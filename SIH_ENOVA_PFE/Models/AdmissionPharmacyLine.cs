using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class AdmissionPharmacyLine
{
    public int Id { get; set; }
    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }

    [MaxLength(40)]
    public string? Code { get; set; }

    [Required]
    [MaxLength(200)]
    public string Label { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? Family { get; set; }

    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }
    public decimal PecPercent { get; set; }
    public decimal PartPatient { get; set; }
    public decimal PartOrganisme { get; set; }
    public DateTime? DispenseDate { get; set; }
    public bool IsInvoiced { get; set; }
}
