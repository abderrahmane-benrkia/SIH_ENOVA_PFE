using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class AdmissionRefund
{
    public int Id { get; set; }
    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }

    [Required]
    [MaxLength(80)]
    public string TypeRefund { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = RegieRefundStatuses.EnAttente;

    [MaxLength(40)]
    public string RefundNumber { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? CashRegister { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }
    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
}
