using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace SIH_ENOVA_PFE.Services.Ui;

/// <summary>
/// Blazor interop for draggable ERP modals (<c>wwwroot/js/app-modal-drag.js</c>).
/// Mark the drag handle with <c>data-app-modal-drag-handle</c> on the modal header.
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

    /// <summary>Scroll overlay/body to top and clear drag offsets so the header is visible on open.</summary>
    public ValueTask PrepareOpenAsync(
        ElementReference overlay,
        ElementReference modalRoot,
        CancellationToken cancellationToken = default)
        => InvokeSafeAsync("AppModalDrag.prepareOpen", cancellationToken, overlay, modalRoot);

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
        catch (JSException)
        {
        }
        catch (TaskCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
    }
}
