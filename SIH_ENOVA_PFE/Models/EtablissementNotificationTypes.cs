namespace SIH_ENOVA_PFE.Models;

public static class EtablissementNotificationTypes
{
    /// <summary>Prescription médicale — HP destination informé avant ambulance.</summary>
    public const string TransferAnnounced = "TransferAnnounced";

    /// <summary>Prescription médicale — Parc Auto de l'établissement émetteur : affecter ambulance.</summary>
    public const string TransferOriginPendingAmbulance = "TransferOriginPendingAmbulance";

    /// <summary>Prescription médecin — Parc Auto origine : revue et demande de validation.</summary>
    public const string TransferOriginPendingValidation = "TransferOriginPendingValidation";

    /// <summary>Demande de validation envoyée au HP destination.</summary>
    public const string TransferValidationRequested = "TransferValidationRequested";

    /// <summary>HP destination a accepté la demande.</summary>
    public const string TransferAccepted = "TransferAccepted";

    /// <summary>HP destination a refusé la demande.</summary>
    public const string TransferRefused = "TransferRefused";

    /// <summary>Ambulance partie — ETA communiquée au HP destination.</summary>
    public const string TransferDispatched = "TransferDispatched";
}

public static class EtablissementNotificationTargets
{
    public const string ParkAuto = "park-auto";

    /// <summary>Service d'accueil / admission — réception des transferts entrants.</summary>
    public const string TransfertsEntrants = "transferts-entrants";
}
