using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Fiche infirmier accompagnant — transfert inter-établissement.</summary>
public class InterEtabTransferNurseSheet
{
    public int Id { get; set; }

    public int TransferId { get; set; }
    public PatientInterEtabTransfer? Transfer { get; set; }

    [MaxLength(40)]
    public string AccompanyingRole { get; set; } = InterEtabAccompanyingRoles.InfirmierService;

    public int? AccompanyingUserId { get; set; }
    public User? AccompanyingUser { get; set; }

    [MaxLength(120)]
    public string NurseName { get; set; } = string.Empty;

    [MaxLength(40)]
    public string? NurseMatricule { get; set; }

    [MaxLength(500)]
    public string? DiagnosisSummary { get; set; }

    [MaxLength(500)]
    public string? TreatmentInProgress { get; set; }

    [MaxLength(300)]
    public string? AllergiesAndAlerts { get; set; }

    [MaxLength(500)]
    public string? MonitoringDuringTransport { get; set; }

    [MaxLength(2000)]
    public string? ClinicalHandoverNotes { get; set; }

    [MaxLength(300)]
    public string? DestinationServiceContact { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public int? CompletedByUserId { get; set; }
    public User? CompletedByUser { get; set; }
}
