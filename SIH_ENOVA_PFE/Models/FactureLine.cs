using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Snapshot immuable des prestations au moment de la facturation.</summary>
public class FactureLine
{
    public int Id { get; set; }

    public int FactureId { get; set; }
    public Facture? Facture { get; set; }

    public int LineOrder { get; set; }

    [Required]
    [MaxLength(32)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Label { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }
}
