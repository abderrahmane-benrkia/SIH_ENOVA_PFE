using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Security;

/// <summary>Aligne les libellés de rôle SQL / historiques sur les constantes RBAC utilisées par [Authorize].</summary>
public static class RoleClaimNormalizer
{
    public static string Normalize(string? roleName)
    {
        var r = (roleName ?? string.Empty).Trim();
        if (r.Length == 0)
        {
            return string.Empty;
        }

        if (HospitalOrgLabels.IsRegisseurRole(r))
        {
            return Rbac.Regisseur;
        }

        if (HospitalOrgLabels.IsAdministratifRoleName(r))
        {
            return Rbac.Administratif;
        }

        if (string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            return Rbac.AdminNational;
        }

        return r;
    }
}
