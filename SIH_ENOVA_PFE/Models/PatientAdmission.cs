using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Admission hospitalière rattachée à un patient et à un périmètre établissement.</summary>
public class PatientAdmission
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    /// <summary>Établissement de saisie / périmètre fonctionnel (sélection nationale ou compte local).</summary>
    public int EtablissementId { get; set; }
    public Etablissement? Etablissement { get; set; }

    [Required]
    [MaxLength(32)]
    public string AdmissionNumber { get; set; } = string.Empty;

    public int ServiceHospitalId { get; set; }
    public ServiceHospital? ServiceHospital { get; set; }

    public int HospitalUnitId { get; set; }
    public HospitalUnit? HospitalUnit { get; set; }

    [Required]
    [MaxLength(200)]
    public string MotifAdmission { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string TypeAdmission { get; set; } = string.Empty;

    public DateOnly RealAdmissionDate { get; set; }

    public int? TreatingDoctorId { get; set; }
    public Doctor? TreatingDoctor { get; set; }

    public int? PrescriberDoctorId { get; set; }
    public Doctor? PrescriberDoctor { get; set; }

    /// <summary>Catégorie débiteur (ex. Mutuelles, PayantDirect).</summary>
    [Required]
    [MaxLength(80)]
    public string DebtorType { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? Convention { get; set; }

    [MaxLength(200)]
    public string? Organisme { get; set; }

    [MaxLength(80)]
    public string? NumeroImmatriculation { get; set; }

    [MaxLength(200)]
    public string? AssureNom { get; set; }

    [MaxLength(2000)]
    public string? Commentaire { get; set; }

    public decimal TotalPatient { get; set; }

    public decimal TotalOrganisme { get; set; }

    /// <summary>Montant global des prestations (hors ventilation patient / organisme).</summary>
    public decimal TotalGlobal { get; set; }

    [Required]
    [MaxLength(40)]
    public string PaymentStatus { get; set; } = "Non facturé";

    [Required]
    [MaxLength(40)]
    public string AdmissionStatus { get; set; } = "Ouverte";

    [Required]
    [MaxLength(40)]
    public string ConsultationStatus { get; set; } = "En attente";

    public DateTime CreatedAt { get; set; }

    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();

    public ICollection<AdmissionPrestation> AdmissionPrestations { get; set; } = new List<AdmissionPrestation>();

    public ICollection<Facture> Factures { get; set; } = new List<Facture>();

    public ICollection<HospitalStay> HospitalStays { get; set; } = new List<HospitalStay>();
}
