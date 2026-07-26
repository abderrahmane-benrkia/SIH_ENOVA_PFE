using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Antécédent persistant rattaché au patient (hors consultation).</summary>
public class PatientMedicalHistoryEntry
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Required]
    [MaxLength(40)]
    public string Category { get; set; } = PatientMedicalHistoryCategories.Medical;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Details { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = PatientMedicalHistoryStatuses.Active;

    public DateTime RecordedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public DateTime? ResolvedAtUtc { get; set; }

    public int? RecordedByUserId { get; set; }
    public User? RecordedByUser { get; set; }

    public int? UpdatedByUserId { get; set; }

    public int? SourceAdmissionId { get; set; }
    public PatientAdmission? SourceAdmission { get; set; }

    public bool IsDeleted { get; set; }
}
