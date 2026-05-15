using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Services.Admissions;

public sealed class AdmissionFormModel
{
    [Required(ErrorMessage = "Le service d’admission est obligatoire.")]
    [Range(1, int.MaxValue, ErrorMessage = "Le service d’admission est obligatoire.")]
    public int ServiceHospitalId { get; set; }

    [Required(ErrorMessage = "L’unité d’admission est obligatoire.")]
    [Range(1, int.MaxValue, ErrorMessage = "L’unité d’admission est obligatoire.")]
    public int HospitalUnitId { get; set; }

    [Required(ErrorMessage = "Le motif est obligatoire.")]
    [MaxLength(200)]
    public string MotifAdmission { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le type d’admission est obligatoire.")]
    [MaxLength(120)]
    public string TypeAdmission { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date d’admission est obligatoire.")]
    public DateOnly? RealAdmissionDate { get; set; }

    public int? TreatingDoctorId { get; set; }

    public int? PrescriberDoctorId { get; set; }

    [Required(ErrorMessage = "La catégorie débiteur est obligatoire.")]
    [MaxLength(80)]
    public string DebtorCategory { get; set; } = AdmissionDebtorCategories.Mutuelles;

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

    /// <summary>Utilisé en édition et validation côté service ; à la création, ignoré (toujours <see cref="AdmissionWorkflowStatuses.Ouverte"/>).</summary>
    [Required(ErrorMessage = "Le statut est obligatoire.")]
    [MaxLength(40)]
    public string AdmissionStatus { get; set; } = AdmissionWorkflowStatuses.Ouverte;
}
