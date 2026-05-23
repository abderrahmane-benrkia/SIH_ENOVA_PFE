using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admin;
using SIH_ENOVA_PFE.Services.ParkAuto;
using SIH_ENOVA_PFE.Services.Seed;

namespace SIH_ENOVA_PFE.Services.Auth;

/// <summary>Repairs auth reference data and guaranteed login accounts after migrations or DB resets.</summary>
public static class AuthDataBootstrap
{
    private const int AdministrationServiceId = 1;
    private const int UniteCentraleId = 1;
    private const int AdminLocalRoleId = 1;
    private const int AdministratifRoleId = 2;
    private const int MedecinRoleId = 3;
    private const int InfirmierChefRoleId = 4;
    private const int InfirmierRoleId = 5;
    private const int AdminNationalRoleId = 6;
    private const int PharmacienRoleId = 7;
    private const int OujdaEtablissementId = 1;

    private static readonly string[] AdminPasswordUsernames =
    [
        "admin",
        "superadmin",
        "admin_oujda",
        "admin_tanger",
        "admin_rabat",
    ];

    private static readonly string[] TestPasswordUsernames =
    [
        "medecin1",
        "infirmierchef1",
        "regie1",
        "pharma1",
        "infirmier1",
        "med_oujda",
        "inf_oujda",
        "agent_oujda",
    ];

