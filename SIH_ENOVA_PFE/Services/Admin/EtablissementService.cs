using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Admin;

public sealed class EtablissementService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public EtablissementService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    private static IQueryable<Etablissement> ActiveSet(DbSet<Etablissement> set) =>
        set.AsQueryable().Where(e => !e.IsDeleted);

    public async Task<IReadOnlyList<Etablissement>> GetAllAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await ActiveSet(db.Etablissements)
            .OrderBy(e => e.Name)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Etablissement>> SearchAsync(string? search, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = ActiveSet(db.Etablissements).AsNoTracking();
        var term = (search ?? string.Empty).Trim();
        if (term.Length > 0)
        {
            var pattern = $"%{term}%";
            q = q.Where(e =>
                EF.Functions.Like(e.Name, pattern)
                || EF.Functions.Like(e.Code, pattern)
                || (e.City != null && EF.Functions.Like(e.City, pattern)));
        }

        return await q.OrderBy(e => e.Name).ToListAsync(ct);
    }

    public async Task<Etablissement?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await ActiveSet(db.Etablissements).AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(Etablissement entity, CancellationToken ct = default)
    {
        entity.IsDeleted = false;
        entity.DeletedAt = null;
        entity.Name = entity.Name.Trim();
        entity.Code = entity.Code.Trim();

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var exists = await db.Etablissements.AnyAsync(
            e => !e.IsDeleted && e.Code == entity.Code,
            ct);
        if (exists)
        {
            return (false, "Ce code est déjà utilisé par un autre établissement.");
        }

        db.Etablissements.Add(entity);
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(Etablissement entity, CancellationToken ct = default)
    {
        entity.Name = entity.Name.Trim();
        entity.Code = entity.Code.Trim();

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var current = await db.Etablissements.FirstOrDefaultAsync(e => e.Id == entity.Id && !e.IsDeleted, ct);
        if (current is null)
        {
            return (false, "Établissement introuvable.");
        }

        var duplicate = await db.Etablissements.AnyAsync(
            e => !e.IsDeleted && e.Id != entity.Id && e.Code == entity.Code,
            ct);
        if (duplicate)
        {
            return (false, "Ce code est déjà utilisé par un autre établissement.");
        }

        current.Name = entity.Name;
        current.Code = entity.Code;
        current.City = entity.City;
        current.Type = entity.Type;
        current.Address = entity.Address;
        current.Phone = entity.Phone;
        current.IsActive = entity.IsActive;

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var e = await db.Etablissements.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
        if (e is null)
        {
            return false;
        }

        e.IsActive = !e.IsActive;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var e = await db.Etablissements.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
        if (e is null)
        {
            return false;
        }

        e.IsDeleted = true;
        e.DeletedAt = DateTime.UtcNow;
        e.IsActive = false;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<EtablissementStats> GetStatsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var list = await ActiveSet(db.Etablissements).AsNoTracking().Select(e => new { e.IsActive }).ToListAsync(ct);
        var total = list.Count;
        var active = list.Count(x => x.IsActive);
        return new EtablissementStats(total, active, total - active);
    }
}

public readonly record struct EtablissementStats(int Total, int Actifs, int Inactifs);
