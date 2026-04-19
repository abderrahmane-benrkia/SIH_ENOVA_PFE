using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Établissement de santé (hôpital, CHU, etc.) — périmètre multi-tenant.</summary>
public class Etablissement
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? City { get; set; }

    [MaxLength(80)]
    public string? Type { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(40)]
    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>Suppression logique ; les enregistrements supprimés ne sont plus listés.</summary>
    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Patient> Patients { get; set; } = new List<Patient>();
}
