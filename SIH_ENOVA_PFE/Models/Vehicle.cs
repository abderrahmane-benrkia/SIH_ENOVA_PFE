using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class Vehicle
{
    public int Id { get; set; }

    public int EtablissementId { get; set; }
    public Etablissement? Etablissement { get; set; }

    [Required]
    [MaxLength(20)]
    public string Matricule { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string Type { get; set; } = VehicleTypes.Ambulance;

    [Required]
    [MaxLength(60)]
    public string Brand { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string Model { get; set; } = string.Empty;

    public int Year { get; set; }

    public int Kilometrage { get; set; }

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = VehicleStatuses.Disponible;

    [Required]
    [MaxLength(30)]
    public string FuelType { get; set; } = VehicleFuelTypes.Diesel;

    public DateOnly? LastMaintenanceDate { get; set; }

    public DateOnly? InsuranceExpiration { get; set; }

    public DateOnly? TechnicalVisitExpiration { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<VehicleMission> Missions { get; set; } = new List<VehicleMission>();
    public ICollection<VehicleMaintenance> Maintenances { get; set; } = new List<VehicleMaintenance>();
    public ICollection<FuelLog> FuelLogs { get; set; } = new List<FuelLog>();
}
