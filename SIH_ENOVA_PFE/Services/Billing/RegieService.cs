using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Admissions;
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

    private static bool CanAccessRegieModule(ClaimsPrincipal user) =>
        ModuleAccessAuthorization.CanAccessRegieModule(user);

    private static bool CanEncaisser(ClaimsPrincipal user) =>
        Rbac.CanPerformRegieEncaissement(user.FindFirstValue(ClaimTypes.Role));

    public async Task<IReadOnlyList<RegieFactureRowDto>> ListEncaissementsCandidatesAsync(
        ClaimsPrincipal user,
        bool onlyAwaitingPayment,
        CancellationToken ct = default)
    {
        if (!CanAccessRegieModule(user))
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
            .Where(e => e.FactureId != null && ids.Contains(e.FactureId.Value) && !e.IsDeleted
                && e.Status == EncaissementStatuses.Valide
                && e.CollectionType == EncaissementCollectionTypes.Reglement)
            .GroupBy(e => e.FactureId!.Value)
            .Select(g => new { Id = g.Key, Sum = g.Sum(x => x.Amount) })
            .ToDictionaryAsync(x => x.Id, x => x.Sum, ct);

        var advPaidBy = await db.AdmissionAdvances.AsNoTracking()
            .Where(a => ids.Contains(a.FactureId!.Value) && a.Status == AdmissionAdvanceStatuses.Facture)
            .GroupBy(a => a.FactureId!.Value)
            .Select(g => new { Id = g.Key, Sum = g.Sum(x => x.Amount) })
            .ToDictionaryAsync(x => x.Id, x => x.Sum, ct);

        var list = new List<RegieFactureRowDto>();
        foreach (var r in rows)
        {
            var paid = paidBy.TryGetValue(r.Id, out var s) ? decimal.Round(s, 2, MidpointRounding.AwayFromZero) : 0m;
            if (advPaidBy.TryGetValue(r.Id, out var adv))
            {
                paid += decimal.Round(adv, 2, MidpointRounding.AwayFromZero);
            }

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
        if (!CanAccessRegieModule(user))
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
                FactureId = e.FactureId ?? 0,
                FactureNumber = e.Facture != null ? e.Facture.FactureNumber : "—",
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
        if (!CanEncaisser(user))
        {
            return (false, "Encaissement réservé au régisseur.", null);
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
            .Where(e => e.FactureId == factureId && !e.IsDeleted && e.Status == EncaissementStatuses.Valide
                && e.CollectionType == EncaissementCollectionTypes.Reglement)
            .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;
        var paidAdv = await db.AdmissionAdvances.AsNoTracking()
            .Where(a => a.FactureId == factureId && a.Status == AdmissionAdvanceStatuses.Facture)
            .SumAsync(a => (decimal?)a.Amount, ct) ?? 0m;
        paid = decimal.Round(paid + paidAdv, 2, MidpointRounding.AwayFromZero);
        var remaining = decimal.Round(facture.TotalPatient - paid, 2, MidpointRounding.AwayFromZero);

        if (remaining <= 0)
        {
            return (false, "Facture déjà soldée côté patient.", null);
        }

        if (amt > remaining + 0.01m)
        {
            return (false, $"Montant supérieur au reste à payer ({remaining:N2} DH).", null);
        }

        var pending = await db.Encaissements
            .Where(e => e.FactureId == factureId && !e.IsDeleted
                && e.Status == EncaissementStatuses.EnAttente
                && e.CollectionType == EncaissementCollectionTypes.Reglement)
            .OrderBy(e => e.Id)
            .FirstOrDefaultAsync(ct);

        Encaissement enc;
        if (pending is not null)
        {
            enc = pending;
            enc.Amount = amt;
            enc.PaymentMethod = method;
            enc.Status = EncaissementStatuses.Valide;
            enc.Date = DateTime.UtcNow;
            enc.Reference = string.IsNullOrWhiteSpace(reference) ? null : reference.Trim();
            enc.CashRegister ??= "Caisse principale";
            enc.Rubrique ??= "L13";
            enc.ReceiptNumber ??= $"REG-{facture.FactureNumber}";
        }
        else
        {
            enc = new Encaissement
            {
                FactureId = factureId,
                PatientAdmissionId = facture.PatientAdmissionId,
                PatientId = facture.PatientId,
                Amount = amt,
                PaymentMethod = method,
                CollectionType = EncaissementCollectionTypes.Reglement,
                Date = DateTime.UtcNow,
                Status = EncaissementStatuses.Valide,
                Reference = string.IsNullOrWhiteSpace(reference) ? null : reference.Trim(),
                CashRegister = "Caisse principale",
                Rubrique = "L13",
                ReceiptNumber = $"REG-{facture.FactureNumber}",
                CreatedByUserId = uid.Value,
            };
            db.Encaissements.Add(enc);
        }

        await db.SaveChangesAsync(ct);

        await FacturePaymentSync.SyncFactureAndAdmissionAsync(db, factureId, ct);

        return (true, null, enc.Id);
    }

    public async Task<FactureDetailDto?> GetFactureForRegieAsync(int factureId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        if (!CanEncaisser(user))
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

    public async Task<RegieFactureConsultationDto?> GetFactureConsultationAsync(
        int factureId,
        int? encaissementId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanAccessRegieModule(user))
        {
            return null;
        }

        var facture = await _facturation.GetFactureDetailForRegieConsultationAsync(factureId, user, ct);
        if (facture is null)
        {
            return null;
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var encQ = db.Encaissements.AsNoTracking()
            .Where(e =>
                e.FactureId == factureId
                && !e.IsDeleted
                && e.Patient!.EtablissementId == etabId.Value);

        if (encaissementId is int eid)
        {
            encQ = encQ.Where(e => e.Id == eid);
        }

        var enc = await encQ
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Id)
            .Select(e => new RegieEncaissementSummaryDto
            {
                Id = e.Id,
                ReceiptNumber = e.ReceiptNumber,
                DateUtc = e.Date,
                PaymentMethod = e.PaymentMethod,
                Amount = e.Amount,
                Status = e.Status,
                OperatorName = (e.CreatedByUser!.FirstName + " " + e.CreatedByUser.LastName).Trim(),
            })
            .FirstOrDefaultAsync(ct);

        return new RegieFactureConsultationDto
        {
            Facture = facture,
            Encaissement = enc,
        };
    }

    public async Task<(bool Ok, byte[]? Pdf, string? FileName, string? Error)> TryGetQuittancePdfAsync(
        int encaissementId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanAccessRegieModule(user))
        {
            return (false, null, null, "Accès refusé.");
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, null, null, "Établissement non défini.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var enc = await db.Encaissements.AsNoTracking()
            .Where(e => e.Id == encaissementId && !e.IsDeleted)
            .Select(e => new
            {
                e.Id,
                e.ReceiptNumber,
                e.Date,
                e.Amount,
                e.PaymentMethod,
                e.Status,
                e.FactureId,
                FactureNumber = e.Facture!.FactureNumber,
                PatientName = (e.Patient!.FirstName + " " + e.Patient.LastName).Trim(),
                AdmissionNumber = e.PatientAdmission!.AdmissionNumber,
                EtabName = e.Patient.Etablissement!.Name,
                EtabCity = e.Patient.Etablissement.City,
                EtabPhone = e.Patient.Etablissement.Phone,
                EtabAddress = e.Patient.Etablissement.Address,
                OperatorName = (e.CreatedByUser!.FirstName + " " + e.CreatedByUser.LastName).Trim(),
            })
            .FirstOrDefaultAsync(ct);

        if (enc is null)
        {
            return (false, null, null, "Encaissement introuvable.");
        }

        if (string.IsNullOrWhiteSpace(enc.ReceiptNumber))
        {
            return (false, null, null, "Aucune quittance disponible.");
        }

        var vm = new QuittancePrintVm(
            enc.ReceiptNumber!,
            enc.Date,
            enc.PatientName,
            enc.FactureNumber,
            enc.AdmissionNumber,
            enc.Amount,
            enc.PaymentMethod,
            enc.OperatorName,
            enc.EtabName,
            enc.EtabCity ?? string.Empty,
            enc.EtabPhone,
            enc.EtabAddress);

        var bytes = QuittancePdfRenderer.Render(vm);
        var fileName = $"Quittance_{enc.ReceiptNumber!.Replace(' ', '_')}.pdf";
        return (true, bytes, fileName, null);
    }

    public async Task<IReadOnlyList<RegieEncaissementRowDto>> SearchEncaissementsAsync(
        RegieEncaissementSearchFilter filter,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanAccessRegieModule(user))
        {
            return Array.Empty<RegieEncaissementRowDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<RegieEncaissementRowDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.Encaissements.AsNoTracking()
            .Where(e => !e.IsDeleted && e.Facture!.EtablissementId == etabId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            q = q.Where(e => e.Status == filter.Status.Trim());
        }

        if (!string.IsNullOrWhiteSpace(filter.CollectionType))
        {
            q = q.Where(e => e.CollectionType == filter.CollectionType.Trim());
        }

        if (!string.IsNullOrWhiteSpace(filter.PaymentMethod))
        {
            q = q.Where(e => e.PaymentMethod == filter.PaymentMethod.Trim());
        }

        if (!string.IsNullOrWhiteSpace(filter.CashRegister))
        {
            var cr = filter.CashRegister.Trim();
            q = q.Where(e => e.CashRegister != null && e.CashRegister.Contains(cr));
        }

        if (filter.EncaissementFromUtc is not null)
        {
            q = q.Where(e => e.Date >= filter.EncaissementFromUtc.Value);
        }

        if (filter.EncaissementToUtc is not null)
        {
            q = q.Where(e => e.Date <= filter.EncaissementToUtc.Value);
        }

        if (filter.AdmissionFromUtc is not null)
        {
            var d = DateOnly.FromDateTime(filter.AdmissionFromUtc.Value);
            q = q.Where(e => e.PatientAdmission!.RealAdmissionDate >= d);
        }

        if (filter.AdmissionToUtc is not null)
        {
            var d = DateOnly.FromDateTime(filter.AdmissionToUtc.Value);
            q = q.Where(e => e.PatientAdmission!.RealAdmissionDate <= d);
        }

        if (!string.IsNullOrWhiteSpace(filter.AdmissionNumber))
        {
            var t = filter.AdmissionNumber.Trim();
            q = q.Where(e => e.PatientAdmission!.AdmissionNumber.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.FactureNumber))
        {
            var t = filter.FactureNumber.Trim();
            q = q.Where(e => e.Facture!.FactureNumber.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.PatientIpp))
        {
            var t = filter.PatientIpp.Trim();
            q = q.Where(e => e.Patient!.Ipp != null && e.Patient.Ipp.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.PatientLastName))
        {
            var t = filter.PatientLastName.Trim();
            q = q.Where(e => e.Patient!.LastName.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.PatientFirstName))
        {
            var t = filter.PatientFirstName.Trim();
            q = q.Where(e => e.Patient!.FirstName.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.Organisme))
        {
            var t = filter.Organisme.Trim();
            q = q.Where(e => e.Patient!.Organisme != null && e.Patient.Organisme.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.OperatorName))
        {
            var t = filter.OperatorName.Trim();
            q = q.Where(e =>
                (e.CreatedByUser!.FirstName + " " + e.CreatedByUser.LastName).Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.ReceiptFrom))
        {
            q = q.Where(e => e.ReceiptNumber != null && string.Compare(e.ReceiptNumber, filter.ReceiptFrom.Trim()) >= 0);
        }

        if (!string.IsNullOrWhiteSpace(filter.ReceiptTo))
        {
            q = q.Where(e => e.ReceiptNumber != null && string.Compare(e.ReceiptNumber, filter.ReceiptTo.Trim()) <= 0);
        }

        if (filter.Sent == true)
        {
            q = q.Where(e => e.TransferId != null);
        }
        else if (filter.Sent == false)
        {
            q = q.Where(e => e.TransferId == null);
        }

        var encRows = await q
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Id)
            .Take(500)
            .Select(e => new RegieEncaissementRowDto
            {
                EncaissementId = e.Id,
                FactureId = e.FactureId ?? 0,
                AdmissionId = e.PatientAdmissionId,
                PatientId = e.PatientId,
                EncaissementDateUtc = e.Date,
                AdmissionDateUtc = e.PatientAdmission!.RealAdmissionDate.ToDateTime(TimeOnly.MinValue),
                OperatorName = (e.CreatedByUser!.FirstName + " " + e.CreatedByUser.LastName).Trim(),
                Organisme = e.Patient!.Organisme,
                AdmissionNumber = e.PatientAdmission.AdmissionNumber,
                AdmissionType = e.PatientAdmission.TypeAdmission,
                FactureNumber = e.Facture!.FactureNumber,
                PatientLastName = e.Patient.LastName,
                PatientFirstName = e.Patient.FirstName,
                PaymentMethod = e.PaymentMethod,
                BankName = e.BankName,
                Reference = e.Reference,
                CollectionType = e.CollectionType,
                Amount = e.Amount,
                ReceiptNumber = e.ReceiptNumber,
                Status = e.Status,
                CashRegister = e.CashRegister,
                IsPendingCreation = false,
            })
            .ToListAsync(ct);

        var includeCandidates = string.IsNullOrWhiteSpace(filter.Status)
            || string.Equals(filter.Status, EncaissementStatuses.EnAttente, StringComparison.Ordinal);

        if (!includeCandidates)
        {
            return encRows;
        }

        var candidates = await ListEncaissementsCandidatesAsync(user, onlyAwaitingPayment: true, ct);
        var factureIdsWithEnc = encRows.Where(r => r.EncaissementId > 0).Select(r => r.FactureId).ToHashSet();
        var pendingFactureIds = encRows
            .Where(r => r.Status == EncaissementStatuses.EnAttente)
            .Select(r => r.FactureId)
            .ToHashSet();

        foreach (var c in candidates)
        {
            if (factureIdsWithEnc.Contains(c.FactureId) && pendingFactureIds.Contains(c.FactureId))
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(filter.FactureNumber)
                && !c.FactureNumber.Contains(filter.FactureNumber.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(filter.AdmissionNumber)
                && !c.AdmissionNumber.Contains(filter.AdmissionNumber.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(filter.PatientLastName)
                && !c.PatientName.Contains(filter.PatientLastName.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(filter.PatientFirstName)
                && !c.PatientName.Contains(filter.PatientFirstName.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            encRows.Add(new RegieEncaissementRowDto
            {
                EncaissementId = null,
                FactureId = c.FactureId,
                AdmissionId = c.AdmissionId,
                PatientId = c.PatientId,
                EncaissementDateUtc = null,
                AdmissionDateUtc = c.DateCreation,
                OperatorName = "—",
                Organisme = "PAYANT",
                AdmissionNumber = c.AdmissionNumber,
                AdmissionType = "—",
                FactureNumber = c.FactureNumber,
                PatientLastName = c.PatientName,
                PatientFirstName = string.Empty,
                PaymentMethod = PaymentMethods.Especes,
                CollectionType = EncaissementCollectionTypes.Reglement,
                Amount = c.RemainingPatient,
                Status = EncaissementStatuses.EnAttente,
                IsPendingCreation = true,
            });
        }

        var awaitingFacture = await ListPayantDirectAwaitingFactureAsync(filter, user, ct);
        var existingAdmissionIds = encRows.Select(r => r.AdmissionId).Where(id => id > 0).ToHashSet();
        foreach (var row in awaitingFacture)
        {
            if (row.AdmissionId > 0 && existingAdmissionIds.Contains(row.AdmissionId))
            {
                continue;
            }

            encRows.Add(row);
        }

        return encRows
            .OrderByDescending(r => r.EncaissementDateUtc ?? r.AdmissionDateUtc)
            .ToList();
    }

    public async Task<(bool Ok, string? Error, int? FactureId)> EnsureFactureForRowAsync(
        RegieEncaissementRowDto row,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (row.FactureId > 0)
        {
            return (true, null, row.FactureId);
        }

        if (!row.AwaitingFacture || row.AdmissionId <= 0 || row.PatientId <= 0)
        {
            return (false, "Facture introuvable pour cet encaissement.", null);
        }

        var (prepOk, prepErr) = await _facturation.PreparePayantDirectAdmissionForRegieAsync(
            row.AdmissionId,
            row.PatientId,
            user,
            ct);
        if (!prepOk)
        {
            return (false, prepErr ?? "Impossible de préparer la facture.", null);
        }

        var factureId = await _facturation.GetActiveFactureIdForAdmissionAsync(row.AdmissionId, user, ct);
        if (factureId is null or <= 0)
        {
            return (false, "Facture non générée après préparation.", null);
        }

        return (true, null, factureId);
    }

    private async Task<IReadOnlyList<RegieEncaissementRowDto>> ListPayantDirectAwaitingFactureAsync(
        RegieEncaissementSearchFilter filter,
        ClaimsPrincipal user,
        CancellationToken ct)
    {
        if (!CanAccessRegieModule(user))
        {
            return Array.Empty<RegieEncaissementRowDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<RegieEncaissementRowDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var activeFactureAdmissionIds = await db.Factures.AsNoTracking()
            .Where(f =>
                f.EtablissementId == etabId.Value
                && (f.Status == FactureStatuses.Generee
                    || f.Status == FactureStatuses.PayeePartiellement
                    || f.Status == FactureStatuses.Payee))
            .Select(f => f.PatientAdmissionId)
            .Distinct()
            .ToListAsync(ct);
        var activeSet = activeFactureAdmissionIds.ToHashSet();

        var q = db.PatientAdmissions.AsNoTracking()
            .Where(a =>
                a.EtablissementId == etabId.Value
                && a.DebtorType == AdmissionDebtorCategories.PayantDirect
                && a.AdmissionStatus != AdmissionWorkflowStatuses.Annulee
                && !activeSet.Contains(a.Id));

        if (!string.IsNullOrWhiteSpace(filter.AdmissionNumber))
        {
            var t = filter.AdmissionNumber.Trim();
            q = q.Where(a => a.AdmissionNumber.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.PatientIpp))
        {
            var t = filter.PatientIpp.Trim();
            q = q.Where(a => a.Patient!.Ipp != null && a.Patient.Ipp.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.PatientLastName))
        {
            var t = filter.PatientLastName.Trim();
            q = q.Where(a => a.Patient!.LastName.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.PatientFirstName))
        {
            var t = filter.PatientFirstName.Trim();
            q = q.Where(a => a.Patient!.FirstName.Contains(t));
        }

        if (filter.AdmissionFromUtc is not null)
        {
            var d = DateOnly.FromDateTime(filter.AdmissionFromUtc.Value);
            q = q.Where(a => a.RealAdmissionDate >= d);
        }

        if (filter.AdmissionToUtc is not null)
        {
            var d = DateOnly.FromDateTime(filter.AdmissionToUtc.Value);
            q = q.Where(a => a.RealAdmissionDate <= d);
        }

        return await q
            .OrderByDescending(a => a.RealAdmissionDate)
            .ThenByDescending(a => a.Id)
            .Select(a => new RegieEncaissementRowDto
            {
                EncaissementId = null,
                FactureId = 0,
                AdmissionId = a.Id,
                PatientId = a.PatientId,
                AwaitingFacture = true,
                EncaissementDateUtc = null,
                AdmissionDateUtc = a.RealAdmissionDate.ToDateTime(TimeOnly.MinValue),
                OperatorName = "—",
                Organisme = "PAYANT",
                AdmissionNumber = a.AdmissionNumber,
                AdmissionType = a.TypeAdmission,
                FactureNumber = "—",
                PatientLastName = a.Patient!.LastName,
                PatientFirstName = a.Patient.FirstName,
                PaymentMethod = PaymentMethods.Especes,
                CollectionType = EncaissementCollectionTypes.Reglement,
                Amount = a.TotalPatient > 0 ? a.TotalPatient : 0m,
                Status = EncaissementStatuses.EnAttente,
                IsPendingCreation = true,
            })
            .Take(200)
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error, int? EncaissementId)> CreatePendingEncaissementAsync(
        int factureId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var detail = await GetFactureForRegieAsync(factureId, user, ct);
        if (detail is null)
        {
            return (false, "Facture introuvable.", null);
        }

        return await SaveEncaissementAsync(new RegieEncaissementSaveCommand
        {
            FactureId = factureId,
            Amount = detail.RemainingPatient,
            PaymentMethod = PaymentMethods.Especes,
            CashRegister = RegieCashRegisters.CentraleMereEnfant,
            Rubrique = "L13",
            ConfirmPayment = false,
        }, user, ct);
    }

    public async Task<(bool Ok, string? Error, int? EncaissementId)> SaveEncaissementAsync(
        RegieEncaissementSaveCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanEncaisser(user))
        {
            return (false, "Encaissement réservé au régisseur.", null);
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

        var method = (cmd.PaymentMethod ?? string.Empty).Trim();
        if (!PaymentMethods.All.Contains(method))
        {
            return (false, "Mode de paiement invalide.", null);
        }

        var amt = decimal.Round(cmd.Amount, 2, MidpointRounding.AwayFromZero);
        if (amt <= 0)
        {
            return (false, "Montant invalide.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var facture = await db.Factures
            .FirstOrDefaultAsync(f => f.Id == cmd.FactureId && f.EtablissementId == etabId.Value, ct);
        if (facture is null)
        {
            return (false, "Facture introuvable.", null);
        }

        var remaining = await GetRemainingPatientAsync(db, cmd.FactureId, ct);
        if (remaining <= 0 && cmd.ConfirmPayment)
        {
            return (false, "Facture déjà soldée.", null);
        }

        if (cmd.ConfirmPayment && amt > remaining + 0.01m)
        {
            return (false, $"Montant supérieur au reste ({remaining:N2} DH).", null);
        }

        Encaissement? enc = null;
        if (cmd.EncaissementId is > 0)
        {
            enc = await db.Encaissements.FirstOrDefaultAsync(
                e => e.Id == cmd.EncaissementId && !e.IsDeleted && e.FactureId == cmd.FactureId, ct);
        }
        else
        {
            enc = await db.Encaissements
                .Where(e => e.FactureId == cmd.FactureId && !e.IsDeleted
                    && e.Status == EncaissementStatuses.EnAttente)
                .OrderBy(e => e.Id)
                .FirstOrDefaultAsync(ct);
        }

        if (enc is null)
        {
            enc = new Encaissement
            {
                FactureId = cmd.FactureId,
                PatientAdmissionId = facture.PatientAdmissionId,
                PatientId = facture.PatientId,
                CollectionType = EncaissementCollectionTypes.Reglement,
                CreatedByUserId = uid.Value,
            };
            db.Encaissements.Add(enc);
        }

        enc.Amount = amt;
        enc.PaymentMethod = method;
        enc.Reference = string.IsNullOrWhiteSpace(cmd.Reference) ? null : cmd.Reference.Trim();
        enc.BankName = string.IsNullOrWhiteSpace(cmd.BankName) ? null : cmd.BankName.Trim();
        enc.Rubrique = string.IsNullOrWhiteSpace(cmd.Rubrique) ? "L13" : cmd.Rubrique.Trim();
        enc.CashRegister = string.IsNullOrWhiteSpace(cmd.CashRegister)
            ? RegieCashRegisters.CentraleMereEnfant
            : cmd.CashRegister.Trim();
        enc.Observation = string.IsNullOrWhiteSpace(cmd.Observation) ? null : cmd.Observation.Trim();
        enc.Date = DateTime.UtcNow;
        enc.ReceiptNumber ??= $"REG-{facture.FactureNumber}";

        if (cmd.ConfirmPayment)
        {
            enc.Status = EncaissementStatuses.Valide;
            await db.SaveChangesAsync(ct);
            await FacturePaymentSync.SyncFactureAndAdmissionAsync(db, cmd.FactureId, ct);
        }
        else
        {
            enc.Status = EncaissementStatuses.EnAttente;
            await db.SaveChangesAsync(ct);
        }

        return (true, null, enc.Id);
    }

    public async Task<(bool Ok, string? Error)> CancelEncaissementAsync(
        int encaissementId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanEncaisser(user))
        {
            return (false, "Annulation réservée au régisseur.");
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var enc = await db.Encaissements
            .Include(e => e.Facture)
            .FirstOrDefaultAsync(e => e.Id == encaissementId && !e.IsDeleted
                && e.Facture!.EtablissementId == etabId.Value, ct);
        if (enc is null)
        {
            return (false, "Encaissement introuvable.");
        }

        if (enc.Status is not (EncaissementStatuses.EnAttente or EncaissementStatuses.Valide))
        {
            return (false, "Cet encaissement ne peut pas être annulé.");
        }

        if (enc.TransferId is not null)
        {
            return (false, "Encaissement déjà transféré — annulation impossible.");
        }

        if (enc.VersementId is not null)
        {
            return (false, "Encaissement déjà versé — annulation impossible.");
        }

        var factureId = enc.FactureId;
        var wasValidated = enc.Status == EncaissementStatuses.Valide;

        enc.Status = EncaissementStatuses.Annule;
        enc.IsDeleted = true;
        enc.DeletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        if (wasValidated && factureId is > 0)
        {
            await FacturePaymentSync.SyncFactureAndAdmissionAsync(db, factureId.Value, ct);
        }

        return (true, null);
    }

    public async Task<IReadOnlyList<RegieEncaissementRowDto>> SearchForTransferAsync(
        RegieTransferSearchFilter filter,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var baseFilter = new RegieEncaissementSearchFilter
        {
            EncaissementFromUtc = filter.EncaissementFromUtc,
            EncaissementToUtc = filter.EncaissementToUtc,
            AdmissionFromUtc = filter.AdmissionFromUtc,
            AdmissionToUtc = filter.AdmissionToUtc,
            Organisme = filter.Organisme,
            PaymentMethod = filter.PaymentMethod,
            CollectionType = filter.CollectionType,
            AdmissionNumber = filter.AdmissionNumber,
            PatientIpp = filter.PatientIpp,
            PatientLastName = filter.PatientLastName,
            PatientFirstName = filter.PatientFirstName,
            OperatorName = filter.OperatorName,
            ReceiptFrom = filter.ReceiptFrom,
            ReceiptTo = filter.ReceiptTo,
            CashRegister = filter.CashRegister,
            Status = EncaissementStatuses.Valide,
            Sent = filter.Sent,
        };

        var rows = (await SearchEncaissementsAsync(baseFilter, user, ct))
            .Where(r => r.EncaissementId is not null)
            .ToList();
        return rows;
    }

    public async Task<(bool Ok, string? Error, int? TransferId)> SendTransferAsync(
        IReadOnlyList<int> encaissementIds,
        string cashRegisterFrom,
        string cashRegisterTo,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanEncaisser(user) || encaissementIds.Count == 0)
        {
            return (false, "Sélection vide.", null);
        }

        var uid = PatientService.GetUserId(user);
        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (uid is null || etabId is null)
        {
            return (false, "Accès refusé.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var encs = await db.Encaissements
            .Where(e => encaissementIds.Contains(e.Id) && !e.IsDeleted
                && e.Status == EncaissementStatuses.Valide
                && e.TransferId == null
                && e.Facture!.EtablissementId == etabId.Value)
            .ToListAsync(ct);

        if (encs.Count == 0)
        {
            return (false, "Aucun encaissement éligible.", null);
        }

        var transfer = new EncaissementTransfer
        {
            EtablissementId = etabId.Value,
            TransferDateUtc = DateTime.UtcNow,
            CreatedByUserId = uid.Value,
            CashRegisterFrom = string.IsNullOrWhiteSpace(cashRegisterFrom)
                ? RegieCashRegisters.CentraleMereEnfant
                : cashRegisterFrom.Trim(),
            CashRegisterTo = string.IsNullOrWhiteSpace(cashRegisterTo)
                ? RegieCashRegisters.CentraleSpecialites
                : cashRegisterTo.Trim(),
            Status = EncaissementTransferStatuses.Envoye,
        };

        foreach (var e in encs)
        {
            transfer.AmountCash += e.PaymentMethod == PaymentMethods.Especes ? e.Amount : 0;
            transfer.AmountCheque += e.PaymentMethod == PaymentMethods.Cheque ? e.Amount : 0;
            transfer.AmountTpe += e.PaymentMethod == PaymentMethods.Carte ? e.Amount : 0;
            transfer.AmountVirement += e.PaymentMethod == PaymentMethods.Virement ? e.Amount : 0;
        }

        db.EncaissementTransfers.Add(transfer);
        await db.SaveChangesAsync(ct);

        foreach (var e in encs)
        {
            e.Transfer = transfer;
            e.TransferId = transfer.Id;
        }

        await db.SaveChangesAsync(ct);
        return (true, null, transfer.Id);
    }

    public async Task<IReadOnlyList<RegieTransferRowDto>> SearchTransfersForReceptionAsync(
        RegieTransferReceptionSearchFilter filter,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanAccessRegieModule(user))
        {
            return Array.Empty<RegieTransferRowDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<RegieTransferRowDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.EncaissementTransfers.AsNoTracking()
            .Where(t => t.EtablissementId == etabId.Value
                && t.Status == EncaissementTransferStatuses.Envoye);

        if (filter.TransferFromUtc is not null)
        {
            q = q.Where(t => t.TransferDateUtc >= filter.TransferFromUtc.Value);
        }

        if (filter.TransferToUtc is not null)
        {
            q = q.Where(t => t.TransferDateUtc <= filter.TransferToUtc.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.TransferNumber)
            && int.TryParse(filter.TransferNumber.Trim(), out var tid))
        {
            q = q.Where(t => t.Id == tid);
        }

        if (!string.IsNullOrWhiteSpace(filter.OperatorName))
        {
            var t = filter.OperatorName.Trim();
            q = q.Where(tfr =>
                (tfr.CreatedByUser!.FirstName + " " + tfr.CreatedByUser.LastName).Contains(t));
        }

        return await q
            .OrderByDescending(t => t.TransferDateUtc)
            .Select(t => new RegieTransferRowDto
            {
                Id = t.Id,
                TransferDateUtc = t.TransferDateUtc,
                OperatorName = (t.CreatedByUser!.FirstName + " " + t.CreatedByUser.LastName).Trim(),
                ReceptionOperatorName = t.ReceivedByUser == null
                    ? null
                    : (t.ReceivedByUser.FirstName + " " + t.ReceivedByUser.LastName).Trim(),
                CashRegisterFrom = t.CashRegisterFrom,
                CashRegisterTo = t.CashRegisterTo,
                AmountCash = t.AmountCash,
                AmountCheque = t.AmountCheque,
                AmountTpe = t.AmountTpe,
                AmountVirement = t.AmountVirement,
                Status = t.Status,
                EncaissementCount = t.Encaissements.Count,
            })
            .Take(200)
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> ReceiveTransferAsync(
        int transferId,
        string receptionStatus,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanAccessRegieModule(user))
        {
            return (false, "Accès refusé.");
        }

        var uid = PatientService.GetUserId(user);
        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (uid is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        var status = receptionStatus.Trim();
        if (status is not (EncaissementTransferStatuses.Recu
            or EncaissementTransferStatuses.RecuAvecReserve
            or EncaissementTransferStatuses.Refuse))
        {
            return (false, "Statut de réception invalide.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.EncaissementTransfers
            .FirstOrDefaultAsync(t => t.Id == transferId && t.EtablissementId == etabId.Value, ct);
        if (transfer is null)
        {
            return (false, "Transfert introuvable.");
        }

        if (transfer.Status != EncaissementTransferStatuses.Envoye)
        {
            return (false, "Ce transfert n'est plus en attente de réception.");
        }

        transfer.Status = status;
        transfer.ReceivedByUserId = uid;
        transfer.ReceivedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<EncaissementListItemDto?> GetEncaissementAsync(
        int encaissementId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanAccessRegieModule(user))
        {
            return null;
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Encaissements.AsNoTracking()
            .Where(e => e.Id == encaissementId && !e.IsDeleted && e.Facture!.EtablissementId == etabId.Value)
            .Select(e => new EncaissementListItemDto
            {
                Id = e.Id,
                FactureId = e.FactureId ?? 0,
                FactureNumber = e.Facture!.FactureNumber,
                PatientName = (e.Patient!.FirstName + " " + e.Patient.LastName).Trim(),
                Amount = e.Amount,
                PaymentMethod = e.PaymentMethod,
                Date = e.Date,
                Reference = e.Reference,
                Status = e.Status,
                CollectionType = e.CollectionType,
                ReceiptNumber = e.ReceiptNumber,
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<RegieRefundRowDto>> SearchRefundsAsync(
        RegieRefundSearchFilter filter,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanAccessRegieModule(user))
        {
            return Array.Empty<RegieRefundRowDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<RegieRefundRowDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.AdmissionRefunds.AsNoTracking()
            .Where(r => r.PatientAdmission!.EtablissementId == etabId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            q = q.Where(r => r.Status == filter.Status.Trim());
        }

        if (!string.IsNullOrWhiteSpace(filter.RefundNumber))
        {
            var t = filter.RefundNumber.Trim();
            q = q.Where(r => r.RefundNumber.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.AdmissionNumber))
        {
            var t = filter.AdmissionNumber.Trim();
            q = q.Where(r => r.PatientAdmission!.AdmissionNumber.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.PatientIpp))
        {
            var t = filter.PatientIpp.Trim();
            q = q.Where(r => r.PatientAdmission!.Patient!.Ipp != null
                && r.PatientAdmission.Patient.Ipp.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.PatientLastName))
        {
            var t = filter.PatientLastName.Trim();
            q = q.Where(r => r.PatientAdmission!.Patient!.LastName.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.PatientFirstName))
        {
            var t = filter.PatientFirstName.Trim();
            q = q.Where(r => r.PatientAdmission!.Patient!.FirstName.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(filter.TypeRefund))
        {
            q = q.Where(r => r.TypeRefund == filter.TypeRefund.Trim());
        }

        if (filter.AdmissionFromUtc is not null)
        {
            var d = DateOnly.FromDateTime(filter.AdmissionFromUtc.Value);
            q = q.Where(r => r.PatientAdmission!.RealAdmissionDate >= d);
        }

        if (filter.AdmissionToUtc is not null)
        {
            var d = DateOnly.FromDateTime(filter.AdmissionToUtc.Value);
            q = q.Where(r => r.PatientAdmission!.RealAdmissionDate <= d);
        }

        return await q
            .OrderByDescending(r => r.CreatedAt)
            .Take(300)
            .Select(r => new RegieRefundRowDto
            {
                Id = r.Id,
                CreatedAt = r.CreatedAt,
                OperatorName = (r.CreatedByUser!.FirstName + " " + r.CreatedByUser.LastName).Trim(),
                Organisme = r.PatientAdmission!.Patient!.Organisme,
                AdmissionNumber = r.PatientAdmission.AdmissionNumber,
                AdmissionType = r.PatientAdmission.TypeAdmission,
                PatientName = (r.PatientAdmission.Patient!.FirstName + " " + r.PatientAdmission.Patient.LastName).Trim(),
                PatientId = r.PatientAdmission.PatientId,
                AdmissionId = r.PatientAdmissionId,
                Amount = r.Amount,
                Description = r.Description,
                RefundNumber = r.RefundNumber,
                TypeRefund = r.TypeRefund,
                Status = r.Status,
            })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> ProcessRefundAsync(
        RegieRefundProcessCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanAccessRegieModule(user))
        {
            return (false, "Accès refusé.");
        }

        var uid = PatientService.GetUserId(user);
        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (uid is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var refund = await db.AdmissionRefunds
            .Include(r => r.PatientAdmission)
            .FirstOrDefaultAsync(r => r.Id == cmd.RefundId
                && r.PatientAdmission!.EtablissementId == etabId.Value, ct);
        if (refund is null)
        {
            return (false, "Remboursement introuvable.");
        }

        if (refund.Status == RegieRefundStatuses.Rembourse)
        {
            return (false, "Déjà remboursé.");
        }

        var amt = decimal.Round(cmd.Amount, 2, MidpointRounding.AwayFromZero);
        if (amt <= 0)
        {
            return (false, "Montant invalide.");
        }

        var adm = refund.PatientAdmission!;
        refund.TypeRefund = cmd.TypeRefund.Trim();
        refund.Amount = amt;
        refund.Description = cmd.Description;
        refund.CashRegister = string.IsNullOrWhiteSpace(cmd.CashRegister)
            ? RegieCashRegisters.CentraleMereEnfant
            : cmd.CashRegister.Trim();
        refund.Status = RegieRefundStatuses.Rembourse;
        refund.ProcessedAtUtc = DateTime.UtcNow;

        if (string.IsNullOrWhiteSpace(refund.RefundNumber))
        {
            refund.RefundNumber = $"REM-{refund.Id:D6}";
        }

        db.Encaissements.Add(new Encaissement
        {
            PatientAdmissionId = adm.Id,
            PatientId = adm.PatientId,
            Amount = amt,
            PaymentMethod = cmd.TypeRefund,
            CollectionType = EncaissementCollectionTypes.Remboursement,
            Date = DateTime.UtcNow,
            Status = EncaissementStatuses.Valide,
            CashRegister = refund.CashRegister,
            Rubrique = "REM",
            ReceiptNumber = refund.RefundNumber,
            CreatedByUserId = uid.Value,
        });

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<IReadOnlyList<RegieEncaissementRowDto>> ListEncaissementsForVersementAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var filter = new RegieEncaissementSearchFilter
        {
            Status = EncaissementStatuses.Valide,
        };
        var rows = (await SearchEncaissementsAsync(filter, user, ct))
            .Where(r => r.EncaissementId is not null)
            .ToList();

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<RegieEncaissementRowDto>();
        }

        var withVersement = await db.Encaissements.AsNoTracking()
            .Where(e => e.VersementId != null && !e.IsDeleted && e.Facture!.EtablissementId == etabId.Value)
            .Select(e => e.Id)
            .ToListAsync(ct);
        var set = withVersement.ToHashSet();
        return rows.Where(r => r.EncaissementId is not null && !set.Contains(r.EncaissementId.Value)).ToList();
    }

    public async Task<IReadOnlyList<RegieVersementRowDto>> SearchVersementsAsync(
        RegieVersementSearchFilter filter,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanAccessRegieModule(user))
        {
            return Array.Empty<RegieVersementRowDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<RegieVersementRowDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.RegieVersements.AsNoTracking()
            .Where(v => v.EtablissementId == etabId.Value);

        if (filter.PaymentFromUtc is not null)
        {
            q = q.Where(v => v.PaymentDateUtc >= filter.PaymentFromUtc.Value);
        }

        if (filter.PaymentToUtc is not null)
        {
            q = q.Where(v => v.PaymentDateUtc <= filter.PaymentToUtc.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.OperatorName))
        {
            var t = filter.OperatorName.Trim();
            q = q.Where(v =>
                (v.CreatedByUser!.FirstName + " " + v.CreatedByUser.LastName).Contains(t));
        }

        return await q
            .OrderByDescending(v => v.CreatedAtUtc)
            .Select(v => new RegieVersementRowDto
            {
                Id = v.Id,
                CreatedAtUtc = v.CreatedAtUtc,
                OperatorName = (v.CreatedByUser!.FirstName + " " + v.CreatedByUser.LastName).Trim(),
                AmountCash = v.AmountCash,
                AmountCheque = v.AmountCheque,
                AmountTpe = v.AmountTpe,
                AmountVirement = v.AmountVirement,
                Status = v.Status,
            })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error, int? VersementId)> CreateVersementAsync(
        RegieVersementCreateCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanEncaisser(user) || cmd.EncaissementIds.Count == 0)
        {
            return (false, "Sélectionnez au moins un encaissement.", null);
        }

        var uid = PatientService.GetUserId(user);
        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (uid is null || etabId is null)
        {
            return (false, "Accès refusé.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var encs = await db.Encaissements
            .Where(e => cmd.EncaissementIds.Contains(e.Id) && !e.IsDeleted
                && e.Status == EncaissementStatuses.Valide
                && e.VersementId == null
                && e.Facture!.EtablissementId == etabId.Value)
            .ToListAsync(ct);

        if (encs.Count == 0)
        {
            return (false, "Aucun encaissement éligible.", null);
        }

        var versement = new RegieVersement
        {
            EtablissementId = etabId.Value,
            PaymentDateUtc = cmd.PaymentDateUtc == default ? DateTime.UtcNow : cmd.PaymentDateUtc,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = uid.Value,
            ReceiptNumber = cmd.ReceiptNumber,
            BankName = cmd.BankName,
            BankAccount = cmd.BankAccount,
            AttachmentFileName = cmd.AttachmentFileName,
            Status = RegieVersementStatuses.Recu,
        };

        foreach (var e in encs)
        {
            versement.AmountCash += e.PaymentMethod == PaymentMethods.Especes ? e.Amount : 0;
            versement.AmountCheque += e.PaymentMethod == PaymentMethods.Cheque ? e.Amount : 0;
            versement.AmountTpe += e.PaymentMethod == PaymentMethods.Carte ? e.Amount : 0;
            versement.AmountVirement += e.PaymentMethod == PaymentMethods.Virement ? e.Amount : 0;
        }

        db.RegieVersements.Add(versement);
        await db.SaveChangesAsync(ct);

        foreach (var e in encs)
        {
            e.VersementId = versement.Id;
        }

        await db.SaveChangesAsync(ct);
        return (true, null, versement.Id);
    }

    private static async Task<decimal> GetRemainingPatientAsync(
        ApplicationDbContext db,
        int factureId,
        CancellationToken ct)
    {
        var facture = await db.Factures.AsNoTracking().FirstAsync(f => f.Id == factureId, ct);
        var paid = await db.Encaissements.AsNoTracking()
            .Where(e => e.FactureId == factureId && !e.IsDeleted && e.Status == EncaissementStatuses.Valide
                && e.CollectionType == EncaissementCollectionTypes.Reglement)
            .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;
        var paidAdv = await db.AdmissionAdvances.AsNoTracking()
            .Where(a => a.FactureId == factureId && a.Status == AdmissionAdvanceStatuses.Facture)
            .SumAsync(a => (decimal?)a.Amount, ct) ?? 0m;
        return decimal.Round(Math.Max(0, facture.TotalPatient - paid - paidAdv), 2, MidpointRounding.AwayFromZero);
    }
}
