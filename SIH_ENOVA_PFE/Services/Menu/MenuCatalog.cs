namespace SIH_ENOVA_PFE.Services.Menu;

/// <summary>Catalogue canonique des modules (titres et routes stub).</summary>
public static class MenuCatalog
{
    public static readonly IReadOnlyDictionary<string, MenuModuleDefinition> ById =
        new Dictionary<string, MenuModuleDefinition>(StringComparer.OrdinalIgnoreCase)
        {
            ["planification"] = new("planification", "Planification Hospitalière", "/mod/planification", "calendar"),
            ["dossier-consultation"] = new("dossier-consultation", "Dossier de Consultation", "/mod/dossier-consultation", "folder"),
            ["tableaux-bi"] = new("tableaux-bi", "Tableaux de Bord BI", "/mod/tableaux-bi", "chart"),
            ["pharmacie"] = new("pharmacie", "Pharmacie", "/mod/pharmacie", "pill"),
            ["hospitalisation"] = new("hospitalisation", "Hospitalisation", "/mod/hospitalisation", "bed"),
            ["urgence"] = new("urgence", "Urgence", "/mod/urgence", "ambulance"),
            ["bloc-operatoire"] = new("bloc-operatoire", "Bloc opératoire", "/mod/bloc-operatoire", "scalpel"),
            ["regie"] = new("regie", "Régie", "/mod/regie", "cash"),
            ["recouvrement"] = new("recouvrement", "Recouvrement", "/mod/recouvrement", "wallet"),
            ["facturation"] = new("facturation", "Gestion de facturation", "/mod/facturation", "invoice"),
        };

    /// <summary>Ordre d’affichage « métier » (liste utilisateur).</summary>
    private static readonly string[] DisplayOrder =
    [
        "planification",
        "dossier-consultation",
        "tableaux-bi",
        "pharmacie",
        "hospitalisation",
        "urgence",
        "bloc-operatoire",
        "regie",
        "recouvrement",
        "facturation",
    ];

    public static IReadOnlyList<MenuModuleDefinition> AllInOrder { get; } = DisplayOrder
        .Select(id => ById[id])
        .ToList();

    public static IReadOnlyList<MenuModuleDefinition> Resolve(IEnumerable<string> ids)
    {
        var list = new List<MenuModuleDefinition>();
        foreach (var id in ids.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (ById.TryGetValue(id, out var m))
            {
                list.Add(m);
            }
        }

        var order = DisplayOrder.Select((id, i) => (id, i)).ToDictionary(x => x.id, x => x.i, StringComparer.OrdinalIgnoreCase);
        return list
            .OrderBy(m => order.GetValueOrDefault(m.Id, 999))
            .ThenBy(m => m.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
