using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Admin;
using SIH_ENOVA_PFE.Services.Menu;

namespace SIH_ENOVA_PFE.Services.Auth;

/// <summary>Reconstruit le cookie d'authentification après mise à jour du profil utilisateur.</summary>
public sealed class AuthSessionRefreshService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthSessionRefreshService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        IHttpContextAccessor httpContextAccessor)
    {
        _dbFactory = dbFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<bool> RefreshSignInAsync(int userId, bool? rememberMeOverride = null, CancellationToken ct = default)
    {
        var http = _httpContextAccessor.HttpContext;
        if (http is null)
        {
            return false;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var user = await db.Users.AsNoTracking()
            .Include(u => u.Role)
            .Include(u => u.HospitalUnit)
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, ct);

        if (user is null)
        {
            return false;
        }

        var roleName = RoleClaimNormalizer.Normalize(user.Role?.Name);
        var portalProfile = HospitalOrgLabels.ResolvePortalProfile(roleName, user.HospitalUnit?.Name);
        var expiration = PasswordExpirationPolicy.Evaluate(user.PasswordChangedAt, user.CreatedAt, user.MustChangePassword);
        var moduleRoutes = await LoadAssignedModuleRoutesAsync(db, user.Id, roleName, ct);
        var principal = BuildPrincipal(user, roleName, portalProfile, expiration, moduleRoutes);

        var authResult = await http.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        var rememberMe = rememberMeOverride ?? authResult.Properties?.IsPersistent ?? false;

        var authProps = new AuthenticationProperties
        {
            IsPersistent = rememberMe,
            AllowRefresh = true,
            IssuedUtc = DateTimeOffset.UtcNow,
        };
        if (rememberMe)
        {
            authProps.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30);
        }

        await http.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProps);

        return true;
    }

    internal static async Task<IReadOnlyList<string>> LoadAssignedModuleRoutesAsync(
        ApplicationDbContext db,
        int userId,
        string? roleName,
        CancellationToken ct = default)
    {
        if (IsAdminRoleForModuleClaims(roleName))
        {
            return Array.Empty<string>();
        }

        var serviceName = await db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.ServiceHospital != null ? u.ServiceHospital.Name : null)
            .FirstOrDefaultAsync(ct);

        var officialModules = OfficialModuleCatalog.FilterAndOrder(
            await db.Modules.AsNoTracking().ToListAsync(ct)).ToList();

        var assignedRoutes = await db.UserModules.AsNoTracking()
            .Where(um => um.UserId == userId && um.IsActive)
            .Join(
                db.Modules.AsNoTracking(),
                um => um.ModuleId,
                m => m.Id,
                (_, m) => m.Route)
            .Where(r => r != null && r != string.Empty)
            .Select(r => OfficialModuleCatalog.NormalizeRoute(r!))
            .Distinct()
            .ToListAsync(ct);

        if (assignedRoutes.Count > 0)
        {
            return HospitalServiceModulePolicy.FilterRoutesForService(serviceName, assignedRoutes);
        }

        var expectedIds = MenuModuleAssignment.GetExpectedModuleIds(roleName, serviceName, officialModules);
        if (expectedIds.Count > 0)
        {
            var expectedRoutes = officialModules
                .Where(m => expectedIds.Contains(m.Id) && !string.IsNullOrWhiteSpace(m.Route))
                .Select(m => OfficialModuleCatalog.NormalizeRoute(m.Route!))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            return HospitalServiceModulePolicy.FilterRoutesForService(serviceName, expectedRoutes);
        }

        return [];
    }

    private static bool IsAdminRoleForModuleClaims(string? roleName)
    {
        var r = (roleName ?? string.Empty).Trim();
        return string.Equals(r, "AdminNational", StringComparison.OrdinalIgnoreCase)
            || string.Equals(r, "AdminLocal", StringComparison.OrdinalIgnoreCase)
            || string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase);
    }

    internal static ClaimsPrincipal BuildPrincipal(
        User user,
        string roleName,
        string portalProfile,
        PasswordExpirationStatus? expirationOverride = null,
        IReadOnlyList<string>? assignedModuleRoutes = null)
    {
        var expiration = expirationOverride
            ?? PasswordExpirationPolicy.Evaluate(user.PasswordChangedAt, user.CreatedAt, user.MustChangePassword);

        var canonicalRole = RoleClaimNormalizer.Normalize(roleName);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new("UserId", user.Id.ToString()),
            new("Role", canonicalRole),
            new(ClaimTypes.GivenName, user.DisplayName),
            new(ClaimTypes.Role, canonicalRole),
            new(AppClaims.PortalProfile, portalProfile),
            new(AppClaims.HospitalUnitName, user.HospitalUnit?.Name ?? string.Empty),
            new(AppClaims.MustChangePassword, user.MustChangePassword.ToString()),
            new(AppClaims.PasswordExpiresAtUtc, expiration.ExpiresAtUtc.ToString("O")),
            new(AppClaims.PasswordExpiringSoon, expiration.IsExpiringSoon.ToString()),
            new(AppClaims.PasswordWasPreviouslySet, user.PasswordChangedAt.HasValue.ToString()),
        };

        if (expiration.DaysRemaining is int days)
        {
            claims.Add(new Claim(AppClaims.PasswordDaysRemaining, days.ToString()));
        }

        if (user.HospitalUnitId is int uid)
        {
            claims.Add(new Claim(AppClaims.HospitalUnitId, uid.ToString()));
        }

        if (assignedModuleRoutes is not null)
        {
            foreach (var route in assignedModuleRoutes)
            {
                if (!string.IsNullOrWhiteSpace(route))
                {
                    claims.Add(new Claim(AppClaims.AssignedModuleRoute, route));
                }
            }
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }
}
