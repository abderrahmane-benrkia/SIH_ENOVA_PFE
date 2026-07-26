namespace SIH_ENOVA_PFE.Models;

public static class VehicleMissionStatuses
{
    public const string Planifiee = "Planifiée";
    public const string EnCours = "En cours";
    public const string Terminee = "Terminée";
    public const string Annulee = "Annulée";

    public static readonly string[] All = [Planifiee, EnCours, Terminee, Annulee];
}
