using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class RequestedExam
{
    public int Id { get; set; }

    public int ConsultationId { get; set; }
    public Consultation? Consultation { get; set; }

    /// <summary>Radiologie, Laboratoire, Autre.</summary>
    [Required]
    [MaxLength(40)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = "Demandé";

    [MaxLength(2000)]
    public string? Result { get; set; }

    public DateTime? ResultUpdatedAtUtc { get; set; }
}
