namespace SIH_ENOVA_PFE.Models;

/// <summary>
/// Libellés officiels et reconnaissance des services / unités / rôles (y compris valeurs historiques en base).
/// </summary>
public static class HospitalOrgLabels
{
    public const string SaaServiceDisplayName = "Service d'Accueil et Admission (SAA)";

    public const string SaaLegacyShortName = "SAA";

    public const string SaaUnitSaa = "SAA";

    public const string SaaUnitRegie = "Régie";

    public const string SaaUnitRecouvrement = "Recouvrement";

    public const string SaaUnitRdv = "RDV";

    /// <summary>Libellé historique (id 4) — alias de <see cref="SaaUnitRegie"/>.</summary>
    public const string SaaGuichetUnitDisplayName = "Guichet — encaissement & accueil";

    /// <summary>Unité SAA par défaut (liste déroulante création utilisateur).</summary>
    public const string SaaDefaultUnitName = SaaUnitSaa;

    /// <summary>Unités officielles du service SAA (ordre d’affichage).</summary>
    public static readonly string[] SaaOrderedUnitNames =
    [
        SaaUnitSaa,
        SaaUnitRegie,
        SaaUnitRecouvrement,
        SaaUnitRdv,
    ];

    /// <summary>Ancienne unité conservée en base (id 40), masquée des listes.</summary>
    public const string SaaLegacyArchivedAccueilUnitName = "Accueil (archivé)";

    public static bool IsSaaService(string? serviceHospitalName)
    {
        var n = (serviceHospitalName ?? string.Empty).Trim();
        if (n.Length == 0)
        {
            return false;
        }

        if (string.Equals(n, SaaLegacyShortName, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (string.Equals(n, SaaServiceDisplayName, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var compact = n.Replace("’", "'", StringComparison.Ordinal);
        return compact.Contains("Accueil", StringComparison.OrdinalIgnoreCase)
               && compact.Contains("Admission", StringComparison.OrdinalIgnoreCase)
               && compact.Contains("SAA", StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsSaaGuichetUnit(string? hospitalUnitName)
    {
        var n = (hospitalUnitName ?? string.Empty).Trim();
        if (n.Length == 0)
        {
            return false;
        }

        if (string.Equals(n, SaaUnitRegie, StringComparison.OrdinalIgnoreCase)
            || string.Equals(n, SaaGuichetUnitDisplayName, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return string.Equals(n, "Régie Centrale", StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsAdministratifRole(string? roleName)
    {
        var n = (roleName ?? string.Empty).Trim();
        return string.Equals(n, "Administratif", StringComparison.OrdinalIgnoreCase)
               || string.Equals(n, "Agent", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Profils équivalents « agent de saisie » (Administratif seed + libellés historiques).</summary>
    public static bool IsAgentDeSaisieRole(string? roleName)
    {
        if (IsAdministratifRole(roleName))
        {
            return true;
        }

        var n = (roleName ?? string.Empty).Trim();
        return string.Equals(n, "Agent de saisie", StringComparison.OrdinalIgnoreCase);
    }
}
