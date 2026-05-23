using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.ParkAuto;

public sealed class VehicleService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patients;

    public VehicleService(IDbContextFactory<ApplicationDbContext> dbFactory, PatientService patients)
    {
        _dbFactory = dbFactory;
        _patients = patients;
    }

    public async Task<ParkAutoDashboardDto?> GetDashboardAsync(ClaimsPrincipal user, CancellationToken ct = default)
    {
        var (_, etabId, _) = await ParkAutoScope.ResolveAsync(user, _patients, ct);
        if (etabId is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var vehicles = await db.Vehicles.AsNoTracking()
            .Where(v => v.EtablissementId == etabId.Value)
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var alertHorizon = DateOnly.FromDateTime(now.AddDays(30));

        var missions = await db.VehicleMissions.AsNoTracking()
            .Include(m => m.Vehicle)
            .Where(m => m.Vehicle!.EtablissementId == etabId.Value)
            .OrderByDescending(m => m.DepartureDate)
            .Take(8)
            .ToListAsync(ct);

        var fuelMonth = await db.FuelLogs.AsNoTracking()
            .Where(f => f.Vehicle!.EtablissementId == etabId.Value && f.Date >= monthStart)
            .SumAsync(f => f.Price, ct);

        var maintMonth = await db.VehicleMaintenances.AsNoTracking()
            .Where(m => m.Vehicle!.EtablissementId == etabId.Value
                        && m.Status == VehicleMaintenanceStatuses.Terminee
                        && m.MaintenanceDate >= DateOnly.FromDateTime(monthStart))
            .SumAsync(m => m.Cost, ct);

        var missionsPerMonth = await db.VehicleMissions.AsNoTracking()
            .Where(m => m.Vehicle!.EtablissementId == etabId.Value && m.DepartureDate >= now.AddMonths(-5))
            .GroupBy(m => new { m.DepartureDate.Year, m.DepartureDate.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
            .ToListAsync(ct);

        var fuelPerMonth = await db.FuelLogs.AsNoTracking()
            .Where(f => f.Vehicle!.EtablissementId == etabId.Value && f.Date >= now.AddMonths(-5))
            .GroupBy(f => new { f.Date.Year, f.Date.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(x => x.Price) })
            .ToListAsync(ct);

        var maintPerMonth = await db.VehicleMaintenances.AsNoTracking()
            .Where(m => m.Vehicle!.EtablissementId == etabId.Value
                        && m.Status == VehicleMaintenanceStatuses.Terminee
                        && m.MaintenanceDate >= DateOnly.FromDateTime(now.AddMonths(-5)))
            .GroupBy(m => new { m.MaintenanceDate.Year, m.MaintenanceDate.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(x => x.Cost) })
            .ToListAsync(ct);

        var alerts = BuildAlerts(vehicles, alertHorizon);

        var missionBase = db.VehicleMissions.Where(m => m.Vehicle!.EtablissementId == etabId.Value);
        var inProgress = await missionBase.CountAsync(m => m.Status == VehicleMissionStatuses.EnCours, ct);
        var linkedHosp = await missionBase.CountAsync(m => m.HospitalStayId != null, ct);
        var urgentActive = await missionBase.CountAsync(
            m => m.Status == VehicleMissionStatuses.EnCours && m.Priority == VehicleMissionPriorities.Urgente, ct);
        var activeTransfers = await missionBase.CountAsync(
            m => m.HospitalStayId != null && m.Status == VehicleMissionStatuses.EnCours, ct);

        return new ParkAutoDashboardDto(
            AmbulanceCount: vehicles.Count(v => v.Type == VehicleTypes.Ambulance),
            AvailableCount: vehicles.Count(v => v.Status == VehicleStatuses.Disponible),
            MaintenanceCount: vehicles.Count(v => v.Status == VehicleStatuses.Maintenance),
            MissionsInProgress: inProgress,
            HospitalLinkedTransfers: linkedHosp,
            UrgentActiveMissions: urgentActive,
            ActiveTransfers: activeTransfers,
            FuelMonthlyCost: fuelMonth,
            MaintenanceMonthlyCost: maintMonth,
            MissionsPerMonth: BuildMonthSeries(missionsPerMonth.Select(x => (x.Year, x.Month, (decimal)x.Count)), now),
            FuelCostPerMonth: BuildMonthSeries(fuelPerMonth.Select(x => (x.Year, x.Month, x.Total)), now),
            MaintenanceCostPerMonth: BuildMonthSeries(maintPerMonth.Select(x => (x.Year, x.Month, x.Total)), now),
            StatusDistribution: vehicles
                .GroupBy(v => v.Status)
                .Select(g => new ParkAutoChartPointDto(g.Key, g.Count()))
                .ToList(),
            RecentMissions: missions.Select(MapMission).ToList(),
            Alerts: alerts);
    }

    public async Task<IReadOnlyList<VehicleListDto>> ListAsync(
        ClaimsPrincipal user,
        string? search,
        string? typeFilter,
        string? statusFilter,
        CancellationToken ct = default)
    {
        var (_, etabId, _) = await ParkAutoScope.ResolveAsync(user, _patients, ct);
        if (etabId is null)
        {
            return Array.Empty<VehicleListDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.Vehicles.AsNoTracking().Where(v => v.EtablissementId == etabId.Value);

        if (!string.IsNullOrWhiteSpace(typeFilter) && typeFilter != "Tous")
        {
            q = q.Where(v => v.Type == typeFilter);
        }

        if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Tous")
        {
            q = q.Where(v => v.Status == statusFilter);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var t = search.Trim();
            q = q.Where(v =>
                v.Matricule.Contains(t)
                || v.Brand.Contains(t)
                || v.Model.Contains(t)
                || v.Type.Contains(t));
        }

        return await q.OrderBy(v => v.Matricule)
            .Select(v => new VehicleListDto(
                v.Id, v.Matricule, v.Type, v.Brand, v.Model, v.Year, v.Kilometrage, v.Status, v.FuelType,
                v.InsuranceExpiration, v.TechnicalVisitExpiration))
            .ToListAsync(ct);
    }

    public async Task<VehicleDetailDto?> GetAsync(int id, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var (_, etabId, _) = await ParkAutoScope.ResolveAsync(user, _patients, ct);
        if (etabId is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var v = await db.Vehicles.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.EtablissementId == etabId.Value, ct);

        return v is null
            ? null
            : new VehicleDetailDto(
                v.Id, v.Matricule, v.Type, v.Brand, v.Model, v.Year, v.Kilometrage, v.Status, v.FuelType,
                v.LastMaintenanceDate, v.InsuranceExpiration, v.TechnicalVisitExpiration, v.Notes, v.CreatedAt);
    }

    public async Task<(bool Ok, string? Error, int? Id)> SaveAsync(
        VehicleFormModel model,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (_, etabId, _) = await ParkAutoScope.ResolveAsync(user, _patients, ct);
        if (etabId is null)
        {
            return (false, "Accès refusé.", null);
        }

        if (string.IsNullOrWhiteSpace(model.Matricule))
        {
            return (false, "Matricule obligatoire.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        if (model.Id > 0)
        {
            var v = await db.Vehicles.FirstOrDefaultAsync(x => x.Id == model.Id && x.EtablissementId == etabId.Value, ct);
            if (v is null)
            {
                return (false, "Véhicule introuvable.", null);
            }

            ApplyForm(v, model);
            await db.SaveChangesAsync(ct);
            return (true, null, v.Id);
        }

        var exists = await db.Vehicles.AnyAsync(
            x => x.EtablissementId == etabId.Value && x.Matricule == model.Matricule.Trim(), ct);
        if (exists)
        {
            return (false, "Ce matricule existe déjà.", null);
        }

        var entity = new Vehicle
        {
            EtablissementId = etabId.Value,
            CreatedAt = DateTime.UtcNow,
        };
        ApplyForm(entity, model);
        db.Vehicles.Add(entity);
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
        var v = await db.Vehicles.FirstOrDefaultAsync(x => x.Id == id && x.EtablissementId == etabId.Value, ct);
        if (v is null)
        {
            return (false, "Véhicule introuvable.");
        }

        if (await db.VehicleMissions.AnyAsync(m => m.VehicleId == id && m.Status == VehicleMissionStatuses.EnCours, ct))
        {
            return (false, "Impossible : mission en cours sur ce véhicule.");
        }

        db.Vehicles.Remove(v);
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<IReadOnlyList<(int Id, string Label)>> GetVehicleOptionsAsync(
        ClaimsPrincipal user,
        bool availableOnly = false,
        CancellationToken ct = default)
    {
        var (_, etabId, _) = await ParkAutoScope.ResolveAsync(user, _patients, ct);
        if (etabId is null)
        {
            return Array.Empty<(int, string)>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.Vehicles.AsNoTracking().Where(v => v.EtablissementId == etabId.Value);
        if (availableOnly)
        {
            q = q.Where(v => v.Status == VehicleStatuses.Disponible);
        }

        return await q.OrderBy(v => v.Matricule)
            .Select(v => new ValueTuple<int, string>(v.Id, $"{v.Matricule} — {v.Brand} {v.Model}"))
            .ToListAsync(ct);
    }

    private static void ApplyForm(Vehicle v, VehicleFormModel m)
    {
        v.Matricule = m.Matricule.Trim();
        v.Type = m.Type;
        v.Brand = m.Brand.Trim();
        v.Model = m.Model.Trim();
        v.Year = m.Year;
        v.Kilometrage = m.Kilometrage;
        v.Status = m.Status;
        v.FuelType = m.FuelType;
        v.LastMaintenanceDate = m.LastMaintenanceDate;
        v.InsuranceExpiration = m.InsuranceExpiration;
        v.TechnicalVisitExpiration = m.TechnicalVisitExpiration;
        v.Notes = string.IsNullOrWhiteSpace(m.Notes) ? null : m.Notes.Trim();
    }

    private static VehicleMissionListDto MapMission(VehicleMission m) =>
        new(
            m.Id,
            m.VehicleId,
            m.Vehicle?.Matricule ?? "—",
            m.DriverName,
            m.PatientName,
            m.Destination,
            m.DepartureDate,
            m.ReturnDate,
            m.DepartureKm,
            m.ReturnKm,
            m.ReturnKm is int rk ? Math.Max(0, rk - m.DepartureKm) : null,
            m.Priority,
            m.Status,
            m.HospitalStayId,
            m.HospitalStayId is int sid ? $"Séjour #{sid}" : null);

    private static IReadOnlyList<ParkAutoChartPointDto> BuildMonthSeries(
        IEnumerable<(int Year, int Month, decimal Value)> data,
        DateTime now)
    {
        var dict = data.ToDictionary(x => (x.Year, x.Month), x => x.Value);
        var list = new List<ParkAutoChartPointDto>();
        for (var i = 5; i >= 0; i--)
        {
            var d = now.AddMonths(-i);
            var key = (d.Year, d.Month);
            dict.TryGetValue(key, out var val);
            list.Add(new ParkAutoChartPointDto($"{d:MMM yy}", val));
        }

        return list;
    }

    private static List<ParkAutoAlertDto> BuildAlerts(List<Vehicle> vehicles, DateOnly horizon)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var alerts = new List<ParkAutoAlertDto>();

        foreach (var v in vehicles)
        {
            if (v.Status == VehicleStatuses.HorsService)
            {
                alerts.Add(new ParkAutoAlertDto("out", "Hors service", $"{v.Matricule} — {v.Brand} {v.Model}", "danger", v.Id));
            }

            if (v.InsuranceExpiration is { } ins && ins <= horizon)
            {
                var sev = ins <= today ? "danger" : "warning";
                alerts.Add(new ParkAutoAlertDto("insurance", "Assurance", $"{v.Matricule} expire le {ins:dd/MM/yyyy}", sev, v.Id));
            }

            if (v.TechnicalVisitExpiration is { } tech && tech <= horizon)
            {
                var sev = tech <= today ? "danger" : "warning";
                alerts.Add(new ParkAutoAlertDto("technical", "Visite technique", $"{v.Matricule} expire le {tech:dd/MM/yyyy}", sev, v.Id));
            }

            if (v.LastMaintenanceDate is { } lm && lm.AddMonths(6) < today && v.Status != VehicleStatuses.Maintenance)
            {
                alerts.Add(new ParkAutoAlertDto("maint", "Entretien dépassé", $"{v.Matricule} — dernier entretien {lm:dd/MM/yyyy}", "warning", v.Id));
            }
        }

        return alerts.OrderBy(a => a.Severity).ThenBy(a => a.Title).ToList();
    }
}
