using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admin;

namespace SIH_ENOVA_PFE.Services.Menu;

/// <summary>Attribution attendue des modules menu selon rôle métier et service hospitalier.</summary>
public static class MenuModuleAssignment
{
    public static HashSet<int> GetExpectedModuleIds(
        string? roleName,
        string? serviceHospitalName,
        IReadOnlyList<Module> officialModules)
    {
        var routes = GetRoleDefaultRoutes(roleName);
        if (routes.Count == 0)
        {
            return [];
        }

        var serviceAllowed = IsMedecinRole((roleName ?? string.Empty).Trim())
            ? officialModules.Select(m => m.Id).ToHashSet()
            : HospitalServiceModulePolicy.GetAllowedModuleIds(serviceHospitalName, officialModules);
        var ids = new HashSet<int>();
        foreach (var module in officialModules)
        {
            if (!serviceAllowed.Contains(module.Id) || module.Route is null)
            {
                continue;
            }

            var normalized = OfficialModuleCatalog.NormalizeRoute(module.Route);
            if (routes.Any(r => string.Equals(normalized, r, StringComparison.OrdinalIgnoreCase)))
            {
                ids.Add(module.Id);
            }
        }

        return ids;
    }

    public static IReadOnlyList<string> GetRoleDefaultRoutes(string? roleName)
    {
        var role = (roleName ?? string.Empty).Trim();
        if (IsAdminRole(role))
        {
            return OfficialModuleCatalog.Definitions
                .Select(d => OfficialModuleCatalog.NormalizeRoute(d.Route))
                .Where(r => r.Length > 0)
                .ToList();
        }

        if (IsMedecinRole(role))
        {
            return ToRoutes(["/menu", "/mod/dossier-consultation", "/mod/hospitalisations"]);
        }

        if (NameEquals(role, "Pharmacien"))
        {
            return ToRoutes(["/menu", "/mod/pharmacie", "/mod/recouvrement", "/mod/facturation"]);
        }

        if (NameEquals(role, "InfirmierChef"))
        {
            return ToRoutes(["/menu", "/mod/pharmacie", "/mod/hospitalisations", "/mod/rdv"]);
        }

        if (NameEquals(role, "Infirmier"))
        {
            return ToRoutes(["/menu", "/mod/hospitalisations", "/mod/urgence"]);
        }

        if (NameEquals(role, "Regisseur"))
        {
            return ToRoutes(["/menu", "/mod/regie", "/mod/recouvrement", "/mod/facturation"]);
        }

        if (HospitalOrgLabels.IsAgentDeSaisieRole(role))
        {
            return ToRoutes(["/menu", "/mod/facturation", "/mod/recouvrement", "/mod/regie", "/mod/rdv"]);
        }

        return ToRoutes(["/menu"]);
    }

    public static bool IsMenuTileRoute(string? route)
    {
        var normalized = OfficialModuleCatalog.NormalizeRoute(route);
        return normalized.Length > 0
            && !string.Equals(normalized, "/menu", StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsMedecinRoleName(string? roleName) =>
        IsMedecinRole((roleName ?? string.Empty).Trim());

    private static List<string> ToRoutes(IEnumerable<string> routes) =>
        routes.Select(OfficialModuleCatalog.NormalizeRoute)
            .Where(r => r.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static bool IsAdminRole(string roleName) =>
        NameEquals(roleName, "Admin")
        || NameEquals(roleName, "AdminNational")
        || NameEquals(roleName, "AdminLocal");

    private static bool IsMedecinRole(string roleName) =>
        NameEquals(roleName, "M\u00e9decin")
        || NameEquals(roleName, "Medecin")
        || NameEquals(roleName, "Doctor");

    private static bool NameEquals(string? a, string b) =>
        string.Equals((a ?? string.Empty).Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
}
