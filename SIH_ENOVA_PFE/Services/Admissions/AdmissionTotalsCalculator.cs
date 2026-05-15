namespace SIH_ENOVA_PFE.Services.Admissions;

/// <summary>
/// Ventilation patient / organisme à partir du total global des prestations et du profil débiteur.
/// Règles PFE : CNOPS/MAFAR (seuil 200 DH), CNSS 100 % organisme, payant 100 % patient, exonéré/gratuité 0 % patient.
/// </summary>
public static class AdmissionTotalsCalculator
{
    private const decimal MutuelleThresholdDh = 200m;

    public static (decimal TotalPatient, decimal TotalOrganisme) ComputePatientOrganismeShares(
        string debtorCategory,
        string? organisme,
        decimal totalGlobal)
    {
        var tg = decimal.Round(totalGlobal, 2, MidpointRounding.AwayFromZero);
        if (tg <= 0)
        {
            return (0, 0);
        }

        var cat = (debtorCategory ?? string.Empty).Trim();
        var org = (organisme ?? string.Empty).Trim();

        if (cat == AdmissionDebtorCategories.PayantDirect)
        {
            return (tg, 0);
        }

        if (cat is AdmissionDebtorCategories.Exoneres or AdmissionDebtorCategories.Gratuite)
        {
            return (0, tg);
        }

        if (cat == AdmissionDebtorCategories.Mutuelles)
        {
            if (IsCnssOrganisme(org))
            {
                return (0, tg);
            }

            if (IsCnopsOrMafar(org))
            {
                if (tg >= MutuelleThresholdDh)
                {
                    var patient = decimal.Round(tg * 0.20m, 2, MidpointRounding.AwayFromZero);
                    var organismeAmt = decimal.Round(tg - patient, 2, MidpointRounding.AwayFromZero);
                    return (patient, organismeAmt);
                }

                return (tg, 0);
            }

            // Autre organisme mutuelle : même logique que CNOPS/MAFAR par défaut métier.
            if (tg >= MutuelleThresholdDh)
            {
                var patient = decimal.Round(tg * 0.20m, 2, MidpointRounding.AwayFromZero);
                var organismeAmt = decimal.Round(tg - patient, 2, MidpointRounding.AwayFromZero);
                return (patient, organismeAmt);
            }

            return (tg, 0);
        }

        // CAS SOCIAUX, En instance, etc. : attente de prise en charge — facturation patient intégrale par défaut.
        return (tg, 0);
    }

    private static bool IsCnssOrganisme(string org)
    {
        var u = org.ToUpperInvariant();
        return u.Contains("CNSS", StringComparison.Ordinal) && !u.Contains("CNOPS", StringComparison.Ordinal);
    }

    private static bool IsCnopsOrMafar(string org)
    {
        var u = org.ToUpperInvariant();
        return u.Contains("CNOPS", StringComparison.Ordinal) || u.Contains("MAFAR", StringComparison.Ordinal);
    }
}
