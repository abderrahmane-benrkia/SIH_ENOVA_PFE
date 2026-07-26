namespace SIH_ENOVA_PFE.Components.ParkAuto;



public static class ParkAutoNav

{

    public const string Base = "/mod/park-auto";

    public const string Vehicles = "/mod/park-auto/vehicles";

    public const string Missions = "/mod/park-auto/missions";

    public const string Transferts = "/mod/park-auto/transferts";

    public const string NotificationsEntrantes = "/mod/park-auto/notifications-entrantes";

    public const string InitierTransfert = "/mod/park-auto/initier-transfert";

    public const string HistoriqueTransferts = "/mod/park-auto/historique-transferts";

    /// <summary>Redirige vers <see cref="InitierTransfert"/>.</summary>

    public const string ValidationsEntrantes = InitierTransfert;

    public const string Maintenance = "/mod/park-auto/maintenance";

    public const string Fuel = "/mod/park-auto/fuel";

}

