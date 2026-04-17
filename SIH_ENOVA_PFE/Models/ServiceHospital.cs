using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class ServiceHospital
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    public ICollection<HospitalUnit> Units { get; set; } = new List<HospitalUnit>();
    public ICollection<User> Users { get; set; } = new List<User>();
}

