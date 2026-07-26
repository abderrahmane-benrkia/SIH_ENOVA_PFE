namespace SIH_ENOVA_PFE.Services.Billing;

public sealed class RegieEncaissementSearchFilter
{
    public DateTime? EncaissementFromUtc { get; set; }
    public DateTime? EncaissementToUtc { get; set; }
    public DateTime? AdmissionFromUtc { get; set; }
    public DateTime? AdmissionToUtc { get; set; }
    public string? Organisme { get; set; }
    public string? AdmissionType { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Status { get; set; } = Models.EncaissementStatuses.EnAttente;
    public string? CollectionType { get; set; }
    public string? OperatorName { get; set; }
    public string? CashRegister { get; set; }
    public string? AdmissionNumber { get; set; }
    public string? PatientIpp { get; set; }
    public string? FactureNumber { get; set; }
    public string? PatientLastName { get; set; }
    public string? PatientFirstName { get; set; }
    public string? ReceiptFrom { get; set; }
    public string? ReceiptTo { get; set; }
    public bool? Sent { get; set; }
}

public sealed class RegieEncaissementRowDto
{
    public int? EncaissementId { get; init; }
    public int FactureId { get; init; }
    public int AdmissionId { get; init; }
    public int PatientId { get; init; }
    public bool AwaitingFacture { get; init; }
    public DateTime? EncaissementDateUtc { get; init; }
    public DateTime AdmissionDateUtc { get; init; }
    public string OperatorName { get; init; } = string.Empty;
    public string? Organisme { get; init; }
    public string AdmissionNumber { get; init; } = string.Empty;
    public string AdmissionType { get; init; } = string.Empty;
    public string FactureNumber { get; init; } = string.Empty;
    public string PatientLastName { get; init; } = string.Empty;
    public string PatientFirstName { get; init; } = string.Empty;
    public string PatientName => $"{PatientFirstName} {PatientLastName}".Trim();
    public string PaymentMethod { get; init; } = string.Empty;
    public string? BankName { get; init; }
    public string? Reference { get; init; }
    public string CollectionType { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string? ReceiptNumber { get; init; }
    public string Status { get; init; } = string.Empty;
    public string? CashRegister { get; init; }
    public bool IsPendingCreation { get; init; }
}

public sealed class RegieEncaissementSaveCommand
{
    public int? EncaissementId { get; set; }
    public int FactureId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = Models.PaymentMethods.Especes;
    public string? Reference { get; set; }
    public string? BankName { get; set; }
    public string? Rubrique { get; set; }
    public string? CashRegister { get; set; }
    public string? Observation { get; set; }
    public bool ConfirmPayment { get; set; }
}

public sealed class RegieTransferSearchFilter
{
    public DateTime? EncaissementFromUtc { get; set; }
    public DateTime? EncaissementToUtc { get; set; }
    public DateTime? AdmissionFromUtc { get; set; }
    public DateTime? AdmissionToUtc { get; set; }
    public string? Organisme { get; set; }
    public string? AdmissionNumber { get; set; }
    public string? CollectionType { get; set; }
    public string? PaymentMethod { get; set; }
    public bool? Sent { get; set; }
    public string? PatientIpp { get; set; }
    public string? PatientLastName { get; set; }
    public string? PatientFirstName { get; set; }
    public string CashRegister { get; set; } = Models.RegieCashRegisters.CentraleMereEnfant;
    public string? OperatorName { get; set; }
    public string? ReceiptFrom { get; set; }
    public string? ReceiptTo { get; set; }
}

public sealed class RegieTransferReceptionSearchFilter
{
    public DateTime? TransferFromUtc { get; set; }
    public DateTime? TransferToUtc { get; set; }
    public string? TransferNumber { get; set; }
    public string? OperatorName { get; set; }
}

public sealed class RegieTransferRowDto
{
    public int Id { get; init; }
    public DateTime TransferDateUtc { get; init; }
    public string OperatorName { get; init; } = string.Empty;
    public string? ReceptionOperatorName { get; init; }
    public string CashRegisterFrom { get; init; } = string.Empty;
    public string CashRegisterTo { get; init; } = string.Empty;
    public decimal AmountCash { get; init; }
    public decimal AmountCheque { get; init; }
    public decimal AmountTpe { get; init; }
    public decimal AmountVirement { get; init; }
    public string Status { get; init; } = string.Empty;
    public int EncaissementCount { get; init; }
}

public sealed class RegieRefundSearchFilter
{
    public DateTime? AdmissionFromUtc { get; set; }
    public DateTime? AdmissionToUtc { get; set; }
    public string? Organisme { get; set; }
    public string? AdmissionType { get; set; }
    public string? PatientLastName { get; set; }
    public string? PatientFirstName { get; set; }
    public string? Status { get; set; }
    public string? RefundNumber { get; set; }
    public string? AdmissionNumber { get; set; }
    public string? PatientIpp { get; set; }
    public string? TypeRefund { get; set; }
}

public sealed class RegieRefundRowDto
{
    public int Id { get; init; }
    public DateTime CreatedAt { get; init; }
    public string OperatorName { get; init; } = string.Empty;
    public string? Organisme { get; init; }
    public string AdmissionNumber { get; init; } = string.Empty;
    public string AdmissionType { get; init; } = string.Empty;
    public string PatientName { get; init; } = string.Empty;
    public int PatientId { get; init; }
    public int AdmissionId { get; init; }
    public decimal Amount { get; init; }
    public string? Description { get; init; }
    public string RefundNumber { get; init; } = string.Empty;
    public string TypeRefund { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
}

public sealed class RegieRefundProcessCommand
{
    public int RefundId { get; set; }
    public string TypeRefund { get; set; } = Models.PaymentMethods.Especes;
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string? CashRegister { get; set; }
}

public sealed class RegieVersementSearchFilter
{
    public DateTime? PaymentFromUtc { get; set; }
    public DateTime? PaymentToUtc { get; set; }
    public string? OperatorName { get; set; }
}

public sealed class RegieVersementRowDto
{
    public int Id { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public string OperatorName { get; init; } = string.Empty;
    public decimal AmountCash { get; init; }
    public decimal AmountCheque { get; init; }
    public decimal AmountTpe { get; init; }
    public decimal AmountVirement { get; init; }
    public decimal Total => AmountCash + AmountCheque + AmountTpe + AmountVirement;
    public string Status { get; init; } = string.Empty;
}

public sealed class RegieVersementCreateCommand
{
    public IReadOnlyList<int> EncaissementIds { get; set; } = Array.Empty<int>();
    public DateTime PaymentDateUtc { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? BankName { get; set; }
    public string? BankAccount { get; set; }
    public string? AttachmentFileName { get; set; }
}

public sealed record RegiePayResult(
    int FactureId,
    int? EncaissementId,
    decimal Amount,
    string PaymentMethod,
    string? Reference,
    string? BankName,
    string? Rubrique,
    string? CashRegister,
    string? Observation,
    bool ConfirmPayment);
