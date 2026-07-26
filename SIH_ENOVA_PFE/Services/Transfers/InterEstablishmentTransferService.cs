using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admissions;
using SIH_ENOVA_PFE.Services.ParkAuto;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.Transfers;

/// <summary>Transfert clinique inter-établissements : partage dossier, mission ambulance, réception.</summary>
public sealed class InterEstablishmentTransferService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patients;
    private readonly AdmissionService _admissions;
    private readonly VehicleMissionService _missions;
    private readonly EstablishmentNotificationService _notifications;

    public InterEstablishmentTransferService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        PatientService patients,
        AdmissionService admissions,
        VehicleMissionService missions,
        EstablishmentNotificationService notifications)
    {
        _dbFactory = dbFactory;
        _patients = patients;
        _admissions = admissions;
        _missions = missions;
        _notifications = notifications;
    }

    public async Task<(bool Ok, string? Error, InterEtabTransferResultDto? Result)> InitiateUrgentTransferAsync(
        InitiateInterEtabTransferCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patients.CanAccessPatientIdAsync(cmd.PatientId, user, ct))
        {
            return (false, "Patient inaccessible.", null);
        }

        var originEtabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (originEtabId is null)
        {
            return (false, "Établissement d'origine non résolu.", null);
        }

        if (string.IsNullOrWhiteSpace(cmd.Reason) || string.IsNullOrWhiteSpace(cmd.DriverName))
        {
            return (false, "Motif et chauffeur sont obligatoires.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var stay = await db.HospitalStays
            .Include(s => s.Patient)
            .Include(s => s.PatientAdmission)
            .FirstOrDefaultAsync(
                s => s.Id == cmd.OriginHospitalStayId
                     && s.PatientId == cmd.PatientId
                     && s.EtablissementId == originEtabId.Value
                     && s.Status == "Active",
                ct);

        if (stay is null)
        {
            return (false, "Séjour hospitalier actif introuvable à l'établissement d'origine.", null);
        }

        var destEtab = await db.Etablissements.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == cmd.DestinationEtablissementId && e.IsActive && !e.IsDeleted, ct);
        if (destEtab is null)
        {
            return (false, "Établissement de destination invalide.", null);
        }

        if (destEtab.Id == originEtabId.Value)
        {
            return (false, "La destination doit être un autre établissement.", null);
        }

        if (!string.IsNullOrWhiteSpace(cmd.SimulationMarker)
            && await db.PatientInterEtabTransfers.AnyAsync(t => t.SimulationMarker == cmd.SimulationMarker, ct))
        {
            var existing = await db.PatientInterEtabTransfers.AsNoTracking()
                .FirstAsync(t => t.SimulationMarker == cmd.SimulationMarker, ct);
            return (true, null, new InterEtabTransferResultDto
            {
                TransferId = existing.Id,
                PatientId = existing.PatientId,
                VehicleMissionId = existing.VehicleMissionId,
                DestinationAdmissionId = existing.DestinationAdmissionId,
                Status = existing.Status,
            });
        }

        var destLabel = $"{destEtab.Name} — {destEtab.City}";
        var patientDisplay = stay.Patient is null
            ? "Patient"
            : $"{stay.Patient.FirstName} {stay.Patient.LastName}".Trim();

        var missionForm = new VehicleMissionFormModel
        {
            VehicleId = cmd.VehicleId,
            HospitalStayId = stay.Id,
            PatientId = cmd.PatientId,
            OriginEtablissementId = originEtabId.Value,
            DestinationEtablissementId = destEtab.Id,
            TransferReason = cmd.Reason.Trim(),
            DriverName = cmd.DriverName.Trim(),
            PatientName = patientDisplay,
            Destination = destLabel,
            DepartureDate = DateTime.UtcNow,
            Priority = VehicleMissionPriorities.Urgente,
            Status = VehicleMissionStatuses.EnCours,
            Notes = cmd.ClinicalSummary,
        };

        var (missionOk, missionErr, missionId) = await _missions.SaveAsync(missionForm, user, ct);
        if (!missionOk || missionId is null)
        {
            return (false, missionErr ?? "Mission ambulance non créée.", null);
        }

        var uid = PatientService.GetUserId(user);
        var now = DateTime.UtcNow;
        var transfer = new PatientInterEtabTransfer
        {
            PatientId = cmd.PatientId,
            OriginEtablissementId = originEtabId.Value,
            DestinationEtablissementId = destEtab.Id,
            OriginAdmissionId = stay.PatientAdmissionId,
            OriginHospitalStayId = stay.Id,
            VehicleMissionId = missionId,
            Reason = cmd.Reason.Trim(),
            ClinicalSummary = string.IsNullOrWhiteSpace(cmd.ClinicalSummary) ? null : cmd.ClinicalSummary.Trim(),
            Status = PatientInterEtabTransferStatuses.InTransit,
            InitiatedAtUtc = now,
            InitiatedByUserId = uid,
            DestinationNotifiedAtUtc = now,
            DispatchedAtUtc = now,
            ExpectedArrivalAtUtc = now.AddMinutes(45),
            SimulationMarker = string.IsNullOrWhiteSpace(cmd.SimulationMarker) ? null : cmd.SimulationMarker.Trim(),
        };
        InterEtabTransferPatientAccess.ApplyPatientSnapshot(transfer, stay.Patient);

        db.PatientInterEtabTransfers.Add(transfer);

        db.HospitalStayMovements.Add(new HospitalStayMovement
        {
            HospitalStayId = stay.Id,
            MovementType = "InterEtabTransferOut",
            OccurredAtUtc = DateTime.UtcNow,
            FromServiceHospitalId = stay.ServiceHospitalId,
            FromRoomCode = stay.RoomCode,
            FromBedCode = stay.BedCode,
            ToServiceHospitalId = stay.ServiceHospitalId,
            ToRoomCode = stay.RoomCode,
            ToBedCode = stay.BedCode,
            PerformedByUserId = uid ?? 1,
            Notes = $"Transfert urgent vers {destLabel}. Motif: {cmd.Reason.Trim()}",
        });

        if (uid is not null)
        {
            db.AuditLogs.Add(new AuditLog
            {
                UserId = uid.Value,
                Action = $"INTER_ETAB_TRANSFER_INIT patient={cmd.PatientId} dest={destEtab.Id} mission={missionId}",
                ActionDate = DateTime.UtcNow,
            });
        }

        await db.SaveChangesAsync(ct);

        var originEtab = await db.Etablissements.AsNoTracking()
            .FirstAsync(e => e.Id == originEtabId.Value, ct);
        _notifications.QueueTransferAnnounced(db, transfer, originEtab, destEtab, stay.Patient);
        _notifications.QueueTransferDispatched(
            db,
            transfer,
            originEtab,
            destEtab,
            stay.Patient,
            missionId.Value,
            transfer.DispatchedAtUtc!.Value,
            transfer.ExpectedArrivalAtUtc);
        await db.SaveChangesAsync(ct);

        return (true, null, new InterEtabTransferResultDto
        {
            TransferId = transfer.Id,
            PatientId = transfer.PatientId,
            VehicleMissionId = missionId,
            Status = transfer.Status,
        });
    }

    public async Task<(bool Ok, string? Error, InterEtabTransferResultDto? Result)> ReceiveAtDestinationAsync(
        ReceiveInterEtabTransferCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var role = user.FindFirstValue(ClaimTypes.Role);
        if (!Rbac.CanReceiveInterEtabTransfer(role))
        {
            return (false, "La réception des transferts entrants est réservée à l'agent d'admission SAA (ou à un administrateur).", null);
        }

        var destEtabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (destEtabId is null)
        {
            return (false, "Établissement de réception non résolu.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .FirstOrDefaultAsync(t => t.Id == cmd.TransferId, ct);

        if (transfer is null)
        {
            return (false, "Transfert introuvable.", null);
        }

        if (transfer.DestinationEtablissementId != destEtabId.Value)
        {
            return (false, "Ce transfert n'est pas destiné à votre établissement.", null);
        }

        if (transfer.Status == PatientInterEtabTransferStatuses.Received)
        {
            return (true, null, new InterEtabTransferResultDto
            {
                TransferId = transfer.Id,
                PatientId = transfer.PatientId,
                VehicleMissionId = transfer.VehicleMissionId,
                DestinationAdmissionId = transfer.DestinationAdmissionId,
                Status = transfer.Status,
            });
        }

        if (transfer.Status != PatientInterEtabTransferStatuses.InTransit
            && transfer.Status != PatientInterEtabTransferStatuses.Initiated
            && transfer.Status != PatientInterEtabTransferStatuses.Accepted)
        {
            return (false, "Statut de transfert incompatible avec la réception.", null);
        }

        var import = await _patients.ImportToCurrentEstablishmentAsync(transfer.PatientId, user, ct);
        if (!import.Ok)
        {
            return (false, import.Message, null);
        }

        var admissionForm = new AdmissionFormModel
        {
            ServiceHospitalId = cmd.ServiceHospitalId,
            HospitalUnitId = cmd.HospitalUnitId,
            MotifAdmission = string.IsNullOrWhiteSpace(cmd.MotifReception)
                ? $"Réception transfert depuis établissement #{transfer.OriginEtablissementId}"
                : cmd.MotifReception.Trim(),
            TypeAdmission = "Transfert inter-établissement",
            RealAdmissionDate = DateOnly.FromDateTime(DateTime.UtcNow),
            TreatingDoctorId = cmd.TreatingDoctorId,
            DebtorCategory = AdmissionDebtorCategories.Mutuelles,
            Convention = transfer.Patient?.DefaultConvention ?? "CNSS",
            Organisme = transfer.Patient?.DefaultOrganisme ?? "CNSS",
            NumeroImmatriculation = transfer.Patient?.DefaultNumeroImmatriculation,
            AssureNom = transfer.Patient is null
                ? null
                : $"{transfer.Patient.FirstName} {transfer.Patient.LastName}".Trim(),
            Commentaire = $"Réception transfert #{transfer.Id} | {transfer.Reason}",
            AdmissionStatus = AdmissionWorkflowStatuses.Ouverte,
        };

        var (admOk, admErr, admId) = await _admissions.CreateAsync(transfer.PatientId, admissionForm, user, ct);
        if (!admOk || admId is null)
        {
            return (false, admErr ?? "Admission de réception non créée.", null);
        }

        transfer = await db.PatientInterEtabTransfers.FirstAsync(t => t.Id == cmd.TransferId, ct);
        transfer.Status = PatientInterEtabTransferStatuses.Received;
        transfer.DestinationAdmissionId = admId;
        transfer.ReceivedAtUtc = DateTime.UtcNow;
        transfer.ReceivedByUserId = PatientService.GetUserId(user);

        if (transfer.VehicleMissionId is int mid)
        {
            var mission = await db.VehicleMissions.Include(m => m.Vehicle)
                .FirstOrDefaultAsync(m => m.Id == mid, ct);
            if (mission is not null && mission.Status == VehicleMissionStatuses.EnCours)
            {
                var returnKm = mission.DepartureKm + 120;
                mission.ReturnKm = returnKm;
                mission.ReturnDate = DateTime.UtcNow;
                mission.Status = VehicleMissionStatuses.Terminee;
                if (mission.Vehicle is not null)
                {
                    mission.Vehicle.Kilometrage = returnKm;
                    mission.Vehicle.Status = VehicleStatuses.Disponible;
                }
            }
        }

        var uid = PatientService.GetUserId(user);
        if (uid is not null)
        {
            db.AuditLogs.Add(new AuditLog
            {
                UserId = uid.Value,
                Action = $"INTER_ETAB_TRANSFER_RECV transfer={transfer.Id} admission={admId}",
                ActionDate = DateTime.UtcNow,
            });
        }

        await db.SaveChangesAsync(ct);

        return (true, null, new InterEtabTransferResultDto
        {
            TransferId = transfer.Id,
            PatientId = transfer.PatientId,
            VehicleMissionId = transfer.VehicleMissionId,
            DestinationAdmissionId = admId,
            Status = transfer.Status,
        });
    }
}
