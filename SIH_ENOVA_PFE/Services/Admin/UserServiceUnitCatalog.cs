using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Admin;

/// <summary>Unités affichées dans le formulaire utilisateur admin, par service (données alignées sur <see cref="HospitalUnit"/>).</summary>
public static class UserServiceUnitCatalog
{
    private static readonly string[] GeneralMedicalUnits = ["Consultation", "Hospitalisation"];

    private static readonly HashSet<string> GeneralMedicalServices = new(StringComparer.OrdinalIgnoreCase)
    {
        "Médecine",
        "Cardiologie",
        "Chirurgie",
        "ORL",
        "Pédiatrie",
        "Ophtalmologie",
        "Dermatologie",
        "Neurologie",
        "Pneumologie",
        "Gastro-entérologie",
        "Traumatologie",
        "Réanimation",
    };

    /// <summary>Ordre d’affichage et de sélection par défaut.</summary>
    public static IReadOnlyList<string> GetOrderedUnitNames(string? serviceHospitalName)
    {
        var n = (serviceHospitalName ?? string.Empty).Trim();
        if (n.Length == 0)
        {
            return Array.Empty<string>();
        }

        if (string.Equals(n, "Administration", StringComparison.OrdinalIgnoreCase))
        {
            return ["Administration"];
        }

        if (HospitalOrgLabels.IsSaaService(n))
        {
            return HospitalOrgLabels.SaaOrderedUnitNames;
        }

        if (string.Equals(n, "Laboratoire", StringComparison.OrdinalIgnoreCase))
        {
            return ["Biologie Médicale"];
        }

        if (string.Equals(n, "Radiologie", StringComparison.OrdinalIgnoreCase))
        {
            return ["Radiologie"];
        }

        if (string.Equals(n, "Pharmacie", StringComparison.OrdinalIgnoreCase))
        {
            return ["Pharmacie"];
        }

        if (string.Equals(n, "Bloc Opératoire", StringComparison.OrdinalIgnoreCase))
        {
            return ["Bloc"];
        }

        if (string.Equals(n, "Urgences", StringComparison.OrdinalIgnoreCase))
        {
            return ["Urgences"];
        }

        if (string.Equals(n, "Maternité", StringComparison.OrdinalIgnoreCase))
        {
            return ["Consultation", "Hospitalisation", "Accouchement"];
        }

        if (GeneralMedicalServices.Contains(n))
        {
            return GeneralMedicalUnits;
        }

        return Array.Empty<string>();
    }

    public static IReadOnlyList<HospitalUnit> FilterUnitsForService(
        string? serviceHospitalName,
        IEnumerable<HospitalUnit> unitsForService)
    {
        var list = unitsForService.ToList();
        var order = GetOrderedUnitNames(serviceHospitalName);
        if (order.Count == 0)
        {
            return list.OrderBy(u => u.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        var byName = list.ToDictionary(u => u.Name, StringComparer.OrdinalIgnoreCase);
        var result = new List<HospitalUnit>();
        foreach (var name in order)
        {
            if (byName.TryGetValue(name, out var u))
            {
                result.Add(u);
            }
        }

        return result.Count > 0
            ? result
            : list.OrderBy(u => u.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static int? PickDefaultUnitId(string? serviceHospitalName, IReadOnlyList<HospitalUnit> filteredUnits)
    {
        if (filteredUnits.Count == 0)
        {
            return null;
        }

        return filteredUnits[0].Id;
    }
}
