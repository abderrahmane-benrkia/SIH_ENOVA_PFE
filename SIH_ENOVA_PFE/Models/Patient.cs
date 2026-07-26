using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class Patient
{
    public int Id { get; set; }

    /// <summary>Identifiant patient permanent (unique par établissement propriétaire du dossier).</summary>
    [MaxLength(40)]
    public string? Ipp { get; set; }

    [Required]
    [MaxLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>CIN marocaine — renseignée si <see cref="IdentityType"/> = CinMarocaine.</summary>
    [MaxLength(20)]
    public string? Cin { get; set; }

    /// <summary>Type d'identité : CIN, passeport, tuteur, urgence provisoire.</summary>
    [Required]
    [MaxLength(30)]
    public string IdentityType { get; set; } = PatientIdentityTypes.CinMarocaine;

    /// <summary>N° passeport, CIN tuteur, ou autre référence selon le type.</summary>
    [MaxLength(40)]
    public string? IdentityReference { get; set; }

    public DateOnly BirthDate { get; set; }

    [Required]
    [MaxLength(20)]
    public string Gender { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? Nationality { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [MaxLength(250)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? Region { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(120)]
    public string? Insurance { get; set; }

    [MaxLength(120)]
    public string? Organisme { get; set; }

    [MaxLength(80)]
    public string? DebtorType { get; set; }

    /// <summary>Catégorie débiteur par défaut (clé métier, ex. Mutuelles, PayantDirect).</summary>
    [MaxLength(80)]
    public string? DefaultDebtorType { get; set; }

    [MaxLength(120)]
    public string? DefaultConvention { get; set; }

    [MaxLength(200)]
    public string? DefaultOrganisme { get; set; }

    [MaxLength(80)]
    public string? DefaultNumeroImmatriculation { get; set; }

    [MaxLength(200)]
    public string? DefaultAssureNom { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }

    [MaxLength(1000)]
    public string? Commentaire { get; set; }

    [MaxLength(500)]
    public string? Allergies { get; set; }

    [MaxLength(20)]
    public string? BloodGroup { get; set; }

    public decimal? WeightKg { get; set; }

    public decimal? HeightCm { get; set; }

    [MaxLength(1000)]
    public string? ChronicDiseases { get; set; }

    [MaxLength(1000)]
    public string? SurgicalHistory { get; set; }

    [MaxLength(1000)]
    public string? CurrentTreatments { get; set; }

    [MaxLength(500)]
    public string? PhotoPath { get; set; }

    public int EtablissementId { get; set; }
    public Etablissement? Etablissement { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<PatientEstablishmentShare> EstablishmentShares { get; set; } = new List<PatientEstablishmentShare>();

    public ICollection<PatientAdmission> Admissions { get; set; } = new List<PatientAdmission>();

    public ICollection<PatientMedicalHistoryEntry> MedicalHistoryEntries { get; set; } = new List<PatientMedicalHistoryEntry>();

    public ICollection<PatientClinicalRecord> ClinicalRecords { get; set; } = new List<PatientClinicalRecord>();
}
