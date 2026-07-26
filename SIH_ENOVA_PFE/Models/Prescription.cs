namespace SIH_ENOVA_PFE.Models;

public class Prescription
{
    public int Id { get; set; }

    public int ConsultationId { get; set; }
    public Consultation? Consultation { get; set; }

    public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
}
