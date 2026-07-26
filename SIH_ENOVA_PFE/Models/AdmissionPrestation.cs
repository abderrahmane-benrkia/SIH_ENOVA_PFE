using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Ligne de prestation rattachée à une admission (quantité et PU éditables).</summary>
public class AdmissionPrestation
{
    public int Id { get; set; }

    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }

    public int PrestationCatalogId { get; set; }
    public PrestationCatalog? PrestationCatalog { get; set; }

    [Range(1, 9999)]
    public int Quantity { get; set; } = 1;

    public decimal UnitPrice { get; set; }
}
