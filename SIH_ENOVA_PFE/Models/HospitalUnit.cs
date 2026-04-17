using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class HospitalUnit
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    public int ServiceHospitalId { get; set; }
    public ServiceHospital? ServiceHospital { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}

