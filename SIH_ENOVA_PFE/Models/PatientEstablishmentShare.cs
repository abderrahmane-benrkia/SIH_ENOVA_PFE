using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>
/// Visibilité inter-établissement temporaire (legacy). L'import transfère désormais la propriété du dossier.
/// </summary>
public class PatientEstablishmentShare
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public int EtablissementId { get; set; }
    public Etablissement? Etablissement { get; set; }

    public DateTime LinkedAt { get; set; }

    public int? LinkedByUserId { get; set; }
}
