using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class Module
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string Route { get; set; } = string.Empty;

    public ICollection<RoleModule> RoleModules { get; set; } = new List<RoleModule>();
}
