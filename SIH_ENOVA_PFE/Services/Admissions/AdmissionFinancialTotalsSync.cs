using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;

namespace SIH_ENOVA_PFE.Services.Admissions;

/// <summary>Recalcule TotalGlobal, TotalPatient et TotalOrganisme pour une admission.</summary>
public static class AdmissionFinancialTotalsSync
{
    public static async Task SyncTotalsAsync(ApplicationDbContext db, int admissionId, CancellationToken ct = default)
    {
        var adm = await db.PatientAdmissions.FirstOrDefaultAsync(a => a.Id == admissionId, ct);
        if (adm is null)
        {
            return;
        }

        var actes = await db.AdmissionPrestations.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .SumAsync(l => (decimal?)(l.Quantity * l.UnitPrice), ct) ?? 0m;
        var sejour = await db.AdmissionStayLines.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .SumAsync(l => (decimal?)l.Total, ct) ?? 0m;
        var pharma = await db.AdmissionPharmacyLines.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .SumAsync(l => (decimal?)l.Total, ct) ?? 0m;

        // Forfait hospitalisation : seuls les lignes de séjour comptent (injections, soins infirmiers, etc. exclus).
        adm.TotalGlobal = adm.ForfaitApplied
            ? decimal.Round(sejour, 2, MidpointRounding.AwayFromZero)
            : decimal.Round(actes + sejour + pharma, 2, MidpointRounding.AwayFromZero);
        var (tp, to) = AdmissionTotalsCalculator.ComputePatientOrganismeShares(adm.DebtorType, adm.Organisme, adm.TotalGlobal);
        adm.TotalPatient = tp;
        adm.TotalOrganisme = to;
        await db.SaveChangesAsync(ct);
    }
}
