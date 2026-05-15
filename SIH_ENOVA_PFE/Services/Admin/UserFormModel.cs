using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Services.Admin;

public sealed class UserFormModel : IValidatableObject
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Le prénom est requis.")]
    [MaxLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est requis.")]
    [MaxLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom d’utilisateur est requis.")]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "E-mail invalide.")]
    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(40)]
    public string? Phone { get; set; }

    [MaxLength(20)]
    public string? Cin { get; set; }

    public string Password { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un rôle.")]
    public int RoleId { get; set; }

    public int? ServiceHospitalId { get; set; }

    public int? HospitalUnitId { get; set; }

    public bool IsActive { get; set; } = true;

    public bool RequirePassword { get; set; }

    /// <summary>Modules autorisés (table Modules en base).</summary>
    public List<int> ModuleIds { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ModuleIds is null || ModuleIds.Count == 0)
        {
            yield return new ValidationResult("Veuillez sélectionner au moins un module autorisé.", new[] { nameof(ModuleIds) });
        }

        if (RequirePassword)
        {
            if (string.IsNullOrWhiteSpace(Password))
            {
                yield return new ValidationResult("Le mot de passe est requis.", new[] { nameof(Password) });
            }
            if (string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                yield return new ValidationResult("Veuillez confirmer le mot de passe.", new[] { nameof(ConfirmPassword) });
            }
            if (!string.IsNullOrWhiteSpace(Password) &&
                !string.IsNullOrWhiteSpace(ConfirmPassword) &&
                !string.Equals(Password, ConfirmPassword, StringComparison.Ordinal))
            {
                yield return new ValidationResult("Les mots de passe ne correspondent pas.", new[] { nameof(Password), nameof(ConfirmPassword) });
            }
        }
    }
}

