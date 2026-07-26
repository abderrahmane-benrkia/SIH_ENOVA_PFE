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

    public decimal MontantPecDemande { get; set; }
    public decimal MontantPecAccorde { get; set; }
    public decimal TauxPecComplementaire { get; set; }
    public DateOnly? DatePriseEnCharge { get; set; }

    [MaxLength(80)]
    public string? ReferencePecExterne { get; set; }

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

    /// <summary>Horodatage de clôture administratives (UTC).</summary>
    public DateTime? ClosedAtUtc { get; set; }

    /// <summary>Forfait hospitalisation appliqué : la facturation ne retient que le séjour (les actes/soins saisis sont ignorés).</summary>
    public bool ForfaitApplied { get; set; }

    public DateTime? ForfaitAppliedAt { get; set; }

    [Required]
    [MaxLength(40)]
    public string ConsultationStatus { get; set; } = "En attente";

    /// <summary>Horodatage du clic « Prendre en charge » — fige le temps d'attente affiché.</summary>
    public DateTime? ConsultationStartedAtUtc { get; set; }

    public DateTime CreatedAt { get; set; }

    /// <summary>Utilisateur ayant enregistré l’admission (opérateur de saisie).</summary>
    public int? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();

    public ICollection<AdmissionPrestation> AdmissionPrestations { get; set; } = new List<AdmissionPrestation>();

    public ICollection<Facture> Factures { get; set; } = new List<Facture>();

    public ICollection<HospitalStay> HospitalStays { get; set; } = new List<HospitalStay>();

    public ICollection<AdmissionMovement> AdmissionMovements { get; set; } = new List<AdmissionMovement>();
    public ICollection<AdmissionStayLine> AdmissionStayLines { get; set; } = new List<AdmissionStayLine>();
    public ICollection<AdmissionPharmacyLine> AdmissionPharmacyLines { get; set; } = new List<AdmissionPharmacyLine>();
    public ICollection<AdmissionAdvance> AdmissionAdvances { get; set; } = new List<AdmissionAdvance>();
    public ICollection<AdmissionCompanion> AdmissionCompanions { get; set; } = new List<AdmissionCompanion>();
    public ICollection<AdmissionDiagnostic> AdmissionDiagnostics { get; set; } = new List<AdmissionDiagnostic>();
    public ICollection<AdmissionDocument> AdmissionDocuments { get; set; } = new List<AdmissionDocument>();
    public ICollection<AdmissionRefund> AdmissionRefunds { get; set; } = new List<AdmissionRefund>();
}
