using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class AdmissionMovement
{
    public int Id { get; set; }
    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }

    [Required]
    [MaxLength(200)]
    public string Label { get; set; } = string.Empty;

    public DateTime? EntryDate { get; set; }
    public DateTime? ExitDate { get; set; }

    [MaxLength(80)]
    public string? MovementType { get; set; }

    [MaxLength(120)]
    public string? StayType { get; set; }

    [MaxLength(120)]
    public string? RoomType { get; set; }

    [MaxLength(120)]
    public string? ServiceName { get; set; }

    [MaxLength(120)]
    public string? UnitName { get; set; }
}
