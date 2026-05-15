using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class Encaissement
{
    public int Id { get; set; }

    public int FactureId { get; set; }
    public Facture? Facture { get; set; }

    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public decimal Amount { get; set; }

    [Required]
    [MaxLength(40)]
    public string PaymentMethod { get; set; } = PaymentMethods.Especes;

    public DateTime Date { get; set; }

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = EncaissementStatuses.Valide;

    [MaxLength(120)]
    public string? Reference { get; set; }

    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }
}
