using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class HospitalTransfusion
{
    public int Id { get; set; }

    public int HospitalStayId { get; set; }
    public HospitalStay? HospitalStay { get; set; }

    public int AuthorDoctorId { get; set; }
    public Doctor? AuthorDoctor { get; set; }

    [Required]
    [MaxLength(80)]
    public string ProductType { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? PatientBloodGroup { get; set; }

    public DateTime PerformedAtUtc { get; set; }

    [MaxLength(2000)]
    public string? Incidents { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }
}
