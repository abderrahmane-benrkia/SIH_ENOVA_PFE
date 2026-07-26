using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Admin;
using SIH_ENOVA_PFE.Services.Admissions;
using SIH_ENOVA_PFE.Services.ParkAuto;
using SIH_ENOVA_PFE.Services.Prestations;
using SIH_ENOVA_PFE.Services.Seed;
using SIH_ENOVA_PFE.Services.Menu;

namespace SIH_ENOVA_PFE.Services.Auth;

/// <summary>Réparation des données d'authentification et comptes de démonstration après migration.</summary>
public static class AuthDataBootstrap
{
    private const int AdministrationServiceId = 1;
    private const int UniteCentraleId = 1;
    private const int SaaUnitRegieId = 4;
    private const int SaaUnitSaaCoreId = 7;
    private const int AdminLocalRoleId = 1;
    private const int AdministratifRoleId = 2;
    private const int RegisseurRoleId = 8;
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

        if (await EnsureSaaRolesCatalogAsync(db, ct))
        {
            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear();
            logger.LogInformation("[AUTH_BOOTSTRAP] saa_roles_catalog_repaired");
        }

        if (await EnsureSaaUnitsCanonicalAsync(db, ct))
        {
            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear();
            logger.LogInformation("[AUTH_BOOTSTRAP] saa_units_canonical_repaired");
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

        var accompAdded = await TransferAccompanyingStaffBootstrap.EnsureAsync(db, logger, ct);
        if (accompAdded > 0)
        {
            db.ChangeTracker.Clear();
        }

        var catalogAdded = await PrestationCatalogBootstrap.EnsureAllEstablishmentsAsync(db, ct);
        if (catalogAdded > 0)
        {
            db.ChangeTracker.Clear();
            logger.LogInformation("[AUTH_BOOTSTRAP] prestation_catalog_ensured count={Count}", catalogAdded);
        }

        var payantDirectRepaired = await EnsurePayantDirectRegiePrestationsAsync(db, ct);
        if (payantDirectRepaired > 0)
        {
            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear();
            logger.LogInformation("[AUTH_BOOTSTRAP] payant_direct_regie_prestations count={Count}", payantDirectRepaired);
        }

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

        var userModulesChanged = await EnsureUserModuleAssignmentsAsync(db, ct);
        if (userModulesChanged)
        {
            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear();
            logger.LogInformation("[AUTH_BOOTSTRAP] user_modules_repaired");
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
            changed |= EnsureDemoPortalUnit(user);
            changed |= EnsureSaaRole(user);
        }

        return changed;
    }

    private static bool EnsureSaaRole(User user)
    {
        var u = user.Username.Trim();
        if (string.Equals(u, "agent_oujda", StringComparison.OrdinalIgnoreCase)
            && user.RoleId != AdministratifRoleId)
        {
            user.RoleId = AdministratifRoleId;
            return true;
        }

        if (string.Equals(u, "regie1", StringComparison.OrdinalIgnoreCase)
            && user.RoleId != RegisseurRoleId)
        {
            user.RoleId = RegisseurRoleId;
            return true;
        }

        return false;
    }

    private static bool EnsureDemoPortalUnit(User user)
    {
        var u = user.Username.Trim();
        if (string.Equals(u, "agent_oujda", StringComparison.OrdinalIgnoreCase)
            && user.HospitalUnitId != SaaUnitSaaCoreId)
        {
            user.HospitalUnitId = SaaUnitSaaCoreId;
            return true;
        }

        if (string.Equals(u, "regie1", StringComparison.OrdinalIgnoreCase)
            && user.HospitalUnitId != SaaUnitRegieId)
        {
            user.HospitalUnitId = SaaUnitRegieId;
            return true;
        }

        return false;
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

    private static async Task<bool> EnsureSaaUnitsCanonicalAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var changed = false;
        var canonicalById = new Dictionary<int, string>
        {
            [SaaUnitRegieId] = HospitalOrgLabels.SaaUnitRegie,
            [SaaUnitSaaCoreId] = HospitalOrgLabels.SaaUnitSaa,
            [38] = HospitalOrgLabels.SaaUnitRecouvrement,
            [39] = HospitalOrgLabels.SaaUnitRdv,
            [40] = HospitalOrgLabels.SaaLegacyArchivedAccueilUnitName,
        };

        foreach (var (id, name) in canonicalById)
        {
            var unit = await db.HospitalUnits.FirstOrDefaultAsync(u => u.Id == id, ct);
            if (unit is null || string.Equals(unit.Name, name, StringComparison.Ordinal))
            {
                continue;
            }

            unit.Name = name;
            changed = true;
        }

        return changed;
    }

    private static async Task<bool> EnsureSaaRolesCatalogAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var changed = false;

        changed |= await EnsureRegisseurRoleCanonicalAsync(db, ct);

        var agentRole = await db.Roles.FirstOrDefaultAsync(r => r.Id == AdministratifRoleId, ct);
        if (agentRole is not null && !string.Equals(agentRole.Name, "Administratif", StringComparison.Ordinal))
        {
            agentRole.Name = "Administratif";
            changed = true;
        }

