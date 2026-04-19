using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Components;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admin;
using SIH_ENOVA_PFE.Services.Auth;
using SIH_ENOVA_PFE.Services.Menu;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<EtablissementService>();
builder.Services.AddScoped<LocalAdminService>();
builder.Services.AddScoped<CurrentEstablishmentService>();

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/auth/logout";
        options.AccessDeniedPath = "/login";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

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
    LoginRequest request) =>
{
    try
    {
        await antiforgery.ValidateRequestAsync(httpContext);
    }
    catch
    {
        return Results.Json(new { success = false, error = "invalid_antiforgery" }, statusCode: StatusCodes.Status400BadRequest);
    }

    if (request is null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.Json(new { success = false, error = "invalid_credentials" });
    }

    var username = request.Username.Trim();
    var validation = await authService.ValidateLoginAsync(username, request.Password);

    if (validation.Status == LoginStatus.InactiveAccount)
    {
        return Results.Json(new { success = false, error = "inactive" });
    }

    if (validation.Status != LoginStatus.Success || validation.UserId is null)
    {
        return Results.Json(new { success = false, error = "invalid_credentials" });
    }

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

    return Results.Json(new { success = true, role = roleName });
}).AllowAnonymous();

app.MapPost("/auth/logout", async Task<IResult> (HttpContext httpContext, IAntiforgery antiforgery) =>
{
    try
    {
        await antiforgery.ValidateRequestAsync(httpContext);
    }
    catch
    {
        return Results.Json(new { success = false, error = "invalid_antiforgery" }, statusCode: StatusCodes.Status400BadRequest);
    }

    await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Json(new { success = true });
}).AllowAnonymous();

app.MapGet("/auth/logout", async (HttpContext httpContext) =>
{
    await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/login");
}).AllowAnonymous();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

internal sealed record LoginRequest(string Username, string Password);
