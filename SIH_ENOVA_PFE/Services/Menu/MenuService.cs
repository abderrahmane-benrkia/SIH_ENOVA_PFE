using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;

namespace SIH_ENOVA_PFE.Services.Menu;

public class MenuService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public MenuService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    /// <summary>
    /// Retourne les modules accessibles selon Service / Unité / Rôle en base.
    /// </summary>
    public async Task<IReadOnlyList<MenuModuleDefinition>> GetModulesForUserAsync(int userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var user = await db.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .Include(u => u.ServiceHospital)
            .Include(u => u.HospitalUnit)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);

        if (user is null)
        {
            return Array.Empty<MenuModuleDefinition>();
        }

        var roleName = NormalizeRole(user.Role?.Name);
        var serviceName = (user.ServiceHospital?.Name ?? string.Empty).Trim();
        var unitName = (user.HospitalUnit?.Name ?? string.Empty).Trim();

        if (NameEquals(roleName, "Admin"))
        {
            return MenuCatalog.AllInOrder.ToList();
        }

        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // —— Service SAA ——
        if (NameEquals(serviceName, "SAA"))
        {
            if (NameEquals(unitName, "SAA"))
            {
                ids.Add("facturation");
            }
            else if (NameEquals(unitName, "Régie"))
            {
                ids.Add("regie");
                ids.Add("facturation");
                ids.Add("tableaux-bi");
            }
        }

        // —— Service Médecin ——
        else if (NameEquals(serviceName, "Médecin"))
        {
            if (IsMedecinRole(roleName))
            {
                ids.Add("dossier-consultation");
                ids.Add("hospitalisation");
            }
            else if (NameEquals(roleName, "Infirmier Chef"))
            {
                ids.Add("hospitalisation");
                ids.Add("pharmacie");
            }
            else if (NameEquals(roleName, "Infirmier"))
            {
                ids.Add("hospitalisation");
            }
        }

        // —— Service Chirurgie ——
        else if (NameEquals(serviceName, "Chirurgie"))
        {
            if (IsMedecinRole(roleName))
            {
                ids.Add("dossier-consultation");
                ids.Add("hospitalisation");
            }
            else if (NameEquals(roleName, "Infirmier Chef"))
            {
                ids.Add("hospitalisation");
                ids.Add("pharmacie");
            }
            else if (NameEquals(roleName, "Infirmier"))
            {
                ids.Add("hospitalisation");
            }
        }

        // —— Service Pharmacie ——
        else if (NameEquals(serviceName, "Pharmacie"))
        {
            ids.Add("pharmacie");
        }

        // —— Agent : accès opérationnel large si aucune règle spécifique ——
        else if (NameEquals(roleName, "Agent") && ids.Count == 0)
        {
            ids.Add("planification");
            ids.Add("tableaux-bi");
            ids.Add("recouvrement");
        }

        return MenuCatalog.Resolve(ids);
    }

    private static bool IsMedecinRole(string roleName) =>
        NameEquals(roleName, "Médecin") || NameEquals(roleName, "Doctor");

    private static string NormalizeRole(string? name)
    {
        var n = (name ?? string.Empty).Trim();
        return n;
    }

    private static bool NameEquals(string? a, string b) =>
        string.Equals((a ?? string.Empty).Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
}
