namespace SIH_ENOVA_PFE.Models;

public sealed class UserModule
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int ModuleId { get; set; }
    public Module? Module { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime AssignedAt { get; set; }

    public int? AssignedByUserId { get; set; }
}