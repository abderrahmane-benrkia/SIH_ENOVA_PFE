using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace SIH_ENOVA_PFE.Services.Auth;

public sealed class ClientLogoutService
{
    private readonly IJSRuntime _js;
    private readonly ILogger<ClientLogoutService> _logger;

    public ClientLogoutService(IJSRuntime js, ILogger<ClientLogoutService> logger)
    {
        _js = js;
        _logger = logger;
    }

    public async Task LogoutAsync(CancellationToken ct = default)
    {
        _logger.LogWarning("[AUTH_LOGOUT] logout button clicked");

        try
        {
            await _js.InvokeVoidAsync("enovaAuth.logout", ct);
            _logger.LogWarning("[AUTH_LOGOUT] client logout POST completed");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "[AUTH_LOGOUT] client logout POST failed; fallback navigation will use /auth/logout");
        }
    }
}
