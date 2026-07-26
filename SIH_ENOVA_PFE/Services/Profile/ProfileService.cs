using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Services.Admin;
using SIH_ENOVA_PFE.Services.Auth;
using SIH_ENOVA_PFE.Services.Security;

namespace SIH_ENOVA_PFE.Services.Profile;

public sealed record UserProfileDto(
    string FirstName,
    string LastName,
    string Username,
    string? ServiceName,
    string? UnitName,
    string? RoleName);

public sealed class ProfileService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly AuthSessionRefreshService _sessionRefresh;
    private readonly ILogger<ProfileService> _logger;

    public ProfileService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        AuthSessionRefreshService sessionRefresh,
        ILogger<ProfileService> logger)
    {
        _dbFactory = dbFactory;
        _sessionRefresh = sessionRefresh;
        _logger = logger;
    }

    public async Task<UserProfileDto?> GetProfileAsync(int userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var u = await db.Users.AsNoTracking()
            .Include(x => x.Role)
            .Include(x => x.ServiceHospital)
            .Include(x => x.HospitalUnit)
            .FirstOrDefaultAsync(x => x.Id == userId, ct);

        if (u is null)
        {
            return null;
        }

        return new UserProfileDto(
            u.FirstName,
            u.LastName,
            u.Username,
            u.ServiceHospital?.Name,
            u.HospitalUnit?.Name,
            u.Role?.Name);
    }

    public async Task<(bool Ok, string? Error)> ChangePasswordAsync(
        int userId,
        string currentPassword,
        string newPassword,
        string confirmPassword,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(currentPassword))
        {
            return (false, "Le mot de passe actuel est obligatoire.");
        }

        if (PasswordRules.IsReservedInitialPassword(newPassword))
        {
            return (false, PasswordRules.ReservedInitialPasswordHint);
        }

        if (!PasswordRules.IsStrong(newPassword))
        {
            return (false, PasswordRules.RequirementsHint);
        }

        if (!string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
        {
            return (false, "La confirmation ne correspond pas au nouveau mot de passe.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var u = await db.Users.FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (u is null)
        {
            return (false, "Utilisateur introuvable.");
        }

        var storedFmt = PasswordHasher.DescribeStoredHashForLog(u.PasswordHash);
        var verifyOk = PasswordHasher.Verify(currentPassword, u.PasswordHash);
        _logger.LogWarning(
            "[AUTH_PBKDF2] password_change_verify user_id={UserId} algorithm={Alg} stored_format={StoredFmt} verify_ok={VerifyOk}",
            userId,
            PasswordHasher.AlgorithmLabel,
            storedFmt,
            verifyOk);

        if (!verifyOk)
        {
            return (false, "Mot de passe actuel incorrect.");
        }

        var newHash = PasswordHasher.Hash(newPassword);
        _logger.LogWarning(
            "[AUTH_PBKDF2] password_change_hash user_id={UserId} algorithm={Alg} new_hash_format={NewFmt}",
            userId,
            PasswordHasher.AlgorithmLabel,
            PasswordHasher.DescribeStoredHashForLog(newHash));

        u.PasswordHash = newHash;
        u.MustChangePassword = false;
        u.PasswordChangedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await _sessionRefresh.RefreshSignInAsync(userId, ct: ct);
        return (true, null);
    }

    /// <summary>Première connexion : définition du mot de passe personnel (sans saisie de l'ancien).</summary>
    public async Task<(bool Ok, string? Error)> CompleteMandatoryPasswordChangeAsync(
        int userId,
        string newPassword,
        string confirmPassword,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(newPassword))
        {
            return (false, "Le nouveau mot de passe est obligatoire.");
        }

        if (!string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
        {
            return (false, "La confirmation ne correspond pas au nouveau mot de passe.");
        }

        if (PasswordRules.IsReservedInitialPassword(newPassword))
        {
            return (false, PasswordRules.ReservedInitialPasswordHint);
        }

        if (!PasswordRules.IsStrong(newPassword))
        {
            return (false, PasswordRules.RequirementsHint);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var u = await db.Users.FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (u is null)
        {
            return (false, "Utilisateur introuvable.");
        }

        if (!u.MustChangePassword)
        {
            return (false, "Aucun changement de mot de passe obligatoire.");
        }

        u.PasswordHash = PasswordHasher.Hash(newPassword);
        u.MustChangePassword = false;
        u.PasswordChangedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        if (!await _sessionRefresh.RefreshSignInAsync(userId, ct: ct))
        {
            return (false, "Session non mise à jour. Reconnectez-vous avec votre nouveau mot de passe.");
        }

        return (true, null);
    }
}
