namespace SIH_ENOVA_PFE.Components.Hospitalisation;

public static class HospitalMedicalActsCatalog
{
    public static readonly string[] BilanTypes = ["Biologie", "Imagerie", "Autre"];

    private static readonly Dictionary<string, string[]> ActsByType = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Biologie"] =
        [
            "Créatinine urinaire",
            "Urée, Acide urique (Uricémie), Créatine urinaire",
            "NFS",
            "Ionogramme sanguin",
        ],
        ["Imagerie"] =
        [
            "ECG",
            "Radiographie thorax",
            "Échographie abdominale",
        ],
        ["Autre"] =
        [
            "Consultation spécialisée",
            "Autre acte",
        ],
    };

    public static IReadOnlyList<string> ActsFor(string? bilanType) =>
        bilanType is not null && ActsByType.TryGetValue(bilanType, out var acts)
            ? acts
            : Array.Empty<string>();
}
