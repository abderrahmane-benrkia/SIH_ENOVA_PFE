using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class Facture
{
    public int Id { get; set; }

    [Required]
    [MaxLength(40)]
    public string FactureNumber { get; set; } = string.Empty;

    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public int EtablissementId { get; set; }
    public Etablissement? Etablissement { get; set; }

    public DateTime DateCreation { get; set; }

    public decimal TotalGlobal { get; set; }

    public decimal TotalPatient { get; set; }

    public decimal TotalOrganisme { get; set; }

    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = FactureStatuses.Brouillon;

    public int GeneratedByUserId { get; set; }
    public User? GeneratedByUser { get; set; }

    public bool IsPrinted { get; set; }

    public ICollection<FactureLine> Lines { get; set; } = new List<FactureLine>();

    public ICollection<Encaissement> Encaissements { get; set; } = new List<Encaissement>();
}
