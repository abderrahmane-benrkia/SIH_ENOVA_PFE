using Microsoft.JSInterop;

namespace SIH_ENOVA_PFE.Services.Ui;

/// <summary>Interop impression ordonnance (<c>wwwroot/js/consultation-print.js</c>).</summary>
public sealed class ConsultationPrintInterop(IJSRuntime jsRuntime) : IAsyncDisposable
{
    private IJSObjectReference? _module;

    public async ValueTask PrintPrescriptionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _module ??= await jsRuntime.InvokeAsync<IJSObjectReference>(
                "import",
                cancellationToken,
                "./js/consultation-print.js");

            await _module.InvokeVoidAsync("printPrescription", cancellationToken);
        }
        catch (JSDisconnectedException)
        {
        }
        catch (TaskCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            await _module.DisposeAsync();
            _module = null;
        }
    }
}
