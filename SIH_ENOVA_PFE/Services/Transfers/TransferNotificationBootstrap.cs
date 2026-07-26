using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Transfers;

/// <summary>Rattrapage des notifications SAA manquantes pour les transferts inter-établissements actifs.</summary>
public static class TransferNotificationBootstrap
{
    public static async Task EnsureAsync(
        ApplicationDbContext db,
        EstablishmentNotificationService notifications,
        ILogger logger,
        CancellationToken ct = default)
    {
        await ReconcileStaleNotificationsAsync(db, logger, ct);
        await BackfillTransferPatientAccessAsync(db, logger, ct);
        await RemovePrematureDestinationSharesAsync(db, logger, ct);
        await PromoteImportedOwnershipAsync(db, logger, ct);

        var activeTransfers = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationEtablissement)
            .Where(t =>
                t.Status != PatientInterEtabTransferStatuses.Cancelled
                && t.Status != PatientInterEtabTransferStatuses.Received)
            .ToListAsync(ct);

        if (activeTransfers.Count == 0)
        {
            return;
        }

        var transferIds = activeTransfers.Select(t => t.Id).ToList();
        var existing = await db.EtablissementNotifications.AsNoTracking()
            .Where(n =>
                n.TransferId != null
                && transferIds.Contains(n.TransferId.Value)
                && n.TargetModule == EtablissementNotificationTargets.TransfertsEntrants)
            .Select(n => new { n.TransferId, n.Type })
            .ToListAsync(ct);

        var announced = existing
            .Where(n => n.Type == EtablissementNotificationTypes.TransferAnnounced)
            .Select(n => n.TransferId!.Value)
            .ToHashSet();
        var dispatched = existing
            .Where(n => n.Type == EtablissementNotificationTypes.TransferDispatched)
            .Select(n => n.TransferId!.Value)
            .ToHashSet();

        var added = 0;
        foreach (var transfer in activeTransfers)
        {
            if (transfer.OriginEtablissement is null || transfer.DestinationEtablissement is null)
            {
                continue;
            }

            if (!announced.Contains(transfer.Id)
                && !dispatched.Contains(transfer.Id)
                && transfer.Status is PatientInterEtabTransferStatuses.Initiated
                    or PatientInterEtabTransferStatuses.Accepted)
            {
                notifications.QueueTransferAnnounced(
                    db,
                    transfer,
                    transfer.OriginEtablissement,
                    transfer.DestinationEtablissement,
                    transfer.Patient);
                added++;
            }

            if (transfer.DispatchedAtUtc is not null
                && transfer.VehicleMissionId is not null
                && !dispatched.Contains(transfer.Id))
            {
                var eta = transfer.ExpectedArrivalAtUtc ?? transfer.DispatchedAtUtc.Value.AddMinutes(45);
                notifications.QueueTransferDispatched(
                    db,
                    transfer,
                    transfer.OriginEtablissement,
                    transfer.DestinationEtablissement,
                    transfer.Patient,
                    transfer.VehicleMissionId.Value,
                    transfer.DispatchedAtUtc.Value,
                    eta);
                added++;
            }
        }

