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
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    public int RoleId { get; set; }
    public Role? Role { get; set; }

    public int? ServiceHospitalId { get; set; }
    public ServiceHospital? ServiceHospital { get; set; }

    public int? HospitalUnitId { get; set; }
    public HospitalUnit? HospitalUnit { get; set; }

    public bool IsActive { get; set; } = true;

    public Doctor? Doctor { get; set; }
}

