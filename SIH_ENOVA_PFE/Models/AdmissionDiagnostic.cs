using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class AdmissionDiagnostic
{
    public int Id { get; set; }
    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }

    [Required]
    [MaxLength(20)]
    public string Kind { get; set; } = AdmissionDiagnosticKinds.Entree;

    [Required]
    [MaxLength(300)]
    public string Label { get; set; } = string.Empty;
}
