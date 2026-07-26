using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Transfert clinique inter-établissements (continuité dossier national, sans duplication patient).</summary>
public class PatientInterEtabTransfer
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    /// <summary>Identité figée à la prescription — visible au HP destination sans lire le dossier propriétaire.</summary>
    [MaxLength(160)]
    public string? PatientDisplayName { get; set; }

    [MaxLength(20)]
    public string? PatientCinSnapshot { get; set; }

    public int OriginEtablissementId { get; set; }
    public Etablissement? OriginEtablissement { get; set; }

    public int DestinationEtablissementId { get; set; }
    public Etablissement? DestinationEtablissement { get; set; }

    /// <summary>Service hospitalier demandé au HP destination.</summary>
    public int? DestinationServiceHospitalId { get; set; }
    public ServiceHospital? DestinationServiceHospital { get; set; }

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

    /// <summary>CasFroid ou CasUrgent — détermine le profil d'accompagnant clinique.</summary>
    [MaxLength(20)]
    public string UrgencyLevel { get; set; } = InterEtabTransferUrgencyLevels.CasStandard;

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = PatientInterEtabTransferStatuses.PendingValidation;

    public DateTime InitiatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public int? InitiatedByUserId { get; set; }
    public User? InitiatedByUser { get; set; }

    public DateTime? ValidationRequestedAtUtc { get; set; }

    public int? ValidationRequestedByUserId { get; set; }
    public User? ValidationRequestedByUser { get; set; }

    public DateTime? DecisionAtUtc { get; set; }

    public int? DecisionByUserId { get; set; }
    public User? DecisionByUser { get; set; }

    [MaxLength(1000)]
    public string? DecisionNotes { get; set; }

    [MaxLength(1000)]
    public string? RefusalReason { get; set; }

    public int? MissionCreatedByUserId { get; set; }
    public User? MissionCreatedByUser { get; set; }

    public DateTime? ReceivedAtUtc { get; set; }

    public int? ReceivedByUserId { get; set; }
    public User? ReceivedByUser { get; set; }

    /// <summary>HP destination alerté qu'un transfert est annoncé.</summary>
    public DateTime? DestinationNotifiedAtUtc { get; set; }

    public DateTime? DispatchedAtUtc { get; set; }

    public DateTime? ExpectedArrivalAtUtc { get; set; }

    public InterEtabTransferAmbulanceSheet? AmbulanceSheet { get; set; }

    public InterEtabTransferNurseSheet? NurseSheet { get; set; }

    public ICollection<InterEtabTransferAttachment> Attachments { get; set; } = new List<InterEtabTransferAttachment>();

    /// <summary>Marqueur idempotent pour simulations / jeux de données contrôlés.</summary>
    [MaxLength(80)]
    public string? SimulationMarker { get; set; }
}
