using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class VehicleMaintenance
{
    public int Id { get; set; }

    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    [Required]
    [MaxLength(80)]
    public string MaintenanceType { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public decimal Cost { get; set; }

    public DateOnly MaintenanceDate { get; set; }

    public DateOnly? NextMaintenanceDate { get; set; }

    [MaxLength(120)]
    public string? ProviderName { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = VehicleMaintenanceStatuses.Planifiee;
}
