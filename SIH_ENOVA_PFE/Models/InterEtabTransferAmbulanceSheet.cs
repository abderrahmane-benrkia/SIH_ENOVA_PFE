using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Fiche ambulancier — transport inter-établissement.</summary>
public class InterEtabTransferAmbulanceSheet
{
    public int Id { get; set; }

    public int TransferId { get; set; }
    public PatientInterEtabTransfer? Transfer { get; set; }

    [MaxLength(120)]
    public string ParamedicName { get; set; } = string.Empty;

    [MaxLength(40)]
    public string? ParamedicMatricule { get; set; }

    [MaxLength(120)]
    public string DriverName { get; set; } = string.Empty;

    public int? VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    [MaxLength(20)]
    public string Priority { get; set; } = VehicleMissionPriorities.Urgente;

    [MaxLength(500)]
    public string? VitalSignsAtDeparture { get; set; }

    [MaxLength(500)]
    public string? EquipmentOnBoard { get; set; }

    [MaxLength(1000)]
    public string? TransportInstructions { get; set; }

    [MaxLength(200)]
    public string PickupLocation { get; set; } = "Accueil / urgences";

    public DateTime? DepartureTimeUtc { get; set; }

    public DateTime? EstimatedArrivalUtc { get; set; }

    [MaxLength(2000)]
    public string? TransportObservations { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public int? CompletedByUserId { get; set; }
    public User? CompletedByUser { get; set; }
}
