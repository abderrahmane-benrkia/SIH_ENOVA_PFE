using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public class FuelLog
{
    public int Id { get; set; }

    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }

    [Required]
    [MaxLength(120)]
    public string Station { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string DriverName { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public int Kilometrage { get; set; }
}
