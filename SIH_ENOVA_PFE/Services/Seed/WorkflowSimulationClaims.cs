using System.Security.Claims;
using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Seed;

internal static class WorkflowSimulationClaims
{
    public static ClaimsPrincipal ForUser(User user, string roleName)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new("UserId", user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, roleName),
        };

        if (user.EtablissementId is int etabId)
        {
            claims.Add(new Claim("EtablissementId", etabId.ToString()));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType: "WorkflowSimulation"));
    }
}
