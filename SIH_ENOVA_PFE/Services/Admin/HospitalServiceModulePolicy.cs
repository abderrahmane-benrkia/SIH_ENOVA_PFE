using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Admin;

/// <summary>
/// Modules autorisés par service hospitalier — sous-ensemble du catalogue <see cref="OfficialModuleCatalog"/>.
/// </summary>
public static class HospitalServiceModulePolicy
{
    private static readonly string[] SaaRoutes =
    [
        "/menu",
        "/mod/facturation",
        "/mod/recouvrement",
        "/mod/regie",
        "/mod/rdv",
        "/mod/transferts-entrants",
    ];

    private static readonly string[] MedecineRoutes =
    [
        "/menu",
        "/mod/dossier-consultation",
        "/mod/hospitalisations",
    ];

    private static readonly string[] ChirurgieRoutes =
    [
        "/menu",
        "/mod/dossier-consultation",
        "/mod/hospitalisations",
        "/mod/bloc-operatoire",
    ];

    private static readonly string[] UrgencesRoutes =
    [
        "/menu",
        "/mod/urgence",
        "/mod/dossier-consultation",
        "/mod/hospitalisations",
    ];

    private static readonly string[] PharmacieRoutes =
    [
        "/menu",
        "/mod/pharmacie",
        "/mod/recouvrement",
        "/mod/facturation",
    ];

    private static readonly string[] BlocOperatoireRoutes =
    [
        "/menu",
        "/mod/bloc-operatoire",
        "/mod/hospitalisations",
    ];

    private static readonly string[] DefaultClinicalRoutes =
    [
        "/menu",
        "/mod/dossier-consultation",
        "/mod/hospitalisations",
    ];

    private static readonly string[] ParkAutoRoutes =
    [
        "/menu",
        "/mod/park-auto",
    ];

    public static IReadOnlySet<int> GetAllowedModuleIds(string? serviceHospitalName, IReadOnlyList<Module> allModules)
    {
        var routes = ResolveRoutes(serviceHospitalName);
        var officialMods = OfficialModuleCatalog.FilterAndOrder(allModules);
        if (routes is null)
        {
            return officialMods.Select(m => m.Id).ToHashSet();
        }

        var set = new HashSet<int>();
        foreach (var m in officialMods)
        {
            if (m.Route is not null && routes.Any(r => RouteMatchesModule(m.Route, r)))
            {
                set.Add(m.Id);
            }
        }

        return set;
    }

    public static IReadOnlyList<string>? ResolveRoutes(string? serviceHospitalName)
    {
        var n = (serviceHospitalName ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(n) || NameEq(n, "Administration"))
        {
            return null;
        }

        if (HospitalOrgLabels.IsSaaService(n))
        {
            return SaaRoutes;
        }

        if (NameEq(n, "M\u00e9decine") || NameEq(n, "M\u00e9decin") || UserServiceUnitCatalog.IsGeneralMedicalService(n))
        {
            return MedecineRoutes;
        }

        if (NameEq(n, "Chirurgie"))
        {
            return ChirurgieRoutes;
        }

        if (NameEq(n, "Urgences"))
        {
            return UrgencesRoutes;
        }

        if (NameEq(n, "Pharmacie"))
        {
            return PharmacieRoutes;
        }

        if (NameEq(n, "Bloc Op\u00e9ratoire"))
        {
            return BlocOperatoireRoutes;
        }

        if (HospitalOrgLabels.IsParkAutoService(n))
        {
            return ParkAutoRoutes;
        }

        return DefaultClinicalRoutes;
    }

    public static bool AreModulesAllowedForService(string? serviceHospitalName, IEnumerable<int> moduleIds, IReadOnlyList<Module> allModules)
    {
        var allowed = GetAllowedModuleIds(serviceHospitalName, allModules);
        return moduleIds.All(allowed.Contains);
    }

    public static List<Module> FilterModulesForService(string? serviceHospitalName, IEnumerable<Module> modules, IReadOnlyList<Module> allModules)
    {
        if (ResolveRoutes(serviceHospitalName) is null)
        {
            return modules.ToList();
        }

        var allowed = GetAllowedModuleIds(serviceHospitalName, allModules);
        return modules.Where(m => allowed.Contains(m.Id)).ToList();
    }

    public static IReadOnlyList<string> FilterRoutesForService(string? serviceHospitalName, IEnumerable<string> routes)
    {
        var allowedPatterns = ResolveRoutes(serviceHospitalName);
        if (allowedPatterns is null)
        {
            return routes.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        return routes
            .Where(r => allowedPatterns.Any(p =>
                string.Equals(
                    OfficialModuleCatalog.NormalizeRoute(r),
                    OfficialModuleCatalog.NormalizeRoute(p),
                    StringComparison.OrdinalIgnoreCase)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool NameEq(string a, string b) =>
        string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    private static bool RouteMatchesModule(string moduleRoute, string allowedPattern)
    {
        var r = OfficialModuleCatalog.NormalizeRoute(moduleRoute);
        var p = OfficialModuleCatalog.NormalizeRoute(allowedPattern);
        return r.Length > 0 && p.Length > 0 && string.Equals(r, p, StringComparison.OrdinalIgnoreCase);
    }
}

