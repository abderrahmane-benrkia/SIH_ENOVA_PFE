using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Transfert clinique inter-établissements (continuité dossier national, sans duplication patient).</summary>
public class PatientInterEtabTransfer
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public int OriginEtablissementId { get; set; }
    public Etablissement? OriginEtablissement { get; set; }

    public int DestinationEtablissementId { get; set; }
    public Etablissement? DestinationEtablissement { get; set; }

    public int? OriginAdmissionId { get; set; }
    public PatientAdmission? OriginAdmission { get; set; }

    public int? OriginHospitalStayId { get; set; }
    public HospitalStay? OriginHospitalStay { get; set; }

    public int? DestinationAdmissionId { get; set; }
    public PatientAdmission? DestinationAdmission { get; set; }

    public int? VehicleMissionId { get; set; }
    public VehicleMission? VehicleMission { get; set; }

    [Required]
    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? ClinicalSummary { get; set; }

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = PatientInterEtabTransferStatuses.Initiated;

    public DateTime InitiatedAtUtc { get; set; }

    public int? InitiatedByUserId { get; set; }
    public User? InitiatedByUser { get; set; }

    public DateTime? ReceivedAtUtc { get; set; }

    public int? ReceivedByUserId { get; set; }
    public User? ReceivedByUser { get; set; }

    /// <summary>Marqueur idempotent pour simulations / jeux de données contrôlés.</summary>
    [MaxLength(80)]
    public string? SimulationMarker { get; set; }
}
