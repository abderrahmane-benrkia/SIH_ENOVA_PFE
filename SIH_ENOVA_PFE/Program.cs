using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Components;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admin;
using SIH_ENOVA_PFE.Services.Auth;
using SIH_ENOVA_PFE.Services.Menu;
using SIH_ENOVA_PFE.Services.Admissions;
using SIH_ENOVA_PFE.Services.Prestations;
using SIH_ENOVA_PFE.Services.Consultations;
using SIH_ENOVA_PFE.Services.Patients;
using SIH_ENOVA_PFE.Services.Ui;
using SIH_ENOVA_PFE.Services.Billing;
using SIH_ENOVA_PFE.Services.Profile;
using SIH_ENOVA_PFE.Services.Hospitalisation;
using SIH_ENOVA_PFE.Services.ParkAuto;
using SIH_ENOVA_PFE.Services.Seed;
using SIH_ENOVA_PFE.Services.Transfers;
using SIH_ENOVA_PFE.Security;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ClientLogoutService>();
builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<EtablissementService>();
builder.Services.AddScoped<LocalAdminService>();
builder.Services.AddScoped<UserManagementService>();
builder.Services.AddScoped<CurrentEstablishmentService>();
builder.Services.AddScoped<NationalShellUi>();
builder.Services.AddScoped<PatientService>();
builder.Services.AddScoped<AdmissionService>();
builder.Services.AddScoped<PrestationService>();
builder.Services.AddScoped<FacturationService>();
builder.Services.AddScoped<AdmissionBillingService>();
builder.Services.AddScoped<RegieService>();
builder.Services.AddScoped<DoctorConsultationService>();
builder.Services.AddScoped<HospitalisationService>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<VehicleMissionService>();
builder.Services.AddScoped<MaintenanceService>();
builder.Services.AddScoped<FuelService>();
builder.Services.AddScoped<InterEstablishmentTransferService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<ModalDragInterop>();
builder.Services.AddScoped<ConsultationPrintInterop>();

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/auth/logout";
        options.AccessDeniedPath = "/access-denied";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthPolicies.LegacyModulesRetired, policy =>
        policy.RequireAssertion(_ => false));
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
    var bootstrapLog = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SIH_ENOVA_PFE.Auth.Bootstrap");
    await using var db = await dbFactory.CreateDbContextAsync();
    await AuthDataBootstrap.EnsureAsync(db, bootstrapLog);

    var workflowLog = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SIH_ENOVA_PFE.WorkflowSimulation");
    await MoroccanHospitalWorkflowSimulation.EnsureAsync(scope.ServiceProvider, workflowLog);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.Use(async (ctx, next) =>
{
    if (ctx.User.Identity?.IsAuthenticated != true)
    {
        await next();
        return;
    }

    var role = ctx.User.FindFirst(ClaimTypes.Role)?.Value;
    if (!AgentHttpAccess.IsAgentRestrictedRole(role))
    {
        await next();
        return;
    }

    var path = ctx.Request.Path.Value ?? string.Empty;
    if (AgentHttpAccess.IsHttpPathAllowedForAgent(path))
    {
        await next();
        return;
    }

    if (HttpMethods.IsGet(ctx.Request.Method) || HttpMethods.IsHead(ctx.Request.Method))
    {
        ctx.Response.Redirect("/access-denied");
        return;
    }

    ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
});

app.MapGet("/auth/antiforgery", (IAntiforgery antiforgery, HttpContext httpContext) =>
{
    var tokens = antiforgery.GetAndStoreTokens(httpContext);
    return Results.Json(new { token = tokens.RequestToken!, fieldName = tokens.HeaderName! });
}).AllowAnonymous();

