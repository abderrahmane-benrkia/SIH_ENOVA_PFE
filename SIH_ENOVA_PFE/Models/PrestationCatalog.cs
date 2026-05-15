using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Acte / prestation tarifée du catalogue (par établissement et service).</summary>
public class PrestationCatalog
{
    public int Id { get; set; }

    public int EtablissementId { get; set; }
    public Etablissement? Etablissement { get; set; }

    public int ServiceHospitalId { get; set; }
    public ServiceHospital? ServiceHospital { get; set; }

    [Required]
    [MaxLength(32)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Label { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<AdmissionPrestation> AdmissionLines { get; set; } = new List<AdmissionPrestation>();
}
