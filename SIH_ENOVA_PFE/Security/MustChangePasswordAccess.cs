using System.Security.Claims;

namespace SIH_ENOVA_PFE.Security;

/// <summary>Routes autorisées tant que l'utilisateur doit changer son mot de passe initial.</summary>
public static class MustChangePasswordAccess
{
    private static readonly HashSet<string> ExactAllow = new(StringComparer.OrdinalIgnoreCase)
    {
        "/",
        "/login",
        "/error",
        "/access-denied",
    };

    private static readonly string[] PrefixAllow =
    [
        "/auth/changer-mot-de-passe-obligatoire",
        "/auth/logout",
        "/auth/antiforgery",
        "/api/profile/complete-mandatory-password-change",
        "/auth",
        "/_blazor",
        "/_framework",
        "/css/",
        "/js/",
        "/lib/",
        "/bootstrap/",
        "/uploads/",
        "/images/",
        "/favicon",
    ];

    public static bool IsRequired(ClaimsPrincipal? user) =>
        user?.Identity?.IsAuthenticated == true
        && string.Equals(
            user.FindFirstValue(AppClaims.MustChangePassword),
            bool.TrueString,
            StringComparison.OrdinalIgnoreCase);

    public static bool IsHttpPathAllowed(string? path)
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
            if (p.Equals(prefix.TrimEnd('/'), StringComparison.OrdinalIgnoreCase)
                || p.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        if (p.Equals("/app.css", StringComparison.OrdinalIgnoreCase)
            || p.EndsWith(".styles.css", StringComparison.OrdinalIgnoreCase))
        {
            return true;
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