        changed |= await RepairMisnamedSeedUserRolesAsync(db, ct);

        var regieUnitIds = await db.HospitalUnits.AsNoTracking()
            .Where(u =>
                u.Name == HospitalOrgLabels.SaaUnitRegie
                || u.Name == HospitalOrgLabels.SaaGuichetUnitDisplayName
                || u.Name == "Régie Centrale")
            .Select(u => u.Id)
            .ToListAsync(ct);

        if (regieUnitIds.Count > 0)
        {
            var misassigned = await db.Users
                .Where(u => u.HospitalUnitId != null && regieUnitIds.Contains(u.HospitalUnitId.Value)
                    && u.RoleId != RegisseurRoleId
                    && u.RoleId != AdminNationalRoleId
                    && u.RoleId != AdminLocalRoleId)
                .ToListAsync(ct);

            foreach (var u in misassigned)
            {
                u.RoleId = RegisseurRoleId;
                changed = true;
            }
        }

        var regieModuleUserIds = await db.UserModules.AsNoTracking()
            .Where(um => um.IsActive && um.ModuleId == ModuleAccessAuthorization.RegieModuleDatabaseId)
            .Select(um => um.UserId)
            .Distinct()
            .ToListAsync(ct);

        if (regieModuleUserIds.Count > 0)
        {
            var misassignedByModule = await db.Users
                .Where(u => regieModuleUserIds.Contains(u.Id)
                    && u.RoleId != RegisseurRoleId
                    && u.RoleId != AdminNationalRoleId
                    && u.RoleId != AdminLocalRoleId)
                .ToListAsync(ct);

            foreach (var u in misassignedByModule)
            {
                u.RoleId = RegisseurRoleId;
                changed = true;
            }
        }

