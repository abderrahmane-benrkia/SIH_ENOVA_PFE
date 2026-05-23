using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class EncaissementTransfer
{
    public int Id { get; set; }

    public int EtablissementId { get; set; }
    public Etablissement? Etablissement { get; set; }

    public DateTime TransferDateUtc { get; set; }

    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public int? ReceivedByUserId { get; set; }
    public User? ReceivedByUser { get; set; }

    public DateTime? ReceivedAtUtc { get; set; }

    [Required]
    [MaxLength(120)]
    public string CashRegisterFrom { get; set; } = RegieCashRegisters.CentraleMereEnfant;

    [Required]
    [MaxLength(120)]
    public string CashRegisterTo { get; set; } = RegieCashRegisters.CentraleSpecialites;

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = EncaissementTransferStatuses.Envoye;

    public decimal AmountCash { get; set; }
    public decimal AmountCheque { get; set; }
    public decimal AmountTpe { get; set; }
    public decimal AmountVirement { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public ICollection<Encaissement> Encaissements { get; set; } = new List<Encaissement>();
}
