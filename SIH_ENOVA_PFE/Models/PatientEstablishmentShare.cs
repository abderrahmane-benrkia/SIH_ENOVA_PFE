using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>
/// Rend un dossier patient visible dans un établissement additionnel (import sans duplication).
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
