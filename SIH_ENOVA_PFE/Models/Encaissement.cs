using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class Encaissement
{
    public int Id { get; set; }

    public int? FactureId { get; set; }
    public Facture? Facture { get; set; }

    [Required]
    [MaxLength(40)]
    public string CollectionType { get; set; } = EncaissementCollectionTypes.Reglement;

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
    public string Status { get; set; } = EncaissementStatuses.EnAttente;

    [MaxLength(120)]
    public string? Reference { get; set; }

    [MaxLength(80)]
    public string? ReceiptNumber { get; set; }

    [MaxLength(120)]
    public string? CashRegister { get; set; }

    [MaxLength(40)]
    public string? Rubrique { get; set; }

    [MaxLength(80)]
    public string? BankName { get; set; }

    [MaxLength(500)]
    public string? Observation { get; set; }

    public int? TransferId { get; set; }
    public EncaissementTransfer? Transfer { get; set; }

    public int? VersementId { get; set; }
    public RegieVersement? Versement { get; set; }

    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }
}
