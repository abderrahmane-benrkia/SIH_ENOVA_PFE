using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.Admissions;

/// <summary>Règles débiteur / convention / organismes pour le formulaire d’admission.</summary>
public static class AdmissionDebtorCategories
{
    public const string Mutuelles = "Mutuelles";
    public const string PayantDirect = "PayantDirect";
    public const string Exoneres = "Exoneres";
    public const string Gratuite = "Gratuite";
    public const string CasSociaux = "CasSociaux";
    public const string EnInstance = "EnInstance";

    public static IReadOnlyList<string> All { get; } =
    [
        Mutuelles,
        PayantDirect,
        Exoneres,
        Gratuite,
        CasSociaux,
        EnInstance,
    ];

    public static string DisplayLabel(string category) => category switch
    {
        Mutuelles => "Mutuelles",
        PayantDirect => "Payant direct",
        Exoneres => "Exonérés",
        Gratuite => "Gratuité",
        CasSociaux => "CAS SOCIAUX",
        EnInstance => "En Instance",
        _ => category,
    };

    /// <summary>Mappe un libellé patient hérité vers une catégorie par défaut.</summary>
    public static string MapPatientDebtorHint(string? patientDebtorType)
    {
        if (string.IsNullOrWhiteSpace(patientDebtorType))
        {
            return Mutuelles;
        }

        var t = patientDebtorType.Trim();
        if (All.Contains(t))
        {
            return t;
        }

        var c = t.ToUpperInvariant();
        if (c.Contains("PAYANT", StringComparison.Ordinal) || c.Contains("DIRECT", StringComparison.Ordinal))
        {
            return PayantDirect;
        }

        if (c.Contains("EXON", StringComparison.Ordinal))
        {
            return Exoneres;
        }

        if (c.Contains("GRATUIT", StringComparison.Ordinal))
        {
            return Gratuite;
        }

        if (c.Contains("SOCIAL", StringComparison.Ordinal) || c.Contains("CAS", StringComparison.Ordinal))
        {
            return CasSociaux;
        }

        if (c.Contains("INSTANCE", StringComparison.Ordinal))
        {
            return EnInstance;
        }

        return Mutuelles;
    }
}

public static class AdmissionDebtorRules
{
    public const string ConventionMutuelles = "Assurance Maladie Obligatoire";
    public const string ConventionPayant = "PAYANT";
    public const string ConventionCasSociaux = "Etablissements Sociaux";
    public const string ConventionEnInstance = "En Instance";

    public static IReadOnlyList<string> MutuelleOrganismes { get; } =
        ["CNOPS", "CNSS", "CNSS PIPC", "MAFAR"];

    public static IReadOnlyList<string> ExoneresOrganismes { get; } =
    [
        "Exonération totale",
        "Exonération partielle — handicap",
        "Exonération partielle — régime spécial",
        "Autre exonération",
    ];

    public static IReadOnlyList<string> GratuiteOrganismes { get; } =
    [
        "Gratuité État",
        "Gratuité collectivité",
        "Gratuité conventionnelle",
        "Urgences / prise en charge spécifique",
    ];

    public static IReadOnlyList<string> CasSociauxOrganismes { get; } =
    [
        "CNSS — prestations sociales",
        "Mutualité sociale agricole",
        "Régime de solidarité",
        "Établissement public social",
        "Autre organisme social",
    ];

    public static string ResolveConvention(string category) => category switch
    {
        AdmissionDebtorCategories.Mutuelles => ConventionMutuelles,
        AdmissionDebtorCategories.PayantDirect => ConventionPayant,
        AdmissionDebtorCategories.Exoneres => string.Empty,
        AdmissionDebtorCategories.Gratuite => string.Empty,
        AdmissionDebtorCategories.CasSociaux => ConventionCasSociaux,
        AdmissionDebtorCategories.EnInstance => ConventionEnInstance,
        _ => string.Empty,
    };

    /// <summary>Organisme imposé ou suggéré selon la catégorie (éditable seulement quand liste).</summary>
    public static string? FixedOrganisme(string category) => category switch
    {
        AdmissionDebtorCategories.PayantDirect => "PAYANT",
        AdmissionDebtorCategories.EnInstance => "En Instance",
        _ => null,
    };

    public static bool UsesOrganismeDropdown(string category) => category is
        AdmissionDebtorCategories.Mutuelles
        or AdmissionDebtorCategories.Exoneres
        or AdmissionDebtorCategories.Gratuite
        or AdmissionDebtorCategories.CasSociaux;

    public static IReadOnlyList<string> OrganismeOptions(string category) => category switch
    {
        AdmissionDebtorCategories.Mutuelles => MutuelleOrganismes,
        AdmissionDebtorCategories.Exoneres => ExoneresOrganismes,
        AdmissionDebtorCategories.Gratuite => GratuiteOrganismes,
        AdmissionDebtorCategories.CasSociaux => CasSociauxOrganismes,
        _ => Array.Empty<string>(),
    };

