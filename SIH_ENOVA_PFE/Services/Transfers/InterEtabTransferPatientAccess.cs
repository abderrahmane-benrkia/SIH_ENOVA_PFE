using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.Transfers;

/// <summary>Partage contrôlé du dossier patient vers le HP destination (séparation logique des périmètres).</summary>
public static class InterEtabTransferPatientAccess
{
    public static void ApplyPatientSnapshot(PatientInterEtabTransfer transfer, Patient? patient)
    {
        transfer.PatientDisplayName = FormatPatientName(patient);
        transfer.PatientCinSnapshot = PatientIdentityRules.ResolveCinSnapshot(patient);
    }

    public static string ResolvePatientName(PatientInterEtabTransfer transfer) =>
        !string.IsNullOrWhiteSpace(transfer.PatientDisplayName)
            ? transfer.PatientDisplayName
            : FormatPatientName(transfer.Patient);

    public static string ResolvePatientCin(PatientInterEtabTransfer transfer) =>
        !string.IsNullOrWhiteSpace(transfer.PatientCinSnapshot)
            ? transfer.PatientCinSnapshot
            : PatientIdentityRules.ResolveCinSnapshot(transfer.Patient);

    /// <summary>Rend le dossier visible au HP destination uniquement via import manuel (réception SAA ou bouton Importer).</summary>
    public static void EnsureDestinationShare(
        ApplicationDbContext db,
        PatientInterEtabTransfer transfer,
        int? linkedByUserId)
    {
        if (transfer.PatientId <= 0 || transfer.DestinationEtablissementId <= 0)
        {
            return;
        }

        var ownerEtabId = db.Patients.AsNoTracking()
            .Where(p => p.Id == transfer.PatientId)
            .Select(p => (int?)p.EtablissementId)
            .FirstOrDefault();

        if (ownerEtabId is null || ownerEtabId.Value == transfer.DestinationEtablissementId)
        {
            return;
        }

        var alreadyShared = db.PatientEstablishmentShares.Local.Any(s =>
                                s.PatientId == transfer.PatientId
                                && s.EtablissementId == transfer.DestinationEtablissementId)
                            || db.PatientEstablishmentShares.Any(s =>
                                s.PatientId == transfer.PatientId
                                && s.EtablissementId == transfer.DestinationEtablissementId);

        if (alreadyShared)
        {
            return;
        }

        db.PatientEstablishmentShares.Add(new PatientEstablishmentShare
        {
            PatientId = transfer.PatientId,
            EtablissementId = transfer.DestinationEtablissementId,
            LinkedAt = DateTime.UtcNow,
            LinkedByUserId = linkedByUserId,
        });
    }

    private static string FormatPatientName(Patient? patient)
    {
        if (patient is null)
        {
            return "—";
        }

        var name = $"{patient.FirstName} {patient.LastName}".Trim();
        return string.IsNullOrEmpty(name) ? (patient.Ipp ?? "Patient") : name;
    }
}
