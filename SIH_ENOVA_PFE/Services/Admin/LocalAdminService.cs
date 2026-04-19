using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Security;

namespace SIH_ENOVA_PFE.Services.Admin;

public sealed record LocalAdminListDto(
    int Id,
    string DisplayName,
    string Username,
    string? EtablissementName,
    string? Email,
    string? Phone,
    bool IsActive,
    DateTime? LastLogin);

public sealed record LocalAdminStats(int Total, int Actifs, int Inactifs, int EtablissementsCouverts);

public sealed class LocalAdminService
{
    public const int AdminLocalRoleId = 1;

    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public LocalAdminService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<LocalAdminStats> GetStatsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.Users.AsNoTracking().Where(u => u.RoleId == AdminLocalRoleId);
        var list = await q.Select(u => new { u.IsActive, u.EtablissementId }).ToListAsync(ct);
        var total = list.Count;
        var actifs = list.Count(x => x.IsActive);
        var couverts = list.Where(x => x.EtablissementId != null).Select(x => x.EtablissementId!.Value).Distinct().Count();
        return new LocalAdminStats(total, actifs, total - actifs, couverts);
    }

    public async Task<IReadOnlyList<LocalAdminListDto>> GetAllAsync(CancellationToken ct = default) =>
        await SearchAsync(null, ct);

    public async Task<IReadOnlyList<LocalAdminListDto>> SearchAsync(string? search, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var term = (search ?? string.Empty).Trim();
        IQueryable<User> q = db.Users
            .AsNoTracking()
            .Include(u => u.Etablissement)
            .Where(u => u.RoleId == AdminLocalRoleId);

        if (term.Length > 0)
        {
            var p = $"%{term}%";
            q = q.Where(u =>
                EF.Functions.Like(u.Username, p)
                || EF.Functions.Like(u.FirstName, p)
                || EF.Functions.Like(u.LastName, p)
                || (u.Email != null && EF.Functions.Like(u.Email, p))
                || (u.Etablissement != null && EF.Functions.Like(u.Etablissement.Name, p)));
        }

        var users = await q
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .Select(u => new
            {
                u.Id,
                u.FirstName,
                u.LastName,
                u.Username,
                EtabName = u.Etablissement != null ? u.Etablissement.Name : null,
                u.Email,
                u.Phone,
                u.IsActive,
            })
            .ToListAsync(ct);

        var ids = users.Select(u => u.Id).ToList();
        var lastByUser = await db.LoginHistories
            .AsNoTracking()
            .Where(l => ids.Contains(l.UserId))
            .GroupBy(l => l.UserId)
            .Select(g => new { UserId = g.Key, Last = g.Max(x => x.LoginDate) })
            .ToDictionaryAsync(x => x.UserId, x => (DateTime?)x.Last, ct);

        return users.Select(u => new LocalAdminListDto(
            u.Id,
            $"{u.FirstName} {u.LastName}".Trim(),
            u.Username,
            u.EtabName,
            u.Email,
            u.Phone,
            u.IsActive,
            lastByUser.GetValueOrDefault(u.Id))).ToList();
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Users
            .AsNoTracking()
            .Include(u => u.Etablissement)
            .FirstOrDefaultAsync(u => u.Id == id && u.RoleId == AdminLocalRoleId, ct);
    }

    public async Task<bool> UsernameExistsAsync(string username, int? exceptUserId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var u = username.Trim();
        var q = db.Users.Where(x => x.Username == u);
        if (exceptUserId is not null)
        {
            q = q.Where(x => x.Id != exceptUserId.Value);
        }

        return await q.AnyAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(User entity, string plainPassword, CancellationToken ct = default)
    {
        if (!PasswordRules.IsStrong(plainPassword))
        {
            return (false, PasswordRules.RequirementsHint);
        }

        entity.RoleId = AdminLocalRoleId;
        entity.PasswordHash = PasswordHasher.Hash(plainPassword);
        entity.Username = entity.Username.Trim();
        entity.FirstName = entity.FirstName.Trim();
        entity.LastName = entity.LastName.Trim();
        entity.Email = string.IsNullOrWhiteSpace(entity.Email) ? null : entity.Email.Trim();
        entity.Phone = string.IsNullOrWhiteSpace(entity.Phone) ? null : entity.Phone.Trim();
        entity.FullName = $"{entity.FirstName} {entity.LastName}".Trim();
        entity.CreatedAt = DateTime.UtcNow;

        if (entity.EtablissementId is null || entity.EtablissementId <= 0)
        {
            return (false, "L’établissement est obligatoire.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await UsernameExistsAsync(entity.Username, null, ct))
        {
            return (false, "Cet identifiant est déjà utilisé.");
        }

        db.Users.Add(entity);
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(
        int id,
        string firstName,
        string lastName,
        string username,
        string? email,
        string? phone,
        int etablissementId,
        bool isActive,
        string? newPasswordPlain,
        CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var u = await db.Users.FirstOrDefaultAsync(x => x.Id == id && x.RoleId == AdminLocalRoleId, ct);
        if (u is null)
        {
            return (false, "Administrateur introuvable.");
        }

        var un = username.Trim();
        if (await db.Users.AnyAsync(x => x.Username == un && x.Id != id, ct))
        {
            return (false, "Cet identifiant est déjà utilisé.");
        }

        u.FirstName = firstName.Trim();
        u.LastName = lastName.Trim();
        u.FullName = $"{u.FirstName} {u.LastName}".Trim();
        u.Username = un;
        u.Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        u.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        u.EtablissementId = etablissementId;
        u.IsActive = isActive;

        if (!string.IsNullOrEmpty(newPasswordPlain))
        {
            if (!PasswordRules.IsStrong(newPasswordPlain))
            {
                return (false, PasswordRules.RequirementsHint);
            }

            u.PasswordHash = PasswordHasher.Hash(newPasswordPlain);
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ResetPasswordAsync(int id, string newPasswordPlain, CancellationToken ct = default)
    {
        if (!PasswordRules.IsStrong(newPasswordPlain))
        {
            return (false, PasswordRules.RequirementsHint);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var u = await db.Users.FirstOrDefaultAsync(x => x.Id == id && x.RoleId == AdminLocalRoleId, ct);
        if (u is null)
        {
            return (false, "Administrateur introuvable.");
        }

        u.PasswordHash = PasswordHasher.Hash(newPasswordPlain);
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<bool> ToggleActiveAsync(int id, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var u = await db.Users.FirstOrDefaultAsync(x => x.Id == id && x.RoleId == AdminLocalRoleId, ct);
        if (u is null)
        {
            return false;
        }

        u.IsActive = !u.IsActive;
        await db.SaveChangesAsync(ct);
        return true;
    }
}
