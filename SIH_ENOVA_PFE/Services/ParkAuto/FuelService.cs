using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.ParkAuto;

public sealed class FuelService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patients;

    public FuelService(IDbContextFactory<ApplicationDbContext> dbFactory, PatientService patients)
    {
        _dbFactory = dbFactory;
        _patients = patients;
    }

    public async Task<IReadOnlyList<FuelLogListDto>> ListAsync(
        ClaimsPrincipal user,
        string? search,
        int? vehicleId,
        DateTime? from,
        DateTime? to,
        CancellationToken ct = default)
    {
        var (_, etabId, _) = await ParkAutoScope.ResolveAsync(user, _patients, ct);
        if (etabId is null)
        {
            return Array.Empty<FuelLogListDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.FuelLogs.AsNoTracking()
            .Include(f => f.Vehicle)
            .Where(f => f.Vehicle!.EtablissementId == etabId.Value);

        if (vehicleId is > 0)
        {
            q = q.Where(f => f.VehicleId == vehicleId);
        }

        if (from is not null)
        {
            q = q.Where(f => f.Date >= from.Value);
        }

        if (to is not null)
        {
            q = q.Where(f => f.Date <= to.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var t = search.Trim();
            q = q.Where(f =>
                f.Station.Contains(t)
                || f.DriverName.Contains(t)
                || f.Vehicle!.Matricule.Contains(t));
        }

        return await q.OrderByDescending(f => f.Date)
            .Select(f => new FuelLogListDto(
                f.Id, f.VehicleId, f.Vehicle!.Matricule, f.Quantity, f.Price, f.Station, f.DriverName, f.Date, f.Kilometrage))
            .ToListAsync(ct);
    }

    public async Task<(decimal MonthlyTotal, decimal AveragePerFill, decimal TotalQuantity)> GetMonthlyStatsAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (_, etabId, _) = await ParkAutoScope.ResolveAsync(user, _patients, ct);
        if (etabId is null)
        {
            return (0, 0, 0);
        }

        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var rows = await db.FuelLogs.AsNoTracking()
            .Where(f => f.Vehicle!.EtablissementId == etabId.Value && f.Date >= monthStart)
            .ToListAsync(ct);

        if (rows.Count == 0)
        {
            return (0, 0, 0);
        }

        var total = rows.Sum(r => r.Price);
        var qty = rows.Sum(r => r.Quantity);
        return (total, total / rows.Count, qty);
    }

    public async Task<(bool Ok, string? Error, int? Id)> SaveAsync(
        FuelLogFormModel model,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (_, etabId, _) = await ParkAutoScope.ResolveAsync(user, _patients, ct);
        if (etabId is null)
        {
            return (false, "Accès refusé.", null);
        }

        if (model.VehicleId <= 0 || model.Quantity <= 0 || model.Price <= 0)
        {
            return (false, "Véhicule, quantité et montant obligatoires.", null);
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
            var row = await db.FuelLogs
                .Include(x => x.Vehicle)
                .FirstOrDefaultAsync(x => x.Id == model.Id && x.Vehicle!.EtablissementId == etabId.Value, ct);
            if (row is null)
            {
                return (false, "Saisie carburant introuvable.", null);
            }

            ApplyForm(row, model);
            if (model.Kilometrage > vehicle.Kilometrage)
            {
                vehicle.Kilometrage = model.Kilometrage;
            }

            await db.SaveChangesAsync(ct);
            return (true, null, row.Id);
        }

        var entity = new Models.FuelLog();
        ApplyForm(entity, model);
        db.FuelLogs.Add(entity);
        if (model.Kilometrage > vehicle.Kilometrage)
        {
            vehicle.Kilometrage = model.Kilometrage;
        }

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
        var row = await db.FuelLogs
            .Include(x => x.Vehicle)
            .FirstOrDefaultAsync(x => x.Id == id && x.Vehicle!.EtablissementId == etabId.Value, ct);
        if (row is null)
        {
            return (false, "Saisie introuvable.");
        }

        db.FuelLogs.Remove(row);
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    private static void ApplyForm(Models.FuelLog f, FuelLogFormModel m)
    {
        f.VehicleId = m.VehicleId;
        f.Quantity = m.Quantity;
        f.Price = m.Price;
        f.Station = m.Station.Trim();
        f.DriverName = m.DriverName.Trim();
        f.Date = m.Date;
        f.Kilometrage = m.Kilometrage;
    }
}
