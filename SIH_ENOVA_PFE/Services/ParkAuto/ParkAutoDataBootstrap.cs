using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.ParkAuto;

/// <summary>Assure le module Parc Automobile et les données démo (idempotent).</summary>
public static class ParkAutoDataBootstrap
{
    public const int ParkAutoModuleId = 12;
    public const int ParkAutoServiceHospitalId = 22;
    public const int ParkAutoHospitalUnitId = 57;

    public static async Task EnsureAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct = default)
    {
        if (!await db.Database.CanConnectAsync(ct))
        {
            return;
        }

        var changed = false;

        if (!await db.Modules.AnyAsync(m => m.Id == ParkAutoModuleId, ct))
        {
            db.Modules.Add(new Module
            {
                Id = ParkAutoModuleId,
                Name = "Parc Automobile",
                Route = "/mod/park-auto",
            });
            changed = true;
        }

        if (!await db.ServiceHospitals.AnyAsync(s => s.Id == ParkAutoServiceHospitalId, ct))
        {
            db.ServiceHospitals.Add(new ServiceHospital
            {
                Id = ParkAutoServiceHospitalId,
                Name = HospitalOrgLabels.ParkAutoServiceDisplayName,
            });
            changed = true;
        }

        if (!await db.HospitalUnits.AnyAsync(u => u.Id == ParkAutoHospitalUnitId, ct))
        {
            db.HospitalUnits.Add(new HospitalUnit
            {
                Id = ParkAutoHospitalUnitId,
                Name = HospitalOrgLabels.ParkAutoUnitDisplayName,
                ServiceHospitalId = ParkAutoServiceHospitalId,
            });
            changed = true;
        }

        if (changed)
        {
            await db.SaveChangesAsync(ct);
            logger.LogInformation("[PARK_AUTO_BOOTSTRAP] module_and_service_registered");
        }

        db.ChangeTracker.Clear();

        if (await db.Vehicles.AnyAsync(ct))
        {
            return;
        }

        if (!await db.Etablissements.AnyAsync(e => e.Id == 1, ct))
        {
            return;
        }

        var seedCreated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        db.Vehicles.AddRange(
            new Vehicle
            {
                Id = 1,
                EtablissementId = 1,
                Matricule = "A-102",
                Type = VehicleTypes.Ambulance,
                Brand = "Mercedes",
                Model = "Sprinter Ambulance",
                Year = 2022,
                Kilometrage = 45200,
                Status = VehicleStatuses.Disponible,
                FuelType = VehicleFuelTypes.Diesel,
                LastMaintenanceDate = today.AddMonths(-2),
                InsuranceExpiration = today.AddMonths(4),
                TechnicalVisitExpiration = today.AddMonths(2),
                Notes = "Ambulance SMUR — équipement complet",
                CreatedAt = seedCreated,
            },
            new Vehicle
            {
                Id = 2,
                EtablissementId = 1,
                Matricule = "ADM-4587",
                Type = VehicleTypes.Administratif,
                Brand = "Renault",
                Model = "Master",
                Year = 2021,
                Kilometrage = 78500,
                Status = VehicleStatuses.Disponible,
                FuelType = VehicleFuelTypes.Diesel,
                LastMaintenanceDate = today.AddMonths(-4),
                InsuranceExpiration = today.AddDays(20),
                TechnicalVisitExpiration = today.AddMonths(6),
                CreatedAt = seedCreated,
            },
            new Vehicle
            {
                Id = 3,
                EtablissementId = 1,
                Matricule = "UT-3310",
                Type = VehicleTypes.Utilitaire,
                Brand = "Ford",
                Model = "Transit",
                Year = 2020,
                Kilometrage = 112300,
                Status = VehicleStatuses.Maintenance,
                FuelType = VehicleFuelTypes.Diesel,
                LastMaintenanceDate = today.AddDays(-5),
                InsuranceExpiration = today.AddMonths(8),
                TechnicalVisitExpiration = today.AddMonths(3),
                CreatedAt = seedCreated,
            },
            new Vehicle
            {
                Id = 4,
                EtablissementId = 1,
                Matricule = "ADM-9021",
                Type = VehicleTypes.Administratif,
                Brand = "Dacia",
                Model = "Duster",
                Year = 2023,
                Kilometrage = 22100,
                Status = VehicleStatuses.EnMission,
                FuelType = VehicleFuelTypes.Essence,
                LastMaintenanceDate = today.AddMonths(-1),
                InsuranceExpiration = today.AddMonths(10),
                TechnicalVisitExpiration = today.AddDays(15),
                CreatedAt = seedCreated,
            });

        db.VehicleMissions.AddRange(
            new VehicleMission
            {
                Id = 1,
                VehicleId = 4,
                DriverName = "BENRKIA ABDERRAHMANE",
                PatientName = "ALAMI Fatima",
                Destination = "CHU Tanger — transfert",
                DepartureDate = DateTime.UtcNow.AddHours(-2),
                DepartureKm = 22000,
                Priority = VehicleMissionPriorities.Urgente,
                Status = VehicleMissionStatuses.EnCours,
                Notes = "Transfert inter-établissement",
            },
            new VehicleMission
            {
                Id = 2,
                VehicleId = 1,
                DriverName = "EL IDRISSI Youssef",
                PatientName = "BENALI Ahmed",
                Destination = "Laboratoire ville — prélèvement",
                DepartureDate = DateTime.UtcNow.AddDays(-2),
                ReturnDate = DateTime.UtcNow.AddDays(-2).AddHours(2),
                DepartureKm = 44800,
                ReturnKm = 45120,
                Priority = VehicleMissionPriorities.Normale,
                Status = VehicleMissionStatuses.Terminee,
            });

        db.VehicleMaintenances.AddRange(
            new VehicleMaintenance
            {
                Id = 1,
                VehicleId = 3,
                MaintenanceType = "Révision générale",
                Description = "Vidange, filtres, freins",
                Cost = 4200m,
                MaintenanceDate = today.AddDays(-5),
                NextMaintenanceDate = today.AddMonths(6),
                ProviderName = "Garage HP Oujda",
                Status = VehicleMaintenanceStatuses.Terminee,
            },
            new VehicleMaintenance
            {
                Id = 2,
                VehicleId = 1,
                MaintenanceType = "Contrôle technique",
                Description = "Visite technique annuelle",
                Cost = 850m,
                MaintenanceDate = today.AddMonths(1),
                ProviderName = "Centre agréé Oujda",
                Status = VehicleMaintenanceStatuses.Planifiee,
            });

        db.FuelLogs.AddRange(
            new FuelLog
            {
                Id = 1,
                VehicleId = 1,
                Quantity = 65m,
                Price = 1040m,
                Station = "Afriquia Oujda Centre",
                DriverName = "EL IDRISSI Youssef",
                Date = DateTime.UtcNow.AddDays(-9),
                Kilometrage = 44500,
            },
            new FuelLog
            {
                Id = 2,
                VehicleId = 2,
                Quantity = 48m,
                Price = 768m,
                Station = "Shell Oujda",
                DriverName = "CHAKIR Nadia",
                Date = DateTime.UtcNow.AddDays(-7),
                Kilometrage = 78000,
            },
            new FuelLog
            {
                Id = 3,
                VehicleId = 4,
                Quantity = 42m,
                Price = 672m,
                Station = "Total Energies",
                DriverName = "BENRKIA ABDERRAHMANE",
                Date = DateTime.UtcNow.AddDays(-1),
                Kilometrage = 21950,
            });

        await db.SaveChangesAsync(ct);
        logger.LogInformation("[PARK_AUTO_BOOTSTRAP] demo_fleet_seeded");
    }
}
