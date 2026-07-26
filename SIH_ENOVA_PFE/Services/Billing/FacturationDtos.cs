namespace SIH_ENOVA_PFE.Services.Billing;

/// <summary>Type de document facturation généré depuis le dossier admission.</summary>
public enum FactureGenerationKind
{
    Final,
    Brouillon,
    Devis,
}

public sealed class AdmissionBillingCandidateDto
{
    public int AdmissionId { get; init; }
    public int PatientId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string AdmissionNumber { get; init; } = string.Empty;
    public DateOnly AdmissionDate { get; init; }
    public string AdmissionStatus { get; init; } = string.Empty;
    public decimal TotalGlobal { get; init; }
    public decimal TotalPatient { get; init; }
    public decimal TotalOrganisme { get; init; }
    public string PaymentStatus { get; init; } = string.Empty;
    public bool HasActiveFacture { get; init; }
    public int? LatestFactureId { get; init; }
    public string LatestFactureStatus { get; init; } = string.Empty;
}

public sealed class FactureListItemDto
{
    public int Id { get; init; }
    public string FactureNumber { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime DateCreation { get; init; }
    public decimal TotalGlobal { get; init; }
    public decimal TotalPatient { get; init; }
    public decimal TotalOrganisme { get; init; }
    public decimal PaidPatient { get; init; }
    public decimal RemainingPatient { get; init; }
    public bool IsPrinted { get; init; }
}

public sealed class FactureLineSnapshotDto
{
    public int LineOrder { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal LineTotal { get; init; }
}

public sealed class FactureDetailDto
{
    public int Id { get; init; }
    public string FactureNumber { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime DateCreation { get; init; }
    public decimal TotalGlobal { get; init; }
    public decimal TotalPatient { get; init; }
    public decimal TotalOrganisme { get; init; }
    public decimal PaidPatient { get; init; }
    public decimal RemainingPatient { get; init; }
    public bool IsPrinted { get; init; }

    public string EtablissementName { get; init; } = string.Empty;
    public string EtablissementCity { get; init; } = string.Empty;
    public string? EtablissementPhone { get; init; }

    public int PatientId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string PatientCin { get; init; } = string.Empty;
    public DateOnly PatientBirthDate { get; init; }

    public int AdmissionId { get; init; }
    public string AdmissionNumber { get; init; } = string.Empty;
    public DateOnly AdmissionDate { get; init; }
    public DateTime? AdmissionClosedAtUtc { get; init; }
    public string TypeAdmission { get; init; } = string.Empty;
    public string PaymentStatus { get; init; } = string.Empty;
    public string DebtorSummary { get; init; } = string.Empty;
    public string? Organisme { get; init; }
    public string? PatientIpp { get; init; }
    public string? EtablissementAddress { get; init; }

    public IReadOnlyList<FactureLineSnapshotDto> Lines { get; init; } = Array.Empty<FactureLineSnapshotDto>();
}

public sealed class RegieEncaissementSummaryDto
{
    public int Id { get; init; }
    public string? ReceiptNumber { get; init; }
    public DateTime? DateUtc { get; init; }
    public string PaymentMethod { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Status { get; init; } = string.Empty;
    public string OperatorName { get; init; } = string.Empty;
    public bool HasReceipt => !string.IsNullOrWhiteSpace(ReceiptNumber);
}

public sealed class RegieFactureConsultationDto
{
    public FactureDetailDto Facture { get; init; } = null!;
    public RegieEncaissementSummaryDto? Encaissement { get; init; }
}

public sealed class RegieFactureRowDto
{
    public int FactureId { get; init; }
    public string FactureNumber { get; init; } = string.Empty;
    public int PatientId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public int AdmissionId { get; init; }
    public string AdmissionNumber { get; init; } = string.Empty;
    public decimal TotalPatient { get; init; }
    public decimal PaidPatient { get; init; }
    public decimal RemainingPatient { get; init; }
    public string FactureStatus { get; init; } = string.Empty;
    public DateTime DateCreation { get; init; }
}

public sealed record EncaissementReceiptVm(
    int EncaissementId,
    string FactureNumber,
    string PatientName,
    string EtablissementName,
    decimal Amount,
    string PaymentMethod,
    string? Reference,
    string DateLocal);

public sealed class EncaissementListItemDto
{
    public int Id { get; init; }
    public int FactureId { get; init; }
    public string FactureNumber { get; init; } = string.Empty;
    public string PatientName { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string PaymentMethod { get; init; } = string.Empty;
    public DateTime Date { get; init; }
    public string? Reference { get; init; }
    public string Status { get; init; } = string.Empty;
    public string CollectionType { get; init; } = string.Empty;
    public string? ReceiptNumber { get; init; }
}
