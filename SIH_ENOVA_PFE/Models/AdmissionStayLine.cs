using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class AdmissionStayLine
{
    public int Id { get; set; }
    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }

    public int? AdmissionMovementId { get; set; }
    public AdmissionMovement? AdmissionMovement { get; set; }

    [Required]
    [MaxLength(200)]
    public string Label { get; set; } = string.Empty;

    public int Duration { get; set; } = 1;
    public decimal Tariff { get; set; }
    public decimal Total { get; set; }
    public decimal PecPercent { get; set; }
    public decimal PecComplementPercent { get; set; }
    public decimal PartPatient { get; set; }
    public decimal PartOrganisme { get; set; }
    public decimal PartOrganismeComplementaire { get; set; }

    [MaxLength(120)]
    public string? StayType { get; set; }

    [MaxLength(120)]
    public string? RoomType { get; set; }

    [MaxLength(120)]
    public string? ServiceName { get; set; }

    [MaxLength(120)]
    public string? UnitName { get; set; }

    public bool IsInvoiced { get; set; }
}
