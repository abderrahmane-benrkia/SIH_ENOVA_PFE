using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Services.Admin;

public sealed class EtablissementFormModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le code est obligatoire.")]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ville est obligatoire.")]
    [MaxLength(120)]
    public string City { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Type { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(40)]
    public string Phone { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public static EtablissementFormModel FromEntity(Models.Etablissement e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        Code = e.Code,
        City = e.City ?? string.Empty,
        Type = e.Type ?? string.Empty,
        Address = e.Address ?? string.Empty,
        Phone = e.Phone ?? string.Empty,
        IsActive = e.IsActive,
    };

    public void ApplyTo(Models.Etablissement e)
    {
        e.Name = Name.Trim();
        e.Code = Code.Trim();
        e.City = string.IsNullOrWhiteSpace(City) ? null : City.Trim();
        e.Type = string.IsNullOrWhiteSpace(Type) ? null : Type.Trim();
        e.Address = string.IsNullOrWhiteSpace(Address) ? null : Address.Trim();
        e.Phone = string.IsNullOrWhiteSpace(Phone) ? null : Phone.Trim();
        e.IsActive = IsActive;
    }
}
