using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Services.Admin;

public sealed class LocalAdminFormModel : IValidatableObject
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [MaxLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [MaxLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "L’identifiant est obligatoire.")]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(40)]
    public string? Phone { get; set; }

    public string? Password { get; set; }

    public string? ConfirmPassword { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L’établissement est obligatoire.")]
    public int EtablissementId { get; set; }

    public bool IsActive { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Id is null)
        {
            if (string.IsNullOrWhiteSpace(Password))
            {
                yield return new ValidationResult("Le mot de passe est obligatoire.", new[] { nameof(Password) });
            }
            else if (!PasswordRules.IsStrong(Password))
            {
                yield return new ValidationResult(PasswordRules.RequirementsHint, new[] { nameof(Password) });
            }
        }
        else if (!string.IsNullOrEmpty(Password))
        {
            if (!PasswordRules.IsStrong(Password!))
            {
                yield return new ValidationResult(PasswordRules.RequirementsHint, new[] { nameof(Password) });
            }
        }

        if (!string.IsNullOrEmpty(Password) || !string.IsNullOrEmpty(ConfirmPassword))
        {
            if (Password != ConfirmPassword)
            {
                yield return new ValidationResult("Les mots de passe ne correspondent pas.", new[] { nameof(ConfirmPassword) });
            }
        }
    }
}