        if (added > 0)
        {
            try
            {
                await db.SaveChangesAsync(ct);
                logger.LogInformation("[TRANSFER_NOTIF] backfilled {Count} destination SAA notification(s)", added);
            }
            catch (Exception ex)
            {
                db.ChangeTracker.Clear();
                logger.LogWarning(ex, "[TRANSFER_NOTIF] backfill skipped: {Message}", ex.Message);
            }
        }
    }

    /// <summary>Marque comme lues les notifications dont le transfert a déjà avancé dans le circuit.</summary>
    private static async Task ReconcileStaleNotificationsAsync(
        ApplicationDbContext db,
        ILogger logger,
        CancellationToken ct)
    {
        var unread = await db.EtablissementNotifications
            .Include(n => n.Transfer)
                .ThenInclude(t => t!.AmbulanceSheet)
            .Where(n => n.ReadAtUtc == null && n.TransferId != null)
            .ToListAsync(ct);

        if (unread.Count == 0)
        {
            return;
        }

        var now = DateTime.UtcNow;
        var reconciled = 0;

        foreach (var n in unread)
        {
            var status = n.Transfer?.Status;
            if (status is null)
            {
                continue;
            }

            var obsolete = n.Type switch
            {
                EtablissementNotificationTypes.TransferValidationRequested
                    => status != PatientInterEtabTransferStatuses.ValidationRequested,
                EtablissementNotificationTypes.TransferOriginPendingValidation
                    => status != PatientInterEtabTransferStatuses.PendingValidation,
                EtablissementNotificationTypes.TransferOriginPendingAmbulance
                    => !PatientInterEtabTransferStatuses.IsAwaitingAmbulance(status)
                       || n.Transfer?.AmbulanceSheet is { CompletedAtUtc: not null },
                EtablissementNotificationTypes.TransferAnnounced
                    => status is PatientInterEtabTransferStatuses.InTransit
                       or PatientInterEtabTransferStatuses.Received
                       or PatientInterEtabTransferStatuses.Cancelled,
                _ => false,
            };

            if (!obsolete)
            {
                continue;
            }

            n.ReadAtUtc = now;
            reconciled++;
        }

        if (reconciled > 0)
        {
            await db.SaveChangesAsync(ct);
            logger.LogInformation("[TRANSFER_NOTIF] reconciled {Count} stale notification(s)", reconciled);
        }
    }

    /// <summary>Figé identité patient sur les transferts actifs.</summary>
    private static async Task BackfillTransferPatientAccessAsync(
        ApplicationDbContext db,
        ILogger logger,
        CancellationToken ct)
    {
        var transfers = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .Where(t =>
                t.Status != PatientInterEtabTransferStatuses.Cancelled
                && t.Status != PatientInterEtabTransferStatuses.Received)
            .ToListAsync(ct);

        if (transfers.Count == 0)
        {
            return;
        }

        var updated = 0;
        foreach (var transfer in transfers)
        {
            if (string.IsNullOrWhiteSpace(transfer.PatientDisplayName) && transfer.Patient is not null)
            {
                InterEtabTransferPatientAccess.ApplyPatientSnapshot(transfer, transfer.Patient);
                updated++;
            }
        }

        if (updated > 0 || db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(ct);
            logger.LogInformation("[TRANSFER_NOTIF] backfilled patient snapshot for {Count} transfer(s)", transfers.Count);
        }
    }

    /// <summary>
    /// Retire les partages destination créés automatiquement par l'ancien workflow transfert
    /// (le dossier doit être importé manuellement ou à la réception SAA).
    /// </summary>
    private static async Task RemovePrematureDestinationSharesAsync(
        ApplicationDbContext db,
        ILogger logger,
        CancellationToken ct)
    {
        var activeTransferKeys = await db.PatientInterEtabTransfers.AsNoTracking()
            .Where(t =>
                t.Status != PatientInterEtabTransferStatuses.Cancelled
                && t.Status != PatientInterEtabTransferStatuses.Received)
            .Select(t => new { t.PatientId, t.DestinationEtablissementId })
            .ToListAsync(ct);

        if (activeTransferKeys.Count == 0)
        {
            return;
        }

        var patientIds = activeTransferKeys.Select(x => x.PatientId).Distinct().ToList();
        var ownerByPatient = await db.Patients.AsNoTracking()
            .Where(p => patientIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.EtablissementId, ct);

        var shares = await db.PatientEstablishmentShares
            .Where(s => patientIds.Contains(s.PatientId))
            .ToListAsync(ct);

        var toRemove = shares
            .Where(s => activeTransferKeys.Any(t =>
                t.PatientId == s.PatientId
                && t.DestinationEtablissementId == s.EtablissementId))
            .Where(s => ownerByPatient.TryGetValue(s.PatientId, out var ownerEtab) && ownerEtab != s.EtablissementId)
            .ToList();

        if (toRemove.Count == 0)
        {
            return;
        }

        db.PatientEstablishmentShares.RemoveRange(toRemove);
        await db.SaveChangesAsync(ct);
        logger.LogInformation("[TRANSFER_NOTIF] removed {Count} premature destination share(s)", toRemove.Count);
    }

    /// <summary>
    /// Ancien import = partage sans transfert de propriété. Promeut le propriétaire du dossier
    /// vers l'établissement importateur (ex. Otmane Tanger → HP Casa).
    /// </summary>
    private static async Task PromoteImportedOwnershipAsync(
        ApplicationDbContext db,
        ILogger logger,
        CancellationToken ct)
    {
        var shares = await db.PatientEstablishmentShares
            .Include(s => s.Patient)
            .ToListAsync(ct);

        if (shares.Count == 0)
        {
            return;
        }

        var promoted = 0;
        foreach (var group in shares
                     .Where(s => s.Patient is not null && s.Patient.EtablissementId != s.EtablissementId)
                     .GroupBy(s => s.PatientId))
        {
            var share = group.OrderByDescending(s => s.LinkedAt).First();
            share.Patient!.EtablissementId = share.EtablissementId;
            db.PatientEstablishmentShares.RemoveRange(group);
            promoted++;
        }

        if (promoted == 0)
        {
            return;
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("[TRANSFER_NOTIF] promoted ownership for {Count} imported patient(s)", promoted);
    }
}
