using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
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

    public AuthService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<UserAssignment> GetAssignmentByUsernameAsync(string username, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return new UserAssignment(null, null, null, null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var user = await db.Users
            .AsNoTracking()
            .Include(x => x.ServiceHospital)
            .Include(x => x.HospitalUnit)
            .FirstOrDefaultAsync(x => x.Username == username, ct);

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

        var user = await db.Users
            .Include(x => x.Role)
            .FirstOrDefaultAsync(x => x.Username == username, ct);

        if (user is null || !PasswordHasher.Verify(password, user.PasswordHash))
        {
            return new LoginResult(LoginStatus.InvalidCredentials, null, null, null, null);
        }

        if (!user.IsActive)
        {
            return new LoginResult(LoginStatus.InactiveAccount, null, null, null, null);
        }

        return new LoginResult(
            LoginStatus.Success,
            user.Id,
            user.Username,
            user.DisplayName,
            user.Role?.Name ?? string.Empty);
    }
}
