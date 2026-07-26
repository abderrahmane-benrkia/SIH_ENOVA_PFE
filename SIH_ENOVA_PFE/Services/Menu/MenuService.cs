using Microsoft.EntityFrameworkCore;

using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Admin;



namespace SIH_ENOVA_PFE.Services.Menu;



public class MenuService

{

    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;



    public MenuService(IDbContextFactory<ApplicationDbContext> dbFactory)

    {

        _dbFactory = dbFactory;

    }



    /// <summary>Routes autorisées pour la navigation (sidebar), dérivées des modules utilisateur.</summary>

    public async Task<IReadOnlySet<string>> GetAllowedRoutesForUserAsync(int userId, CancellationToken ct = default)

    {

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var user = await db.Users.AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);

        var modules = await GetModulesForUserAsync(userId, ct);

        var routes = modules

            .Select(m => OfficialModuleCatalog.NormalizeRoute(m.Route))

            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        routes.Add("/menu");

        routes.Add("/settings");

        if (routes.Contains("/mod/hospitalisations"))
        {
            routes.Add("/mod/hospitalisations/entrees-sorties");
            routes.Add("/mod/hospitalisations/patients-entrants");
            routes.Add("/mod/hospitalisations/patients-sortants");
            routes.Add("/mod/hospitalisations/transferts");
            routes.Add("/mod/hospitalisations/lits-disponibles");
            routes.Add("/mod/hospitalisations/reservation-lit");
            routes.Add("/mod/hospitalisations/repas");
            routes.Add("/mod/hospitalisations/service");
            routes.Add("/mod/hospitalisations/prestations");
            routes.Add("/mod/hospitalisations/create");
            routes.Add("/mod/hospitalisation");
        }

        if (routes.Contains("/mod/facturation"))

        {

            routes.Add("/patients");

            routes.Add("/mod/facturation/patients");

            routes.Add("/mod/facturation/admissions");

            routes.Add("/mod/facturation/admissions/list");

            routes.Add("/mod/facturation/gestion");

            routes.Add("/mod/transferts-entrants");

        }

        if (routes.Contains("/mod/regie") || routes.Contains("/mod/recouvrement"))
        {
            routes.Add("/mod/transferts-entrants");
        }

        if (routes.Contains("/mod/park-auto"))
        {
            routes.Add("/mod/park-auto/vehicles");
            routes.Add("/mod/park-auto/missions");
            routes.Add("/mod/park-auto/maintenance");
            routes.Add("/mod/park-auto/fuel");
            routes.Add("/mod/park-auto/transferts");
            routes.Add("/mod/park-auto/notifications-entrantes");
            routes.Add("/mod/park-auto/initier-transfert");
            routes.Add("/mod/park-auto/validations-entrantes");
            routes.Add("/mod/park-auto/historique-transferts");
        }

