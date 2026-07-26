using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class VehicleMission
{
    public int Id { get; set; }

    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    /// <summary>Lien optionnel vers un séjour d'hospitalisation (transfert ambulancier).</summary>
    public int? HospitalStayId { get; set; }
    public HospitalStay? HospitalStay { get; set; }

    public int? PatientId { get; set; }
    public Patient? Patient { get; set; }

    public int? OriginEtablissementId { get; set; }
    public Etablissement? OriginEtablissement { get; set; }

    public int? DestinationEtablissementId { get; set; }
    public Etablissement? DestinationEtablissement { get; set; }

    [MaxLength(500)]
    public string? TransferReason { get; set; }

    [Required]
    [MaxLength(120)]
    public string DriverName { get; set; } = string.Empty;

    [MaxLength(160)]
    public string? PatientName { get; set; }

    [Required]
    [MaxLength(200)]
    public string Destination { get; set; } = string.Empty;

    public DateTime DepartureDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public int DepartureKm { get; set; }

    public int? ReturnKm { get; set; }

    [Required]
    [MaxLength(20)]
    public string Priority { get; set; } = VehicleMissionPriorities.Normale;

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = VehicleMissionStatuses.EnCours;

    [MaxLength(2000)]
    public string? Notes { get; set; }
}
