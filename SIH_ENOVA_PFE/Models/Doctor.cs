using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class Doctor
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    [Required]
    [MaxLength(120)]
    public string Specialty { get; set; } = string.Empty;

    public int ServiceHospitalId { get; set; }
    public ServiceHospital? ServiceHospital { get; set; }

    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
}