        return routes;

    }



    public async Task<IReadOnlyList<MenuModuleDefinition>> GetModulesForUserAsync(int userId, CancellationToken ct = default)

    {

        await using var db = await _dbFactory.CreateDbContextAsync(ct);



        var user = await db.Users

            .AsNoTracking()

            .Include(u => u.Role)

            .Include(u => u.ServiceHospital)

            .Include(u => u.HospitalUnit)

            .FirstOrDefaultAsync(u => u.Id == userId, ct);



        if (user is null)

        {

            return Array.Empty<MenuModuleDefinition>();

        }



        var roleName = NormalizeRole(user.Role?.Name);



        if (IsAdminRole(roleName))

        {

            return OrderLikeOfficialCatalog(MenuCatalog.AllInOrder.ToList());

        }



        var explicitMods = await db.UserModules.AsNoTracking()
            .Where(um => um.UserId == userId && um.IsActive)
            .Join(db.Modules.AsNoTracking(), um => um.ModuleId, m => m.Id, (_, m) => m)
            .ToListAsync(ct);

        var officialMods = await db.Modules.AsNoTracking().ToListAsync(ct);
        var officialOrdered = OfficialModuleCatalog.FilterAndOrder(officialMods).ToList();

        // Modules explicitement cochés par l'admin : priorité sur les défauts du rôle métier.
        if (explicitMods.Count == 0)
        {
            var expectedIds = MenuModuleAssignment.GetExpectedModuleIds(roleName, user.ServiceHospital?.Name, officialOrdered);

            if (expectedIds.Count > 0)
            {
                explicitMods = officialOrdered.Where(m => expectedIds.Contains(m.Id)).ToList();
            }
            else if (MenuModuleAssignment.GetRoleDefaultRoutes(roleName) is { Count: > 1 } roleRoutes)
            {
                explicitMods = officialOrdered
                    .Where(m => m.Route is not null
                        && roleRoutes.Contains(OfficialModuleCatalog.NormalizeRoute(m.Route), StringComparer.OrdinalIgnoreCase))
                    .ToList();
            }
        }

        if (explicitMods.Count > 0)
        {
            if (!MenuModuleAssignment.IsMedecinRoleName(roleName))
            {
                explicitMods = HospitalServiceModulePolicy.FilterModulesForService(
                    user.ServiceHospital?.Name,
                    explicitMods,
                    officialOrdered);
            }

            var ordered = explicitMods.Select(ToMenuDef).ToList();
            return OrderLikeOfficialCatalog(ordered);
        }

        return Array.Empty<MenuModuleDefinition>();

    }



    private static bool IsAdminRole(string roleName) =>

        NameEquals(roleName, "Admin")

        || NameEquals(roleName, "AdminNational")

        || NameEquals(roleName, "AdminLocal");



    private static string NormalizeRole(string? name) => (name ?? string.Empty).Trim();



    private static bool NameEquals(string? a, string b) =>

        string.Equals((a ?? string.Empty).Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);



    private static List<MenuModuleDefinition> OrderLikeOfficialCatalog(List<MenuModuleDefinition> modules)

    {

        modules.RemoveAll(m => !OfficialModuleCatalog.IsOfficialRoute(m.Route));



        var order = OfficialModuleCatalog.Definitions

            .Select((d, i) => (Key: OfficialModuleCatalog.NormalizeRoute(d.Route), i))

            .ToDictionary(x => x.Key, x => x.i, StringComparer.OrdinalIgnoreCase);



        return modules

            .OrderBy(m => order.GetValueOrDefault(OfficialModuleCatalog.NormalizeRoute(m.Route), 999))

            .ThenBy(m => m.Title, StringComparer.OrdinalIgnoreCase)

            .ToList();

    }



    private static MenuModuleDefinition ToMenuDef(Module m)

    {

        var official = OfficialModuleCatalog.TryGetByRoute(m.Route);

        var id = official?.MenuCardId ?? $"m{m.Id}";

        var icon = official?.IconKey ?? IconForRoute(m.Route);

        return new MenuModuleDefinition(id, OfficialModuleCatalog.DisplayLabel(m), m.Route, icon);

    }



    private static string IconForRoute(string route)

    {

        var official = OfficialModuleCatalog.TryGetByRoute(route);

        if (official is not null)

        {

            return official.IconKey;

        }



        var r = OfficialModuleCatalog.NormalizeRoute(route);

        if (r == "/menu") return "grid";

        if (r.Contains("dossier-consultation")) return "folder";

        if (r.Contains("rdv")) return "calendar";

        if (r.Contains("pharmacie")) return "pill";

        if (r.Contains("hospitalisation")) return "bed";

        if (r.Contains("urgence")) return "ambulance";

        if (r.Contains("bloc-operatoire")) return "scalpel";

        if (r.Contains("regie")) return "cash";

        if (r.Contains("recouvrement")) return "receipt";

        if (r.Contains("facturation")) return "invoice";

        return "grid";

    }

}


