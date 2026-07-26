using System.Security.Claims;
using SIH_ENOVA_PFE.Services.Admin;

namespace SIH_ENOVA_PFE.Security;

/// <summary>
/// Accès aux routes module : rôle RBAC métier ou module explicitement attribué à l'utilisateur (UserModules).
/// </summary>
public static class ModuleAccessAuthorization
{
    public const int RegieModuleDatabaseId = 4;
    public const string RegieRoute = "/mod/regie";

    public const int ParkAutoModuleDatabaseId = 12;
    public const string ParkAutoRoute = "/mod/park-auto";

    public static bool HasAssignedModuleRoute(ClaimsPrincipal user, string route)
    {
        var normalized = OfficialModuleCatalog.NormalizeRoute(route);
        return user.Claims
            .Where(c => c.Type == AppClaims.AssignedModuleRoute)
            .Any(c => string.Equals(OfficialModuleCatalog.NormalizeRoute(c.Value), normalized, StringComparison.OrdinalIgnoreCase));
    }

    public static bool CanAccessRegieModule(ClaimsPrincipal user)
    {
        var role = user.FindFirstValue(ClaimTypes.Role);
        if (Rbac.IsIn(role, Rbac.RegieModule))
        {
            return true;
        }

        return HasAssignedModuleRoute(user, RegieRoute);
    }

    public static bool CanAccessParkAutoModule(ClaimsPrincipal user)
    {
        var role = user.FindFirstValue(ClaimTypes.Role);
        if (Rbac.IsIn(role, Rbac.ParkAutoModule))
        {
            return true;
        }

        return HasAssignedModuleRoute(user, ParkAutoRoute);
    }

    public static bool CanAccessInterEtabTransferModule(ClaimsPrincipal user)
    {
        var role = user.FindFirstValue(ClaimTypes.Role);
        if (Rbac.IsIn(role, Rbac.InterEtabTransferModule))
        {
            return true;
        }

        return HasAssignedModuleRoute(user, "/mod/facturation")
            || HasAssignedModuleRoute(user, RegieRoute)
            || HasAssignedModuleRoute(user, "/mod/recouvrement");
    }
}
