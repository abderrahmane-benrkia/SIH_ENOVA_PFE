using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class Consultation
{
    public int Id { get; set; }

    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }

    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    public DateTime ConsultedAtUtc { get; set; }

    [Required]
    [MaxLength(500)]
    public string Motif { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Symptoms { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Diagnostic { get; set; } = string.Empty;

    [MaxLength(40)]
    public string? DiagnosticSeverity { get; set; }

    [MaxLength(4000)]
    public string? Observation { get; set; }

    /// <summary>Codes : Domicile, Suivi, Hospitalisation, Orientation.</summary>
    [Required]
    [MaxLength(40)]
    public string DecisionCode { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? DecisionNotes { get; set; }

    public Prescription? Prescription { get; set; }
    public ICollection<RequestedExam> RequestedExams { get; set; } = new List<RequestedExam>();
    public ICollection<SpecialistOpinionRequest> SpecialistOpinionRequests { get; set; } = new List<SpecialistOpinionRequest>();
}
