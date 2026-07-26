using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.ParkAuto;

public sealed class VehicleMissionService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patients;

    public VehicleMissionService(IDbContextFactory<ApplicationDbContext> dbFactory, PatientService patients)
    {
        _dbFactory = dbFactory;
        _patients = patients;
    }

    public async Task<IReadOnlyList<VehicleMissionListDto>> ListAsync(
        ClaimsPrincipal user,
        string? search,
        string? statusFilter,
        CancellationToken ct = default)
    {
        var (_, etabId, _, ok) = await ResolveMissionScopeAsync(user, ct: ct);
        if (!ok || etabId is null)
        {
            return Array.Empty<VehicleMissionListDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.VehicleMissions.AsNoTracking()
            .Include(m => m.Vehicle)
            .Include(m => m.HospitalStay)!.ThenInclude(s => s!.Patient)
            .Where(m => m.Vehicle!.EtablissementId == etabId.Value);

        if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Tous")
        {
            q = q.Where(m => m.Status == statusFilter);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var t = search.Trim();
            q = q.Where(m =>
                m.DriverName.Contains(t)
                || m.Destination.Contains(t)
                || (m.PatientName != null && m.PatientName.Contains(t))
                || m.Vehicle!.Matricule.Contains(t));
        }

        var rows = await q.OrderByDescending(m => m.DepartureDate).ToListAsync(ct);
        return rows.Select(MapList).ToList();
    }

    public async Task<IReadOnlyList<HospitalAmbulanceMissionDto>> ListForHospitalStayAsync(
        int hospitalStayId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (_, etabId, _, ok) = await ResolveMissionScopeAsync(user, allowHospitalRead: true, ct: ct);
        if (!ok || etabId is null)
        {
            return Array.Empty<HospitalAmbulanceMissionDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stayOk = await db.HospitalStays.AsNoTracking()
            .AnyAsync(s => s.Id == hospitalStayId && s.EtablissementId == etabId.Value, ct);
        if (!stayOk)
        {
            return Array.Empty<HospitalAmbulanceMissionDto>();
        }

        var rows = await db.VehicleMissions.AsNoTracking()
            .Include(m => m.Vehicle)
            .Where(m => m.HospitalStayId == hospitalStayId)
            .OrderByDescending(m => m.DepartureDate)
            .ToListAsync(ct);

        return rows.Select(m => new HospitalAmbulanceMissionDto(
            m.Id,
            m.Vehicle?.Matricule ?? "—",
            m.DriverName,
            m.Destination,
            m.DepartureDate,
            m.ReturnDate,
            m.ReturnKm is int rk ? Math.Max(0, rk - m.DepartureKm) : null,
            m.Priority,
            m.Status)).ToList();
    }

    public async Task<(bool Ok, string? Error, int? Id)> SaveAsync(
        VehicleMissionFormModel model,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (_, etabId, _, ok) = await ResolveMissionScopeAsync(user, requireManage: true, ct: ct);
        if (!ok || etabId is null)
        {
            return (false, "Accès réservé au gestionnaire Parc Automobile.", null);
        }

        if (model.VehicleId <= 0 || string.IsNullOrWhiteSpace(model.DriverName) || string.IsNullOrWhiteSpace(model.Destination))
        {
            return (false, "Véhicule, chauffeur et destination sont obligatoires.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var vehicle = await db.Vehicles.FirstOrDefaultAsync(
            v => v.Id == model.VehicleId && v.EtablissementId == etabId.Value, ct);
        if (vehicle is null)
        {
            return (false, "Véhicule introuvable.", null);
        }

        if (model.HospitalStayId is int stayId)
        {
            var stayValid = await db.HospitalStays.AnyAsync(
                s => s.Id == stayId && s.EtablissementId == etabId.Value && s.Status == "Active", ct);
            if (!stayValid)
            {
                return (false, "Séjour hospitalier introuvable ou non actif.", null);
            }
        }

        if (model.Id > 0)
        {
            var m = await db.VehicleMissions
                .Include(x => x.Vehicle)
                .FirstOrDefaultAsync(x => x.Id == model.Id && x.Vehicle!.EtablissementId == etabId.Value, ct);
            if (m is null)
            {
                return (false, "Mission introuvable.", null);
            }

            ApplyForm(m, model);
            await SyncVehicleStatusAsync(db, vehicle, m, ct);
            await db.SaveChangesAsync(ct);
            return (true, null, m.Id);
        }

        if (vehicle.Status != VehicleStatuses.Disponible && vehicle.Status != VehicleStatuses.EnMission)
        {
            return (false, "Le véhicule n'est pas disponible.", null);
        }

        var entity = new VehicleMission();
        ApplyForm(entity, model);
        if (entity.DepartureKm <= 0)
        {
            entity.DepartureKm = vehicle.Kilometrage;
        }

        entity.Status = VehicleMissionStatuses.EnCours;
        db.VehicleMissions.Add(entity);
        vehicle.Status = VehicleStatuses.EnMission;

        await db.SaveChangesAsync(ct);
        return (true, null, entity.Id);
    }

    public async Task<(bool Ok, string? Error)> StartMissionAsync(int missionId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var (_, etabId, _, ok) = await ResolveMissionScopeAsync(user, requireManage: true, ct: ct);
        if (!ok || etabId is null)
        {
            return (false, "Accès réservé au gestionnaire Parc Automobile.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var m = await db.VehicleMissions.Include(x => x.Vehicle)
            .FirstOrDefaultAsync(x => x.Id == missionId && x.Vehicle!.EtablissementId == etabId.Value, ct);
        if (m?.Vehicle is null)
        {
            return (false, "Mission introuvable.");
        }

        if (m.Vehicle.Status != VehicleStatuses.Disponible && m.Vehicle.Status != VehicleStatuses.EnMission)
        {
            return (false, "Véhicule indisponible.");
        }

        m.Status = VehicleMissionStatuses.EnCours;
        m.DepartureDate = DateTime.UtcNow;
        m.DepartureKm = m.Vehicle.Kilometrage;
        m.Vehicle.Status = VehicleStatuses.EnMission;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> EndMissionAsync(
        int missionId,
        int returnKm,
        DateTime returnDateUtc,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (_, etabId, _, ok) = await ResolveMissionScopeAsync(user, requireManage: true, ct: ct);
        if (!ok || etabId is null)
        {
            return (false, "Accès réservé au gestionnaire Parc Automobile.");
        }

        if (returnKm <= 0)
        {
            return (false, "Kilométrage retour invalide.");
        }

        var returnUtc = returnDateUtc.Kind == DateTimeKind.Utc
            ? returnDateUtc
            : DateTime.SpecifyKind(returnDateUtc, DateTimeKind.Local).ToUniversalTime();

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var m = await db.VehicleMissions.Include(x => x.Vehicle)
            .FirstOrDefaultAsync(x => x.Id == missionId && x.Vehicle!.EtablissementId == etabId.Value, ct);
        if (m?.Vehicle is null)
        {
            return (false, "Mission introuvable.");
        }

        if (returnKm < m.DepartureKm)
        {
            return (false, "Le kilométrage retour doit être supérieur au départ.");
        }

        if (returnUtc < m.DepartureDate)
        {
            return (false, "La date de retour doit être postérieure au départ.");
        }

        m.ReturnKm = returnKm;
        m.ReturnDate = returnUtc;
        m.Status = VehicleMissionStatuses.Terminee;
        m.Vehicle.Kilometrage = returnKm;
        m.Vehicle.Status = VehicleStatuses.Disponible;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> CancelMissionAsync(int missionId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var (_, etabId, _, ok) = await ResolveMissionScopeAsync(user, requireManage: true, ct: ct);
        if (!ok || etabId is null)
        {
            return (false, "Accès réservé au gestionnaire Parc Automobile.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var m = await db.VehicleMissions.Include(x => x.Vehicle)
            .FirstOrDefaultAsync(x => x.Id == missionId && x.Vehicle!.EtablissementId == etabId.Value, ct);
        if (m?.Vehicle is null)
        {
            return (false, "Mission introuvable.");
        }

        m.Status = VehicleMissionStatuses.Annulee;
        m.ReturnDate ??= DateTime.UtcNow;
        if (m.Vehicle.Status == VehicleStatuses.EnMission)
        {
            m.Vehicle.Status = VehicleStatuses.Disponible;
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    private async Task<(int? UserId, int? EtabId, string Role, bool Ok)> ResolveMissionScopeAsync(
        ClaimsPrincipal user,
        bool requireManage = false,
        bool allowHospitalRead = false,
        CancellationToken ct = default)
    {
        var role = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var canParkView = ParkAutoScope.CanAccess(user);
        var canParkManage = ParkAutoScope.CanManage(user);
        var canHosRead = Rbac.IsIn(role, Rbac.HospitalizationModule);

        var allowed = requireManage
            ? canParkManage
            : allowHospitalRead
                ? canParkView || canHosRead
                : canParkView;

        if (!allowed)
        {
            return (null, null, role, false);
        }

        var userId = PatientService.GetUserId(user);
        if (userId is null)
        {
            return (null, null, role, false);
        }

        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        return (userId, etabId, role, etabId is not null);
    }

    private static void ApplyForm(VehicleMission m, VehicleMissionFormModel model)
    {
        m.VehicleId = model.VehicleId;
        m.HospitalStayId = model.HospitalStayId;
        m.PatientId = model.PatientId;
        m.OriginEtablissementId = model.OriginEtablissementId;
        m.DestinationEtablissementId = model.DestinationEtablissementId;
        m.TransferReason = string.IsNullOrWhiteSpace(model.TransferReason) ? null : model.TransferReason.Trim();
        m.DriverName = model.DriverName.Trim();
        m.PatientName = string.IsNullOrWhiteSpace(model.PatientName) ? null : model.PatientName.Trim();
        m.Destination = model.Destination.Trim();
        m.DepartureDate = model.DepartureDate.Kind == DateTimeKind.Utc
            ? model.DepartureDate
            : DateTime.SpecifyKind(model.DepartureDate, DateTimeKind.Local).ToUniversalTime();
        m.ReturnDate = model.ReturnDate;
        m.DepartureKm = model.DepartureKm;
        m.ReturnKm = model.ReturnKm;
        m.Priority = model.Priority;
        m.Status = model.Status;
        m.Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim();
    }

    private static VehicleMissionListDto MapList(VehicleMission m)
    {
        string? stayLabel = null;
        if (m.HospitalStayId is int sid && m.HospitalStay?.Patient is { } p)
        {
            stayLabel = $"Séjour #{sid} — {p.FirstName} {p.LastName}".Trim();
        }

        return new VehicleMissionListDto(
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
            stayLabel);
    }

    private static async Task SyncVehicleStatusAsync(
        ApplicationDbContext db,
        Vehicle vehicle,
        VehicleMission mission,
        CancellationToken ct)
    {
        if (mission.Status == VehicleMissionStatuses.EnCours)
        {
            vehicle.Status = VehicleStatuses.EnMission;
        }
        else if (mission.Status == VehicleMissionStatuses.Terminee && mission.ReturnKm is int rk)
        {
            vehicle.Kilometrage = Math.Max(vehicle.Kilometrage, rk);
            vehicle.Status = VehicleStatuses.Disponible;
        }
        else if (mission.Status == VehicleMissionStatuses.Annulee && vehicle.Status == VehicleStatuses.EnMission)
        {
            var otherActive = await db.VehicleMissions.AnyAsync(
                x => x.VehicleId == vehicle.Id && x.Id != mission.Id && x.Status == VehicleMissionStatuses.EnCours, ct);
            if (!otherActive)
            {
                vehicle.Status = VehicleStatuses.Disponible;
            }
        }
    }
}
