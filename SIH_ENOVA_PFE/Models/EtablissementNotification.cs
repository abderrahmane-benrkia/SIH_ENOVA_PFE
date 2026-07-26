using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Notification inter-établissements (ex. transfert ambulance → Parc auto destination).</summary>
public class EtablissementNotification
{
    public int Id { get; set; }

    public int DestinationEtablissementId { get; set; }
    public Etablissement? DestinationEtablissement { get; set; }

    public int OriginEtablissementId { get; set; }
    public Etablissement? OriginEtablissement { get; set; }

    [Required]
    [MaxLength(40)]
    public string Type { get; set; } = string.Empty;

    /// <summary>Module cible (ex. park-auto).</summary>
    [Required]
    [MaxLength(40)]
    public string TargetModule { get; set; } = EtablissementNotificationTargets.ParkAuto;

    public int? TransferId { get; set; }
    public PatientInterEtabTransfer? Transfer { get; set; }

    public int? VehicleMissionId { get; set; }
    public VehicleMission? VehicleMission { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Message { get; set; } = string.Empty;

    public DateTime? DispatchedAtUtc { get; set; }

    public DateTime? ExpectedArrivalAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? ReadAtUtc { get; set; }

    public int? ReadByUserId { get; set; }
    public User? ReadByUser { get; set; }
}
