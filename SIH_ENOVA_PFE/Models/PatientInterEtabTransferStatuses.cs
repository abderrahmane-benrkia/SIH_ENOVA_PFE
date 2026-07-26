namespace SIH_ENOVA_PFE.Models;

public static class PatientInterEtabTransferStatuses
{
    /// <summary>Prescription médecin — en attente de revue Parc Auto origine.</summary>
    public const string PendingValidation = "PendingValidation";

    /// <summary>Demande de validation envoyée au HP destination.</summary>
    public const string ValidationRequested = "ValidationRequested";

    /// <summary>HP destination a accepté — Parc Auto origine peut affecter l'ambulance.</summary>
    public const string Accepted = "Accepted";

    /// <summary>HP destination a refusé le transfert.</summary>
    public const string Refused = "Refused";

    /// <summary>Legacy / rétrocompatibilité — prescription directe sans validation inter-établissement.</summary>
    public const string Initiated = "Initiated";

    public const string InTransit = "InTransit";
    public const string Received = "Received";
    public const string Cancelled = "Cancelled";

    public static bool IsAwaitingAmbulance(string status) =>
        status is Accepted or Initiated;

    public static bool IsActive(string status) =>
        status is not Received and not Cancelled;
}
