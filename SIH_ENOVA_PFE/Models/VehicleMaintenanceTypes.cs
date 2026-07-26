namespace SIH_ENOVA_PFE.Models;

public static class VehicleMaintenanceTypes
{
    public const string RevisionGenerale = "Révision générale";
    public const string ControleTechnique = "Contrôle technique";
    public const string Vidange = "Vidange";
    public const string Freins = "Freins";
    public const string Pneumatiques = "Pneumatiques";
    public const string Batterie = "Batterie";
    public const string Climatisation = "Climatisation";
    public const string Autre = "Autre";

    public static readonly string[] All =
    [
        RevisionGenerale,
        ControleTechnique,
        Vidange,
        Freins,
        Pneumatiques,
        Batterie,
        Climatisation,
        Autre,
    ];
}
