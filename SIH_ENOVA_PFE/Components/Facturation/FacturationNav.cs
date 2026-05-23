namespace SIH_ENOVA_PFE.Components.Facturation;

/// <summary>Routes module facturation (aligné Enova — dossier facturation).</summary>
public static class FacturationNav
{
    public const string Base = "/mod/facturation";
    public const string AdmissionsHub = "/mod/facturation/admissions";
    public const string AdmissionsList = "/mod/facturation/admissions/list";
    public const string PatientsHub = "/mod/facturation/patients";
    public const string Gestion = "/mod/facturation/gestion";
    public const string Regie = "/mod/regie";

    public static string AdmissionDossier(int admissionId) => $"{Base}/admission/{admissionId}";

    public static readonly string[] AdmissionsRoutes =
    [
        AdmissionsHub,
        AdmissionsList,
    ];

    public static bool IsInModule(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        path = path.TrimEnd('/');
        return path.StartsWith(Base, StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsAdmissionsPath(string path)
    {
        path = path.TrimEnd('/');
        foreach (var route in AdmissionsRoutes)
        {
            if (string.Equals(path, route, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return path.StartsWith($"{Base}/admission/", StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsAdmissionDossierPath(string path) =>
        path.TrimEnd('/').StartsWith($"{Base}/admission/", StringComparison.OrdinalIgnoreCase);
}
