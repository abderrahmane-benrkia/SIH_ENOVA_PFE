using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Admissions;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.Billing;

public sealed class FacturationService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patientService;

    public FacturationService(IDbContextFactory<ApplicationDbContext> dbFactory, PatientService patientService)
    {
        _dbFactory = dbFactory;
        _patientService = patientService;
    }

    private static string? RoleOf(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.Role);

    private static bool CanUseFacturationModule(ClaimsPrincipal user)
    {
        var r = RoleOf(user);
        return Rbac.IsIn(r, Rbac.FacturationGestionBillingRoles) || Rbac.IsIn(r, Rbac.RegieModule);
    }

    private static bool CanGenerate(ClaimsPrincipal user) =>
        Rbac.IsIn(RoleOf(user), Rbac.FacturationGestionBillingRoles);

    public async Task<bool> EnsureEtablissementAccessAsync(int etablissementId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        return etabId == etablissementId;
    }

    public async Task<IReadOnlyList<AdmissionBillingCandidateDto>> ListBillableAdmissionsAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanGenerate(user))
        {
            return Array.Empty<AdmissionBillingCandidateDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<AdmissionBillingCandidateDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var blockingStatuses = new[]
        {
            FactureStatuses.Generee,
            FactureStatuses.PayeePartiellement,
            FactureStatuses.Payee,
        };

        var rows = await db.PatientAdmissions.AsNoTracking()
            .Where(a =>
                a.EtablissementId == etabId.Value
                && a.TotalGlobal > 0
                && a.AdmissionStatus != AdmissionWorkflowStatuses.Annulee)
            .OrderByDescending(a => a.RealAdmissionDate)
            .ThenByDescending(a => a.Id)
            .Select(a => new
            {
                a.Id,
                a.PatientId,
                PatientFirst = a.Patient!.FirstName,
                PatientLast = a.Patient.LastName,
                a.AdmissionNumber,
                a.RealAdmissionDate,
                a.AdmissionStatus,
                a.TotalGlobal,
                a.TotalPatient,
                a.TotalOrganisme,
                a.PaymentStatus,
                Blocking = db.Factures.Any(f =>
                    f.PatientAdmissionId == a.Id
                    && blockingStatuses.Contains(f.Status)),
                LatestId = db.Factures.AsNoTracking()
                    .Where(f => f.PatientAdmissionId == a.Id)
                    .OrderByDescending(f => f.Id)
                    .Select(f => (int?)f.Id)
                    .FirstOrDefault(),
            })
            .ToListAsync(ct);

        return rows.ConvertAll(r => new AdmissionBillingCandidateDto
        {
            AdmissionId = r.Id,
            PatientId = r.PatientId,
            PatientName = ($"{r.PatientFirst} {r.PatientLast}").Trim(),
            AdmissionNumber = r.AdmissionNumber,
            AdmissionDate = r.RealAdmissionDate,
            AdmissionStatus = r.AdmissionStatus,
            TotalGlobal = r.TotalGlobal,
            TotalPatient = r.TotalPatient,
            TotalOrganisme = r.TotalOrganisme,
            PaymentStatus = r.PaymentStatus,
            HasActiveFacture = r.Blocking,
            LatestFactureId = r.LatestId,
        });
    }

    public async Task<IReadOnlyList<FactureListItemDto>> ListFacturesForAdmissionAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return Array.Empty<FactureListItemDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<FactureListItemDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var ok = await db.PatientAdmissions.AsNoTracking()
            .AnyAsync(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value, ct);
        if (!ok)
        {
            return Array.Empty<FactureListItemDto>();
        }

        var factures = await db.Factures.AsNoTracking()
            .Where(f => f.PatientAdmissionId == admissionId)
            .OrderByDescending(f => f.Id)
            .Select(f => new { f.Id, f.FactureNumber, f.Status, f.DateCreation, f.TotalGlobal, f.TotalPatient, f.TotalOrganisme, f.IsPrinted })
            .ToListAsync(ct);

        var ids = factures.ConvertAll(f => f.Id);
        var paidBy = await db.Encaissements.AsNoTracking()
            .Where(e => ids.Contains(e.FactureId) && !e.IsDeleted && e.Status == EncaissementStatuses.Valide)
            .GroupBy(e => e.FactureId)
            .Select(g => new { Id = g.Key, Sum = g.Sum(x => x.Amount) })
            .ToDictionaryAsync(x => x.Id, x => x.Sum, ct);

        return factures.ConvertAll(f =>
        {
            var paid = paidBy.TryGetValue(f.Id, out var s) ? decimal.Round(s, 2, MidpointRounding.AwayFromZero) : 0m;
            var rem = decimal.Round(Math.Max(0, f.TotalPatient - paid), 2, MidpointRounding.AwayFromZero);
            return new FactureListItemDto
            {
                Id = f.Id,
                FactureNumber = f.FactureNumber,
                Status = f.Status,
                DateCreation = f.DateCreation,
                TotalGlobal = f.TotalGlobal,
                TotalPatient = f.TotalPatient,
                TotalOrganisme = f.TotalOrganisme,
                PaidPatient = paid,
                RemainingPatient = rem,
                IsPrinted = f.IsPrinted,
            };
        });
    }

    public async Task<(bool Ok, string? Error, int? FactureId)> TryGenerateFactureAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanGenerate(user))
        {
            return (false, "Droits insuffisants pour générer une facture.", null);
        }

        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return (false, "Patient introuvable ou accès refusé.", null);
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini.", null);
        }

        var uid = PatientService.GetUserId(user);
        if (uid is null)
        {
            return (false, "Utilisateur non identifié.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var admission = await db.PatientAdmissions
            .Include(a => a.AdmissionPrestations)
            .ThenInclude(l => l.PrestationCatalog)
            .FirstOrDefaultAsync(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value, ct);

        if (admission is null)
        {
            return (false, "Admission introuvable.", null);
        }

        if (string.Equals(admission.AdmissionStatus, AdmissionWorkflowStatuses.Annulee, StringComparison.Ordinal))
        {
            return (false, "Admission annulée.", null);
        }

        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);

        admission = await db.PatientAdmissions
            .Include(a => a.AdmissionPrestations)
            .ThenInclude(l => l.PrestationCatalog)
            .FirstAsync(a => a.Id == admissionId, ct);

        if (admission.TotalGlobal <= 0 || admission.AdmissionPrestations.Count == 0)
        {
            return (false, "Aucune prestation à facturer.", null);
        }

        var blocking = await db.Factures.AnyAsync(f =>
                f.PatientAdmissionId == admissionId
                && (f.Status == FactureStatuses.Generee
                    || f.Status == FactureStatuses.PayeePartiellement
                    || f.Status == FactureStatuses.Payee),
            ct);

        if (blocking)
        {
            return (false, "Une facture active existe déjà pour cette admission.", null);
        }

        var drafts = await db.Factures.Where(f =>
                f.PatientAdmissionId == admissionId && f.Status == FactureStatuses.Brouillon)
            .ToListAsync(ct);
        if (drafts.Count > 0)
        {
            db.Factures.RemoveRange(drafts);
            await db.SaveChangesAsync(ct);
        }

        var year = DateTime.UtcNow.Year;
        var prefix = $"FAC-{year}-";
        var seq = await db.Factures
            .Where(x => x.EtablissementId == etabId.Value && x.FactureNumber.StartsWith(prefix))
            .CountAsync(ct) + 1;
        var number = $"{prefix}{seq:D6}";

        var facture = new Facture
        {
            FactureNumber = number,
            PatientAdmissionId = admissionId,
            PatientId = patientId,
            EtablissementId = etabId.Value,
            DateCreation = DateTime.UtcNow,
            TotalGlobal = admission.TotalGlobal,
            TotalPatient = admission.TotalPatient,
            TotalOrganisme = admission.TotalOrganisme,
            Status = FactureStatuses.Generee,
            GeneratedByUserId = uid.Value,
            IsPrinted = false,
        };

        db.Factures.Add(facture);
        await db.SaveChangesAsync(ct);

        var order = 0;
        foreach (var line in admission.AdmissionPrestations.OrderBy(l => l.Id))
        {
            var cat = line.PrestationCatalog;
            var total = decimal.Round(line.Quantity * line.UnitPrice, 2, MidpointRounding.AwayFromZero);
            db.FactureLines.Add(new FactureLine
            {
                FactureId = facture.Id,
                LineOrder = ++order,
                Code = cat?.Code ?? "—",
                Label = cat?.Label ?? "Prestation",
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice,
                LineTotal = total,
            });
        }

        admission.PaymentStatus = "Facturé";
        await db.SaveChangesAsync(ct);

        return (true, null, facture.Id);
    }

    public async Task<FactureDetailDto?> GetFactureDetailAsync(int factureId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        if (!CanUseFacturationModule(user))
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var f = await db.Factures.AsNoTracking()
            .Where(x => x.Id == factureId)
            .Select(x => new { x.Id, x.EtablissementId })
            .FirstOrDefaultAsync(ct);

        if (f is null || !await EnsureEtablissementAccessAsync(f.EtablissementId, user, ct))
        {
            return null;
        }

        return await LoadFactureDetailCoreAsync(db, factureId, ct);
    }

    public async Task<FactureDetailDto?> GetFactureDetailForAdmissionAsync(
        int factureId,
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanUseFacturationModule(user))
        {
            return null;
        }

        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return null;
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var ok = await db.Factures.AsNoTracking()
            .AnyAsync(f => f.Id == factureId && f.PatientAdmissionId == admissionId && f.PatientId == patientId && f.EtablissementId == etabId.Value, ct);
        if (!ok)
        {
            return null;
        }

        return await LoadFactureDetailCoreAsync(db, factureId, ct);
    }

    private static async Task<FactureDetailDto?> LoadFactureDetailCoreAsync(ApplicationDbContext db, int factureId, CancellationToken ct)
    {
        var head = await db.Factures.AsNoTracking()
            .Where(f => f.Id == factureId)
            .Select(f => new
            {
                f.Id,
                f.FactureNumber,
                f.Status,
                f.DateCreation,
                f.TotalGlobal,
                f.TotalPatient,
                f.TotalOrganisme,
                f.IsPrinted,
                f.PatientId,
                f.PatientAdmissionId,
                PatientFirst = f.Patient!.FirstName,
                PatientLast = f.Patient.LastName,
                PatientCin = f.Patient.Cin,
                PatientBirth = f.Patient.BirthDate,
                EtabName = f.Etablissement!.Name,
                EtabCity = f.Etablissement.City,
                EtabPhone = f.Etablissement.Phone,
                AdmNum = f.PatientAdmission!.AdmissionNumber,
                AdmDate = f.PatientAdmission.RealAdmissionDate,
                f.PatientAdmission.DebtorType,
                f.PatientAdmission.Convention,
                f.PatientAdmission.Organisme,
            })
            .FirstOrDefaultAsync(ct);

        if (head is null)
        {
            return null;
        }

        var lines = await db.FactureLines.AsNoTracking()
            .Where(l => l.FactureId == factureId)
            .OrderBy(l => l.LineOrder)
            .Select(l => new FactureLineSnapshotDto
            {
                LineOrder = l.LineOrder,
                Code = l.Code,
                Label = l.Label,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice,
                LineTotal = l.LineTotal,
            })
            .ToListAsync(ct);

        var paid = await db.Encaissements.AsNoTracking()
            .Where(e => e.FactureId == factureId && !e.IsDeleted && e.Status == EncaissementStatuses.Valide)
            .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;
        paid = decimal.Round(paid, 2, MidpointRounding.AwayFromZero);
        var rem = decimal.Round(Math.Max(0, head.TotalPatient - paid), 2, MidpointRounding.AwayFromZero);

        var debtorLabel = AdmissionDebtorCategories.DisplayLabel(head.DebtorType);
        var parts = new List<string> { debtorLabel };
        if (!string.IsNullOrWhiteSpace(head.Convention))
        {
            parts.Add(head.Convention);
        }

        if (!string.IsNullOrWhiteSpace(head.Organisme))
        {
            parts.Add(head.Organisme);
        }

        return new FactureDetailDto
        {
            Id = head.Id,
            FactureNumber = head.FactureNumber,
            Status = head.Status,
            DateCreation = head.DateCreation,
            TotalGlobal = head.TotalGlobal,
            TotalPatient = head.TotalPatient,
            TotalOrganisme = head.TotalOrganisme,
            PaidPatient = paid,
            RemainingPatient = rem,
            IsPrinted = head.IsPrinted,
            EtablissementName = head.EtabName,
            EtablissementCity = head.EtabCity ?? string.Empty,
            EtablissementPhone = head.EtabPhone,
            PatientId = head.PatientId,
            PatientName = ($"{head.PatientFirst} {head.PatientLast}").Trim(),
            PatientCin = head.PatientCin,
            PatientBirthDate = head.PatientBirth,
            AdmissionId = head.PatientAdmissionId,
            AdmissionNumber = head.AdmNum,
            AdmissionDate = head.AdmDate,
            DebtorSummary = string.Join(" · ", parts),
            Organisme = head.Organisme,
            Lines = lines,
        };
    }

    public async Task<(bool Ok, byte[]? Pdf, string? FileName, string? Error)> TryGetFacturePdfAsync(
        int factureId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanUseFacturationModule(user))
        {
            return (false, null, null, "Accès refusé.");
        }

        var detail = await GetFactureDetailAsync(factureId, user, ct);
        if (detail is null)
        {
            return (false, null, null, "Facture introuvable.");
        }

        var bytes = FacturePdfRenderer.Render(detail);
        var name = $"Facture_{detail.FactureNumber.Replace(' ', '_')}.pdf";
        return (true, bytes, name, null);
    }

    public async Task<(bool Ok, string? Error)> MarkPrintedAsync(int factureId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        if (!CanUseFacturationModule(user))
        {
            return (false, "Accès refusé.");
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var f = await db.Factures.FirstOrDefaultAsync(x => x.Id == factureId && x.EtablissementId == etabId.Value, ct);
        if (f is null)
        {
            return (false, "Facture introuvable.");
        }

        f.IsPrinted = true;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }
}
