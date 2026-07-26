using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Admissions;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.Billing;

public sealed class AdmissionBillingService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patientService;

    public AdmissionBillingService(IDbContextFactory<ApplicationDbContext> dbFactory, PatientService patientService)
    {
        _dbFactory = dbFactory;
        _patientService = patientService;
    }

    private static bool CanAccess(ClaimsPrincipal user) =>
        Rbac.CanShowFacturationHub(user.FindFirstValue(ClaimTypes.Role))
        || Rbac.IsIn(user.FindFirstValue(ClaimTypes.Role), Rbac.FacturationGestionBillingRoles)
        || Rbac.IsIn(user.FindFirstValue(ClaimTypes.Role), Rbac.RegieModule);

    public async Task<bool> EnsureAdmissionAccessAsync(int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!CanAccess(user) || !await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return false;
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return false;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.PatientAdmissions.AsNoTracking()
            .AnyAsync(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value, ct);
    }

    public async Task<AdmissionBillingTotalsDto?> GetTotalsAsync(int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);

        var adm = await db.PatientAdmissions.AsNoTracking().FirstAsync(a => a.Id == admissionId, ct);
        var actes = await db.AdmissionPrestations.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .SumAsync(l => (decimal?)(l.Quantity * l.UnitPrice), ct) ?? 0m;
        var sejour = await db.AdmissionStayLines.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .SumAsync(l => (decimal?)l.Total, ct) ?? 0m;
        var pharma = await db.AdmissionPharmacyLines.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .SumAsync(l => (decimal?)l.Total, ct) ?? 0m;

        var total = adm.ForfaitApplied
            ? decimal.Round(sejour, 2, MidpointRounding.AwayFromZero)
            : decimal.Round(actes + sejour + pharma, 2, MidpointRounding.AwayFromZero);
        var orgCompl = decimal.Round(adm.MontantPecAccorde, 2, MidpointRounding.AwayFromZero);

        return new AdmissionBillingTotalsDto
        {
            TotalPatient = adm.TotalPatient,
            TotalOrganisme = adm.TotalOrganisme,
            TotalOrganismeComplementaire = orgCompl,
            TotalPharmacie = decimal.Round(pharma, 2, MidpointRounding.AwayFromZero),
            TotalSejour = decimal.Round(sejour, 2, MidpointRounding.AwayFromZero),
            TotalActes = decimal.Round(actes, 2, MidpointRounding.AwayFromZero),
            TotalFacture = total,
            ForfaitApplied = adm.ForfaitApplied,
        };
    }

    /// <summary>
    /// Applique le forfait hospitalisation : les soins saisis (actes) restent visibles mais ne participent plus au total facture.
    /// </summary>
    public async Task<(bool Ok, string? Error)> ApplyForfaitAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var adm = await db.PatientAdmissions.FirstOrDefaultAsync(a => a.Id == admissionId && a.PatientId == patientId, ct);
        if (adm is null)
        {
            return (false, "Admission introuvable.");
        }

        if (string.Equals(adm.AdmissionStatus, AdmissionWorkflowStatuses.Annulee, StringComparison.Ordinal))
        {
            return (false, "Admission annulée.");
        }

        if (adm.ForfaitApplied)
        {
            return (true, null);
        }

        var sejourTotal = await db.AdmissionStayLines.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .SumAsync(l => (decimal?)l.Total, ct) ?? 0m;
        if (sejourTotal <= 0)
        {
            return (false, "Générez d’abord le forfait séjour (onglet Mouvements → forfait séjour, ou onglet Séjour) avant d’appliquer le forfait.");
        }

        adm.ForfaitApplied = true;
        adm.ForfaitAppliedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> RevokeForfaitAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var adm = await db.PatientAdmissions.FirstOrDefaultAsync(a => a.Id == admissionId && a.PatientId == patientId, ct);
        if (adm is null)
        {
            return (false, "Admission introuvable.");
        }

        if (!adm.ForfaitApplied)
        {
            return (true, null);
        }

        adm.ForfaitApplied = false;
        adm.ForfaitAppliedAt = null;
        await db.SaveChangesAsync(ct);
        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);
        return (true, null);
    }

    public async Task<AdmissionPecDto?> GetPecAsync(int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var a = await db.PatientAdmissions.AsNoTracking().FirstAsync(x => x.Id == admissionId, ct);
        return new AdmissionPecDto
        {
            Organisme = a.Organisme,
            NumeroImmatriculation = a.NumeroImmatriculation,
            AssureNom = a.AssureNom,
            MontantDemande = a.MontantPecDemande,
            MontantAccorde = a.MontantPecAccorde,
            TauxPec = a.TauxPecComplementaire,
            DatePriseEnCharge = a.DatePriseEnCharge,
            ReferenceExterne = a.ReferencePecExterne,
        };
    }

    public async Task SyncPecFromOrganismeAsync(int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var a = await db.PatientAdmissions.FirstAsync(x => x.Id == admissionId, ct);
        if (string.IsNullOrWhiteSpace(a.Organisme))
        {
            return;
        }

        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);
        a = await db.PatientAdmissions.FirstAsync(x => x.Id == admissionId, ct);

        if (a.MontantPecDemande <= 0)
        {
            a.MontantPecDemande = a.TotalGlobal;
        }

        if (a.TauxPecComplementaire <= 0 && (a.Organisme?.Contains("CNSS", StringComparison.OrdinalIgnoreCase) ?? false))
        {
            a.TauxPecComplementaire = 50m;
        }

        if (a.MontantPecAccorde <= 0 && a.TauxPecComplementaire > 0)
        {
            a.MontantPecAccorde = decimal.Round(a.MontantPecDemande * a.TauxPecComplementaire / 100m, 2, MidpointRounding.AwayFromZero);
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<AdmissionMovementDto>> ListMovementsAsync(int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return Array.Empty<AdmissionMovementDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.AdmissionMovements.AsNoTracking()
            .Where(m => m.PatientAdmissionId == admissionId)
            .OrderBy(m => m.Id)
            .Select(m => new AdmissionMovementDto
            {
                Id = m.Id,
                Label = m.Label,
                EntryDate = m.EntryDate,
                ExitDate = m.ExitDate,
                MovementType = m.MovementType,
                StayType = m.StayType,
                RoomType = m.RoomType,
                ServiceName = m.ServiceName,
                UnitName = m.UnitName,
            })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> SaveMovementAsync(
        int admissionId, int patientId, AdmissionMovementDto dto, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        AdmissionMovement entity;
        if (dto.Id > 0)
        {
            entity = await db.AdmissionMovements.FirstAsync(m => m.Id == dto.Id && m.PatientAdmissionId == admissionId, ct);
        }
        else
        {
            entity = new AdmissionMovement { PatientAdmissionId = admissionId };
            db.AdmissionMovements.Add(entity);
        }

        entity.Label = dto.Label.Trim();
        entity.EntryDate = dto.EntryDate;
        entity.ExitDate = dto.ExitDate;
        entity.MovementType = dto.MovementType;
        entity.StayType = dto.StayType;
        entity.RoomType = dto.RoomType;
        entity.ServiceName = dto.ServiceName;
        entity.UnitName = dto.UnitName;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> DeleteMovementAsync(int movementId, int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var m = await db.AdmissionMovements.FirstOrDefaultAsync(x => x.Id == movementId && x.PatientAdmissionId == admissionId, ct);
        if (m is null)
        {
            return (false, "Mouvement introuvable.");
        }

        db.AdmissionMovements.Remove(m);
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error, int LinesCreated)> GenerateStayFromMovementsAsync(
        int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.", 0);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var movements = await db.AdmissionMovements.Where(m => m.PatientAdmissionId == admissionId).ToListAsync(ct);
        if (movements.Count == 0)
        {
            return (false, "Aucun mouvement à convertir.", 0);
        }

        var adm = await db.PatientAdmissions.AsNoTracking()
            .Include(a => a.ServiceHospital)
            .Include(a => a.HospitalUnit)
            .FirstAsync(a => a.Id == admissionId, ct);
        db.AdmissionStayLines.RemoveRange(await db.AdmissionStayLines.Where(l => l.PatientAdmissionId == admissionId).ToListAsync(ct));
        var serviceName = adm.ServiceHospital?.Name;
        var unitName = adm.HospitalUnit?.Name;

        var created = 0;
        foreach (var m in movements)
        {
            var duration = 1;
            if (m.EntryDate.HasValue && m.ExitDate.HasValue)
            {
                var days = (m.ExitDate.Value.Date - m.EntryDate.Value.Date).Days;
                duration = Math.Max(1, days == 0 ? 1 : days);
            }

            var tariff = string.Equals(m.RoomType, "Chambre de 2 lits", StringComparison.OrdinalIgnoreCase) ? 200m
                : string.Equals(m.RoomType, "Chambre individuelle", StringComparison.OrdinalIgnoreCase) ? 350m
                : 200m;
            var total = decimal.Round(tariff * duration, 2, MidpointRounding.AwayFromZero);
            var (tp, to) = AdmissionTotalsCalculator.ComputePatientOrganismeShares(adm.DebtorType, adm.Organisme, total);

            db.AdmissionStayLines.Add(new AdmissionStayLine
            {
                PatientAdmissionId = admissionId,
                AdmissionMovementId = m.Id,
                Label = string.IsNullOrWhiteSpace(m.Label) ? m.RoomType ?? "Séjour" : m.Label,
                Duration = duration,
                Tariff = tariff,
                Total = total,
                PartPatient = tp,
                PartOrganisme = to,
                StayType = m.StayType,
                RoomType = m.RoomType,
                ServiceName = m.ServiceName ?? serviceName,
                UnitName = m.UnitName ?? unitName,
            });
            created++;
        }

        await db.SaveChangesAsync(ct);
        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);
        return (true, null, created);
    }

    public async Task<IReadOnlyList<AdmissionStayLineDto>> ListStayLinesAsync(int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return Array.Empty<AdmissionStayLineDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.AdmissionStayLines.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .Select(l => new AdmissionStayLineDto
            {
                Id = l.Id,
                Label = l.Label,
                Duration = l.Duration,
                Tariff = l.Tariff,
                Total = l.Total,
                PecPercent = l.PecPercent,
                PartPatient = l.PartPatient,
                StayType = l.StayType,
                RoomType = l.RoomType,
                ServiceName = l.ServiceName,
                UnitName = l.UnitName,
            })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<AdmissionPharmacyLineDto>> ListPharmacyLinesAsync(int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return Array.Empty<AdmissionPharmacyLineDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.AdmissionPharmacyLines.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .Select(l => new AdmissionPharmacyLineDto
            {
                Id = l.Id,
                Code = l.Code,
                Label = l.Label,
                Family = l.Family,
                Dci = l.Code,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice,
                Total = l.Total,
                PartPatient = l.PartPatient,
                DispenseDate = l.DispenseDate,
            })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> AddPharmacyLineAsync(
        int admissionId, int patientId, string label, string? code, int qty, decimal unitPrice, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        if (string.IsNullOrWhiteSpace(label))
        {
            return (false, "Libellé requis.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var adm = await db.PatientAdmissions.AsNoTracking().FirstAsync(a => a.Id == admissionId, ct);
        var q = qty <= 0 ? 1 : qty;
        var total = decimal.Round(q * unitPrice, 2, MidpointRounding.AwayFromZero);
        var (tp, to) = AdmissionTotalsCalculator.ComputePatientOrganismeShares(adm.DebtorType, adm.Organisme, total);

        db.AdmissionPharmacyLines.Add(new AdmissionPharmacyLine
        {
            PatientAdmissionId = admissionId,
            Code = code,
            Label = label.Trim(),
            Family = "Médicament",
            Quantity = q,
            UnitPrice = unitPrice,
            Total = total,
            PartPatient = tp,
            PartOrganisme = to,
            DispenseDate = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(ct);
        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> DeletePharmacyLineAsync(int lineId, int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var line = await db.AdmissionPharmacyLines.FirstOrDefaultAsync(l => l.Id == lineId && l.PatientAdmissionId == admissionId, ct);
        if (line is null)
        {
            return (false, "Ligne introuvable.");
        }

        db.AdmissionPharmacyLines.Remove(line);
        await db.SaveChangesAsync(ct);
        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);
        return (true, null);
    }

    public async Task<IReadOnlyList<AdmissionAdvanceDto>> ListAdvancesAsync(int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return Array.Empty<AdmissionAdvanceDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.AdmissionAdvances.AsNoTracking()
            .Where(a => a.PatientAdmissionId == admissionId)
            .OrderByDescending(a => a.Id)
            .Select(a => new AdmissionAdvanceDto
            {
                Id = a.Id,
                AdvanceNumber = a.AdvanceNumber,
                TypeAdvance = a.TypeAdvance,
                Amount = a.Amount,
                Status = a.Status,
                CreatedAt = a.CreatedAt,
                FactureId = a.FactureId,
            })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error, int? AdvanceId)> CreateAdvanceAsync(
        int admissionId, int patientId, string typeAdvance, decimal amount, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.", null);
        }

        var uid = PatientService.GetUserId(user);
        if (uid is null || amount <= 0)
        {
            return (false, "Montant invalide.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var adm = await db.PatientAdmissions.FirstAsync(a => a.Id == admissionId, ct);
        var year = DateTime.UtcNow.Year % 100;
        var seq = await db.AdmissionAdvances.CountAsync(a => a.EtablissementId == adm.EtablissementId, ct) + 1;
        var number = $"{seq}/{year}";

        var adv = new AdmissionAdvance
        {
            PatientAdmissionId = admissionId,
            PatientId = patientId,
            EtablissementId = adm.EtablissementId,
            AdvanceNumber = number,
            TypeAdvance = typeAdvance,
            Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero),
            Status = AdmissionAdvanceStatuses.Nouveau,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = uid.Value,
        };
        db.AdmissionAdvances.Add(adv);

        var enc = new Encaissement
        {
            PatientAdmissionId = admissionId,
            PatientId = patientId,
            Amount = adv.Amount,
            PaymentMethod = typeAdvance,
            CollectionType = EncaissementCollectionTypes.Avance,
            Status = EncaissementStatuses.EnAttente,
            Date = default,
            CreatedByUserId = uid.Value,
        };
        db.Encaissements.Add(enc);
        await db.SaveChangesAsync(ct);

        adv.EncaissementId = enc.Id;
        await db.SaveChangesAsync(ct);
        return (true, null, adv.Id);
    }

    public async Task<(bool Ok, string? Error)> EncashAdvanceAsync(
        int advanceId, int admissionId, int patientId, string paymentMethod, string cashRegister, string? rubrique, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!Rbac.CanPerformRegieEncaissement(user.FindFirstValue(System.Security.Claims.ClaimTypes.Role)))
        {
            return (false, "Encaissement réservé au régisseur (module Régie).");
        }

        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var adv = await db.AdmissionAdvances
            .Include(a => a.Encaissement)
            .FirstOrDefaultAsync(a => a.Id == advanceId && a.PatientAdmissionId == admissionId, ct);
        if (adv is null || adv.Encaissement is null)
        {
            return (false, "Avance introuvable.");
        }

        adv.Status = AdmissionAdvanceStatuses.Encaisse;
        adv.TypeAdvance = paymentMethod;
        adv.Encaissement.PaymentMethod = paymentMethod;
        adv.Encaissement.Status = EncaissementStatuses.Valide;
        adv.Encaissement.Date = DateTime.UtcNow;
        adv.Encaissement.CashRegister = cashRegister;
        adv.Encaissement.Rubrique = rubrique;
        adv.Encaissement.ReceiptNumber = $"AV{adv.AdvanceNumber.Replace("/", "")}";

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> SettleFactureWithAdvanceAsync(
        int factureId, int advanceId, int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var facture = await db.Factures.FirstOrDefaultAsync(f => f.Id == factureId && f.PatientAdmissionId == admissionId, ct);
        var adv = await db.AdmissionAdvances.FirstOrDefaultAsync(a => a.Id == advanceId && a.PatientAdmissionId == admissionId, ct);
        if (facture is null || adv is null)
        {
            return (false, "Facture ou avance introuvable.");
        }

        if (adv.Status != AdmissionAdvanceStatuses.Encaisse)
        {
            return (false, "L'avance doit être encaissée avant imputation.");
        }

        adv.FactureId = factureId;
        adv.Status = AdmissionAdvanceStatuses.Facture;
        if (adv.EncaissementId is int eid)
        {
            var enc = await db.Encaissements.FirstAsync(e => e.Id == eid, ct);
            enc.FactureId = factureId;
        }

        var paidAdvances = await db.AdmissionAdvances.AsNoTracking()
            .Where(a => a.PatientAdmissionId == admissionId && a.FactureId == factureId && a.Status == AdmissionAdvanceStatuses.Facture)
            .SumAsync(a => (decimal?)a.Amount, ct) ?? 0m;

        var paidEnc = await db.Encaissements.AsNoTracking()
            .Where(e => e.FactureId == factureId && !e.IsDeleted && e.Status == EncaissementStatuses.Valide
                && e.CollectionType == EncaissementCollectionTypes.Reglement)
            .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;

        var remaining = decimal.Round(Math.Max(0, facture.TotalPatient - paidAdvances - paidEnc), 2, MidpointRounding.AwayFromZero);

        var pending = await db.Encaissements
            .Where(e => e.FactureId == factureId && e.CollectionType == EncaissementCollectionTypes.Reglement
                && e.Status == EncaissementStatuses.EnAttente && !e.IsDeleted)
            .ToListAsync(ct);
        foreach (var p in pending)
        {
            p.Amount = remaining;
        }

        await db.SaveChangesAsync(ct);
        await FacturePaymentSync.SyncFactureAndAdmissionAsync(db, factureId, ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> DissociateAdvanceFromFactureAsync(
        int advanceId, int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var adv = await db.AdmissionAdvances.FirstOrDefaultAsync(a => a.Id == advanceId && a.PatientAdmissionId == admissionId, ct);
        if (adv is null)
        {
            return (false, "Avance introuvable.");
        }

        var factureId = adv.FactureId;
        adv.FactureId = null;
        adv.Status = AdmissionAdvanceStatuses.Encaisse;
        if (adv.EncaissementId is int eid)
        {
            var enc = await db.Encaissements.FirstOrDefaultAsync(e => e.Id == eid, ct);
            if (enc is not null)
            {
                enc.FactureId = null;
            }
        }

        await db.SaveChangesAsync(ct);
        if (factureId is int fid)
        {
            await FacturePaymentSync.SyncFactureAndAdmissionAsync(db, fid, ct);
        }

        return (true, null);
    }

    public async Task<IReadOnlyList<AdmissionEncaissementRowDto>> ListEncaissementRowsAsync(
        int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return Array.Empty<AdmissionEncaissementRowDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Encaissements.AsNoTracking()
            .Where(e => e.PatientAdmissionId == admissionId && !e.IsDeleted)
            .OrderByDescending(e => e.Id)
            .Select(e => new AdmissionEncaissementRowDto
            {
                Id = e.Id,
                FactureId = e.FactureId,
                FactureNumber = e.Facture != null ? e.Facture.FactureNumber : null,
                CollectionType = e.CollectionType,
                PaymentMethod = e.PaymentMethod,
                Amount = e.Amount,
                Status = e.Status,
                Date = e.Date == default ? null : e.Date,
                ReceiptNumber = e.ReceiptNumber,
            })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<AdmissionCompanionDto>> ListCompanionsAsync(int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return Array.Empty<AdmissionCompanionDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.AdmissionCompanions.AsNoTracking()
            .Where(c => c.PatientAdmissionId == admissionId)
            .Select(c => new AdmissionCompanionDto
            {
                Id = c.Id,
                Relationship = c.Relationship,
                FullName = c.FullName,
                IdNumber = c.IdNumber,
                Phone1 = c.Phone1,
                Address = c.Address,
                Comment = c.Comment,
            })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> SaveCompanionAsync(
        int admissionId, int patientId, AdmissionCompanionDto dto, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        AdmissionCompanion c;
        if (dto.Id > 0)
        {
            c = await db.AdmissionCompanions.FirstAsync(x => x.Id == dto.Id && x.PatientAdmissionId == admissionId, ct);
        }
        else
        {
            c = new AdmissionCompanion { PatientAdmissionId = admissionId };
            db.AdmissionCompanions.Add(c);
        }

        c.Relationship = dto.Relationship;
        c.FullName = dto.FullName;
        c.IdNumber = dto.IdNumber;
        c.Phone1 = dto.Phone1;
        c.Address = dto.Address;
        c.Comment = dto.Comment;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<IReadOnlyList<AdmissionDiagnosticDto>> ListDiagnosticsAsync(
        int admissionId, int patientId, string kind, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return Array.Empty<AdmissionDiagnosticDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.AdmissionDiagnostics.AsNoTracking()
            .Where(d => d.PatientAdmissionId == admissionId && d.Kind == kind)
            .Select(d => new AdmissionDiagnosticDto { Id = d.Id, Kind = d.Kind, Label = d.Label })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> AddDiagnosticAsync(
        int admissionId, int patientId, string kind, string label, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct) || string.IsNullOrWhiteSpace(label))
        {
            return (false, "Libellé requis.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        db.AdmissionDiagnostics.Add(new AdmissionDiagnostic
        {
            PatientAdmissionId = admissionId,
            Kind = kind,
            Label = label.Trim(),
        });
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<IReadOnlyList<AdmissionDocumentDto>> ListDocumentsAsync(int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return Array.Empty<AdmissionDocumentDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.AdmissionDocuments.AsNoTracking()
            .Where(d => d.PatientAdmissionId == admissionId)
            .OrderByDescending(d => d.Id)
            .Select(d => new AdmissionDocumentDto
            {
                Id = d.Id,
                Title = d.Title,
                FileName = d.FileName,
                Comment = d.Comment,
                CreatedAt = d.CreatedAt,
            })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> AddDocumentAsync(
        int admissionId, int patientId, string title, string? fileName, string? comment, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct) || string.IsNullOrWhiteSpace(title))
        {
            return (false, "Titre requis.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        db.AdmissionDocuments.Add(new AdmissionDocument
        {
            PatientAdmissionId = admissionId,
            Title = title.Trim(),
            FileName = fileName,
            Comment = comment,
            CreatedAt = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<IReadOnlyList<AdmissionRefundDto>> ListRefundsAsync(int admissionId, int patientId, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return Array.Empty<AdmissionRefundDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.AdmissionRefunds.AsNoTracking()
            .Where(r => r.PatientAdmissionId == admissionId)
            .Select(r => new AdmissionRefundDto
            {
                Id = r.Id,
                TypeRefund = r.TypeRefund,
                Amount = r.Amount,
                Description = r.Description,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
            })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> CreateRefundAsync(
        int admissionId, int patientId, string typeRefund, decimal amount, string? description, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!await EnsureAdmissionAccessAsync(admissionId, patientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        var uid = PatientService.GetUserId(user);
        if (uid is null || amount <= 0)
        {
            return (false, "Montant invalide.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var refund = new AdmissionRefund
        {
            PatientAdmissionId = admissionId,
            TypeRefund = typeRefund,
            Amount = amount,
            Description = description,
            Status = RegieRefundStatuses.EnAttente,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = uid.Value,
        };
        db.AdmissionRefunds.Add(refund);
        await db.SaveChangesAsync(ct);
        refund.RefundNumber = $"REM-{refund.Id:D6}";
        await db.SaveChangesAsync(ct);
        return (true, null);
    }
}
