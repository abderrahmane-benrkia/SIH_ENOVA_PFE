namespace SIH_ENOVA_PFE.Services.Prestations;

public sealed class PrestationCatalogOptionDto
{
    public int Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public decimal UnitPrice { get; init; }
    public string ServiceName { get; init; } = string.Empty;
}

public sealed class AdmissionPrestationLineDto
{
    public int Id { get; init; }
    public int PrestationCatalogId { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }

    public decimal LineTotal => Quantity * UnitPrice;
}
