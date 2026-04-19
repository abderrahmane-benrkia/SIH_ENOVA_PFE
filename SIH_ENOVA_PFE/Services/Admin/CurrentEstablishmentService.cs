using Microsoft.JSInterop;
using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Admin;

/// <summary>
/// Contexte d’établissement sélectionné pour le SuperAdmin (persistance <c>localStorage</c> côté navigateur).
/// </summary>
public sealed class CurrentEstablishmentService
{
    public const string StorageKey = "sih_sa_current_etab_id_v1";

    private readonly IJSRuntime _js;
    private readonly EtablissementService _etabService;

    private int? _selectedId;
    private bool _hydrated;

    public event Action? SelectionChanged;

    public CurrentEstablishmentService(IJSRuntime js, EtablissementService etabService)
    {
        _js = js;
        _etabService = etabService;
    }

    public int? SelectedId => _selectedId;

    public bool IsHydrated => _hydrated;

    public async Task HydrateAsync(CancellationToken ct = default)
    {
        if (_hydrated)
        {
            return;
        }

        try
        {
            var s = await _js.InvokeAsync<string?>("enovaStorage.getItem", StorageKey);
            if (!string.IsNullOrWhiteSpace(s) && int.TryParse(s, out var id) && id > 0)
            {
                _selectedId = id;
            }
        }
        catch
        {
            // Pas encore de circuit JS ou stockage indisponible
        }

        _hydrated = true;
    }

    public async Task<bool> ValidateOrClearAsync(CancellationToken ct = default)
    {
        if (_selectedId is null)
        {
            return false;
        }

        var e = await _etabService.GetByIdAsync(_selectedId.Value, ct);
        if (e is null)
        {
            await ClearAsync(ct);
            return false;
        }

        return true;
    }

    public async Task SetSelectedIdAsync(int etablissementId, CancellationToken ct = default)
    {
        var e = await _etabService.GetByIdAsync(etablissementId, ct);
        if (e is null)
        {
            return;
        }

        _selectedId = etablissementId;
        try
        {
            await _js.InvokeVoidAsync("enovaStorage.setItem", StorageKey, etablissementId.ToString());
        }
        catch
        {
            // persistance échouée ; la session mémoire reste
        }

        SelectionChanged?.Invoke();
    }

    public async Task ClearAsync(CancellationToken ct = default)
    {
        _selectedId = null;
        try
        {
            await _js.InvokeVoidAsync("enovaStorage.removeItem", StorageKey);
        }
        catch
        {
            // ignore
        }

        SelectionChanged?.Invoke();
    }

    public async Task<Etablissement?> GetSelectedEtablissementAsync(CancellationToken ct = default)
    {
        if (_selectedId is null)
        {
            return null;
        }

        return await _etabService.GetByIdAsync(_selectedId.Value, ct);
    }
}