app.MapPost("/auth/login", async Task<IResult> (
    HttpContext httpContext,
    IAntiforgery antiforgery,
    AuthService authService,
    IDbContextFactory<ApplicationDbContext> dbFactory,
    ILoggerFactory loggerFactory,
    [FromBody] LoginRequest? request) =>
{
    var loginLog = loggerFactory.CreateLogger("SIH_ENOVA_PFE.Auth.Login");
    try
    {
        await antiforgery.ValidateRequestAsync(httpContext);
    }
    catch
    {
        loginLog.LogWarning("[AUTH_PBKDF2] endpoint antiforgery_failed");
        return Results.Json(new { success = false, error = "invalid_antiforgery" }, statusCode: StatusCodes.Status400BadRequest);
    }

    if (request is null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
    {
        loginLog.LogWarning(
            "[AUTH_PBKDF2] endpoint missing_credentials request_null={Null} user_len={ULen} pass_len={PLen}",
            request is null,
            request?.Username?.Trim().Length ?? 0,
            request?.Password?.Length ?? 0);
        return Results.Json(new { success = false, error = "invalid_credentials" });
    }

    var username = request.Username.Trim();
    loginLog.LogWarning("[AUTH_PBKDF2] endpoint validate_begin username_len={Len}", username.Length);
    var validation = await authService.ValidateLoginAsync(username, request.Password);

    if (validation.Status == LoginStatus.InactiveAccount)
    {
        loginLog.LogWarning("[AUTH_PBKDF2] endpoint result=inactive");
        return Results.Json(new { success = false, error = "inactive" });
    }

    if (validation.Status != LoginStatus.Success || validation.UserId is null)
    {
        loginLog.LogWarning("[AUTH_PBKDF2] endpoint result=invalid_credentials status={Status}", validation.Status);
        return Results.Json(new { success = false, error = "invalid_credentials" });
    }

    loginLog.LogWarning("[AUTH_PBKDF2] endpoint result=success user_id={UserId}", validation.UserId);

    var roleName = validation.RoleName ?? string.Empty;

    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, validation.UserId.Value.ToString()),
        new(ClaimTypes.Name, validation.Username ?? username),
        new("UserId", validation.UserId.Value.ToString()),
        new("Role", roleName),
        new(ClaimTypes.GivenName, validation.DisplayName ?? string.Empty),
        new(ClaimTypes.Role, roleName),
    };

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var principal = new ClaimsPrincipal(identity);

    await httpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal,
        new AuthenticationProperties
        {
            IsPersistent = true,
            AllowRefresh = true,
            IssuedUtc = DateTimeOffset.UtcNow,
        });

    try
    {
        await using (var db = await dbFactory.CreateDbContextAsync())
        {
            db.LoginHistories.Add(new LoginHistory
            {
                UserId = validation.UserId.Value,
                LoginDate = DateTime.UtcNow,
                IPAddress = httpContext.Connection.RemoteIpAddress?.ToString(),
            });
            await db.SaveChangesAsync();
        }
    }
    catch
    {
        // Best-effort: session is already established.
    }

    return Results.Json(new { success = true, role = roleName });
}).AllowAnonymous();

app.MapPost("/auth/logout", async Task<IResult> (HttpContext httpContext, ILoggerFactory loggerFactory) =>
    await PerformLogoutAsync(httpContext, loggerFactory, redirect: false)).AllowAnonymous();

app.MapGet("/auth/logout", async Task<IResult> (HttpContext httpContext, ILoggerFactory loggerFactory) =>
    await PerformLogoutAsync(httpContext, loggerFactory, redirect: true)).AllowAnonymous();

app.MapGet("/api/billing/factures/{id:int}/pdf", async Task<IResult> (
    int id,
    HttpContext http,
    FacturationService facturation) =>
{
    if (http.User.Identity is not { IsAuthenticated: true })
    {
        return Results.Unauthorized();
    }

    var (ok, pdf, fileName, err) = await facturation.TryGetFacturePdfAsync(id, http.User);
    if (!ok || pdf is null)
    {
        return Results.BadRequest(err ?? "pdf_error");
    }

    return Results.File(pdf, "application/pdf", fileName);
}).RequireAuthorization();

