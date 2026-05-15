using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class HospitalPrescriptionLine
{
    public int Id { get; set; }

    public int HospitalPrescriptionId { get; set; }
    public HospitalPrescription? HospitalPrescription { get; set; }

    [Required]
    [MaxLength(200)]
    public string DrugName { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? Dosage { get; set; }

    [MaxLength(80)]
    public string? Route { get; set; }

    [MaxLength(120)]
    public string? Frequency { get; set; }

    [MaxLength(120)]
    public string? Duration { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }
}
