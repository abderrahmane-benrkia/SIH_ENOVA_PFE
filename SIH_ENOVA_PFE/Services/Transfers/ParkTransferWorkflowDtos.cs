namespace SIH_ENOVA_PFE.Services.Transfers;

public static class ParkTransferInboxActionKinds
{
    public const string PendingValidationRequest = "PendingValidationRequest";
    public const string IncomingValidation = "IncomingValidation";
    public const string AwaitingAmbulance = "AwaitingAmbulance";
    public const string RefusedChangeDestination = "RefusedChangeDestination";
    public const string AwaitingServiceAlert = "AwaitingServiceAlert";
    /// <summary>Alias historique.</summary>
    public const string AwaitingReception = AwaitingServiceAlert;
}

public sealed class ParkTransferInboxItemDto
{
    public int TransferId { get; init; }
    public string ActionKind { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string PatientName { get; init; } = string.Empty;
    public string PatientCin { get; init; } = string.Empty;
    public string CounterpartyLabel { get; init; } = string.Empty;
    public string StatusLabel { get; init; } = string.Empty;
    public string UrgencyLabel { get; init; } = string.Empty;
    public DateTime SortAtUtc { get; init; }
    public string PrimaryActionLabel { get; init; } = string.Empty;
    public string PrimaryActionHref { get; init; } = string.Empty;
    public bool IsOriginPerspective { get; init; }
}

public sealed class ParkTransferHistoryFilters
{
    public DateTime? FromUtc { get; init; }
    public DateTime? ToUtc { get; init; }
    public string? PatientQuery { get; init; }
    public string? OriginQuery { get; init; }
    public string? DestinationQuery { get; init; }
    public string? Status { get; init; }
}

public sealed class ParkTransferHistoryItemDto
{
    public int TransferId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string PatientCin { get; init; } = string.Empty;
    public string OriginName { get; init; } = string.Empty;
    public string OriginCity { get; init; } = string.Empty;
    public string DestinationName { get; init; } = string.Empty;
    public string DestinationCity { get; init; } = string.Empty;
    public string RawStatus { get; init; } = string.Empty;
    public string StatusLabel { get; init; } = string.Empty;
    public DateTime InitiatedAtUtc { get; init; }
    public DateTime? ClosedAtUtc { get; init; }
    public string? RefusalReason { get; init; }
    public string? DecisionNotes { get; init; }
    public bool IsOriginPerspective { get; init; }
}

public sealed class ParkTransferDetailDto
{
    public int TransferId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string PatientCin { get; init; } = string.Empty;
    public string OriginName { get; init; } = string.Empty;
    public string OriginCity { get; init; } = string.Empty;
    public string DestinationName { get; init; } = string.Empty;
    public string DestinationCity { get; init; } = string.Empty;
    public string? DestinationServiceName { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string? MedicalNotes { get; init; }
    public string UrgencyLabel { get; init; } = string.Empty;
    public string StatusLabel { get; init; } = string.Empty;
    public string RawStatus { get; init; } = string.Empty;
    public string AccompanyingName { get; init; } = string.Empty;
    public string AccompanyingRoleLabel { get; init; } = string.Empty;
    public DateTime InitiatedAtUtc { get; init; }
    public DateTime? ValidationRequestedAtUtc { get; init; }
    public DateTime? DecisionAtUtc { get; init; }
    public DateTime? DispatchedAtUtc { get; init; }
    public DateTime? ReceivedAtUtc { get; init; }
    public DateTime? ExpectedArrivalAtUtc { get; init; }
    public string? RefusalReason { get; init; }
    public string? DecisionNotes { get; init; }
    public IReadOnlyList<TransferAttachmentDto> Attachments { get; init; } = Array.Empty<TransferAttachmentDto>();
}

public sealed class ChangeTransferDestinationCommand
{
    public int TransferId { get; init; }
    public int DestinationEtablissementId { get; init; }
    public int DestinationServiceHospitalId { get; init; }
}

public sealed class ConfirmLogisticHandoffCommand
{
    public int TransferId { get; init; }
}
