namespace SIH_ENOVA_PFE.Services.Ui;

/// <summary>
/// Coordination UI (hors logique métier) entre pages et le shell national (sélecteur d’établissement).
/// </summary>
public sealed class NationalShellUi
{
    private bool _nationalUiReady = true;

    /// <summary>
    /// Indique que l’hydratation du contexte national (établissement courant) est terminée pour l’UI.
    /// </summary>
    public bool NationalUiReady => _nationalUiReady;

    public event Action? OpenEtabPickerRequested;

    public event Action? NationalUiReadyChanged;

    public void RequestOpenEtabPicker()
    {
        OpenEtabPickerRequested?.Invoke();
    }

    public void SetNationalUiReady(bool ready)
    {
        if (_nationalUiReady == ready)
        {
            return;
        }

        _nationalUiReady = ready;
        NationalUiReadyChanged?.Invoke();
    }
}
