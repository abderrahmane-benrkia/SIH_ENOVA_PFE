using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class RegieVersement
{
    public int Id { get; set; }

    public int EtablissementId { get; set; }
    public Etablissement? Etablissement { get; set; }

    public DateTime PaymentDateUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public decimal AmountCash { get; set; }
    public decimal AmountCheque { get; set; }
    public decimal AmountTpe { get; set; }
    public decimal AmountVirement { get; set; }

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = RegieVersementStatuses.Cree;

    [MaxLength(80)]
    public string? ReceiptNumber { get; set; }

    [MaxLength(120)]
    public string? BankName { get; set; }

    [MaxLength(120)]
    public string? BankAccount { get; set; }

    [MaxLength(260)]
    public string? AttachmentFileName { get; set; }

    public ICollection<Encaissement> Encaissements { get; set; } = new List<Encaissement>();
}
