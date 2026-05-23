namespace SIH_ENOVA_PFE.Components.Hospitalisation;

/// <summary>Routes sidebar module hospitalisation (aligné Enova).</summary>
public static class HospitalisationNav
{
    public const string Base = "/mod/hospitalisations";
    public const string EntreesSorties = "/mod/hospitalisations/entrees-sorties";
    public const string PatientsEntrants = "/mod/hospitalisations/patients-entrants";
    public const string PatientsEntrantsAjouter = "/mod/hospitalisations/patients-entrants/ajouter";
    public const string PatientsSortants = "/mod/hospitalisations/patients-sortants";
    public const string Transferts = "/mod/hospitalisations/transferts";
    public const string LitsDisponibles = "/mod/hospitalisations/lits-disponibles";
    public const string ReservationLit = "/mod/hospitalisations/reservation-lit";
    public const string Repas = "/mod/hospitalisations/repas";
    public const string Service = "/mod/hospitalisations/service";
    public const string ServicePatients = "/mod/hospitalisations/service/patients-hospitalises";
    public const string ServicePancarte = "/mod/hospitalisations/service/pancarte-globale";
    public const string ServiceActivites = "/mod/hospitalisations/service/activites-globales";
    public const string ServicePatientsSortis = "/mod/hospitalisations/service/patients-sortis";
    public const string Prestations = "/mod/hospitalisations/prestations";

    public static readonly string[] MouvementsRoutes =
    [
        Base,
        EntreesSorties,
        PatientsEntrants,
        PatientsEntrantsAjouter,
        PatientsSortants,
        Transferts,
        LitsDisponibles,
        ReservationLit,
        Repas,
    ];

    public static readonly string[] ServiceRoutes =
    [
        Service,
        ServicePatients,
        ServicePancarte,
        ServiceActivites,
        ServicePatientsSortis,
    ];

    public static bool IsMouvementsPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        path = path.TrimEnd('/');
        foreach (var route in MouvementsRoutes)
        {
            if (string.Equals(path, route, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        if (!path.StartsWith(Base + "/", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (IsServicePath(path) || path.StartsWith(Prestations, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }

    public static bool IsServicePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        path = path.TrimEnd('/');
        foreach (var route in ServiceRoutes)
        {
            if (string.Equals(path, route, StringComparison.OrdinalIgnoreCase)
                || path.StartsWith(route + "/", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
