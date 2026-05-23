using SIH_ENOVA_PFE.Models;

using SIH_ENOVA_PFE.Services.Menu;



namespace SIH_ENOVA_PFE.Services.Admin;



/// <summary>

/// Référentiel unique des 10 modules VitaCore officiels (menu, RBAC, formulaires admin, seed).

/// </summary>

public static class OfficialModuleCatalog

{

    public sealed record OfficialModuleDefinition(

        int DatabaseId,

        string Route,

        string DisplayName,

        string MenuCardId,

        string IconKey);



    /// <summary>Ordre d'affichage canonique (Enova Santé).</summary>

    public static readonly IReadOnlyList<OfficialModuleDefinition> Definitions =

    [

        new(1, "/menu", "Tableau de bord BI", "menu-dashboard", "grid"),

        new(6, "/mod/dossier-consultation", "Dossier de Consultation", "dossier-consultation", "folder"),

        new(9, "/mod/rdv", "Planification Hospitalière (Gestion RDV)", "planification-rdv", "calendar"),

        new(5, "/mod/pharmacie", "Pharmacie", "pharmacie", "pill"),

        new(7, "/mod/hospitalisations", "Hospitalisation", "hospitalisation", "bed"),

        new(11, "/mod/urgence", "Urgence", "urgence", "ambulance"),

        new(8, "/mod/bloc-operatoire", "Bloc Opératoire", "bloc-operatoire", "scalpel"),

        new(4, "/mod/regie", "Régie", "regie", "cash"),

        new(3, "/mod/recouvrement", "Recouvrement", "recouvrement", "receipt"),

        new(2, "/mod/facturation", "Gestion de Facturation", "facturation", "invoice"),

        new(12, "/mod/park-auto", "Parc Automobile", "park-auto", "car"),

    ];



    public static readonly int[] OfficialDatabaseIds = Definitions.Select(d => d.DatabaseId).ToArray();



    public static readonly HashSet<string> OfficialNormalizedRoutes = Definitions

        .Select(d => NormalizeRoute(d.Route))

        .ToHashSet(StringComparer.OrdinalIgnoreCase);



  private static readonly Dictionary<string, OfficialModuleDefinition> ByRoute = Definitions

        .ToDictionary(d => NormalizeRoute(d.Route), d => d, StringComparer.OrdinalIgnoreCase);



    private static readonly Dictionary<int, OfficialModuleDefinition> ByDatabaseId = Definitions

        .ToDictionary(d => d.DatabaseId);



    /// <summary>Routes historiques retirées du produit (ne pas exposer en cartes menu / autorisations).</summary>

    public static readonly HashSet<string> RetiredProductRoutes = new(StringComparer.OrdinalIgnoreCase)

    {

        "/mod/planification",

        "/mod/dossier-medical",

        "/mod/laboratoire",

        "/mod/rapports",

        "/mod/facturation/gestion",

        "/patients",

        "/mod/admissions",

        "/mod/bilans",

        "/mod/ordonnances",

        "/mod/avis-specialises",

        "/mod/dossier-anesthesie",

        "/mod/comptes-rendus-operatoires",

        "/mod/hospitalisation",

        "/settings",

        "/admin/users",

    };



    public static string NormalizeRoute(string? route)

    {

        var s = (route ?? string.Empty).Trim();

        if (s.Length == 0)

        {

            return string.Empty;

        }



        return s.TrimEnd('/').ToLowerInvariant();

    }



    public static bool IsOfficialRoute(string? route)

    {

        var n = NormalizeRoute(route);

        return n.Length > 0 && OfficialNormalizedRoutes.Contains(n);

    }



    public static bool IsRetiredProductRoute(string? route)

    {

        var n = NormalizeRoute(route);

        return n.Length > 0 && RetiredProductRoutes.Contains(n);

    }



    /// <summary>Compatibilité : ancien filtre menu — routes hors catalogue officiel.</summary>

    public static bool IsRetiredNavigationRoute(string? route) => IsRetiredProductRoute(route);



    public static OfficialModuleDefinition? TryGetByRoute(string? route)

    {

        var n = NormalizeRoute(route);

        return n.Length > 0 && ByRoute.TryGetValue(n, out var def) ? def : null;

    }



    public static OfficialModuleDefinition? TryGetByDatabaseId(int id) =>

        ByDatabaseId.TryGetValue(id, out var def) ? def : null;



    public static string DisplayLabel(Module m)

    {

        var official = TryGetByRoute(m.Route);

        if (official is not null)

        {

            return official.DisplayName;

        }



        return m.Name;

    }



    public static IReadOnlyList<Module> FilterAndOrder(IEnumerable<Module> modules)

    {

        var byId = modules

            .Where(m => TryGetByDatabaseId(m.Id) is not null)

            .GroupBy(m => m.Id)

            .ToDictionary(g => g.Key, g => g.First());



        var list = new List<Module>();

        foreach (var def in Definitions)

        {

            if (byId.TryGetValue(def.DatabaseId, out var mod))

            {

                list.Add(mod);

            }

        }



        return list;

    }



    public static IReadOnlyList<MenuModuleDefinition> ToMenuDefinitions() =>

        Definitions

            .Select(d => new MenuModuleDefinition(d.MenuCardId, d.DisplayName, d.Route, d.IconKey))

            .ToList();

}


