using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.Billing;

public sealed class RegieService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patientService;
    private readonly FacturationService _facturation;

    public RegieService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        PatientService patientService,
        FacturationService facturation)
    {
        _dbFactory = dbFactory;
        _patientService = patientService;
        _facturation = facturation;
    }

    private static bool CanRegie(ClaimsPrincipal user) =>
        Rbac.IsIn(user.FindFirstValue(ClaimTypes.Role), Rbac.RegieModule);

    public async Task<IReadOnlyList<RegieFactureRowDto>> ListEncaissementsCandidatesAsync(
        ClaimsPrincipal user,
        bool onlyAwaitingPayment,
        CancellationToken ct = default)
    {
        if (!CanRegie(user))
        {
            return Array.Empty<RegieFactureRowDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<RegieFactureRowDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var q = db.Factures.AsNoTracking()
            .Where(f =>
                f.EtablissementId == etabId.Value
                && f.TotalPatient > 0
                && f.Status != FactureStatuses.Annulee
                && f.Status != FactureStatuses.Brouillon);

        if (onlyAwaitingPayment)
        {
            q = q.Where(f => f.Status == FactureStatuses.Generee || f.Status == FactureStatuses.PayeePartiellement);
        }

        var rows = await q
            .OrderByDescending(f => f.DateCreation)
            .Select(f => new
            {
                f.Id,
                f.FactureNumber,
                f.PatientId,
                PatientFirst = f.Patient!.FirstName,
                PatientLast = f.Patient.LastName,
                f.PatientAdmissionId,
                AdmNum = f.PatientAdmission!.AdmissionNumber,
                f.TotalPatient,
                f.Status,
                f.DateCreation,
            })
            .ToListAsync(ct);

        var ids = rows.ConvertAll(r => r.Id);
        var paidBy = await db.Encaissements.AsNoTracking()
            .Where(e => ids.Contains(e.FactureId) && !e.IsDeleted && e.Status == EncaissementStatuses.Valide)
            .GroupBy(e => e.FactureId)
            .Select(g => new { Id = g.Key, Sum = g.Sum(x => x.Amount) })
            .ToDictionaryAsync(x => x.Id, x => x.Sum, ct);

        var list = new List<RegieFactureRowDto>();
        foreach (var r in rows)
        {
            var paid = paidBy.TryGetValue(r.Id, out var s) ? decimal.Round(s, 2, MidpointRounding.AwayFromZero) : 0m;
            var rem = decimal.Round(Math.Max(0, r.TotalPatient - paid), 2, MidpointRounding.AwayFromZero);
            if (onlyAwaitingPayment && rem <= 0.01m)
            {
                continue;
            }

            list.Add(new RegieFactureRowDto
            {
                FactureId = r.Id,
                FactureNumber = r.FactureNumber,
                PatientId = r.PatientId,
                PatientName = ($"{r.PatientFirst} {r.PatientLast}").Trim(),
                AdmissionId = r.PatientAdmissionId,
                AdmissionNumber = r.AdmNum,
                TotalPatient = r.TotalPatient,
                PaidPatient = paid,
                RemainingPatient = rem,
                FactureStatus = r.Status,
                DateCreation = r.DateCreation,
            });
        }

        return list;
    }

    public async Task<IReadOnlyList<EncaissementListItemDto>> ListRecentEncaissementsAsync(
        ClaimsPrincipal user,
        int take = 200,
        CancellationToken ct = default)
    {
        if (!CanRegie(user))
        {
            return Array.Empty<EncaissementListItemDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<EncaissementListItemDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Encaissements.AsNoTracking()
            .Where(e => !e.IsDeleted && e.Facture!.EtablissementId == etabId.Value)
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Id)
            .Take(take)
            .Select(e => new EncaissementListItemDto
            {
                Id = e.Id,
                FactureId = e.FactureId,
                FactureNumber = e.Facture!.FactureNumber,
                PatientName = (e.Patient!.FirstName + " " + e.Patient.LastName).Trim(),
                Amount = e.Amount,
                PaymentMethod = e.PaymentMethod,
                Date = e.Date,
                Reference = e.Reference,
                Status = e.Status,
            })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error, int? EncaissementId)> TryRecordEncaissementAsync(
        int factureId,
        decimal amount,
        string paymentMethod,
        string? reference,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanRegie(user))
        {
            return (false, "Accès régie refusé.", null);
        }

        var uid = PatientService.GetUserId(user);
        if (uid is null)
        {
            return (false, "Utilisateur non identifié.", null);
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini.", null);
        }

        var method = (paymentMethod ?? string.Empty).Trim();
        if (!PaymentMethods.All.Any(x => x == method))
        {
            return (false, "Mode de paiement invalide.", null);
        }

        var amt = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        if (amt <= 0)
        {
            return (false, "Montant invalide.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var facture = await db.Factures
            .Include(f => f.PatientAdmission)
            .FirstOrDefaultAsync(f => f.Id == factureId && f.EtablissementId == etabId.Value, ct);

        if (facture is null)
        {
            return (false, "Facture introuvable.", null);
        }

        if (facture.TotalPatient <= 0)
        {
            return (false, "Aucun montant patient à encaisser.", null);
        }

        if (facture.Status == FactureStatuses.Annulee || facture.Status == FactureStatuses.Brouillon)
        {
            return (false, "Facture non éligible à l’encaissement.", null);
        }

        var paid = await db.Encaissements.AsNoTracking()
            .Where(e => e.FactureId == factureId && !e.IsDeleted && e.Status == EncaissementStatuses.Valide)
            .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;
        paid = decimal.Round(paid, 2, MidpointRounding.AwayFromZero);
        var remaining = decimal.Round(facture.TotalPatient - paid, 2, MidpointRounding.AwayFromZero);

        if (remaining <= 0)
        {
            return (false, "Facture déjà soldée côté patient.", null);
        }

        if (amt > remaining + 0.01m)
        {
            return (false, $"Montant supérieur au reste à payer ({remaining:N2} DH).", null);
        }

        var enc = new Encaissement
        {
            FactureId = factureId,
            PatientAdmissionId = facture.PatientAdmissionId,
            PatientId = facture.PatientId,
            Amount = amt,
            PaymentMethod = method,
            Date = DateTime.UtcNow,
            Status = EncaissementStatuses.Valide,
            Reference = string.IsNullOrWhiteSpace(reference) ? null : reference.Trim(),
            CreatedByUserId = uid.Value,
        };

        db.Encaissements.Add(enc);
        await db.SaveChangesAsync(ct);

        await FacturePaymentSync.SyncFactureAndAdmissionAsync(db, factureId, ct);

        return (true, null, enc.Id);
    }

    public async Task<FactureDetailDto?> GetFactureForRegieAsync(int factureId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        if (!CanRegie(user))
        {
            return null;
        }

        var detail = await _facturation.GetFactureDetailAsync(factureId, user, ct);
        if (detail is null || detail.TotalPatient <= 0)
        {
            return null;
        }

        return detail;
    }
}
