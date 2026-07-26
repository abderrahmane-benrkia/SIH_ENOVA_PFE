using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class AdmissionDocument
{
    public int Id { get; set; }
    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(260)]
    public string? FileName { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }
}
