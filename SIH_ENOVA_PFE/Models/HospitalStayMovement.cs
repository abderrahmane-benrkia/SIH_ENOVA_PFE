using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class HospitalStayMovement
{
    public int Id { get; set; }

    public int HospitalStayId { get; set; }
    public HospitalStay? HospitalStay { get; set; }

    [Required]
    [MaxLength(60)]
    public string MovementType { get; set; } = string.Empty;

    [MaxLength(40)]
    public string? FromRoomCode { get; set; }

    [MaxLength(40)]
    public string? FromBedCode { get; set; }

    [MaxLength(40)]
    public string? ToRoomCode { get; set; }

    [MaxLength(40)]
    public string? ToBedCode { get; set; }

    public int? FromServiceHospitalId { get; set; }
    public ServiceHospital? FromServiceHospital { get; set; }

    public int? ToServiceHospitalId { get; set; }
    public ServiceHospital? ToServiceHospital { get; set; }

    public DateTime OccurredAtUtc { get; set; }

    public int PerformedByUserId { get; set; }
    public User? PerformedByUser { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }
}
