using SIH_ENOVA_PFE.Services.Admin;

namespace SIH_ENOVA_PFE.Services.Menu;

/// <summary>Cartes menu — dérivé exclusivement de <see cref="OfficialModuleCatalog"/>.</summary>
public static class MenuCatalog
{
    public static IReadOnlyList<MenuModuleDefinition> AllInOrder { get; } =
        OfficialModuleCatalog.ToMenuDefinitions();

    public static IReadOnlyDictionary<string, MenuModuleDefinition> ById { get; } =
        AllInOrder.ToDictionary(m => m.Id, StringComparer.OrdinalIgnoreCase);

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

        var order = AllInOrder
            .Select((m, i) => (m.Id, i))
            .ToDictionary(x => x.Id, x => x.i, StringComparer.OrdinalIgnoreCase);

        return list
            .OrderBy(m => order.GetValueOrDefault(m.Id, 999))
            .ThenBy(m => m.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
