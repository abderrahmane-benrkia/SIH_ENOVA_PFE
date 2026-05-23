using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Security;

/// <summary>Restriction HTTP des chemins applicatifs pour le profil agent de saisie (Administratif / Agent).</summary>
public static class AgentHttpAccess
{
    private static readonly HashSet<string> ExactAllow = new(StringComparer.OrdinalIgnoreCase)
    {
        "/",
        "/menu",
        "/settings",
        "/about",
        "/access-denied",
        "/login",
        "/error",
    };

    private static readonly string[] PrefixAllow =
    [
        "/mod/facturation",
        "/mod/admissions",
        "/patients",
        "/auth",
        "/_blazor",
        "/_framework",
    ];

    /// <summary>Préfixes métier interdits pour l’agent (parcours facturation via /mod/facturation autorisé).</summary>
    private static readonly string[] ForbiddenModPrefixes =
    [
        "/mod/recouvrement",
        "/mod/regie",
        "/mod/pharmacie",
        "/mod/dossier-consultation",
        "/mod/hospitalisation",
        "/mod/hospitalisations",
        "/mod/bloc-operatoire",
        "/mod/rdv",
        "/mod/urgence",
        "/mod/planification",
        "/mod/laboratoire",
        "/mod/dossier-medical",
        "/mod/rapports",
        "/mod/facturation/gestion",
    ];

    public static bool IsAgentRestrictedRole(string? roleName) => HospitalOrgLabels.IsAgentDeSaisieRole(roleName);

    public static bool IsHttpPathAllowedForAgent(string? path)
    {
        var p = Normalize(path);
        if (p.Length == 0)
        {
            return true;
        }

        if (ExactAllow.Contains(p))
        {
            return true;
        }

        foreach (var prefix in PrefixAllow)
        {
            if (p.Equals(prefix, StringComparison.OrdinalIgnoreCase) || p.StartsWith(prefix + "/", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        if (p.StartsWith("/api/profile/", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        // Fichiers statiques courants (hors chemins métier /mod/*)
        if (p.StartsWith("/css/", StringComparison.OrdinalIgnoreCase)
            || p.StartsWith("/bootstrap/", StringComparison.OrdinalIgnoreCase)
            || p.StartsWith("/js/", StringComparison.OrdinalIgnoreCase)
            || p.StartsWith("/lib/", StringComparison.OrdinalIgnoreCase)
            || p.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase)
            || p.StartsWith("/images/", StringComparison.OrdinalIgnoreCase)
            || p.StartsWith("/favicon", StringComparison.OrdinalIgnoreCase)
            || p.Equals("/app.css", StringComparison.OrdinalIgnoreCase)
            || p.EndsWith(".styles.css", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (p.StartsWith("/admin", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        foreach (var bad in ForbiddenModPrefixes)
        {
            if (p.StartsWith(bad, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        if (p.StartsWith("/mod/", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return false;
    }

    private static string Normalize(string? path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return string.Empty;
        }

        var p = path.Split('?', '#')[0].TrimEnd('/');
        return p.Length == 0 ? "/" : p;
    }
}
