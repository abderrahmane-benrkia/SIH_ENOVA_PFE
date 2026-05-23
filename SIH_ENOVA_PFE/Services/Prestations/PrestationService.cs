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
        System.Security.Claims.ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var ctx = await ResolveAdmissionContextAsync(admissionId, patientId, user, ct);
        if (ctx is null)
        {
            return Array.Empty<PrestationCatalogOptionDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.PrestationCatalogs.AsNoTracking()
            .Where(p => p.EtablissementId == ctx.Value.EtablissementId
                        && p.ServiceHospitalId == ctx.Value.ServiceHospitalId
                        && p.IsActive)
            .OrderBy(p => p.Label)
            .Select(p => new PrestationCatalogOptionDto
            {
                Id = p.Id,
                Code = p.Code,
                Label = p.Label,
                UnitPrice = p.UnitPrice,
                ServiceName = p.ServiceHospital!.Name,
            })
            .ToListAsync(ct);
    }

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
                    && p.ServiceHospitalId == ctx.Value.ServiceHospitalId
                    && p.IsActive,
                ct);

        if (catalog is null)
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

    private async Task<(int EtablissementId, int ServiceHospitalId, bool CanEditFinancials)?> ResolveAdmissionContextAsync(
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
            .Select(a => new { a.ServiceHospitalId, a.AdmissionStatus })
            .FirstOrDefaultAsync(ct);

        if (row is null)
        {
            return null;
        }

        var status = row.AdmissionStatus.Trim();
        var locked = string.Equals(status, AdmissionWorkflowStatuses.Annulee, StringComparison.Ordinal)
                     || string.Equals(status, AdmissionWorkflowStatuses.Cloturee, StringComparison.Ordinal);

        return (etabId.Value, row.ServiceHospitalId, !locked);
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
