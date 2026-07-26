using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class HospitalBiologyOrder
{
    public int Id { get; set; }

    public int HospitalStayId { get; set; }
    public HospitalStay? HospitalStay { get; set; }

    public int AuthorDoctorId { get; set; }
    public Doctor? AuthorDoctor { get; set; }

    [Required]
    [MaxLength(80)]
    public string AnalysisType { get; set; } = "Laboratoire";

    [Required]
    [MaxLength(40)]
    public string Priority { get; set; } = "Normal";

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = "Ordered";

    [MaxLength(2000)]
    public string? Notes { get; set; }

    [MaxLength(4000)]
    public string? ResultText { get; set; }

    public DateTime OrderedAtUtc { get; set; }

    public DateTime? ResultAtUtc { get; set; }
}
