using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Auth;
using SIH_ENOVA_PFE.Services.Security;

namespace SIH_ENOVA_PFE.Services.Seed;

/// <summary>Personnel accompagnant de démo — HP Oujda, service Neurologie (+ anesthésiste bloc).</summary>
public static class TransferAccompanyingStaffBootstrap
{
    private const string Marker = "ENOVA_NEURO_ACCOMP_V1";

    public static async Task<int> EnsureAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct = default)
    {
        var etab = await db.Etablissements.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Code == "HP_OUJDA" && e.IsActive && !e.IsDeleted, ct);
        if (etab is null)
        {
            logger.LogDebug("[TRANSFER_STAFF] HP_OUJDA not found");
            return 0;
        }

        var neuro = await db.ServiceHospitals.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Name == "Neurologie", ct);
        if (neuro is null)
        {
            logger.LogDebug("[TRANSFER_STAFF] Neurologie service not found");
            return 0;
        }

        var bloc = await db.ServiceHospitals.AsNoTracking()
            .Where(s => s.Name.Contains("Bloc") || s.Name.Contains("bloc") || s.Name.Contains("Anesth"))
            .OrderBy(s => s.Id)
            .FirstOrDefaultAsync(ct) ?? neuro;

        var unit = await db.HospitalUnits.AsNoTracking()
            .Where(u => u.ServiceHospitalId == neuro.Id)
            .OrderBy(u => u.Id)
            .Select(u => u.Id)
            .FirstOrDefaultAsync(ct);

        if (unit == 0)
        {
            unit = 1;
        }

        var aideRoleId = await EnsureAideSoignantRoleAsync(db, ct);
        var infRole = await db.Roles.AsNoTracking().FirstAsync(r => r.Name == Rbac.Infirmier, ct);
        var medRole = await db.Roles.AsNoTracking().FirstAsync(r => r.Name == Rbac.Medecin, ct);

        var added = 0;
        added += await EnsureUserAsync(db, "aide_neuro_fatima", "Fatima", "Zahraoui", aideRoleId, etab.Id, neuro.Id, unit, "AS-NEU-01", ct);
        added += await EnsureUserAsync(db, "aide_neuro_youssef", "Youssef", "Alaoui", aideRoleId, etab.Id, neuro.Id, unit, "AS-NEU-02", ct);
        added += await EnsureUserAsync(db, "inf_neuro_sanae", "Sanae", "Bennani", infRole.Id, etab.Id, neuro.Id, unit, "INF-NEU-01", ct);
        added += await EnsureUserAsync(db, "inf_neuro_omar", "Omar", "Tazi", infRole.Id, etab.Id, neuro.Id, unit, "INF-NEU-02", ct);
        added += await EnsureUserAsync(db, "anest_bloc_nadia", "Dr Nadia", "Cherkaoui", medRole.Id, etab.Id, bloc.Id, unit, "AN-BLOC-01", ct);

        if (added > 0)
        {
            await db.SaveChangesAsync(ct);
            logger.LogInformation("[TRANSFER_STAFF] neurologie_accompagnants_added count={Count} marker={Marker}", added, Marker);
        }

        return added;
    }

    private static async Task<int> EnsureAideSoignantRoleAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var existing = await db.Roles.FirstOrDefaultAsync(r => r.Name == RbacAideSoignant.RoleName, ct);
        if (existing is not null)
        {
            return existing.Id;
        }

        var role = new Role { Name = RbacAideSoignant.RoleName };
        db.Roles.Add(role);
        await db.SaveChangesAsync(ct);
        return role.Id;
    }

    private static async Task<int> EnsureUserAsync(
        ApplicationDbContext db,
        string username,
        string firstName,
        string lastName,
        int roleId,
        int etabId,
        int serviceId,
        int unitId,
        string cin,
        CancellationToken ct)
    {
        if (await db.Users.AnyAsync(u => u.Username == username, ct))
        {
            return 0;
        }

        db.Users.Add(new User
        {
            Username = username,
            PasswordHash = AuthSeedDefaults.InfPasswordHash,
            FirstName = firstName,
            LastName = lastName,
            FullName = $"{firstName} {lastName}",
            Cin = cin,
            Email = $"{username}@demo.esante.ma",
            RoleId = roleId,
            EtablissementId = etabId,
            ServiceHospitalId = serviceId,
            HospitalUnitId = unitId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        });
        return 1;
    }
}
