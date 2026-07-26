using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace SIH_ENOVA_PFE.Security;

/// <summary>Normalise le claim Role à chaque requête (sessions existantes incluses).</summary>
public sealed class RoleClaimsTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true)
        {
            return Task.FromResult(principal);
        }

        var current = principal.FindFirstValue(ClaimTypes.Role);
        var normalized = RoleClaimNormalizer.Normalize(current);
        if (string.IsNullOrEmpty(normalized)
            || string.Equals(current, normalized, StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(principal);
        }

        if (principal.Identity is not ClaimsIdentity identity)
        {
            return Task.FromResult(principal);
        }

        var toRemove = identity.Claims
            .Where(c => c.Type == ClaimTypes.Role || c.Type == "Role")
            .ToList();
        foreach (var claim in toRemove)
        {
            identity.RemoveClaim(claim);
        }

        identity.AddClaim(new Claim(ClaimTypes.Role, normalized));
        identity.AddClaim(new Claim("Role", normalized));
        return Task.FromResult(principal);
    }
}
