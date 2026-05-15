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

        var sum = await db.AdmissionPrestations.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .SumAsync(l => (decimal?)(l.Quantity * l.UnitPrice), ct) ?? 0m;

        adm.TotalGlobal = decimal.Round(sum, 2, MidpointRounding.AwayFromZero);
        var (tp, to) = AdmissionTotalsCalculator.ComputePatientOrganismeShares(adm.DebtorType, adm.Organisme, adm.TotalGlobal);
        adm.TotalPatient = tp;
        adm.TotalOrganisme = to;
        await db.SaveChangesAsync(ct);
    }
}