app.MapGet("/api/profile/me", async Task<IResult> (HttpContext http, ProfileService profiles) =>
{
    var idStr = http.User.FindFirst("UserId")?.Value ?? http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (!int.TryParse(idStr, out var userId))
    {
        return Results.Unauthorized();
    }

    var dto = await profiles.GetProfileAsync(userId);
    return dto is null ? Results.NotFound() : Results.Json(dto);
}).RequireAuthorization();

app.MapPost("/api/profile/change-password", async Task<IResult> (
    HttpContext http,
    IAntiforgery antiforgery,
    ProfileService profiles,
    ChangePasswordApiRequest body) =>
{
    try
    {
        await antiforgery.ValidateRequestAsync(http);
    }
    catch
    {
        return Results.Json(new { ok = false, error = "invalid_antiforgery" }, statusCode: StatusCodes.Status400BadRequest);
    }

    var idStr = http.User.FindFirst("UserId")?.Value ?? http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (!int.TryParse(idStr, out var userId))
    {
        return Results.Json(new { ok = false, error = "unauthorized" }, statusCode: StatusCodes.Status401Unauthorized);
    }

    var (ok, err) = await profiles.ChangePasswordAsync(
        userId,
        body.CurrentPassword ?? string.Empty,
        body.NewPassword ?? string.Empty,
        body.ConfirmPassword ?? string.Empty);

    if (!ok)
    {
        return Results.Json(new { ok = false, error = err ?? "error" }, statusCode: StatusCodes.Status400BadRequest);
    }

    return Results.Json(new { ok = true });
}).RequireAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

static async Task<IResult> PerformLogoutAsync(HttpContext httpContext, ILoggerFactory loggerFactory, bool redirect)
{
    var log = loggerFactory.CreateLogger("SIH_ENOVA_PFE.Auth.Logout");
    log.LogWarning("[AUTH_LOGOUT] logout started path={Path} method={Method} authenticated={Authenticated}",
        httpContext.Request.Path,
        httpContext.Request.Method,
        httpContext.User.Identity?.IsAuthenticated == true);

    await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    log.LogWarning("[AUTH_LOGOUT] signout completed");

    ClearAuthSession(httpContext);
    log.LogWarning("[AUTH_LOGOUT] auth cleared");

    log.LogWarning("[AUTH_LOGOUT] redirecting to /login");
    return redirect
        ? Results.Redirect("/login")
        : Results.Json(new { success = true, redirectUrl = "/login" });
}

static void ClearAuthSession(HttpContext httpContext)
{
    httpContext.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
    httpContext.Response.Headers.Pragma = "no-cache";
    httpContext.User = new ClaimsPrincipal(new ClaimsIdentity());

    httpContext.Features.Get<Microsoft.AspNetCore.Http.Features.ISessionFeature>()?.Session.Clear();

    foreach (var cookieName in httpContext.Request.Cookies.Keys)
    {
        if (cookieName.StartsWith(".AspNetCore.Cookies", StringComparison.OrdinalIgnoreCase)
            || cookieName.StartsWith(".AspNetCore.Session", StringComparison.OrdinalIgnoreCase)
            || cookieName.Contains("Antiforgery", StringComparison.OrdinalIgnoreCase))
        {
            httpContext.Response.Cookies.Delete(cookieName);
        }
    }
}

internal sealed record LoginRequest(
    [property: JsonPropertyName("username")] string? Username,
    [property: JsonPropertyName("password")] string? Password);

internal sealed record ChangePasswordApiRequest(
    [property: JsonPropertyName("currentPassword")] string? CurrentPassword,
    [property: JsonPropertyName("newPassword")] string? NewPassword,
    [property: JsonPropertyName("confirmPassword")] string? ConfirmPassword);
