using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class LoginHistory
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public DateTime LoginDate { get; set; }

    [MaxLength(64)]
    public string? IPAddress { get; set; }
}
