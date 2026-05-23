using System.Security.Claims;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.ParkAuto;

internal static class ParkAutoScope
{
    public static bool CanAccess(string? role) => Rbac.IsIn(role, Rbac.ParkAutoModule);

    public static async Task<(int? UserId, int? EtabId, string Role)> ResolveAsync(
        ClaimsPrincipal user,
        PatientService patients,
        CancellationToken ct)
    {
        var role = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        if (!CanAccess(role))
        {
            return (null, null, role);
        }

        var userId = PatientService.GetUserId(user);
        if (userId is null)
        {
            return (null, null, role);
        }

        var etabId = await patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        return (userId, etabId, role);
    }
}
