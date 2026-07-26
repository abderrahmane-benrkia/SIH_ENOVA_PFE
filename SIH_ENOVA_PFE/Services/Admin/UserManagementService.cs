using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Auth;
using SIH_ENOVA_PFE.Services.Security;

namespace SIH_ENOVA_PFE.Services.Admin;

public sealed record UserMgmtStats(int Total, int Actifs, int Inactifs, int ServicesCouverts);

public sealed record UserListDto(
    int Id,
    string DisplayName,
    string Username,
    string RoleName,
    string? ServiceName,
    string? UnitName,
    int ModulesCount,
    string? Email,
    bool IsActive);

public sealed record UserScope(
    int CurrentUserId,
    bool IsNationalAdmin,
    int? EtablissementId,
    bool ViewAllEstablishments);

public sealed class UserManagementService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    // Roles gérés par AdminLocal
    private static readonly HashSet<int> ManagedRoleIds = new()
    {
        2, // Administratif (SAA)
        8, // Regisseur
        3, // Medecin
        4, // InfirmierChef
        5, // Infirmier
        7, // Pharmacien
    };

    public UserManagementService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<(int? EtablissementId, string? RoleName)> GetUserContextAsync(int userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var u = await db.Users
            .AsNoTracking()
            .Include(x => x.Role)
            .FirstOrDefaultAsync(x => x.Id == userId, ct);

        return (u?.EtablissementId, u?.Role?.Name);
    }

    public async Task<IReadOnlyList<Role>> GetManagedRolesAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Roles
            .AsNoTracking()
            .Where(r => ManagedRoleIds.Contains(r.Id))
            .OrderBy(r => r.Name)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ServiceHospital>> GetServicesAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.ServiceHospitals
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<HospitalUnit>> GetUnitsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.HospitalUnits
            .AsNoTracking()
            .OrderBy(u => u.ServiceHospitalId)
            .ThenBy(u => u.Name)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Module>> GetModulesAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var rows = await db.Modules.AsNoTracking().ToListAsync(ct);
        return OfficialModuleCatalog.FilterAndOrder(rows);
    }

    public async Task<UserMgmtStats> GetStatsAsync(UserScope scope, string? search = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = ScopedUsersQuery(db, scope, search, tracking: false);

        var total = await q.CountAsync(ct);
        var actifs = await q.CountAsync(x => x.IsActive, ct);
        var inactifs = total - actifs;
        var services = await q.Where(x => x.ServiceHospitalId != null)
            .Select(x => x.ServiceHospitalId!.Value)
            .Distinct()
            .CountAsync(ct);

        return new UserMgmtStats(total, actifs, inactifs, services);
    }

    public async Task<IReadOnlyList<UserListDto>> SearchAsync(UserScope scope, string? search, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var q = ScopedUsersQuery(db, scope, search, tracking: false)
            .Include(x => x.Role)
            .Include(x => x.ServiceHospital)
            .Include(x => x.HospitalUnit)
            .OrderByDescending(x => x.IsActive)
            .ThenBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .Take(400);

        var rows = await q
            .Select(x => new UserListDto(
                x.Id,
                x.DisplayName,
                x.Username,
                x.Role != null ? x.Role.Name : "—",
                x.ServiceHospital != null ? x.ServiceHospital.Name : null,
                x.HospitalUnit != null ? x.HospitalUnit.Name : null,
                db.UserModules.Count(um => um.UserId == x.Id && um.IsActive),
                x.Email,
                x.IsActive))
            .ToListAsync(ct);

        return rows;
    }

    public async Task<User?> GetDetailsAsync(UserScope scope, int userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var user = await ScopedUsersQuery(db, scope, search: null, tracking: false)
            .Include(x => x.Role)
            .Include(x => x.ServiceHospital)
            .Include(x => x.HospitalUnit)
            .Include(x => x.UserModules)
            .FirstOrDefaultAsync(x => x.Id == userId, ct);

        return user;
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(UserScope scope, UserFormModel model, CancellationToken ct = default)
    {
        if (!CanWrite(scope, out var err))
        {
            return (false, err);
        }

        if (scope.EtablissementId is null || scope.EtablissementId.Value <= 0)
        {
            return (false, "Établissement introuvable pour votre session.");
        }

        if (!ManagedRoleIds.Contains(model.RoleId))
        {
            return (false, "Rôle non autorisé pour la gestion locale.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var username = (model.Username ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(username))
        {
            return (false, "Username invalide.");
        }

        var exists = await db.Users.AsNoTracking().AnyAsync(x => x.Username == username, ct);
        if (exists)
        {
            return (false, "Ce username est déjà utilisé.");
        }

        if (!await ValidateServiceUnitAsync(db, model.ServiceHospitalId, model.HospitalUnitId, ct))
        {
            return (false, "Service / unité incohérents.");
        }

        var modCheck = await ValidateModulesForServiceAsync(db, model.ServiceHospitalId, model.ModuleIds, ct);
        if (!modCheck.ok)
        {
            return (false, modCheck.err);
        }

        await NormalizeRegisseurAssignmentAsync(db, model, ct);

        var u = new User
        {
            Username = username,
            FirstName = (model.FirstName ?? string.Empty).Trim(),
            LastName = (model.LastName ?? string.Empty).Trim(),
            FullName = null,
            Cin = string.IsNullOrWhiteSpace(model.Cin) ? null : model.Cin.Trim(),
            Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim(),
            RoleId = model.RoleId,
            ServiceHospitalId = model.ServiceHospitalId,
            HospitalUnitId = model.HospitalUnitId,
            EtablissementId = scope.EtablissementId.Value,
            IsActive = model.IsActive,
            PasswordHash = AuthSeedDefaults.DefaultNewUserPasswordHash,
            MustChangePassword = true,
            PasswordChangedAt = null,
            CreatedAt = DateTime.UtcNow,
        };

        db.Users.Add(u);
        await db.SaveChangesAsync(ct);

        await SetUserModulesAsync(db, u.Id, model.ModuleIds, scope.CurrentUserId, ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(UserScope scope, UserFormModel model, CancellationToken ct = default)
    {
        if (!CanWrite(scope, out var err))
        {
            return (false, err);
        }

        if (model.Id is null || model.Id.Value <= 0)
        {
            return (false, "Identifiant utilisateur invalide.");
        }

        if (!ManagedRoleIds.Contains(model.RoleId))
        {
            return (false, "Rôle non autorisé pour la gestion locale.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var user = await ScopedUsersQuery(db, scope, search: null, tracking: true)
            .FirstOrDefaultAsync(x => x.Id == model.Id.Value, ct);

        if (user is null)
        {
            return (false, "Utilisateur introuvable ou hors périmètre.");
        }

        var username = (model.Username ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(username))
        {
            return (false, "Username invalide.");
        }

        var exists = await db.Users.AsNoTracking().AnyAsync(x => x.Username == username && x.Id != user.Id, ct);
        if (exists)
        {
            return (false, "Ce username est déjà utilisé.");
        }

        if (!await ValidateServiceUnitAsync(db, model.ServiceHospitalId, model.HospitalUnitId, ct))
        {
            return (false, "Service / unité incohérents.");
        }

        var modCheck = await ValidateModulesForServiceAsync(db, model.ServiceHospitalId, model.ModuleIds, ct);
        if (!modCheck.ok)
        {
            return (false, modCheck.err);
        }

        await NormalizeRegisseurAssignmentAsync(db, model, ct);

        user.Username = username;
        user.FirstName = (model.FirstName ?? string.Empty).Trim();
        user.LastName = (model.LastName ?? string.Empty).Trim();
        user.FullName = null;
        user.Cin = string.IsNullOrWhiteSpace(model.Cin) ? null : model.Cin.Trim();
        user.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        user.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
        user.RoleId = model.RoleId;
        user.ServiceHospitalId = model.ServiceHospitalId;
        user.HospitalUnitId = model.HospitalUnitId;
        user.IsActive = model.IsActive;

        await db.SaveChangesAsync(ct);
        await SetUserModulesAsync(db, user.Id, model.ModuleIds, scope.CurrentUserId, ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ToggleActiveAsync(UserScope scope, int userId, CancellationToken ct = default)
    {
        if (!CanWrite(scope, out var err))
        {
            return (false, err);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var user = await ScopedUsersQuery(db, scope, search: null, tracking: true).FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (user is null)
        {
            return (false, "Utilisateur introuvable ou hors périmètre.");
        }

        user.IsActive = !user.IsActive;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ResetPasswordAsync(UserScope scope, int userId, CancellationToken ct = default)
    {
        if (!CanWrite(scope, out var err))
        {
            return (false, err);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var user = await ScopedUsersQuery(db, scope, search: null, tracking: true).FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (user is null)
        {
            return (false, "Utilisateur introuvable ou hors périmètre.");
        }

        user.PasswordHash = AuthSeedDefaults.DefaultNewUserPasswordHash;
        user.MustChangePassword = true;
        user.PasswordChangedAt = null;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    private static bool CanWrite(UserScope scope, out string? error)
    {
        // AdminNational : autoriser l’édition uniquement en mode périmètre (pas en "voir tous").
        if (scope.IsNationalAdmin && scope.ViewAllEstablishments)
        {
            error = "En mode « voir tous », l’édition est désactivée. Désactivez « voir tous » pour éditer un établissement ciblé.";
            return false;
        }

        error = null;
        return true;
    }

    private static IQueryable<User> ScopedUsersQuery(ApplicationDbContext db, UserScope scope, string? search, bool tracking)
    {
        var q = db.Users.AsQueryable();

        // Périmètre établissement (AdminLocal strict)
        if (!scope.IsNationalAdmin)
        {
            if (scope.EtablissementId is null)
            {
                return q.Where(_ => false);
            }
            q = q.Where(x => x.EtablissementId == scope.EtablissementId);
        }
        else
        {
            if (!scope.ViewAllEstablishments && scope.EtablissementId is not null)
            {
                q = q.Where(x => x.EtablissementId == scope.EtablissementId);
            }
        }

        // Exclure les comptes sensibles (AdminNational/AdminLocal)
        q = q.Where(x => ManagedRoleIds.Contains(x.RoleId));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(x =>
                x.Username.Contains(s) ||
                x.FirstName.Contains(s) ||
                x.LastName.Contains(s) ||
                (x.Email != null && x.Email.Contains(s)) ||
                (x.Cin != null && x.Cin.Contains(s)));
        }

        return tracking ? q : q.AsNoTracking();
    }

    private static async Task NormalizeRegisseurAssignmentAsync(
        ApplicationDbContext db,
        UserFormModel model,
        CancellationToken ct)
    {
        const int regisseurRoleId = 8;
        var needsRegisseur = model.ModuleIds.Contains(ModuleAccessAuthorization.RegieModuleDatabaseId);

        if (!needsRegisseur && model.HospitalUnitId is int unitId)
        {
            var unitName = await db.HospitalUnits.AsNoTracking()
                .Where(u => u.Id == unitId)
                .Select(u => u.Name)
                .FirstOrDefaultAsync(ct);
            needsRegisseur = HospitalOrgLabels.IsSaaGuichetUnit(unitName);
        }

        if (needsRegisseur)
        {
            model.RoleId = regisseurRoleId;
        }
    }

    private static async Task<bool> ValidateServiceUnitAsync(ApplicationDbContext db, int? serviceId, int? unitId, CancellationToken ct)
    {
        if (serviceId is null)
        {
            return unitId is null;
        }

        var serviceOk = await db.ServiceHospitals.AsNoTracking().AnyAsync(x => x.Id == serviceId.Value, ct);
        if (!serviceOk)
        {
            return false;
        }

        if (unitId is null)
        {
            return true;
        }

        return await db.HospitalUnits.AsNoTracking()
            .AnyAsync(x => x.Id == unitId.Value && x.ServiceHospitalId == serviceId.Value, ct);
    }

    private static async Task<(bool ok, string? err)> ValidateModulesForServiceAsync(
        ApplicationDbContext db,
        int? serviceHospitalId,
        IReadOnlyList<int> moduleIds,
        CancellationToken ct)
    {
        var ids = moduleIds?.Distinct().ToList() ?? new List<int>();
        if (ids.Count == 0)
        {
            return (true, null);
        }

        string? svcName = null;
        if (serviceHospitalId is not null)
        {
            svcName = await db.ServiceHospitals.AsNoTracking()
                .Where(s => s.Id == serviceHospitalId.Value)
                .Select(s => s.Name)
                .FirstOrDefaultAsync(ct);
        }

        var allMods = await db.Modules.AsNoTracking().ToListAsync(ct);
        var official = OfficialModuleCatalog.FilterAndOrder(allMods).ToList();
        if (!ids.All(mid => official.Any(o => o.Id == mid)))
        {
            return (false, "Seuls les modules métier officiels peuvent être attribués.");
        }

        if (!HospitalServiceModulePolicy.AreModulesAllowedForService(svcName, ids, official))
        {
            return (false, "Les modules sélectionnés ne correspondent pas au service choisi.");
        }

        return (true, null);
    }

    private static async Task SetUserModulesAsync(ApplicationDbContext db, int userId, IReadOnlyList<int> moduleIds, int assignedByUserId, CancellationToken ct)
    {
        var ids = moduleIds?.Distinct().ToList() ?? new List<int>();

        var existing = await db.UserModules.Where(x => x.UserId == userId).ToListAsync(ct);
        db.UserModules.RemoveRange(existing);

        var now = DateTime.UtcNow;
        foreach (var mid in ids)
        {
            db.UserModules.Add(new UserModule
            {
                UserId = userId,
                ModuleId = mid,
                IsActive = true,
                AssignedAt = now,
                AssignedByUserId = assignedByUserId,
            });
        }

        await db.SaveChangesAsync(ct);
    }
}

