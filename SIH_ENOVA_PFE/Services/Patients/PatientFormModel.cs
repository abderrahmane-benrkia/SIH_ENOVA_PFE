using System.ComponentModel.DataAnnotations;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admissions;

namespace SIH_ENOVA_PFE.Services.Patients;

public sealed class PatientFormModel : IValidatableObject
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [MaxLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [MaxLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string IdentityType { get; set; } = PatientIdentityTypes.CinMarocaine;

    [MaxLength(20)]
    public string? Cin { get; set; }

    [MaxLength(40)]
    public string? IdentityReference { get; set; }

    [Required(ErrorMessage = "Le sexe est obligatoire.")]
    [MaxLength(20)]
    public string Gender { get; set; } = "M";

    [Required(ErrorMessage = "La date de naissance est obligatoire.")]
    public DateOnly? BirthDate { get; set; }

    [MaxLength(80)]
    public string? Nationality { get; set; }

    [MaxLength(250)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? Region { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Format e-mail invalide.")]
    [MaxLength(200)]
    public string? Email { get; set; }

    [Required(ErrorMessage = "La catégorie débiteur est obligatoire.")]
    [MaxLength(80)]
    public string DefaultDebtorType { get; set; } = AdmissionDebtorCategories.Mutuelles;

    [MaxLength(120)]
    public string? DefaultConvention { get; set; }

    [MaxLength(200)]
    public string? DefaultOrganisme { get; set; }

    [MaxLength(80)]
    public string? DefaultNumeroImmatriculation { get; set; }

    [MaxLength(200)]
    public string? DefaultAssureNom { get; set; }

    [MaxLength(1000)]
    public string? Commentaire { get; set; }

    [MaxLength(500)]
    public string? Allergies { get; set; }

    [MaxLength(1000)]
    public string? ChronicDiseases { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }

    /// <summary>Chemin relatif photo existante (affichage / édition).</summary>
    public string? PhotoPath { get; set; }

    public static PatientFormModel FromPatient(Models.Patient p)
    {
        var category = !string.IsNullOrWhiteSpace(p.DefaultDebtorType)
            ? p.DefaultDebtorType.Trim()
            : AdmissionDebtorCategories.MapPatientDebtorHint(p.DebtorType);

        var m = new PatientFormModel
        {
            Id = p.Id,
            LastName = p.LastName,
            FirstName = p.FirstName,
            IdentityType = p.IdentityType,
            Cin = p.Cin,
            IdentityReference = p.IdentityReference,
            Gender = p.Gender,
            BirthDate = p.BirthDate,
            Nationality = p.Nationality,
            Address = p.Address,
            City = p.City,
            Region = p.Region,
            Phone = p.Phone,
            Email = p.Email,
            DefaultDebtorType = category,
            DefaultConvention = p.DefaultConvention ?? p.Insurance,
            DefaultOrganisme = p.DefaultOrganisme ?? p.Organisme,
            DefaultNumeroImmatriculation = p.DefaultNumeroImmatriculation,
            DefaultAssureNom = p.DefaultAssureNom,
            Commentaire = p.Commentaire,
            Allergies = p.Allergies,
            ChronicDiseases = p.ChronicDiseases,
            Notes = p.Notes,
            PhotoPath = p.PhotoPath,
        };

        AdmissionDebtorRules.ApplyCategoryDefaults(m);

        if (category == AdmissionDebtorCategories.Mutuelles)
        {
            if (!string.IsNullOrWhiteSpace(p.DefaultNumeroImmatriculation))
            {
                m.DefaultNumeroImmatriculation = p.DefaultNumeroImmatriculation;
            }

            if (!string.IsNullOrWhiteSpace(p.DefaultAssureNom))
            {
                m.DefaultAssureNom = p.DefaultAssureNom;
            }

            if (!string.IsNullOrWhiteSpace(p.DefaultOrganisme)
                && AdmissionDebtorRules.MutuelleOrganismes.Contains(p.DefaultOrganisme))
            {
                m.DefaultOrganisme = p.DefaultOrganisme;
            }
        }
        else if (!string.IsNullOrWhiteSpace(p.DefaultOrganisme)
                 && AdmissionDebtorRules.OrganismeOptions(category).Contains(p.DefaultOrganisme))
        {
            m.DefaultOrganisme = p.DefaultOrganisme;
        }

        return m;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var err = PatientIdentityRules.ValidateForm(this);
        if (err is not null)
        {
            var member = PatientIdentityTypes.Normalize(IdentityType) switch
            {
                PatientIdentityTypes.CinMarocaine => nameof(Cin),
                PatientIdentityTypes.Passport or PatientIdentityTypes.TutorCin => nameof(IdentityReference),
                _ => nameof(IdentityType),
            };
            yield return new ValidationResult(err, [member]);
        }
    }
}
