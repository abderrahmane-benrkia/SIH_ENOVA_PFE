namespace SIH_ENOVA_PFE.Services.Prestations;

/// <summary>Catalogue NGAP marocain (biologie B, radiologie T, consultation C) — tarifs indicatifs DH.</summary>
public static class NgapActCatalog
{
    public const char FamilyBiologie = 'B';
    public const char FamilyRadiologie = 'T';
    public const char FamilyConsultation = 'C';

    public static readonly NgapActDefinition[] Acts =
    [
        // B — Biologie
        new("B118", "Glycémie", 45m, FamilyBiologie, "Laboratoire"),
        new("B216", "Numération formule sanguine (NFS)", 120m, FamilyBiologie, "Laboratoire"),
        new("B111", "Créatinine", 35m, FamilyBiologie, "Laboratoire"),
        new("B135", "Urée", 40m, FamilyBiologie, "Laboratoire"),
        new("B370", "CRP", 95m, FamilyBiologie, "Laboratoire"),
        new("B223", "Vitesse de sédimentation (VS)", 55m, FamilyBiologie, "Laboratoire"),
        new("B106", "Cholestérol total (CT)", 80m, FamilyBiologie, "Laboratoire"),
        new("B134", "Triglycérides (TG)", 75m, FamilyBiologie, "Laboratoire"),
        new("B100", "Ionogramme sanguin", 110m, FamilyBiologie, "Laboratoire"),
        new("B205", "Troponine", 180m, FamilyBiologie, "Laboratoire"),

        // T — Radiologie
        new("T101", "Radiographie de la main", 150m, FamilyRadiologie, "Radiologie"),
        new("T113", "Radiographie de l'épaule", 180m, FamilyRadiologie, "Radiologie"),
        new("T100", "Radiographie du genou", 200m, FamilyRadiologie, "Radiologie"),
        new("T110", "Radiographie du thorax", 160m, FamilyRadiologie, "Radiologie"),
        new("T120", "Radiographie du bassin", 190m, FamilyRadiologie, "Radiologie"),
        new("T201", "Échographie abdominale", 450m, FamilyRadiologie, "Radiologie"),
        new("T301", "Scanner thoraco-abdominal", 1800m, FamilyRadiologie, "Radiologie"),
        new("T401", "IRM cérébrale", 2200m, FamilyRadiologie, "Radiologie"),

        // C — Consultation
        new("C10", "Consultation médecin généraliste", 180m, FamilyConsultation, "Médecine"),
        new("C20", "Consultation médecin spécialiste", 300m, FamilyConsultation, "Médecine"),
    ];

    public static bool IsConsultationAdmission(string? typeAdmission)
    {
        var t = (typeAdmission ?? string.Empty).Trim();
        return t.Contains("consultation", StringComparison.OrdinalIgnoreCase);
    }

    public static char? ParseFamily(string? familyKey)
    {
        if (string.IsNullOrWhiteSpace(familyKey))
        {
            return null;
        }

        var f = familyKey.Trim().ToUpperInvariant()[0];
        return f is FamilyBiologie or FamilyRadiologie or FamilyConsultation ? f : null;
    }

    public static string FamilyLabel(char family) => family switch
    {
        FamilyBiologie => "B — Biologie",
        FamilyRadiologie => "T — Radiologie",
        FamilyConsultation => "C — Consultation",
        _ => family.ToString(),
    };

    public static IEnumerable<NgapActDefinition> ForFamily(char? family) =>
        family is null
            ? Acts
            : Acts.Where(a => a.Family == family.Value);

    public static NgapActDefinition? FindByCode(string? code) =>
        string.IsNullOrWhiteSpace(code)
            ? null
            : Acts.FirstOrDefault(a => string.Equals(a.Code, code.Trim(), StringComparison.OrdinalIgnoreCase));

    public sealed record NgapActDefinition(
        string Code,
        string Label,
        decimal Price,
        char Family,
        string ServiceName);
}
