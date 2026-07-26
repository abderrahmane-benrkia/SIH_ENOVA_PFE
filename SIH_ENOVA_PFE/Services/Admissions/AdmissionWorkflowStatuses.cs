namespace SIH_ENOVA_PFE.Services.Admissions;

/// <summary>Cycle de vie métier d’une admission (pas de suppression physique).</summary>
public static class AdmissionWorkflowStatuses
{
    public const string Ouverte = "Ouverte";
    public const string EnCours = "En cours";
    public const string Cloturee = "Clôturée";
    public const string Annulee = "Annulée";

    public static readonly string[] AllOrdered = { Ouverte, EnCours, Cloturee, Annulee };

    /// <summary>Statuts modifiables en fiche ; <see cref="Annulee"/> via l’action dédiée uniquement.</summary>
    public static readonly string[] EditableOrdered = { Ouverte, EnCours, Cloturee };

    public static bool IsKnown(string? status) =>
        !string.IsNullOrWhiteSpace(status) && AllOrdered.Contains(status.Trim());
}
