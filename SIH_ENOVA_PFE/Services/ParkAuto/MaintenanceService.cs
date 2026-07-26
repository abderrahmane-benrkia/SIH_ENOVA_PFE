using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.ParkAuto;

public sealed class MaintenanceService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patients;

    public MaintenanceService(IDbContextFactory<ApplicationDbContext> dbFactory, PatientService patients)
    {
        _dbFactory = dbFactory;
        _patients = patients;
    }

    public async Task<IReadOnlyList<VehicleMaintenanceListDto>> ListAsync(
        ClaimsPrincipal user,
        string? search,
        string? statusFilter,
        CancellationToken ct = default)
    {
        var (_, etabId, _) = await ParkAutoScope.ResolveAsync(user, _patients, ct);
        if (etabId is null)
        {
            return Array.Empty<VehicleMaintenanceListDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.VehicleMaintenances.AsNoTracking()
            .Include(m => m.Vehicle)
            .Where(m => m.Vehicle!.EtablissementId == etabId.Value);

        if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Tous")
        {
            q = q.Where(m => m.Status == statusFilter);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var t = search.Trim();
            q = q.Where(m =>
                m.MaintenanceType.Contains(t)
                || m.Description.Contains(t)
                || (m.ProviderName != null && m.ProviderName.Contains(t))
                || m.Vehicle!.Matricule.Contains(t));
        }

        return await q.OrderByDescending(m => m.MaintenanceDate)
            .Select(m => new VehicleMaintenanceListDto(
                m.Id, m.VehicleId, m.Vehicle!.Matricule, m.MaintenanceType, m.Description, m.Cost,
                m.MaintenanceDate, m.NextMaintenanceDate, m.ProviderName, m.Status))
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error, int? Id)> SaveAsync(
        VehicleMaintenanceFormModel model,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (_, etabId, _) = await ParkAutoScope.ResolveAsync(user, _patients, ct);
        if (etabId is null)
        {
            return (false, "Accès refusé.", null);
        }

        if (model.VehicleId <= 0 || string.IsNullOrWhiteSpace(model.MaintenanceType))
        {
            return (false, "Véhicule et type d'entretien obligatoires.", null);
        }

        if (!VehicleMaintenanceTypes.All.Contains(model.MaintenanceType.Trim()))
        {
            return (false, "Type d'entretien invalide.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var vehicle = await db.Vehicles.FirstOrDefaultAsync(
            v => v.Id == model.VehicleId && v.EtablissementId == etabId.Value, ct);
        if (vehicle is null)
        {
            return (false, "Véhicule introuvable.", null);
        }

        if (model.Id > 0)
        {
            var row = await db.VehicleMaintenances
                .Include(x => x.Vehicle)
                .FirstOrDefaultAsync(x => x.Id == model.Id && x.Vehicle!.EtablissementId == etabId.Value, ct);
            if (row is null)
            {
                return (false, "Entretien introuvable.", null);
            }

            ApplyForm(row, model);
            await ApplyVehicleMaintenanceStateAsync(vehicle, row);
            await db.SaveChangesAsync(ct);
            return (true, null, row.Id);
        }

        var entity = new VehicleMaintenance();
        ApplyForm(entity, model);
        db.VehicleMaintenances.Add(entity);
        await ApplyVehicleMaintenanceStateAsync(vehicle, entity);
        await db.SaveChangesAsync(ct);
        return (true, null, entity.Id);
    }

    public async Task<(bool Ok, string? Error)> DeleteAsync(int id, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var (_, etabId, _) = await ParkAutoScope.ResolveAsync(user, _patients, ct);
        if (etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var row = await db.VehicleMaintenances
            .Include(x => x.Vehicle)
            .FirstOrDefaultAsync(x => x.Id == id && x.Vehicle!.EtablissementId == etabId.Value, ct);
        if (row is null)
        {
            return (false, "Entretien introuvable.");
        }

        db.VehicleMaintenances.Remove(row);
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    private static void ApplyForm(VehicleMaintenance m, VehicleMaintenanceFormModel model)
    {
        m.VehicleId = model.VehicleId;
        m.MaintenanceType = model.MaintenanceType.Trim();
        m.Description = model.Description.Trim();
        m.Cost = model.Cost;
        m.MaintenanceDate = model.MaintenanceDate;
        m.NextMaintenanceDate = model.NextMaintenanceDate;
        m.ProviderName = string.IsNullOrWhiteSpace(model.ProviderName) ? null : model.ProviderName.Trim();
        m.Status = model.Status;
    }

    private static Task ApplyVehicleMaintenanceStateAsync(Vehicle vehicle, VehicleMaintenance maintenance)
    {
        if (maintenance.Status == VehicleMaintenanceStatuses.Planifiee
            && maintenance.MaintenanceDate <= DateOnly.FromDateTime(DateTime.UtcNow))
        {
            vehicle.Status = VehicleStatuses.Maintenance;
        }
        else if (maintenance.Status == VehicleMaintenanceStatuses.Terminee)
        {
            vehicle.LastMaintenanceDate = maintenance.MaintenanceDate;
            if (vehicle.Status == VehicleStatuses.Maintenance)
            {
                vehicle.Status = VehicleStatuses.Disponible;
            }
        }

        return Task.CompletedTask;
    }
}