    public static bool RequiresMutuelleFields(string category) =>
        category == AdmissionDebtorCategories.Mutuelles;

    public static string? Validate(AdmissionFormModel form)
    {
        if (string.IsNullOrWhiteSpace(form.DebtorCategory) || !AdmissionDebtorCategories.All.Contains(form.DebtorCategory))
        {
            return "Veuillez sélectionner une catégorie de débiteur.";
        }

        var cat = form.DebtorCategory;

        if (cat == AdmissionDebtorCategories.Mutuelles)
        {
            if (string.IsNullOrWhiteSpace(form.Organisme))
            {
                return "L’organisme est obligatoire pour les mutuelles.";
            }

            if (string.IsNullOrWhiteSpace(form.NumeroImmatriculation))
            {
                return "Le numéro d’immatriculation est obligatoire pour les mutuelles.";
            }

            if (string.IsNullOrWhiteSpace(form.AssureNom))
            {
                return "Le nom de l’assuré(e) est obligatoire pour les mutuelles.";
            }
        }
        else if (cat == AdmissionDebtorCategories.Exoneres
                 || cat == AdmissionDebtorCategories.Gratuite
                 || cat == AdmissionDebtorCategories.CasSociaux)
        {
            if (string.IsNullOrWhiteSpace(form.Organisme))
            {
                return "L’organisme est obligatoire pour cette catégorie.";
            }
        }

        return null;
    }

    public static void ApplyCategoryDefaults(AdmissionFormModel form)
    {
        var cat = form.DebtorCategory;
        form.Convention = ResolveConvention(cat);
        var fixedOrg = FixedOrganisme(cat);
        if (fixedOrg is not null)
        {
            form.Organisme = fixedOrg;
        }
        else if (UsesOrganismeDropdown(cat))
        {
            var opts = OrganismeOptions(cat);
            if (opts.Count > 0 && (string.IsNullOrWhiteSpace(form.Organisme) || !opts.Contains(form.Organisme)))
            {
                form.Organisme = opts[0];
            }
        }

        if (!RequiresMutuelleFields(cat))
        {
            form.NumeroImmatriculation = null;
            form.AssureNom = null;
        }
    }

    /// <summary>Aligne convention, organisme et champs mutuelle sur la catégorie du profil patient.</summary>
    public static void ApplyCategoryDefaults(PatientFormModel form)
    {
        if (string.IsNullOrWhiteSpace(form.DefaultDebtorType) || !AdmissionDebtorCategories.All.Contains(form.DefaultDebtorType))
        {
            form.DefaultDebtorType = AdmissionDebtorCategories.Mutuelles;
        }

        var cat = form.DefaultDebtorType;
        var conv = ResolveConvention(cat);
        form.DefaultConvention = string.IsNullOrEmpty(conv) ? null : conv;
        var fixedOrg = FixedOrganisme(cat);
        if (fixedOrg is not null)
        {
            form.DefaultOrganisme = fixedOrg;
        }
        else if (UsesOrganismeDropdown(cat))
        {
            var opts = OrganismeOptions(cat);
            if (opts.Count > 0 && (string.IsNullOrWhiteSpace(form.DefaultOrganisme) || !opts.Contains(form.DefaultOrganisme)))
            {
                form.DefaultOrganisme = opts[0];
            }
        }

        if (!RequiresMutuelleFields(cat))
        {
            form.DefaultNumeroImmatriculation = null;
            form.DefaultAssureNom = null;
        }
    }

    public static string? ValidatePatientDebtor(PatientFormModel form)
    {
        if (string.IsNullOrWhiteSpace(form.DefaultDebtorType) || !AdmissionDebtorCategories.All.Contains(form.DefaultDebtorType))
        {
            return "Veuillez sélectionner une catégorie de débiteur.";
        }

        var cat = form.DefaultDebtorType;

        if (cat == AdmissionDebtorCategories.Mutuelles)
        {
            if (string.IsNullOrWhiteSpace(form.DefaultOrganisme))
            {
                return "L’organisme est obligatoire pour les mutuelles.";
            }

            if (string.IsNullOrWhiteSpace(form.DefaultNumeroImmatriculation))
            {
                return "Le numéro d’immatriculation est obligatoire pour les mutuelles.";
            }

            if (string.IsNullOrWhiteSpace(form.DefaultAssureNom))
            {
                return "Le nom de l’assuré(e) est obligatoire pour les mutuelles.";
            }
        }
        else if (cat == AdmissionDebtorCategories.Exoneres
                 || cat == AdmissionDebtorCategories.Gratuite
                 || cat == AdmissionDebtorCategories.CasSociaux)
        {
            if (string.IsNullOrWhiteSpace(form.DefaultOrganisme))
            {
                return "L’organisme est obligatoire pour cette catégorie.";
            }
        }

        return null;
    }
}
