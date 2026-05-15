using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Compte rendu d'hospitalisation (CRH).</summary>
public class HospitalDischargeSummary
{
    public int Id { get; set; }

    public int HospitalStayId { get; set; }
    public HospitalStay? HospitalStay { get; set; }

    public int AuthorDoctorId { get; set; }
    public Doctor? AuthorDoctor { get; set; }

    [MaxLength(4000)]
    public string? ClinicalSummary { get; set; }

    [MaxLength(2000)]
    public string? Diagnosis { get; set; }

    [MaxLength(4000)]
    public string? Interventions { get; set; }

    [MaxLength(4000)]
    public string? DischargePrescription { get; set; }

    [MaxLength(2000)]
    public string? Recommendations { get; set; }

    [MaxLength(500)]
    public string? Orientation { get; set; }

    [MaxLength(500)]
    public string? FollowUpAppointment { get; set; }

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = "Draft";

    public DateTime? ValidatedAtUtc { get; set; }

    public int? ValidatedByDoctorId { get; set; }
    public Doctor? ValidatedByDoctor { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
