using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Dossier clinique persistant : bilans, examens, documents, suivi chronique.</summary>
public class PatientClinicalRecord
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Required]
    [MaxLength(40)]
    public string RecordType { get; set; } = PatientClinicalRecordTypes.Bilan;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Content { get; set; }

    [MaxLength(4000)]
    public string? ResultText { get; set; }

    [MaxLength(40)]
    public string Status { get; set; } = "Active";

    public DateTime RecordDateUtc { get; set; }

    public int? SourceConsultationId { get; set; }
    public Consultation? SourceConsultation { get; set; }

    public int? SourceAdmissionId { get; set; }
    public PatientAdmission? SourceAdmission { get; set; }

    public int? SourceHospitalStayId { get; set; }
    public HospitalStay? SourceHospitalStay { get; set; }

    public int? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public bool IsDeleted { get; set; }
}
