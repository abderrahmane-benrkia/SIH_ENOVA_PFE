using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.Transfers;

public sealed class EstablishmentNotificationService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patients;

    public EstablishmentNotificationService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        PatientService patients)
    {
        _dbFactory = dbFactory;
        _patients = patients;
    }

    public void QueueTransferAnnounced(
        ApplicationDbContext db,
        PatientInterEtabTransfer transfer,
        Etablissement origin,
        Etablissement destination,
        Patient? patient)
    {
        var patientLabel = FormatPatientName(patient);
        var originLabel = FormatEtab(origin);
        var destLabel = FormatEtab(destination);
        var message =
            $"Transfert depuis {originLabel} vers {destLabel}. "
            + $"Patient : {patientLabel}. Motif : {transfer.Reason.Trim()}. "
            + $"Ambulance en cours d'affectation à l'établissement émetteur.";

        AddDestinationNotification(
            db,
            transfer,
            origin,
            destination,
            EtablissementNotificationTypes.TransferAnnounced,
            EtablissementNotificationTargets.ParkAuto,
            $"Transfert annoncé — {originLabel}",
            message);

        AddDestinationNotification(
            db,
            transfer,
            origin,
            destination,
            EtablissementNotificationTypes.TransferAnnounced,
            EtablissementNotificationTargets.TransfertsEntrants,
            $"Transfert entrant annoncé — {originLabel}",
            $"Un patient est transféré depuis {originLabel}. {patientLabel}. Motif : {transfer.Reason.Trim()}. "
            + "Préparez la réception administrative à l'arrivée de l'ambulance.");
    }

    /// <summary>Notifie le Parc Auto de l'établissement émetteur (affectation ambulance).</summary>
    public void QueueTransferOriginPendingAmbulance(
        ApplicationDbContext db,
        PatientInterEtabTransfer transfer,
        Etablissement origin,
        Etablissement destination,
        Patient? patient)
    {
        var patientLabel = FormatPatientName(patient);
        var destLabel = FormatEtab(destination);
        db.EtablissementNotifications.Add(new EtablissementNotification
        {
            DestinationEtablissementId = origin.Id,
            OriginEtablissementId = origin.Id,
            TransferId = transfer.Id > 0 ? transfer.Id : null,
            Transfer = transfer.Id > 0 ? null : transfer,
            Type = EtablissementNotificationTypes.TransferOriginPendingAmbulance,
            TargetModule = EtablissementNotificationTargets.ParkAuto,
            Title = $"Affecter ambulance — vers {destLabel}",
            Message =
                $"Transfert prescrit vers {destLabel}. Patient : {patientLabel}. "
                + $"Motif : {transfer.Reason.Trim()}. "
                + $"Complétez la fiche ambulancier et affectez un véhicule.",
            CreatedAtUtc = DateTime.UtcNow,
        });
    }

    /// <summary>Prescription médecin — Parc Auto origine : revue et demande de validation destination.</summary>
    public void QueueTransferOriginPendingValidation(
        ApplicationDbContext db,
        PatientInterEtabTransfer transfer,
        Etablissement origin,
        Etablissement destination,
        Patient? patient)
    {
        var patientLabel = FormatPatientName(patient);
        var destLabel = FormatEtab(destination);
        db.EtablissementNotifications.Add(new EtablissementNotification
        {
            DestinationEtablissementId = origin.Id,
            OriginEtablissementId = origin.Id,
            TransferId = transfer.Id > 0 ? transfer.Id : null,
            Transfer = transfer.Id > 0 ? null : transfer,
            Type = EtablissementNotificationTypes.TransferOriginPendingValidation,
            TargetModule = EtablissementNotificationTargets.ParkAuto,
            Title = $"Demande de transfert — vers {destLabel}",
            Message =
                $"Nouvelle prescription de transfert vers {destLabel}. Patient : {patientLabel}. "
                + $"Motif : {transfer.Reason.Trim()}. "
                + "Vérifiez les documents et envoyez la demande de validation au HP destination.",
            CreatedAtUtc = DateTime.UtcNow,
        });
    }

    /// <summary>Demande de validation envoyée au Parc Auto du HP destination.</summary>
    public void QueueTransferValidationRequested(
        ApplicationDbContext db,
        PatientInterEtabTransfer transfer,
        Etablissement origin,
        Etablissement destination,
        Patient? patient,
        string? serviceName)
    {
        var patientLabel = FormatPatientName(patient);
        var originLabel = FormatEtab(origin);
        var servicePart = string.IsNullOrWhiteSpace(serviceName) ? string.Empty : $" Service demandé : {serviceName}.";
        var message =
            $"Patient : {patientLabel}. Provenance : {originLabel}.{servicePart} "
            + $"Motif : {transfer.Reason.Trim()}. "
            + "Vérifiez la disponibilité lit/service hors système puis acceptez ou refusez.";

        db.EtablissementNotifications.Add(new EtablissementNotification
        {
            DestinationEtablissementId = destination.Id,
            OriginEtablissementId = origin.Id,
            TransferId = transfer.Id,
            Type = EtablissementNotificationTypes.TransferValidationRequested,
            TargetModule = EtablissementNotificationTargets.ParkAuto,
            Title = "Nouvelle demande de transfert",
            Message = message,
            CreatedAtUtc = DateTime.UtcNow,
        });
    }

    /// <summary>HP destination a accepté — notification au Parc Auto origine.</summary>
    public void QueueTransferAccepted(
        ApplicationDbContext db,
        PatientInterEtabTransfer transfer,
        Etablissement origin,
        Etablissement destination,
        Patient? patient,
        string? notes)
    {
        var patientLabel = FormatPatientName(patient);
        var destLabel = FormatEtab(destination);
        var notesPart = string.IsNullOrWhiteSpace(notes) ? string.Empty : $" Notes : {notes.Trim()}";
        db.EtablissementNotifications.Add(new EtablissementNotification
        {
            DestinationEtablissementId = origin.Id,
            OriginEtablissementId = destination.Id,
            TransferId = transfer.Id,
            Type = EtablissementNotificationTypes.TransferAccepted,
            TargetModule = EtablissementNotificationTargets.ParkAuto,
            Title = $"Transfert accepté — {destLabel}",
            Message =
                $"Le HP destination a accepté le transfert de {patientLabel} vers {destLabel}.{notesPart} "
                + "Vous pouvez affecter l'ambulance.",
            CreatedAtUtc = DateTime.UtcNow,
        });
    }

    /// <summary>HP destination a refusé — notification au Parc Auto origine.</summary>
    public void QueueTransferRefused(
        ApplicationDbContext db,
        PatientInterEtabTransfer transfer,
        Etablissement origin,
        Etablissement destination,
        Patient? patient,
        string refusalReason)
    {
        var patientLabel = FormatPatientName(patient);
        var destLabel = FormatEtab(destination);
        db.EtablissementNotifications.Add(new EtablissementNotification
        {
            DestinationEtablissementId = origin.Id,
            OriginEtablissementId = destination.Id,
            TransferId = transfer.Id,
            Type = EtablissementNotificationTypes.TransferRefused,
            TargetModule = EtablissementNotificationTargets.ParkAuto,
            Title = $"Transfert refusé — {destLabel}",
            Message =
                $"Le HP destination a refusé le transfert de {patientLabel}. "
                + $"Motif du refus : {refusalReason.Trim()}",
            CreatedAtUtc = DateTime.UtcNow,
        });
    }

    public void MarkOriginPendingAmbulanceRead(
        ApplicationDbContext db,
        int transferId,
        int originEtablissementId,
        int? readByUserId)
    {
        MarkTransferNotificationsRead(
            db,
            transferId,
            originEtablissementId,
            readByUserId,
            EtablissementNotificationTypes.TransferOriginPendingAmbulance);
    }

    public void MarkTransferNotificationsRead(
        ApplicationDbContext db,
        int transferId,
        int destinationEtablissementId,
        int? readByUserId,
        params string[] types)
    {
        var now = DateTime.UtcNow;
        var typeFilter = types.Length > 0 ? types.ToHashSet(StringComparer.Ordinal) : null;

        var rows = db.EtablissementNotifications.Local
            .Where(n =>
                n.TransferId == transferId
                && n.DestinationEtablissementId == destinationEtablissementId
                && n.ReadAtUtc == null
                && (typeFilter == null || typeFilter.Contains(n.Type)))
            .ToList();

        if (rows.Count == 0)
        {
            rows = db.EtablissementNotifications
                .Where(n =>
                    n.TransferId == transferId
                    && n.DestinationEtablissementId == destinationEtablissementId
                    && n.ReadAtUtc == null
                    && (typeFilter == null || typeFilter.Contains(n.Type)))
                .ToList();
        }

        foreach (var n in rows)
        {
            n.ReadAtUtc = now;
            n.ReadByUserId = readByUserId;
        }
    }

    public void QueueTransferDispatched(
        ApplicationDbContext db,
        PatientInterEtabTransfer transfer,
        Etablissement origin,
        Etablissement destination,
        Patient? patient,
        int vehicleMissionId,
        DateTime dispatchedAtUtc,
        DateTime? expectedArrivalUtc)
    {
        var patientLabel = FormatPatientName(patient);
        var originLabel = FormatEtab(origin);
        var resolvedEta = expectedArrivalUtc ?? dispatchedAtUtc.AddMinutes(45);
        var etaLocal = resolvedEta.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
        var depLocal = dispatchedAtUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");

        var dispatchMessage =
            $"Départ le {depLocal} depuis {originLabel}. "
            + $"Arrivée prévue : {etaLocal}. Patient : {patientLabel}.";

        AddDestinationNotification(
            db,
            transfer,
            origin,
            destination,
            EtablissementNotificationTypes.TransferDispatched,
            EtablissementNotificationTargets.ParkAuto,
            $"Ambulance en route — {originLabel}",
            dispatchMessage,
            vehicleMissionId,
            dispatchedAtUtc,
            resolvedEta);

        AddDestinationNotification(
            db,
            transfer,
            origin,
            destination,
            EtablissementNotificationTypes.TransferDispatched,
            EtablissementNotificationTargets.TransfertsEntrants,
            $"Ambulance en route — {originLabel}",
            dispatchMessage,
            vehicleMissionId,
            dispatchedAtUtc,
            resolvedEta);
    }

    private static void AddDestinationNotification(
        ApplicationDbContext db,
        PatientInterEtabTransfer transfer,
        Etablissement origin,
        Etablissement destination,
        string type,
        string targetModule,
        string title,
        string message,
        int? vehicleMissionId = null,
        DateTime? dispatchedAtUtc = null,
        DateTime? expectedArrivalAtUtc = null)
    {
        db.EtablissementNotifications.Add(new EtablissementNotification
        {
            DestinationEtablissementId = destination.Id,
            OriginEtablissementId = origin.Id,
            TransferId = transfer.Id > 0 ? transfer.Id : null,
            Transfer = transfer.Id > 0 ? null : transfer,
            Type = type,
            TargetModule = targetModule,
            Title = title,
            Message = message,
            VehicleMissionId = vehicleMissionId,
            DispatchedAtUtc = dispatchedAtUtc,
            ExpectedArrivalAtUtc = expectedArrivalAtUtc,
            CreatedAtUtc = DateTime.UtcNow,
        });
    }

    public async Task<int> CountUnreadAsync(
        ClaimsPrincipal user,
        string targetModule = EtablissementNotificationTargets.ParkAuto,
        CancellationToken ct = default)
    {
        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return 0;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.EtablissementNotifications.AsNoTracking()
            .CountAsync(n =>
                n.DestinationEtablissementId == etabId.Value
                && n.TargetModule == targetModule
                && n.ReadAtUtc == null,
                ct);
    }

    public async Task<IReadOnlyList<EtablissementNotificationDto>> ListForDestinationAsync(
        ClaimsPrincipal user,
        bool unreadOnly = false,
        string targetModule = EtablissementNotificationTargets.ParkAuto,
        CancellationToken ct = default)
    {
        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<EtablissementNotificationDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.EtablissementNotifications.AsNoTracking()
            .Include(n => n.OriginEtablissement)
            .Include(n => n.Transfer)
                .ThenInclude(t => t!.Patient)
            .Include(n => n.Transfer)
                .ThenInclude(t => t!.DestinationEtablissement)
            .Include(n => n.Transfer)
                .ThenInclude(t => t!.AmbulanceSheet)
            .Where(n => n.DestinationEtablissementId == etabId.Value && n.TargetModule == targetModule);

        if (unreadOnly)
        {
            q = q.Where(n => n.ReadAtUtc == null);
        }

        var rows = await q
            .OrderByDescending(n => n.CreatedAtUtc)
            .Take(100)
            .ToListAsync(ct);

        return rows.Select(Map).ToList();
    }

    public async Task<(bool Ok, string? Error)> MarkReadAsync(
        int notificationId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini.");
        }

        var uid = PatientService.GetUserId(user);
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var n = await db.EtablissementNotifications
            .FirstOrDefaultAsync(x =>
                x.Id == notificationId && x.DestinationEtablissementId == etabId.Value,
                ct);

        if (n is null)
        {
            return (false, "Notification introuvable.");
        }

        if (n.ReadAtUtc is null)
        {
            n.ReadAtUtc = DateTime.UtcNow;
            n.ReadByUserId = uid;
            await db.SaveChangesAsync(ct);
        }

        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> MarkAllReadAsync(
        ClaimsPrincipal user,
        string targetModule = EtablissementNotificationTargets.ParkAuto,
        CancellationToken ct = default)
    {
        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini.");
        }

        var uid = PatientService.GetUserId(user);
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var rows = await db.EtablissementNotifications
            .Where(n =>
                n.DestinationEtablissementId == etabId.Value
                && n.TargetModule == targetModule
                && n.ReadAtUtc == null)
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        foreach (var n in rows)
        {
            n.ReadAtUtc = now;
            n.ReadByUserId = uid;
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    private static EtablissementNotificationDto Map(EtablissementNotification n)
    {
        var transfer = n.Transfer;
        var status = transfer?.Status;
        var expectedArrival = n.ExpectedArrivalAtUtc
            ?? transfer?.ExpectedArrivalAtUtc
            ?? transfer?.AmbulanceSheet?.EstimatedArrivalUtc
            ?? (n.DispatchedAtUtc ?? transfer?.DispatchedAtUtc)?.AddMinutes(45);

        return new EtablissementNotificationDto
        {
            Id = n.Id,
            Type = n.Type,
            Title = n.Title,
            Message = n.Message,
            OriginEtablissementName = n.OriginEtablissement?.Name ?? "—",
            OriginCity = n.OriginEtablissement?.City,
            DestinationEtablissementName = transfer?.DestinationEtablissement?.Name,
            DestinationCity = transfer?.DestinationEtablissement?.City,
            RequiresAmbulanceAssignment =
                n.Type == EtablissementNotificationTypes.TransferOriginPendingAmbulance
                && status is not null
                && PatientInterEtabTransferStatuses.IsAwaitingAmbulance(status)
                && transfer?.AmbulanceSheet?.CompletedAtUtc is null,
            RequiresValidationRequest =
                n.Type == EtablissementNotificationTypes.TransferOriginPendingValidation
                && status == PatientInterEtabTransferStatuses.PendingValidation,
            RequiresValidationDecision =
                n.Type == EtablissementNotificationTypes.TransferValidationRequested
                && status == PatientInterEtabTransferStatuses.ValidationRequested,
            PatientName = transfer is null
                ? null
                : InterEtabTransferPatientAccess.ResolvePatientName(transfer),
            Priority = transfer?.AmbulanceSheet?.Priority,
            CreatedAtUtc = n.CreatedAtUtc,
            DispatchedAtUtc = n.DispatchedAtUtc ?? transfer?.DispatchedAtUtc,
            ExpectedArrivalAtUtc = expectedArrival,
            TransferId = n.TransferId,
            IsRead = n.ReadAtUtc is not null,
        };
    }

    private static string FormatEtab(Etablissement e) =>
        string.IsNullOrWhiteSpace(e.City) ? e.Name : $"{e.Name} ({e.City})";

    private static string FormatPatientName(Patient? p)
    {
        if (p is null)
        {
            return "—";
        }

        var name = $"{p.FirstName} {p.LastName}".Trim();
        return string.IsNullOrEmpty(name) ? (p.Ipp ?? "Patient") : name;
    }
}
