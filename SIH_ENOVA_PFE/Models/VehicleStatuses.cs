namespace SIH_ENOVA_PFE.Models;

public static class VehicleStatuses
{
    public const string Disponible = "Disponible";
    public const string EnMission = "En mission";
    public const string Maintenance = "Maintenance";
    public const string HorsService = "Hors service";

    public static readonly string[] All = [Disponible, EnMission, Maintenance, HorsService];
}
