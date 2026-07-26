using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace SIH_ENOVA_PFE.Services.Ui;

/// <summary>
/// Interop Blazor pour les modales déplaçables (<c>wwwroot/js/app-modal-drag.js</c>).
/// Poignée de déplacement : attribut <c>data-app-modal-drag-handle</c> sur l'en-tête.
/// </summary>
public sealed class ModalDragInterop(IJSRuntime jsRuntime)
{
    public const string DefaultHandleSelector = "[data-app-modal-drag-handle]";

    public ValueTask BindAsync(ElementReference modalRoot, CancellationToken cancellationToken = default)
        => InvokeSafeAsync("AppModalDrag.bind", cancellationToken, modalRoot);

    public ValueTask BindAsync(
        ElementReference modalRoot,
        string handleSelector,
        CancellationToken cancellationToken = default)
        => InvokeSafeAsync(
            "AppModalDrag.bind",
            cancellationToken,
            modalRoot,
            new { handleSelector });

    public ValueTask ResetAsync(ElementReference modalRoot, CancellationToken cancellationToken = default)
        => InvokeSafeAsync("AppModalDrag.reset", cancellationToken, modalRoot);

    /// <summary>Remonte le scroll et réinitialise le déplacement à l'ouverture.</summary>
    public ValueTask PrepareOpenAsync(
        ElementReference overlay,
        ElementReference modalRoot,
        CancellationToken cancellationToken = default)
        => InvokeSafeAsync("AppModalDrag.prepareOpen", cancellationToken, overlay, modalRoot);

    /// <summary>Téléporte la modale hors du contenu scrollable et la centre dans le viewport.</summary>
    public ValueTask PrepareCenteredOpenAsync(
        ElementReference overlay,
        ElementReference modalRoot,
        CancellationToken cancellationToken = default)
        => InvokeSafeAsync("AppModalDrag.prepareCenteredOpen", cancellationToken, overlay, modalRoot);

    public ValueTask TeardownAdminModalAsync(
        ElementReference overlay,
        ElementReference modalRoot,
        CancellationToken cancellationToken = default)
        => InvokeSafeAsync("AppModalDrag.teardownAdminModal", cancellationToken, overlay, modalRoot);

    public ValueTask TeardownOverlayAsync(
        ElementReference overlay,
        CancellationToken cancellationToken = default)
        => InvokeSafeAsync("AppModalDrag.teardownOverlay", cancellationToken, overlay);

    public ValueTask RelayoutAsync(
        ElementReference overlay,
        ElementReference modalRoot,
        CancellationToken cancellationToken = default)
        => InvokeSafeAsync("AppModalDrag.relayout", cancellationToken, overlay, modalRoot);

    private async ValueTask InvokeSafeAsync(
        string identifier,
        CancellationToken cancellationToken,
        params object?[] args)
    {
        try
        {
            await jsRuntime.InvokeVoidAsync(identifier, cancellationToken, args);
        }
        catch (JSDisconnectedException)
        {
        }
        catch (InvalidOperationException)
        {
            // Prerender statique ou circuit non connecté — pas d'appel JS possible.
        }
        catch (JSException)
        {
        }
        catch (TaskCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
    }
}