        return changed;
    }

    /// <summary>Id 8 = Regisseur (seed EF). Répare si un autre rôle (ex. AideSoignant) occupe cet identifiant.</summary>
    private static async Task<bool> EnsureRegisseurRoleCanonicalAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var changed = false;
        var role8 = await db.Roles.FirstOrDefaultAsync(r => r.Id == RegisseurRoleId, ct);

        if (role8 is null)
        {
            db.Roles.Add(new Role { Id = RegisseurRoleId, Name = Rbac.Regisseur });
            return true;
        }

        if (string.Equals(role8.Name, Rbac.Regisseur, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var aideRole = await db.Roles.FirstOrDefaultAsync(
            r => r.Name == RbacAideSoignant.RoleName && r.Id != RegisseurRoleId,
            ct);
        if (aideRole is null)
        {
            aideRole = new Role { Name = RbacAideSoignant.RoleName };
            db.Roles.Add(aideRole);
            await db.SaveChangesAsync(ct);
            changed = true;
        }

        var aides = await db.Users
            .Where(u => u.RoleId == RegisseurRoleId && EF.Functions.Like(u.Username, "aide[_]%"))
            .ToListAsync(ct);
        foreach (var u in aides)
        {
            u.RoleId = aideRole.Id;
            changed = true;
        }

        role8.Name = Rbac.Regisseur;
        changed = true;
        return changed;
    }

    /// <summary>Comptes démo nationaux créés avec le mauvais libellé de rôle (id 8 historique).</summary>
    private static async Task<bool> RepairMisnamedSeedUserRolesAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var changed = false;

        var agents = await db.Users
            .Where(u => u.RoleId == RegisseurRoleId && EF.Functions.Like(u.Username, "agent[_]%"))
            .ToListAsync(ct);
        foreach (var u in agents)
        {
            u.RoleId = AdministratifRoleId;
            changed = true;
        }

        var facteurs = await db.Users
            .Where(u => u.RoleId == RegisseurRoleId && EF.Functions.Like(u.Username, "fact[_]%"))
            .ToListAsync(ct);
        foreach (var u in facteurs)
        {
            u.RoleId = PharmacienRoleId;
            changed = true;
        }

        var regieAccounts = await db.Users
            .Where(u => u.RoleId != RegisseurRoleId
                && (EF.Functions.Like(u.Username, "regie[_]%") || EF.Functions.Like(u.Username, "regie%")))
            .ToListAsync(ct);
        foreach (var u in regieAccounts)
        {
            if (u.RoleId is AdminNationalRoleId or AdminLocalRoleId)
            {
                continue;
            }

            u.RoleId = RegisseurRoleId;
            changed = true;
        }

        return changed;
    }

    /// <summary>Ajoute une prestation catalogue par défaut aux admissions payant direct sans lignes (file d'attente régie).</summary>
    private static async Task<int> EnsurePayantDirectRegiePrestationsAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var activeFactureAdmissionIds = await db.Factures.AsNoTracking()
            .Where(f =>
                f.Status == FactureStatuses.Generee
                || f.Status == FactureStatuses.PayeePartiellement
                || f.Status == FactureStatuses.Payee)
            .Select(f => f.PatientAdmissionId)
            .Distinct()
            .ToListAsync(ct);
        var activeSet = activeFactureAdmissionIds.ToHashSet();

        var admissions = await db.PatientAdmissions
            .Where(a =>
                a.DebtorType == AdmissionDebtorCategories.PayantDirect
                && a.AdmissionStatus != AdmissionWorkflowStatuses.Annulee
                && !activeSet.Contains(a.Id)
                && !db.AdmissionPrestations.Any(l => l.PatientAdmissionId == a.Id))
            .ToListAsync(ct);

        if (admissions.Count == 0)
        {
            return 0;
        }

        var repaired = 0;
        foreach (var admission in admissions)
        {
            var catalog = await db.PrestationCatalogs.AsNoTracking()
                .Where(p =>
                    p.EtablissementId == admission.EtablissementId
                    && p.ServiceHospitalId == admission.ServiceHospitalId
                    && p.IsActive)
                .OrderBy(p => p.Code)
                .FirstOrDefaultAsync(ct);

            if (catalog is null)
            {
                continue;
            }

            db.AdmissionPrestations.Add(new AdmissionPrestation
            {
                PatientAdmissionId = admission.Id,
                PrestationCatalogId = catalog.Id,
                Quantity = 1,
                UnitPrice = catalog.UnitPrice,
            });
            await db.SaveChangesAsync(ct);
            await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admission.Id, ct);
            repaired++;
        }

        return repaired;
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
        changed |= await EnsureRoleModuleLinksAsync(db, MedecinRoleId, new[] { 1, 6, 7 }, ct);
        changed |= await EnsureRoleModuleLinksAsync(db, InfirmierChefRoleId, new[] { 1, 5, 7, 9 }, ct);
        changed |= await EnsureRoleModuleLinksAsync(db, InfirmierRoleId, new[] { 1, 7 }, ct);
        changed |= await EnsureRoleModuleLinksAsync(db, PharmacienRoleId, new[] { 1, 5, 3, 2 }, ct);
        changed |= await EnsureRoleModuleLinksAsync(db, AdministratifRoleId, new[] { 1, 2, 3, 9, ParkAutoDataBootstrap.ParkAutoModuleId }, ct);
        changed |= await EnsureRoleModuleLinksAsync(db, RegisseurRoleId, new[] { 1, 4, 2, 3 }, ct);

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

    private static async Task<bool> EnsureUserModuleAssignmentsAsync(ApplicationDbContext db, CancellationToken ct)
    {
        if (!await db.Modules.AnyAsync(ct))
        {
            return false;
        }

        var officialModules = OfficialModuleCatalog.FilterAndOrder(
            await db.Modules.AsNoTracking().ToListAsync(ct)).ToList();

        var assignedBy = await db.Users.AsNoTracking()
            .Where(u => u.Username == "admin" || u.Username == "superadmin")
            .Select(u => u.Id)
            .FirstOrDefaultAsync(ct);

        if (assignedBy == 0)
        {
            assignedBy = 1;
        }

        var users = await db.Users
            .Include(u => u.Role)
            .Include(u => u.ServiceHospital)
            .Where(u => u.IsActive
                && u.RoleId != AdminNationalRoleId
                && u.RoleId != AdminLocalRoleId)
            .ToListAsync(ct);

        var changed = false;
        var now = DateTime.UtcNow;

        foreach (var user in users)
        {
            var expectedIds = MenuModuleAssignment.GetExpectedModuleIds(
                user.Role?.Name,
                user.ServiceHospital?.Name,
                officialModules);

            if (expectedIds.Count == 0)
            {
                continue;
            }

            var existingIds = await db.UserModules
                .Where(um => um.UserId == user.Id && um.IsActive)
                .Select(um => um.ModuleId)
                .ToListAsync(ct);

            foreach (var moduleId in expectedIds)
            {
                if (existingIds.Contains(moduleId))
                {
                    continue;
                }

                db.UserModules.Add(new UserModule
                {
                    UserId = user.Id,
                    ModuleId = moduleId,
                    IsActive = true,
                    AssignedAt = now,
                    AssignedByUserId = assignedBy,
                });
                changed = true;
            }

            if (user.RoleId == MedecinRoleId)
            {
                var rdvModuleId = officialModules
                    .FirstOrDefault(m => string.Equals(
                        OfficialModuleCatalog.NormalizeRoute(m.Route),
                        "/mod/rdv",
                        StringComparison.OrdinalIgnoreCase))
                    ?.Id;

                if (rdvModuleId is int rdvId)
                {
                    var strayRdv = await db.UserModules
                        .Where(um => um.UserId == user.Id && um.ModuleId == rdvId)
                        .ToListAsync(ct);

                    if (strayRdv.Count > 0)
                    {
                        db.UserModules.RemoveRange(strayRdv);
                        changed = true;
                    }
                }
            }
        }

        return changed;
    }

    private static bool IsRoleModuleDuplicate(DbUpdateException ex)
    {
        var message = ex.InnerException?.Message ?? ex.Message;
        return message.Contains("IX_RoleModules_RoleId_ModuleId", StringComparison.OrdinalIgnoreCase)
               || message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase);
    }
}
