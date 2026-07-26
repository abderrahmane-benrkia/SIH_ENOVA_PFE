namespace SIH_ENOVA_PFE.Services.Transfers;

public sealed class EtablissementNotificationDto
{
    public int Id { get; init; }
    public string Type { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string OriginEtablissementName { get; init; } = string.Empty;
    public string? OriginCity { get; init; }
    public string? DestinationEtablissementName { get; init; }
    public string? DestinationCity { get; init; }
    /// <summary>Parc Auto émetteur : affectation ambulance requise.</summary>
    public bool RequiresAmbulanceAssignment { get; init; }
    /// <summary>Parc Auto émetteur : envoyer demande de validation.</summary>
    public bool RequiresValidationRequest { get; init; }
    /// <summary>Parc Auto destination : accepter ou refuser.</summary>
    public bool RequiresValidationDecision { get; init; }
    public string? PatientName { get; init; }
    public string? Priority { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? DispatchedAtUtc { get; init; }
    public DateTime? ExpectedArrivalAtUtc { get; init; }
    public int? TransferId { get; init; }
    public bool IsRead { get; init; }
}
