using System.Security.Claims;
using Microsoft.AspNetCore.Hosting;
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
    private readonly string _webRootPath;
    private string? _logoSvgCache;

    public FacturationService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        PatientService patientService,
        IWebHostEnvironment env)
    {
        _dbFactory = dbFactory;
        _patientService = patientService;
        _webRootPath = env.WebRootPath;
    }

    private static string? RoleOf(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.Role);

    private static bool CanUseFacturationModule(ClaimsPrincipal user)
    {
        var r = RoleOf(user);
        return Rbac.IsIn(r, Rbac.FacturationGestionBillingRoles) || Rbac.IsIn(r, Rbac.RegieModule);
    }

    private static bool CanViewFactureDocuments(ClaimsPrincipal user) =>
        CanUseFacturationModule(user) || ModuleAccessAuthorization.CanAccessRegieModule(user);

    private static bool CanGenerate(ClaimsPrincipal user) =>
        Rbac.CanGenerateFacture(RoleOf(user));

    /// <summary>Préparation automatique payant direct — agent SAA uniquement (pas le régisseur).</summary>
    private static bool CanPreparePayantDirectRegie(ClaimsPrincipal user)
    {
        var r = RoleOf(user);
        return Rbac.CanGenerateFacture(r) || Rbac.IsIn(r, Rbac.AdmissionsModule);
    }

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
            .Where(e => e.FactureId != null && ids.Contains(e.FactureId.Value) && !e.IsDeleted
                && e.Status == EncaissementStatuses.Valide)
            .GroupBy(e => e.FactureId!.Value)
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

    public async Task<int?> GetHospitalStayIdForAdmissionAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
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
        return await db.HospitalStays.AsNoTracking()
            .Where(s => s.PatientAdmissionId == admissionId
                        && s.PatientAdmission!.PatientId == patientId
                        && s.PatientAdmission.EtablissementId == etabId.Value)
            .OrderByDescending(s => s.Id)
            .Select(s => (int?)s.Id)
            .FirstOrDefaultAsync(ct);
    }

    public Task<(bool Ok, string? Error, int? FactureId)> TryGenerateFactureAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default) =>
        TryGenerateFactureAsync(admissionId, patientId, user, FactureGenerationKind.Final, ct);

    public async Task<(bool Ok, string? Error, int? FactureId)> TryGenerateFactureAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        FactureGenerationKind kind,
        CancellationToken ct = default,
        bool payantDirectRegieFlow = false)
    {
        if (!CanGenerate(user) && !(payantDirectRegieFlow && CanPreparePayantDirectRegie(user)))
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

        if (payantDirectRegieFlow
            && !CanGenerate(user)
            && !string.Equals(admission.DebtorType, AdmissionDebtorCategories.PayantDirect, StringComparison.Ordinal))
        {
            return (false, "Génération réservée aux admissions payant direct.", null);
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

        var stayLines = await db.AdmissionStayLines.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .ToListAsync(ct);
        var pharmaLines = await db.AdmissionPharmacyLines.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .ToListAsync(ct);

        if (admission.ForfaitApplied)
        {
            if (stayLines.Count == 0 || stayLines.Sum(s => s.Total) <= 0)
            {
                return (false, "Forfait hospitalisation : aucune ligne de séjour à facturer.", null);
            }
        }
        else if (admission.TotalGlobal <= 0
                 || (admission.AdmissionPrestations.Count == 0 && stayLines.Count == 0 && pharmaLines.Count == 0))
        {
            return (false, "Aucun élément à facturer (actes, séjour ou pharmacie).", null);
        }

        var isFinal = kind == FactureGenerationKind.Final;

        var blocking = await db.Factures.AnyAsync(f =>
                f.PatientAdmissionId == admissionId
                && (f.Status == FactureStatuses.Generee
                    || f.Status == FactureStatuses.PayeePartiellement
                    || f.Status == FactureStatuses.Payee),
            ct);

        if (blocking && isFinal)
        {
            return (false, "Une facture active existe déjà pour cette admission.", null);
        }

        if (blocking && !isFinal)
        {
            return (false, "Une facture validée existe déjà — impossible de créer un brouillon ou un devis.", null);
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
        var prefix = kind switch
        {
            FactureGenerationKind.Devis => $"DEV-{year}-",
            FactureGenerationKind.Brouillon => $"BRO-{year}-",
            _ => $"FAC-{year}-",
        };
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
            Status = isFinal ? FactureStatuses.Generee : FactureStatuses.Brouillon,
            GeneratedByUserId = uid.Value,
            IsPrinted = false,
        };

        db.Factures.Add(facture);
        await db.SaveChangesAsync(ct);

        var order = 0;
        if (!admission.ForfaitApplied)
        {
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
        }

        foreach (var s in stayLines.OrderBy(l => l.Id))
        {
            db.FactureLines.Add(new FactureLine
            {
                FactureId = facture.Id,
                LineOrder = ++order,
                Code = "SEJ",
                Label = s.Label,
                Quantity = s.Duration,
                UnitPrice = s.Tariff,
                LineTotal = s.Total,
            });
        }

        if (!admission.ForfaitApplied)
        {
            foreach (var p in pharmaLines.OrderBy(l => l.Id))
            {
                db.FactureLines.Add(new FactureLine
                {
                    FactureId = facture.Id,
                    LineOrder = ++order,
                    Code = p.Code ?? "PHAR",
                    Label = p.Label,
                    Quantity = p.Quantity,
                    UnitPrice = p.UnitPrice,
                    LineTotal = p.Total,
                });
            }
        }

        if (isFinal)
        {
            var advancePaid = await db.AdmissionAdvances.AsNoTracking()
                .Where(a => a.PatientAdmissionId == admissionId && a.Status == AdmissionAdvanceStatuses.Encaisse)
                .SumAsync(a => (decimal?)a.Amount, ct) ?? 0m;
            var remaining = decimal.Round(Math.Max(0, facture.TotalPatient - advancePaid), 2, MidpointRounding.AwayFromZero);

            if (remaining > 0)
            {
                db.Encaissements.Add(new Encaissement
                {
                    FactureId = facture.Id,
                    PatientAdmissionId = admissionId,
                    PatientId = patientId,
                    Amount = remaining,
                    PaymentMethod = "Non défini",
                    CollectionType = EncaissementCollectionTypes.Reglement,
                    Status = EncaissementStatuses.EnAttente,
                    Date = default,
                    CreatedByUserId = uid.Value,
                });
            }

            admission.PaymentStatus = "Facturé";
        }

        await db.SaveChangesAsync(ct);

        return (true, null, facture.Id);
    }

    /// <summary>Génère automatiquement une facture pour les admissions payant direct (guichet régie).</summary>
    public async Task TryAutoGenerateFactureForPayantDirectAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanGenerate(user) && !CanPreparePayantDirectRegie(user))
        {
            return;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var adm = await db.PatientAdmissions.AsNoTracking()
            .Where(a => a.Id == admissionId && a.PatientId == patientId)
            .Select(a => new { a.DebtorType, a.TotalGlobal, a.TotalPatient })
            .FirstOrDefaultAsync(ct);

        if (adm is null
            || adm.TotalGlobal <= 0
            || adm.TotalPatient <= 0
            || !string.Equals(adm.DebtorType, AdmissionDebtorCategories.PayantDirect, StringComparison.Ordinal))
        {
            return;
        }

        var hasActive = await db.Factures.AnyAsync(f =>
                f.PatientAdmissionId == admissionId
                && (f.Status == FactureStatuses.Generee
                    || f.Status == FactureStatuses.PayeePartiellement
                    || f.Status == FactureStatuses.Payee),
            ct);

        if (hasActive)
        {
            return;
        }

        await TryGenerateFactureAsync(admissionId, patientId, user, FactureGenerationKind.Final, ct, payantDirectRegieFlow: true);
    }

    /// <summary>Admissions payant direct sans prestation (TotalGlobal = 0).</summary>
    public async Task<IReadOnlyList<AdmissionBillingCandidateDto>> ListPayantDirectWithoutPrestationsAsync(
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
        var rows = await db.PatientAdmissions.AsNoTracking()
            .Where(a =>
                a.EtablissementId == etabId.Value
                && a.TotalGlobal <= 0
                && a.DebtorType == AdmissionDebtorCategories.PayantDirect
                && a.AdmissionStatus != AdmissionWorkflowStatuses.Annulee)
            .OrderByDescending(a => a.RealAdmissionDate)
            .Select(a => new
            {
                a.Id,
                a.PatientId,
                PatientFirst = a.Patient!.FirstName,
                PatientLast = a.Patient.LastName,
                a.AdmissionNumber,
                a.RealAdmissionDate,
                a.AdmissionStatus,
                a.PaymentStatus,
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
            TotalGlobal = 0,
            TotalPatient = 0,
            TotalOrganisme = 0,
            PaymentStatus = r.PaymentStatus,
            HasActiveFacture = false,
        });
    }

    /// <summary>Ajoute une prestation catalogue par défaut, recalcule les totaux et génère la facture si besoin.</summary>
    public async Task<(bool Ok, string? Error)> PreparePayantDirectAdmissionForRegieAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanPreparePayantDirectRegie(user))
        {
            return (false, "Droits insuffisants pour préparer l'encaissement.");
        }

        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return (false, "Patient introuvable ou accès refusé.");
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var admission = await db.PatientAdmissions
            .FirstOrDefaultAsync(a =>
                a.Id == admissionId
                && a.PatientId == patientId
                && a.EtablissementId == etabId.Value, ct);

        if (admission is null)
        {
            return (false, "Admission introuvable.");
        }

        if (!string.Equals(admission.DebtorType, AdmissionDebtorCategories.PayantDirect, StringComparison.Ordinal))
        {
            return (false, "Cette action est réservée aux admissions payant direct.");
        }

        var hasLines = await db.AdmissionPrestations.AnyAsync(l => l.PatientAdmissionId == admissionId, ct);
        if (!hasLines)
        {
            var catalog = await db.PrestationCatalogs.AsNoTracking()
                .Where(p =>
                    p.EtablissementId == etabId.Value
                    && p.ServiceHospitalId == admission.ServiceHospitalId
                    && p.IsActive)
                .OrderBy(p => p.Code)
                .FirstOrDefaultAsync(ct);

            if (catalog is null)
            {
                return (false, "Aucune prestation catalogue pour ce service. Ajoutez une prestation manuellement sur l'admission.");
            }

            db.AdmissionPrestations.Add(new AdmissionPrestation
            {
                PatientAdmissionId = admissionId,
                PrestationCatalogId = catalog.Id,
                Quantity = 1,
                UnitPrice = catalog.UnitPrice,
            });
            await db.SaveChangesAsync(ct);
        }

        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);

        var hasActiveFacture = await db.Factures.AnyAsync(f =>
                f.PatientAdmissionId == admissionId
                && (f.Status == FactureStatuses.Generee
                    || f.Status == FactureStatuses.PayeePartiellement
                    || f.Status == FactureStatuses.Payee),
            ct);

        if (!hasActiveFacture)
        {
            var (ok, err, _) = await TryGenerateFactureAsync(
                admissionId,
                patientId,
                user,
                FactureGenerationKind.Final,
                ct,
                payantDirectRegieFlow: true);
            if (!ok)
            {
                return (false, err ?? "Facture non générée.");
            }
        }

        return (true, null);
    }

    public async Task<int?> GetActiveFactureIdForAdmissionAsync(
        int admissionId,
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
        return await db.Factures.AsNoTracking()
            .Where(f =>
                f.PatientAdmissionId == admissionId
                && f.EtablissementId == etabId.Value
                && (f.Status == FactureStatuses.Generee
                    || f.Status == FactureStatuses.PayeePartiellement
                    || f.Status == FactureStatuses.Payee))
            .OrderByDescending(f => f.DateCreation)
            .Select(f => (int?)f.Id)
            .FirstOrDefaultAsync(ct);
    }

    private static bool CanAccessRegieModule(ClaimsPrincipal user) =>
        ModuleAccessAuthorization.CanAccessRegieModule(user)
        || CanPreparePayantDirectRegie(user);

    public async Task<FactureDetailDto?> GetFactureDetailForRegieConsultationAsync(
        int factureId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanViewFactureDocuments(user))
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
                PatientIdentityType = f.Patient.IdentityType,
                PatientIdentityReference = f.Patient.IdentityReference,
                PatientBirth = f.Patient.BirthDate,
                EtabName = f.Etablissement!.Name,
                EtabCity = f.Etablissement.City,
                EtabPhone = f.Etablissement.Phone,
                EtabAddress = f.Etablissement.Address,
                PatientIpp = f.Patient.Ipp,
                AdmNum = f.PatientAdmission!.AdmissionNumber,
                AdmDate = f.PatientAdmission.RealAdmissionDate,
                AdmClosedAtUtc = f.PatientAdmission.ClosedAtUtc,
                AdmType = f.PatientAdmission.TypeAdmission,
                AdmPaymentStatus = f.PatientAdmission.PaymentStatus,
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
            PatientCin = PatientIdentityRules.FormatDisplay(
                head.PatientIdentityType,
                head.PatientCin,
                head.PatientIdentityReference,
                head.PatientIpp),
            PatientBirthDate = head.PatientBirth,
            AdmissionId = head.PatientAdmissionId,
            AdmissionNumber = head.AdmNum,
            AdmissionDate = head.AdmDate,
            AdmissionClosedAtUtc = head.AdmClosedAtUtc,
            TypeAdmission = head.AdmType,
            PaymentStatus = head.AdmPaymentStatus,
            DebtorSummary = string.Join(" · ", parts),
            Organisme = head.Organisme,
            PatientIpp = head.PatientIpp,
            EtablissementAddress = head.EtabAddress,
            Lines = lines,
        };
    }

    public async Task<(bool Ok, byte[]? Pdf, string? FileName, string? Error)> TryGetFacturePdfAsync(
        int factureId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanViewFactureDocuments(user))
        {
            return (false, null, null, "Accès refusé.");
        }

        var detail = await GetFactureDetailForRegieConsultationAsync(factureId, user, ct)
            ?? await GetFactureDetailAsync(factureId, user, ct);
        if (detail is null)
        {
            return (false, null, null, "Facture introuvable.");
        }

        _logoSvgCache ??= FacturePdfRenderer.LoadLogoSvgFromWebRoot(_webRootPath);
        var bytes = FacturePdfRenderer.Render(detail, _logoSvgCache);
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

    public async Task<IReadOnlyList<AdmissionBillingCandidateDto>> ListAdmissionsForModuleAsync(
        ClaimsPrincipal user,
        string? search,
        CancellationToken ct = default)
    {
        if (!CanUseFacturationModule(user) && !Rbac.CanShowFacturationHub(RoleOf(user)))
        {
            return Array.Empty<AdmissionBillingCandidateDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<AdmissionBillingCandidateDto>();
        }

        var term = (search ?? string.Empty).Trim();

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var blockingStatuses = new[]
        {
            FactureStatuses.Generee,
            FactureStatuses.PayeePartiellement,
            FactureStatuses.Payee,
        };

        var q = db.PatientAdmissions.AsNoTracking()
            .Where(a =>
                a.EtablissementId == etabId.Value
                && a.AdmissionStatus != AdmissionWorkflowStatuses.Annulee);

        if (!string.IsNullOrEmpty(term))
        {
            q = q.Where(a =>
                EF.Functions.Like(a.AdmissionNumber, $"%{term}%")
                || EF.Functions.Like(a.Patient!.FirstName, $"%{term}%")
                || EF.Functions.Like(a.Patient.LastName, $"%{term}%")
                || (a.Patient.Ipp != null && EF.Functions.Like(a.Patient.Ipp, $"%{term}%")));
        }

        var rows = await q
            .OrderByDescending(a => a.RealAdmissionDate)
            .ThenByDescending(a => a.Id)
            .Take(500)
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
                LatestStatus = db.Factures.AsNoTracking()
                    .Where(f => f.PatientAdmissionId == a.Id)
                    .OrderByDescending(f => f.Id)
                    .Select(f => f.Status)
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
            LatestFactureStatus = r.LatestStatus ?? string.Empty,
        });
    }

    public async Task<(int PatientId, string PatientName, string? Ipp)?> ResolveAdmissionPatientAsync(
        int admissionId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var row = await db.PatientAdmissions.AsNoTracking()
            .Where(a => a.Id == admissionId && a.EtablissementId == etabId.Value)
            .Select(a => new
            {
                a.PatientId,
                a.Patient!.FirstName,
                a.Patient.LastName,
                a.Patient.Ipp,
            })
            .FirstOrDefaultAsync(ct);

        if (row is null || !await _patientService.CanAccessPatientIdAsync(row.PatientId, user, ct))
        {
            return null;
        }

        return (row.PatientId, ($"{row.FirstName} {row.LastName}").Trim(), row.Ipp);
    }

    public async Task<IReadOnlyList<EncaissementListItemDto>> ListEncaissementsForAdmissionAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanUseFacturationModule(user) && !Rbac.CanShowFacturationHub(RoleOf(user)))
        {
            return Array.Empty<EncaissementListItemDto>();
        }

        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return Array.Empty<EncaissementListItemDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<EncaissementListItemDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var ok = await db.PatientAdmissions.AsNoTracking()
            .AnyAsync(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value, ct);
        if (!ok)
        {
            return Array.Empty<EncaissementListItemDto>();
        }

        return await db.Encaissements.AsNoTracking()
            .Where(e => e.PatientAdmissionId == admissionId && !e.IsDeleted)
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Id)
            .Select(e => new EncaissementListItemDto
            {
                Id = e.Id,
                FactureId = e.FactureId ?? 0,
                FactureNumber = e.Facture != null ? e.Facture.FactureNumber : "—",
                PatientName = e.Patient != null ? (e.Patient.FirstName + " " + e.Patient.LastName).Trim() : "—",
                Amount = e.Amount,
                PaymentMethod = e.PaymentMethod,
                Date = e.Date,
                Reference = e.Reference,
                Status = e.Status,
                CollectionType = e.CollectionType,
                ReceiptNumber = e.ReceiptNumber,
            })
            .ToListAsync(ct);
    }
}
