using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Security;

namespace SIH_ENOVA_PFE.Services.Auth;

public enum LoginStatus
{
    Success = 0,
    InvalidCredentials = 1,
    InactiveAccount = 2,
}

public sealed record LoginResult(
    LoginStatus Status,
    int? UserId,
    string? Username,
    string? DisplayName,
    string? RoleName);

public sealed record UserAssignment(string? ServiceName, string? UnitName, int? ServiceId, int? UnitId);

public class AuthService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IDbContextFactory<ApplicationDbContext> dbFactory, ILogger<AuthService> logger)
    {
        _dbFactory = dbFactory;
        _logger = logger;
    }

    public async Task<UserAssignment> GetAssignmentByUsernameAsync(string username, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return new UserAssignment(null, null, null, null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var normalized = NormalizeUsername(username);
        var user = await db.Users
            .AsNoTracking()
            .Include(u => u.ServiceHospital)
            .Include(u => u.HospitalUnit)
            .FirstOrDefaultAsync(x => x.Username.ToLower() == normalized, ct);

        if (user is null)
        {
            return new UserAssignment(null, null, null, null);
        }

        return new UserAssignment(
            user.ServiceHospital?.Name,
            user.HospitalUnit?.Name,
            user.ServiceHospitalId,
            user.HospitalUnitId);
    }

    public async Task<LoginResult> ValidateLoginAsync(string username, string password, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var normalized = NormalizeUsername(username);
        var user = await db.Users
            .AsNoTracking()
            .Include(x => x.Role)
            .FirstOrDefaultAsync(x => x.Username.ToLower() == normalized, ct);

        if (user is null)
        {
            _logger.LogWarning("[AUTH_PBKDF2] user_found=false username_len={Len}", normalized.Length);
            return new LoginResult(LoginStatus.InvalidCredentials, null, null, null, null);
        }

        var verifyOk = PasswordHasher.Verify(password, user.PasswordHash);

        if (!verifyOk)
        {
            _logger.LogWarning("[AUTH_PBKDF2] authentication_result=failure reason=bad_password user_id={UserId}", user.Id);
            return new LoginResult(LoginStatus.InvalidCredentials, null, null, null, null);
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("[AUTH_PBKDF2] authentication_result=failure reason=inactive user_id={UserId}", user.Id);
            return new LoginResult(LoginStatus.InactiveAccount, null, null, null, null);
        }

        _logger.LogWarning("[AUTH_PBKDF2] authentication_result=success user_id={UserId} role={Role}", user.Id, user.Role?.Name ?? string.Empty);
        return new LoginResult(
            LoginStatus.Success,
            user.Id,
            user.Username,
            user.DisplayName,
            user.Role?.Name ?? string.Empty);
    }

    private static string NormalizeUsername(string username) =>
        username.Trim().ToLowerInvariant();
}
