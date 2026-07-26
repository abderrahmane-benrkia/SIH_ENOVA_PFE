using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class HospitalObservation
{
    public int Id { get; set; }

    public int HospitalStayId { get; set; }
    public HospitalStay? HospitalStay { get; set; }

    public int AuthorUserId { get; set; }
    public User? AuthorUser { get; set; }

    /// <summary>Medical, Nursing, Administrative.</summary>
    [Required]
    [MaxLength(40)]
    public string Category { get; set; } = "Nursing";

    [Required]
    [MaxLength(4000)]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}
