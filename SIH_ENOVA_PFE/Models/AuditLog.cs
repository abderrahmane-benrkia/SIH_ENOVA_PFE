using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class AuditLog
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    [Required]
    [MaxLength(500)]
    public string Action { get; set; } = string.Empty;

    public DateTime ActionDate { get; set; }
}
