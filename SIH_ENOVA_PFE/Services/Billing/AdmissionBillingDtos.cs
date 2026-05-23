namespace SIH_ENOVA_PFE.Services.Billing;

public sealed class AdmissionBillingTotalsDto
{
    public decimal TotalPatient { get; init; }
    public decimal TotalOrganisme { get; init; }
    public decimal TotalOrganismeComplementaire { get; init; }
    public decimal TotalPharmacie { get; init; }
    public decimal TotalSejour { get; init; }
    public decimal TotalActes { get; init; }
    public decimal TotalFacture { get; init; }
    public bool ForfaitApplied { get; init; }
}

public sealed class AdmissionMovementDto
{
    public int Id { get; init; }
    public string Label { get; init; } = string.Empty;
    public DateTime? EntryDate { get; init; }
    public DateTime? ExitDate { get; init; }
    public string? MovementType { get; init; }
    public string? StayType { get; init; }
    public string? RoomType { get; init; }
    public string? ServiceName { get; init; }
    public string? UnitName { get; init; }
}

public sealed class AdmissionStayLineDto
{
    public int Id { get; init; }
    public string Label { get; init; } = string.Empty;
    public int Duration { get; init; }
    public decimal Tariff { get; init; }
    public decimal Total { get; init; }
    public decimal PecPercent { get; init; }
    public decimal PartPatient { get; init; }
    public string? StayType { get; init; }
    public string? RoomType { get; init; }
    public string? ServiceName { get; init; }
    public string? UnitName { get; init; }
}

public sealed class AdmissionPharmacyLineDto
{
    public int Id { get; init; }
    public string? Code { get; init; }
    public string Label { get; init; } = string.Empty;
    public string? Family { get; init; }
    public string? Dci { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal Total { get; init; }
    public decimal PartPatient { get; init; }
    public DateTime? DispenseDate { get; init; }
}

public sealed class AdmissionAdvanceDto
{
    public int Id { get; init; }
    public string AdvanceNumber { get; init; } = string.Empty;
    public string TypeAdvance { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public string? OperatorName { get; init; }
    public int? FactureId { get; init; }
}

public sealed class AdmissionCompanionDto
{
    public int Id { get; init; }
    public string Relationship { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string? IdNumber { get; init; }
    public string? Phone1 { get; init; }
    public string? Address { get; init; }
    public string? Comment { get; init; }
}

public sealed class AdmissionDiagnosticDto
{
    public int Id { get; init; }
    public string Kind { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
}

public sealed class AdmissionDocumentDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? FileName { get; init; }
    public string? Comment { get; init; }
    public DateTime CreatedAt { get; init; }
}

public sealed class AdmissionRefundDto
{
    public int Id { get; init; }
    public string TypeRefund { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string? Description { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}

public sealed class AdmissionEncaissementRowDto
{
    public int Id { get; init; }
    public int? FactureId { get; init; }
    public string? FactureNumber { get; init; }
    public string CollectionType { get; init; } = string.Empty;
    public string PaymentMethod { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime? Date { get; init; }
    public string? ReceiptNumber { get; init; }
    public string? OperatorName { get; init; }
}

public sealed class AdmissionPecDto
{
    public string? Organisme { get; init; }
    public string? NumeroImmatriculation { get; init; }
    public string? AssureNom { get; init; }
    public decimal MontantDemande { get; init; }
    public decimal MontantAccorde { get; init; }
    public decimal TauxPec { get; init; }
    public DateOnly? DatePriseEnCharge { get; init; }
    public string? ReferenceExterne { get; init; }
}
