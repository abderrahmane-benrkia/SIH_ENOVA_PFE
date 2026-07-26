using System.Security.Claims;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admin;

namespace SIH_ENOVA_PFE.Security;

/// <summary>
/// Restriction HTTP pour le profil <see cref="AppClaims.ProfileAgentSaisie"/> uniquement
/// (pas le régisseur ni recouvrement / RDV SAA).
/// </summary>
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
        "/mod/transferts-entrants",
        "/api/billing",
        "/patients",
        "/auth",
        "/_blazor",
        "/_framework",
    ];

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
        "/mod/park-auto",
    ];

    /// <summary>Legacy : rôle seul (sans claim PortalProfile).</summary>
    public static bool IsAgentRestrictedRole(string? roleName) =>
        HospitalOrgLabels.IsAgentDeSaisieRole(roleName);

    /// <summary>Appliquer le filtre HTTP agent de saisie (parcours facturation restreint).</summary>
    public static bool ShouldApplyAgentHttpRestrictions(ClaimsPrincipal user)
    {
        var profile = user.FindFirstValue(AppClaims.PortalProfile);
        if (!string.IsNullOrWhiteSpace(profile))
        {
            return HospitalOrgLabels.IsAgentSaisiePortalProfile(profile);
        }

        var role = user.FindFirstValue(ClaimTypes.Role);
        return IsAgentRestrictedRole(role);
    }

    public static bool IsHttpPathAllowedForAgent(ClaimsPrincipal user, string? path)
    {
        var p = Normalize(path);
        if (p.Length == 0)
        {
            return true;
        }

        if (IsExplicitlyAssignedModulePath(user, p))
        {
            return true;
        }

        if (p.StartsWith("/mod/park-auto", StringComparison.OrdinalIgnoreCase)
            && ModuleAccessAuthorization.CanAccessParkAutoModule(user))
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

    private static bool IsExplicitlyAssignedModulePath(ClaimsPrincipal user, string normalizedPath)
    {
        foreach (var claim in user.Claims.Where(c => c.Type == AppClaims.AssignedModuleRoute))
        {
            var moduleRoute = OfficialModuleCatalog.NormalizeRoute(claim.Value);
            if (moduleRoute.Length == 0)
            {
                continue;
            }

            if (normalizedPath.Equals(moduleRoute, StringComparison.OrdinalIgnoreCase)
                || normalizedPath.StartsWith(moduleRoute + "/", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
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
