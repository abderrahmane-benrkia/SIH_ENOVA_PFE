using System.Globalization;
using System.Text;

namespace SIH_ENOVA_PFE.Services.Admissions;

/// <summary>Règles métier d’admission selon le service (motifs, types, médecin obligatoire).</summary>
public static class AdmissionRules
{
    public enum ServiceProfile
    {
        Other,
        MedecineLike,
        Laboratoire,
        Radiologie,
        Maternite,
        Pharmacie,
        Saa,
        Administration,
    }

    public static ServiceProfile GetProfile(string? serviceName)
    {
        if (string.IsNullOrWhiteSpace(serviceName))
        {
            return ServiceProfile.Other;
        }

        var n = serviceName.Trim();
        var compact = RemoveDiacritics(n.ToLowerInvariant());

        if (compact.Contains("laboratoire", StringComparison.OrdinalIgnoreCase) || compact.Contains("biologie", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceProfile.Laboratoire;
        }

        if (compact.Contains("radiologie", StringComparison.OrdinalIgnoreCase) || compact.Contains("imagerie", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceProfile.Radiologie;
        }

        if (compact.Contains("maternite", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceProfile.Maternite;
        }

        if (compact.Contains("pharmacie", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceProfile.Pharmacie;
        }

        if (compact.Contains("accueil", StringComparison.OrdinalIgnoreCase) && compact.Contains("admission", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceProfile.Saa;
        }

        if (compact.Contains("administration", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceProfile.Administration;
        }

        if (compact.Contains("medecine", StringComparison.OrdinalIgnoreCase)
            || compact.Contains("chirurgie", StringComparison.OrdinalIgnoreCase)
            || compact.Contains("urgence", StringComparison.OrdinalIgnoreCase)
            || compact.Contains("bloc", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceProfile.MedecineLike;
        }

        return ServiceProfile.Other;
    }

    public static bool IsTreatingDoctorRequired(string? serviceName)
    {
        return !string.IsNullOrWhiteSpace(serviceName);
    }

    /// <summary>Suggestions de motif (liste déroulante) selon le profil.</summary>
    public static IReadOnlyList<string> GetMotifOptions(ServiceProfile profile) => profile switch
    {
        ServiceProfile.Radiologie => new[] { "Radiologie", "Imagerie médicale", "Contrôle post-opératoire" },
        ServiceProfile.Laboratoire => new[] { "Analyse biologique", "Bilan pré-opératoire", "Suivi thérapeutique" },
        ServiceProfile.Maternite => new[]
        {
            "Consultation prénatale",
            "Accouchement",
            "Surveillance grossesse",
            "Urgence gynécologique",
        },
        ServiceProfile.Pharmacie => new[] { "Dispensation", "Conseil pharmaceutique", "Préparation" },
        ServiceProfile.Saa => new[] { "Orientation", "Admission programme", "Urgence administrative" },
        _ => new[]
        {
            "Consultation",
            "Hospitalisation",
            "Urgence",
            "Acte externe",
            "Suivi",
        },
    };

    public static IReadOnlyList<string> GetTypeOptions(ServiceProfile profile) => profile switch
    {
        ServiceProfile.Radiologie or ServiceProfile.Laboratoire or ServiceProfile.Pharmacie
            => new[] { "Prestation Externe", "Ambulatoire" },
        ServiceProfile.Maternite
            => new[] { "Consultation", "Hospitalisation", "Urgence" },
        _ => new[] { "Consultation", "Hospitalisation", "Urgence", "Prestation Externe" },
    };

    /// <summary>Remplit motif / type par défaut lors du changement de service (workflow prescripteur).</summary>
    public static void ApplyDefaultMotifAndType(string? serviceName, AdmissionFormModel form)
    {
        var p = GetProfile(serviceName);
        var motifs = GetMotifOptions(p);
        var types = GetTypeOptions(p);
        if (motifs.Count > 0)
        {
            form.MotifAdmission = motifs[0];
        }

        if (types.Count > 0)
        {
            form.TypeAdmission = types[0];
        }
    }

    private static string RemoveDiacritics(string text)
    {
        var norm = text.Normalize(NormalizationForm.FormD);
        return string.Concat(norm.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
    }
}
