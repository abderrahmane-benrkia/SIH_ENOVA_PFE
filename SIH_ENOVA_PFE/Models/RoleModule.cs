namespace SIH_ENOVA_PFE.Models;

public class RoleModule
{
    public int Id { get; set; }

    public int RoleId { get; set; }
    public Role? Role { get; set; }

    public int ModuleId { get; set; }
    public Module? Module { get; set; }
}
