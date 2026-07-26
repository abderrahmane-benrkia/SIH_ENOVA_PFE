using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admin;

namespace SIH_ENOVA_PFE.Services.Auth;

/// <summary>Applique l'expiration (90 j) et prépare l'état utilisateur avant connexion.</summary>
public sealed class PasswordExpirationService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public PasswordExpirationService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public PasswordExpirationStatus Evaluate(User user) =>
        PasswordExpirationPolicy.Evaluate(user.PasswordChangedAt, user.CreatedAt, user.MustChangePassword);

    /// <summary>Si le mot de passe est expiré, active <see cref="User.MustChangePassword"/> en base.</summary>
    public async Task<User> EnsureExpirationEnforcedAsync(int userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, ct);
        if (user is null)
        {
            throw new InvalidOperationException($"Utilisateur {userId} introuvable.");
        }

        return await EnsureExpirationEnforcedAsync(user, db, ct);
    }

    public async Task<User> EnsureExpirationEnforcedAsync(User user, ApplicationDbContext db, CancellationToken ct = default)
    {
        if (!PasswordExpirationPolicy.TracksPasswordAge(user.MustChangePassword, user.PasswordChangedAt))
        {
            return user;
        }

        var status = Evaluate(user);
        if (status.IsExpired)
        {
            user.MustChangePassword = true;
            await db.SaveChangesAsync(ct);
        }

        return user;
    }
}
