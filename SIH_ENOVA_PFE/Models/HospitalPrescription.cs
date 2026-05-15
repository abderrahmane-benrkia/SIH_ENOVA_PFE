using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Prescription hospitalière (distincte de la consultation ambulatoire).</summary>
public class HospitalPrescription
{
    public int Id { get; set; }

    public int HospitalStayId { get; set; }
    public HospitalStay? HospitalStay { get; set; }

    public int AuthorDoctorId { get; set; }
    public Doctor? AuthorDoctor { get; set; }

    [Required]
    [MaxLength(40)]
    public string Section { get; set; } = "Medication";

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = "Active";

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? ValidatedAtUtc { get; set; }

    public ICollection<HospitalPrescriptionLine> Lines { get; set; } = new List<HospitalPrescriptionLine>();
}
