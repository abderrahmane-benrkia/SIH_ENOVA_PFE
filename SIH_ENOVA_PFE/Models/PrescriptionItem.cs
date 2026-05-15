using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class PrescriptionItem
{
    public int Id { get; set; }

    public int PrescriptionId { get; set; }
    public Prescription? Prescription { get; set; }

    [Required]
    [MaxLength(200)]
    public string MedicineName { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Dosage { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? Frequency { get; set; }

    [Required]
    [MaxLength(120)]
    public string Duration { get; set; } = string.Empty;
}
