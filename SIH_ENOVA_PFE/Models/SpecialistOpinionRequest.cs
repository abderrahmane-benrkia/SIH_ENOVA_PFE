using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class SpecialistOpinionRequest
{
    public int Id { get; set; }

    public int ConsultationId { get; set; }
    public Consultation? Consultation { get; set; }

    public int? RequestedServiceHospitalId { get; set; }
    public ServiceHospital? RequestedServiceHospital { get; set; }

    public int? RequestedDoctorId { get; set; }
    public Doctor? RequestedDoctor { get; set; }

    [Required]
    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = "Demandé";

    [MaxLength(2000)]
    public string? Response { get; set; }

    public DateTime RequestedAtUtc { get; set; }

    public DateTime? RespondedAtUtc { get; set; }
}