    public static async Task EnsureAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct = default)
    {
        if (!await db.Database.CanConnectAsync(ct))
        {
            logger.LogWarning("[AUTH_BOOTSTRAP] database_unreachable");
            return;
        }

        await db.Database.MigrateAsync(ct);
        db.ChangeTracker.Clear();

        if (!await db.Roles.AnyAsync(ct))
        {
            logger.LogWarning("[AUTH_BOOTSTRAP] no_roles — apply EF migrations");
            return;
        }

        if (!await db.ServiceHospitals.AnyAsync(s => s.Id == AdministrationServiceId, ct))
        {
            logger.LogWarning("[AUTH_BOOTSTRAP] missing ServiceHospital id={Id}", AdministrationServiceId);
            return;
        }

        if (!await db.HospitalUnits.AnyAsync(u => u.Id == UniteCentraleId, ct))
        {
            logger.LogWarning("[AUTH_BOOTSTRAP] missing HospitalUnit id={Id}", UniteCentraleId);
            return;
        }

        var usersChanged = false;

        usersChanged |= await RepairAdminAccountsAsync(db, ct);
        usersChanged |= await RepairTestAccountsAsync(db, ct);
        usersChanged |= await EnsureGuaranteedAdminAsync(db, ct);

        if (usersChanged)
        {
            await db.SaveChangesAsync(ct);
            logger.LogInformation("[AUTH_BOOTSTRAP] auth_users_repaired");
        }
        else
        {
            logger.LogDebug("[AUTH_BOOTSTRAP] auth_users_ok");
        }

        db.ChangeTracker.Clear();

        await ParkAutoDataBootstrap.EnsureAsync(db, logger, ct);
        db.ChangeTracker.Clear();

        var nationalDemo = await NationalDemoDataBootstrap.EnsureAsync(db, logger, ct);
        db.ChangeTracker.Clear();
        logger.LogInformation(
            "[AUTH_BOOTSTRAP] national_demo users={Users} patients={Patients} total={Total}",
            nationalDemo.UsersCreated,
            nationalDemo.PatientsCreated,
            nationalDemo.TotalRecords);

        var roleModulesChanged = await EnsureRoleModulesAsync(db, ct);
        if (roleModulesChanged)
        {
            try
            {
                await db.SaveChangesAsync(ct);
                logger.LogInformation("[AUTH_BOOTSTRAP] role_modules_repaired");
            }
            catch (DbUpdateException ex) when (IsRoleModuleDuplicate(ex))
            {
                db.ChangeTracker.Clear();
                logger.LogWarning(ex, "[AUTH_BOOTSTRAP] role_modules_duplicate_skipped");
            }
        }
    }

    private static async Task<bool> RepairAdminAccountsAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var changed = false;
        var hash = AuthSeedDefaults.AdminPasswordHash;

        foreach (var username in AdminPasswordUsernames)
        {
            var user = await FindUserAsync(db, username, ct);
            if (user is null)
            {
                continue;
            }

            changed |= ApplyAdminProfile(user, hash);
        }

        return changed;
    }

    private static async Task<bool> RepairTestAccountsAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var changed = false;
        var hash = AuthSeedDefaults.TestPasswordHash;

        foreach (var username in TestPasswordUsernames)
        {
            var user = await FindUserAsync(db, username, ct);
            if (user is null)
            {
                continue;
            }

            if (!string.Equals(user.PasswordHash, hash, StringComparison.Ordinal))
            {
                user.PasswordHash = hash;
                changed = true;
            }

            if (!user.IsActive)
            {
                user.IsActive = true;
                changed = true;
            }

            changed |= EnsureServiceUnit(user);
        }

        return changed;
    }

    private static async Task<bool> EnsureGuaranteedAdminAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var hash = AuthSeedDefaults.AdminPasswordHash;
        var user = await FindUserAsync(db, "admin", ct);

        if (user is not null)
        {
            return ApplyAdminProfile(user, hash);
        }

        if (!await db.Roles.AnyAsync(r => r.Id == AdminLocalRoleId, ct))
        {
            return false;
        }

        db.Users.Add(new User
        {
            Username = "admin",
            FirstName = "Administrator",
            LastName = "Système",
            FullName = "Administrator",
            RoleId = AdminLocalRoleId,
            IsActive = true,
            PasswordHash = hash,
            ServiceHospitalId = AdministrationServiceId,
            HospitalUnitId = UniteCentraleId,
            EtablissementId = OujdaEtablissementId,
            CreatedAt = DateTime.UtcNow,
        });

        return true;
    }

    private static bool ApplyAdminProfile(User user, string hash)
    {
        var changed = false;

        if (!string.Equals(user.PasswordHash, hash, StringComparison.Ordinal))
        {
            user.PasswordHash = hash;
            changed = true;
        }

        if (!user.IsActive)
        {
            user.IsActive = true;
            changed = true;
        }

        var roleId = string.Equals(user.Username, "superadmin", StringComparison.OrdinalIgnoreCase)
            ? AdminNationalRoleId
            : AdminLocalRoleId;

        if (user.RoleId != roleId)
        {
            user.RoleId = roleId;
            changed = true;
        }

        if (user.ServiceHospitalId != AdministrationServiceId)
        {
            user.ServiceHospitalId = AdministrationServiceId;
            changed = true;
        }

        if (user.HospitalUnitId != UniteCentraleId)
        {
            user.HospitalUnitId = UniteCentraleId;
            changed = true;
        }

        if (user.EtablissementId is null && !string.Equals(user.Username, "superadmin", StringComparison.OrdinalIgnoreCase))
        {
            user.EtablissementId = OujdaEtablissementId;
            changed = true;
        }

        return changed;
    }

    private static bool EnsureServiceUnit(User user)
    {
        if (user.ServiceHospitalId is not null && user.HospitalUnitId is not null)
        {
            return false;
        }

        user.ServiceHospitalId ??= AdministrationServiceId;
        user.HospitalUnitId ??= UniteCentraleId;
        return true;
    }

    private static Task<User?> FindUserAsync(ApplicationDbContext db, string username, CancellationToken ct)
    {
        var normalized = username.Trim().ToLowerInvariant();
        return db.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == normalized, ct);
    }

    private static async Task<bool> EnsureRoleModulesAsync(ApplicationDbContext db, CancellationToken ct)
    {
        if (!await db.Modules.AnyAsync(ct))
        {
            return false;
        }

        var changed = false;
        var allOfficial = OfficialModuleCatalog.OfficialDatabaseIds;

        changed |= await EnsureRoleModuleLinksAsync(db, AdminNationalRoleId, allOfficial, ct);
        changed |= await EnsureRoleModuleLinksAsync(db, AdminLocalRoleId, allOfficial, ct);
        changed |= await EnsureRoleModuleLinksAsync(db, MedecinRoleId, new[] { 1, 6, 7, 9, ParkAutoDataBootstrap.ParkAutoModuleId }, ct);
        changed |= await EnsureRoleModuleLinksAsync(db, InfirmierChefRoleId, new[] { 1, 5, 7, 9, ParkAutoDataBootstrap.ParkAutoModuleId }, ct);
        changed |= await EnsureRoleModuleLinksAsync(db, InfirmierRoleId, new[] { 1, 7, 11, ParkAutoDataBootstrap.ParkAutoModuleId }, ct);
        changed |= await EnsureRoleModuleLinksAsync(db, PharmacienRoleId, new[] { 1, 5, 3, 2 }, ct);
        changed |= await EnsureRoleModuleLinksAsync(db, AdministratifRoleId, new[] { 1, 4, 2, 3, 9, ParkAutoDataBootstrap.ParkAutoModuleId }, ct);

        return changed;
    }

    private static async Task<bool> EnsureRoleModuleLinksAsync(
        ApplicationDbContext db,
        int roleId,
        IEnumerable<int> moduleIds,
        CancellationToken ct)
    {
        if (!await db.Roles.AnyAsync(r => r.Id == roleId, ct))
        {
            return false;
        }

        var changed = false;

        foreach (var moduleId in moduleIds.Distinct())
        {
            if (!await db.Modules.AnyAsync(m => m.Id == moduleId, ct))
            {
                continue;
            }

            if (await RoleModuleLinkExistsAsync(db, roleId, moduleId, ct))
            {
                continue;
            }

            db.RoleModules.Add(new RoleModule
            {
                RoleId = roleId,
                ModuleId = moduleId,
            });
            changed = true;
        }

        return changed;
    }

    private static Task<bool> RoleModuleLinkExistsAsync(
        ApplicationDbContext db,
        int roleId,
        int moduleId,
        CancellationToken ct)
    {
        if (db.RoleModules.Local.Any(x => x.RoleId == roleId && x.ModuleId == moduleId))
        {
            return Task.FromResult(true);
        }

        return db.RoleModules.AnyAsync(x =>
            x.RoleId == roleId &&
            x.ModuleId == moduleId,
            ct);
    }

    private static bool IsRoleModuleDuplicate(DbUpdateException ex)
    {
        var message = ex.InnerException?.Message ?? ex.Message;
        return message.Contains("IX_RoleModules_RoleId_ModuleId", StringComparison.OrdinalIgnoreCase)
               || message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase);
    }
}
