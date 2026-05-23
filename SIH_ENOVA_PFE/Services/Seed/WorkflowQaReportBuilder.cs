using System.Text;

namespace SIH_ENOVA_PFE.Services.Seed;

public sealed class WorkflowQaFinding
{
    public required string Area { get; init; }
    public required string Status { get; init; }
    public required string Detail { get; init; }
}

public sealed class WorkflowQaReport
{
    public List<WorkflowQaFinding> Findings { get; } = new();
    public string Summary { get; set; } = string.Empty;
    public Dictionary<string, object?> Metrics { get; } = new();

    public void Add(string area, string status, string detail) =>
        Findings.Add(new WorkflowQaFinding { Area = area, Status = status, Detail = detail });

    public string ToMarkdown()
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Rapport QA — Simulation parcours patient eSanté Maroc");
        sb.AppendLine();
        sb.AppendLine($"**Généré :** {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
        sb.AppendLine();
        sb.AppendLine("## 1. Résumé du workflow");
        sb.AppendLine(Summary);
        sb.AppendLine();
        sb.AppendLine("## 2. Métriques");
        foreach (var (k, v) in Metrics)
        {
            sb.AppendLine($"- **{k}:** {v}");
        }

        sb.AppendLine();
        sb.AppendLine("## 3. Modules impliqués");
        sb.AppendLine("- Patients / Admissions (SAA)");
        sb.AppendLine("- Facturation & Régie & Recouvrement");
        sb.AppendLine("- Dossier de consultation");
        sb.AppendLine("- Hospitalisation");
        sb.AppendLine("- Parc Automobile (ambulance)");
        sb.AppendLine("- Interopérabilité inter-établissements");
        sb.AppendLine();
        sb.AppendLine("## 4. Entités base de données");
        sb.AppendLine("Patient, PatientEstablishmentShare, PatientAdmission, AdmissionPrestation, Facture, Encaissement, Consultation, Prescription, HospitalStay, HospitalStayMovement, VehicleMission, PatientInterEtabTransfer, AuditLog");
        sb.AppendLine();
        sb.AppendLine("## 5–12. Résultats par domaine");
        sb.AppendLine("| Domaine | Statut | Détail |");
        sb.AppendLine("|---------|--------|--------|");
        foreach (var f in Findings)
        {
            sb.AppendLine($"| {f.Area} | {f.Status} | {f.Detail} |");
        }

        var broken = Findings.Count(f => f.Status == "❌ Broken");
        var warn = Findings.Count(f => f.Status == "⚠ Needs improvement");
        var ok = Findings.Count(f => f.Status == "✅ Working");

        sb.AppendLine();
        sb.AppendLine("## Évaluation production");
        sb.AppendLine($"- ✅ Working: {ok}");
        sb.AppendLine($"- ⚠ Needs improvement: {warn}");
        sb.AppendLine($"- ❌ Broken: {broken}");
        sb.AppendLine();
        sb.AppendLine(broken == 0
            ? "**Verdict :** Prêt pour démonstration PFE avec réserves documentées."
            : "**Verdict :** Corrections requises avant production.");

        return sb.ToString();
    }
}
