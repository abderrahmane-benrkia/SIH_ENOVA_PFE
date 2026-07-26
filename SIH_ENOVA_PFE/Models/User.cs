using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(400)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>Champ de compatibilité ; préférer FirstName/LastName.</summary>
    [MaxLength(200)]
    public string? FullName { get; set; }

    [MaxLength(20)]
    public string? Cin { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(40)]
    public string? Phone { get; set; }

    public int RoleId { get; set; }
    public Role? Role { get; set; }

    public int? ServiceHospitalId { get; set; }
    public ServiceHospital? ServiceHospital { get; set; }

    public int? HospitalUnitId { get; set; }
    public HospitalUnit? HospitalUnit { get; set; }

    public int? EtablissementId { get; set; }
    public Etablissement? Etablissement { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>À la prochaine connexion, l'utilisateur doit définir un nouveau mot de passe (hors mot de passe initial).</summary>
    public bool MustChangePassword { get; set; }

    /// <summary>Date du dernier changement de mot de passe (UTC). Null tant que le mot de passe initial n'a pas été remplacé.</summary>
    public DateTime? PasswordChangedAt { get; set; }

    public DateTime? ExpirationDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public Doctor? Doctor { get; set; }

    public ICollection<LoginHistory> LoginHistories { get; set; } = new List<LoginHistory>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    public ICollection<UserModule> UserModules { get; set; } = new List<UserModule>();

    public string DisplayName =>
        !string.IsNullOrWhiteSpace(FullName)
            ? FullName.Trim()
            : $"{FirstName} {LastName}".Trim();
}
