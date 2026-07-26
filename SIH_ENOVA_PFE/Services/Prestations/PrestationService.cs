using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using System.Security.Claims;
using SIH_ENOVA_PFE.Services.Admissions;
using SIH_ENOVA_PFE.Services.Billing;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.Prestations;

public sealed class PrestationService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patientService;
    private readonly FacturationService _facturation;

    public PrestationService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        PatientService patientService,
        FacturationService facturation)
    {
        _dbFactory = dbFactory;
        _patientService = patientService;
        _facturation = facturation;
    }

    public async Task<IReadOnlyList<PrestationCatalogOptionDto>> GetCatalogForAdmissionServiceAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (catalog, _) = await GetCatalogForAdmissionWithMetaAsync(admissionId, patientId, user, ct);
        return catalog;
    }

    public async Task<AdmissionPrestationBillingContextDto?> GetAdmissionBillingContextAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var ctx = await ResolveAdmissionContextAsync(admissionId, patientId, user, ct);
        if (ctx is null)
        {
            return null;
        }

        var type = ctx.Value.TypeAdmission ?? string.Empty;
        return new AdmissionPrestationBillingContextDto
        {
            TypeAdmission = type,
            ServiceHospitalId = ctx.Value.ServiceHospitalId,
            IsConsultationAdmission = NgapActCatalog.IsConsultationAdmission(type),
        };
    }

    public async Task<(IReadOnlyList<PrestationCatalogOptionDto> Catalog, bool UsedEstablishmentFallback)> GetCatalogForAdmissionWithMetaAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var ctx = await ResolveAdmissionContextAsync(admissionId, patientId, user, ct);
        if (ctx is null)
        {
            return (Array.Empty<PrestationCatalogOptionDto>(), false);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var etabCode = await db.Etablissements.AsNoTracking()
            .Where(e => e.Id == ctx.Value.EtablissementId)
            .Select(e => e.Code)
            .FirstOrDefaultAsync(ct);

        if (!string.IsNullOrWhiteSpace(etabCode))
        {
            var added = await PrestationCatalogBootstrap.EnsureEstablishmentCatalogAsync(
                db, ctx.Value.EtablissementId, etabCode, ct: ct);
            var ngapAdded = await PrestationCatalogBootstrap.EnsureNgapCatalogAsync(
                db, ctx.Value.EtablissementId, ct: ct);
            if (added + ngapAdded > 0)
            {
                await db.SaveChangesAsync(ct);
            }

            await PrestationCatalogBootstrap.EnsureServiceCatalogAsync(
                db, ctx.Value.EtablissementId, etabCode, ctx.Value.ServiceHospitalId, ct);
        }

        if (NgapActCatalog.IsConsultationAdmission(ctx.Value.TypeAdmission))
        {
            var ngap = await QueryNgapCatalogAsync(db, ctx.Value.EtablissementId, ct);
            if (ngap.Count > 0)
            {
                return (ngap, false);
            }
        }

        var forService = await QueryCatalogAsync(db, ctx.Value.EtablissementId, ctx.Value.ServiceHospitalId, ct);
        if (forService.Count > 0)
        {
            return (forService, false);
        }

        var allEtab = await QueryCatalogAsync(db, ctx.Value.EtablissementId, serviceHospitalId: null, ct);
        return (allEtab, allEtab.Count > 0);
    }

    private static async Task<List<PrestationCatalogOptionDto>> QueryCatalogAsync(
        ApplicationDbContext db,
        int etablissementId,
        int? serviceHospitalId,
        CancellationToken ct)
    {
        var q = db.PrestationCatalogs.AsNoTracking()
            .Where(p => p.EtablissementId == etablissementId && p.IsActive);

        if (serviceHospitalId is int sid)
        {
            q = q.Where(p => p.ServiceHospitalId == sid);
        }

        var rows = await q
            .OrderBy(p => p.Code)
            .ThenBy(p => p.Label)
            .Select(p => new PrestationCatalogOptionDto
            {
                Id = p.Id,
                Code = p.Code,
                Label = p.Label,
                UnitPrice = p.UnitPrice,
                ServiceName = p.ServiceHospital!.Name,
            })
            .ToListAsync(ct);

        return rows.Select(WithNgapFamily).ToList();
    }

    private static async Task<List<PrestationCatalogOptionDto>> QueryNgapCatalogAsync(
        ApplicationDbContext db,
        int etablissementId,
        CancellationToken ct)
    {
        var ngapCodes = NgapActCatalog.Acts.Select(a => a.Code).ToList();
        var rows = await db.PrestationCatalogs.AsNoTracking()
            .Where(p => p.EtablissementId == etablissementId && p.IsActive && ngapCodes.Contains(p.Code))
            .OrderBy(p => p.Code)
            .Select(p => new PrestationCatalogOptionDto
            {
                Id = p.Id,
                Code = p.Code,
                Label = p.Label,
                UnitPrice = p.UnitPrice,
                ServiceName = p.ServiceHospital!.Name,
            })
            .ToListAsync(ct);

        return rows.Select(WithNgapFamily).OrderBy(c => c.NgapFamily).ThenBy(c => c.Code).ToList();
    }

    private static PrestationCatalogOptionDto WithNgapFamily(PrestationCatalogOptionDto dto)
    {
        var family = DetectNgapFamily(dto.Code);
        if (family is null)
        {
            return dto;
        }

        return new PrestationCatalogOptionDto
        {
            Id = dto.Id,
            Code = dto.Code,
            Label = dto.Label,
            UnitPrice = dto.UnitPrice,
            ServiceName = dto.ServiceName,
            NgapFamily = family,
        };
    }

    private static char? DetectNgapFamily(string code)
    {
        var def = NgapActCatalog.FindByCode(code);
        if (def is not null)
        {
            return def.Family;
        }

        if (code.Length >= 2)
        {
            var f = char.ToUpperInvariant(code[0]);
            if (f is NgapActCatalog.FamilyBiologie or NgapActCatalog.FamilyRadiologie or NgapActCatalog.FamilyConsultation
                && char.IsDigit(code[1]))
            {
                return f;
            }
        }

        return null;
    }

    private static bool IsNgapCatalogCode(string code) => DetectNgapFamily(code) is not null;

    public async Task<IReadOnlyList<AdmissionPrestationLineDto>> ListLinesAsync(
        int admissionId,
        int patientId,
        System.Security.Claims.ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return Array.Empty<AdmissionPrestationLineDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<AdmissionPrestationLineDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var ok = await db.PatientAdmissions.AsNoTracking()
            .AnyAsync(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value, ct);
        if (!ok)
        {
            return Array.Empty<AdmissionPrestationLineDto>();
        }

        return await db.AdmissionPrestations.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .OrderBy(l => l.Id)
            .Select(l => new AdmissionPrestationLineDto
            {
                Id = l.Id,
                PrestationCatalogId = l.PrestationCatalogId,
                Code = l.PrestationCatalog!.Code,
                Label = l.PrestationCatalog.Label,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice,
            })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> AddLineAsync(
        int admissionId,
        int patientId,
        int prestationCatalogId,
        int quantity,
        decimal? unitPriceOverride,
        System.Security.Claims.ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var ctx = await ResolveAdmissionContextAsync(admissionId, patientId, user, ct);
        if (ctx is null)
        {
            return (false, "Admission introuvable ou accès refusé.");
        }

        if (!ctx.Value.CanEditFinancials)
        {
            return (false, "Cette admission ne permet plus l’ajout de prestations.");
        }

        if (quantity < 1 || quantity > 9999)
        {
            return (false, "Quantité invalide.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var catalog = await db.PrestationCatalogs
            .FirstOrDefaultAsync(p =>
                    p.Id == prestationCatalogId
                    && p.EtablissementId == ctx.Value.EtablissementId
                    && p.IsActive,
                ct);

        if (catalog is null)
        {
            return (false, "Prestation catalogue introuvable.");
        }

        var crossServiceAllowed = IsNgapCatalogCode(catalog.Code)
                                  || NgapActCatalog.IsConsultationAdmission(ctx.Value.TypeAdmission);
        if (!crossServiceAllowed && catalog.ServiceHospitalId != ctx.Value.ServiceHospitalId)
        {
            return (false, "Prestation catalogue invalide pour ce service.");
        }

        var price = unitPriceOverride is decimal o && o >= 0 ? decimal.Round(o, 2, MidpointRounding.AwayFromZero) : catalog.UnitPrice;
        if (price < 0)
        {
            return (false, "Prix unitaire invalide.");
        }

        db.AdmissionPrestations.Add(new AdmissionPrestation
        {
            PatientAdmissionId = admissionId,
            PrestationCatalogId = catalog.Id,
            Quantity = quantity,
            UnitPrice = price,
        });

        await db.SaveChangesAsync(ct);
        await RecalculateAdmissionTotalGlobalAsync(admissionId, patientId, user, ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateLineAsync(
        int lineId,
        int admissionId,
        int patientId,
        int quantity,
        decimal unitPrice,
        System.Security.Claims.ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var ctx = await ResolveAdmissionContextAsync(admissionId, patientId, user, ct);
        if (ctx is null)
        {
            return (false, "Admission introuvable ou accès refusé.");
        }

        if (!ctx.Value.CanEditFinancials)
        {
            return (false, "Cette admission ne permet plus la modification des prestations.");
        }

        if (quantity < 1 || quantity > 9999)
        {
            return (false, "Quantité invalide.");
        }

        var price = decimal.Round(unitPrice, 2, MidpointRounding.AwayFromZero);
        if (price < 0)
        {
            return (false, "Prix unitaire invalide.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var line = await db.AdmissionPrestations
            .FirstOrDefaultAsync(l => l.Id == lineId && l.PatientAdmissionId == admissionId, ct);
        if (line is null)
        {
            return (false, "Ligne introuvable.");
        }

        line.Quantity = quantity;
        line.UnitPrice = price;
        await db.SaveChangesAsync(ct);
        await RecalculateAdmissionTotalGlobalAsync(admissionId, patientId, user, ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> RemoveLineAsync(
        int lineId,
        int admissionId,
        int patientId,
        System.Security.Claims.ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var ctx = await ResolveAdmissionContextAsync(admissionId, patientId, user, ct);
        if (ctx is null)
        {
            return (false, "Admission introuvable ou accès refusé.");
        }

        if (!ctx.Value.CanEditFinancials)
        {
            return (false, "Cette admission ne permet plus la suppression de prestations.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var line = await db.AdmissionPrestations
            .FirstOrDefaultAsync(l => l.Id == lineId && l.PatientAdmissionId == admissionId, ct);
        if (line is null)
        {
            return (false, "Ligne introuvable.");
        }

        db.AdmissionPrestations.Remove(line);
        await db.SaveChangesAsync(ct);
        await RecalculateAdmissionTotalGlobalAsync(admissionId, patientId, user, ct);
        return (true, null);
    }

    private async Task<(int EtablissementId, int ServiceHospitalId, bool CanEditFinancials, string? TypeAdmission)?> ResolveAdmissionContextAsync(
        int admissionId,
        int patientId,
        System.Security.Claims.ClaimsPrincipal user,
        CancellationToken ct)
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
        var row = await db.PatientAdmissions.AsNoTracking()
            .Where(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value)
            .Select(a => new { a.ServiceHospitalId, a.AdmissionStatus, a.TypeAdmission })
            .FirstOrDefaultAsync(ct);

        if (row is null)
        {
            return null;
        }

        var status = row.AdmissionStatus.Trim();
        var locked = string.Equals(status, AdmissionWorkflowStatuses.Annulee, StringComparison.Ordinal)
                     || string.Equals(status, AdmissionWorkflowStatuses.Cloturee, StringComparison.Ordinal);

        return (etabId.Value, row.ServiceHospitalId, !locked, row.TypeAdmission);
    }

    private async Task RecalculateAdmissionTotalGlobalAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);
        await _facturation.TryAutoGenerateFactureForPayantDirectAsync(admissionId, patientId, user, ct);
    }
}
