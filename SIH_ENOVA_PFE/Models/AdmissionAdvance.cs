using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class AdmissionAdvance
{
    public int Id { get; set; }
    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public int EtablissementId { get; set; }

    [Required]
    [MaxLength(32)]
    public string AdvanceNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string TypeAdvance { get; set; } = PaymentMethods.Especes;

    public decimal Amount { get; set; }

    [MaxLength(120)]
    public string? Bank { get; set; }

    [MaxLength(60)]
    public string? BankNumber { get; set; }

    [MaxLength(60)]
    public string? ChequeNumber { get; set; }

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = AdmissionAdvanceStatuses.Nouveau;

    public int? FactureId { get; set; }
    public Facture? Facture { get; set; }

    public int? EncaissementId { get; set; }
    public Encaissement? Encaissement { get; set; }

    public DateTime CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
}
