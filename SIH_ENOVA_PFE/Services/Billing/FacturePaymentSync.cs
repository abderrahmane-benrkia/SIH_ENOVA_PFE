using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Billing;

public static class FacturePaymentSync
{
    public static async Task SyncFactureAndAdmissionAsync(ApplicationDbContext db, int factureId, CancellationToken ct = default)
    {
        var f = await db.Factures.FirstOrDefaultAsync(x => x.Id == factureId, ct);
        if (f is null || string.Equals(f.Status, FactureStatuses.Annulee, StringComparison.Ordinal))
        {
            return;
        }

        var paid = await db.Encaissements.AsNoTracking()
            .Where(e => e.FactureId == factureId && !e.IsDeleted && e.Status == EncaissementStatuses.Valide)
            .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;
        paid = decimal.Round(paid, 2, MidpointRounding.AwayFromZero);
        var tp = f.TotalPatient;

        if (tp <= 0)
        {
            f.Status = FactureStatuses.Payee;
        }
        else if (paid <= 0)
        {
            f.Status = FactureStatuses.Generee;
        }
        else if (paid + 0.01m >= tp)
        {
            f.Status = FactureStatuses.Payee;
        }
        else
        {
            f.Status = FactureStatuses.PayeePartiellement;
        }

        var adm = await db.PatientAdmissions.FirstOrDefaultAsync(a => a.Id == f.PatientAdmissionId, ct);
        if (adm is not null)
        {
            if (f.Status == FactureStatuses.Payee)
            {
                adm.PaymentStatus = "Payé";
            }
            else if (f.Status == FactureStatuses.PayeePartiellement)
            {
                adm.PaymentStatus = "Payé partiellement";
            }
            else if (f.Status == FactureStatuses.Generee)
            {
                adm.PaymentStatus = "Facturé";
            }
        }

        await db.SaveChangesAsync(ct);
    }
}
