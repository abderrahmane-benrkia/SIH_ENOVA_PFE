using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class Role
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<RoleModule> RoleModules { get; set; } = new List<RoleModule>();
}

