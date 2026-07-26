using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.ParkAuto;
using SIH_ENOVA_PFE.Services.Patients;
using SIH_ENOVA_PFE.Services.Seed;
using SIH_ENOVA_PFE.Services.Admissions;

namespace SIH_ENOVA_PFE.Services.Transfers;

/// <summary>Transfert inter-établissement : prescription médecin, affectation Parc Auto, réception HP destination.</summary>
public sealed class ConsultationInterEtabTransferService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patients;
    private readonly VehicleMissionService _missions;
    private readonly EstablishmentNotificationService _notifications;
    private readonly InterEtabTransferAttachmentStorage _attachmentStorage;

    public ConsultationInterEtabTransferService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        PatientService patients,
        VehicleMissionService missions,
        EstablishmentNotificationService notifications,
        InterEtabTransferAttachmentStorage attachmentStorage)
    {
        _dbFactory = dbFactory;
        _patients = patients;
        _missions = missions;
        _notifications = notifications;
        _attachmentStorage = attachmentStorage;
    }

    public async Task<IReadOnlyList<EtablissementOptionDto>> ListDestinationEstablishmentsAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var originEtabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (originEtabId is null)
        {
            return Array.Empty<EtablissementOptionDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var catalogCodes = NationalDemoSeedCatalog.CanonicalEstablishmentCodes;
        return await db.Etablissements.AsNoTracking()
            .Where(e => e.IsActive && !e.IsDeleted
                        && e.Id != originEtabId.Value
                        && catalogCodes.Contains(e.Code))
            .OrderBy(e => e.Name)
            .Select(e => new EtablissementOptionDto
            {
                Id = e.Id,
                Label = e.Name + (e.City != null ? $" — {e.City}" : string.Empty),
            })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ServiceHospitalOptionDto>> ListDestinationServicesAsync(
        CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.ServiceHospitals.AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new ServiceHospitalOptionDto { Id = s.Id, Name = s.Name })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<AccompanyingStaffOptionDto>> ListAccompanyingStaffAsync(
        int admissionId,
        string urgencyLevel,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var originEtabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (originEtabId is null)
        {
            return Array.Empty<AccompanyingStaffOptionDto>();
        }

        var level = InterEtabTransferUrgencyLevels.Normalize(urgencyLevel);
        if (InterEtabTransferUrgencyLevels.IsGrave(level))
        {
            return Array.Empty<AccompanyingStaffOptionDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var admission = await db.PatientAdmissions.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == admissionId && a.EtablissementId == originEtabId.Value, ct);
        if (admission is null)
        {
            return Array.Empty<AccompanyingStaffOptionDto>();
        }

        return await ListServiceAccompanyingStaffAsync(db, admission.ServiceHospitalId, originEtabId.Value, ct);
    }

    public async Task<ConsultationTransferPackageDto?> GetPackageForAdmissionAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patients.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return null;
        }

        var originEtabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (originEtabId is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var admission = await db.PatientAdmissions.AsNoTracking()
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(
                a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == originEtabId.Value,
                ct);
        if (admission is null)
        {
            return null;
        }

        var transfer = await db.PatientInterEtabTransfers.AsNoTracking()
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationEtablissement)
            .Include(t => t.DestinationServiceHospital)
            .Include(t => t.AmbulanceSheet)
            .Include(t => t.NurseSheet)
            .Include(t => t.Attachments)
            .Where(t => t.OriginAdmissionId == admissionId
                        && t.Status != PatientInterEtabTransferStatuses.Cancelled
                        && t.Status != PatientInterEtabTransferStatuses.Received)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync(ct);

        if (transfer is null)
        {
            return new ConsultationTransferPackageDto
            {
                PatientId = patientId,
                PatientName = FormatPatientName(admission.Patient),
                PatientCin = admission.Patient?.Cin ?? "—",
                OriginAdmissionId = admissionId,
                CanEditMedical = CanEditMedical(GetRoles(user)),
            };
        }

        return MapPackage(transfer, admission, CanEditMedical(GetRoles(user)));
    }

    public async Task<(bool Ok, string? Error, ConsultationTransferPackageDto? Package)> UpdatePrescriptionFromConsultationAsync(
        UpdateConsultationTransferCommand cmd,
        ClaimsPrincipal user,
        IReadOnlyList<TransferAttachmentUpload>? uploads = null,
        CancellationToken ct = default)
    {
        if (!CanEditMedical(GetRoles(user)))
        {
            return (false, "Seul le médecin peut modifier un transfert.", null);
        }

        if (!await _patients.CanAccessPatientIdAsync(cmd.PatientId, user, ct))
        {
            return (false, "Patient inaccessible.", null);
        }

        if (string.IsNullOrWhiteSpace(cmd.Reason))
        {
            return (false, "Le motif de transfert est obligatoire.", null);
        }

        if (cmd.DestinationServiceHospitalId <= 0)
        {
            return (false, "Le service de destination est obligatoire.", null);
        }

        var urgency = InterEtabTransferUrgencyLevels.Normalize(cmd.UrgencyLevel);
        var isGrave = InterEtabTransferUrgencyLevels.IsGrave(urgency);

        if (!isGrave && cmd.AccompanyingUserId <= 0)
        {
            return (false, "Sélectionnez l'accompagnant (aide-soignant ou infirmier du service).", null);
        }

        if (isGrave && string.IsNullOrWhiteSpace(cmd.AccompanyingManualName))
        {
            return (false, "Saisissez le nom de l'anesthésiste accompagnant (cas grave).", null);
        }

        var originEtabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (originEtabId is null)
        {
            return (false, "Établissement d'origine non résolu.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .Include(t => t.NurseSheet)
            .Include(t => t.AmbulanceSheet)
            .Include(t => t.Attachments)
            .FirstOrDefaultAsync(
                t => t.Id == cmd.TransferId
                     && t.PatientId == cmd.PatientId
                     && t.OriginAdmissionId == cmd.OriginAdmissionId
                     && t.OriginEtablissementId == originEtabId.Value,
                ct);

        if (transfer is null)
        {
            return (false, "Transfert introuvable.", null);
        }

        if (!IsPrescriptionEditable(transfer))
        {
            return (false, "Cette prescription ne peut plus être modifiée (ambulance affectée ou transport lancé).", null);
        }

        var admission = await db.PatientAdmissions
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(
                a => a.Id == cmd.OriginAdmissionId
                     && a.PatientId == cmd.PatientId
                     && a.EtablissementId == originEtabId.Value,
                ct);
        if (admission is null)
        {
            return (false, "Admission introuvable.", null);
        }

        var dest = await db.Etablissements
            .FirstOrDefaultAsync(e => e.Id == cmd.DestinationEtablissementId && e.IsActive && !e.IsDeleted, ct);
        if (dest is null || dest.Id == originEtabId.Value)
        {
            return (false, "HP de destination invalide.", null);
        }

        var destService = await db.ServiceHospitals
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == cmd.DestinationServiceHospitalId, ct);
        if (destService is null)
        {
            return (false, "Service de destination invalide.", null);
        }

        User? accompanyant = null;
        string accompanyRole;
        string accompanyName;
        string? accompanyMatricule;

        if (isGrave)
        {
            accompanyRole = InterEtabAccompanyingRoles.AnesthesisteBloc;
            accompanyName = cmd.AccompanyingManualName!.Trim();
            accompanyMatricule = string.IsNullOrWhiteSpace(cmd.AccompanyingManualMatricule)
                ? null
                : cmd.AccompanyingManualMatricule.Trim();
        }
        else
        {
            accompanyant = await db.Users.AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == cmd.AccompanyingUserId && u.IsActive, ct);
            if (accompanyant is null)
            {
                return (false, "Accompagnant introuvable.", null);
            }

            accompanyRole = accompanyant.Role?.Name == RbacAideSoignant.RoleName
                ? InterEtabAccompanyingRoles.AideSoignantService
                : InterEtabAccompanyingRoles.InfirmierService;
            accompanyName = FormatUserName(accompanyant);
            accompanyMatricule = accompanyant.Cin;
        }

        var uid = PatientService.GetUserId(user);
        var now = DateTime.UtcNow;
        var destChanged = transfer.DestinationEtablissementId != dest.Id;
        var previousDestId = transfer.DestinationEtablissementId;
        var previousStatus = transfer.Status;

        transfer.DestinationEtablissementId = dest.Id;
        transfer.DestinationServiceHospitalId = destService.Id;
        transfer.Reason = cmd.Reason.Trim();
        transfer.ClinicalSummary = string.IsNullOrWhiteSpace(cmd.MedicalNotes) ? null : cmd.MedicalNotes.Trim();
        transfer.UrgencyLevel = urgency;
        transfer.UpdatedAtUtc = now;
        InterEtabTransferPatientAccess.ApplyPatientSnapshot(transfer, admission.Patient);

        ReplaceAttachments(db, transfer, cmd.Attachments, uid, now);

        await db.SaveChangesAsync(ct);
        var uploadError = await SaveNewAttachmentFilesAsync(transfer, uploads, ct);
        if (uploadError is not null)
        {
            return (false, uploadError, null);
        }

        if (uploads is { Count: > 0 })
        {
            await db.SaveChangesAsync(ct);
        }

        var nurse = transfer.NurseSheet;
        if (nurse is null)
        {
            nurse = new InterEtabTransferNurseSheet { TransferId = transfer.Id };
            db.InterEtabTransferNurseSheets.Add(nurse);
            transfer.NurseSheet = nurse;
        }

        nurse.AccompanyingRole = accompanyRole;
        nurse.AccompanyingUserId = accompanyant?.Id;
        nurse.NurseName = accompanyName;
        nurse.NurseMatricule = accompanyMatricule;
        nurse.AllergiesAndAlerts = admission.Patient?.Allergies;
        nurse.TreatmentInProgress = admission.Patient?.CurrentTreatments;
        nurse.CompletedAtUtc = now;
        nurse.CompletedByUserId = uid;

        var ambSheet = transfer.AmbulanceSheet;
        if (ambSheet is null)
        {
            ambSheet = new InterEtabTransferAmbulanceSheet
            {
                TransferId = transfer.Id,
                PickupLocation = $"Consultation — {admission.AdmissionNumber}",
            };
            db.InterEtabTransferAmbulanceSheets.Add(ambSheet);
            transfer.AmbulanceSheet = ambSheet;
        }

        ambSheet.Priority = isGrave ? VehicleMissionPriorities.Urgente : VehicleMissionPriorities.Normale;

        if (uid is not null)
        {
            db.AuditLogs.Add(new AuditLog
            {
                UserId = uid.Value,
                Action = $"INTER_ETAB_UPDATE id={transfer.Id} dest={dest.Id}",
                ActionDate = now,
            });
        }

        if (destChanged)
        {
            if (previousStatus is PatientInterEtabTransferStatuses.ValidationRequested
                or PatientInterEtabTransferStatuses.Accepted
                or PatientInterEtabTransferStatuses.Initiated
                or PatientInterEtabTransferStatuses.Refused)
            {
                ResetWorkflowAfterDoctorDestinationChange(transfer);
            }
            else
            {
                transfer.DestinationNotifiedAtUtc = null;
            }

            var originEtab = await db.Etablissements
                .AsNoTracking()
                .FirstAsync(e => e.Id == originEtabId.Value, ct);

            if (previousDestId != dest.Id)
            {
                _notifications.MarkTransferNotificationsRead(
                    db,
                    transfer.Id,
                    previousDestId,
                    uid,
                    EtablissementNotificationTypes.TransferValidationRequested,
                    EtablissementNotificationTypes.TransferRefused,
                    EtablissementNotificationTypes.TransferAnnounced);
            }

            _notifications.MarkTransferNotificationsRead(
                db,
                transfer.Id,
                originEtabId.Value,
                uid,
                EtablissementNotificationTypes.TransferRefused,
                EtablissementNotificationTypes.TransferOriginPendingValidation);

            _notifications.QueueTransferAnnounced(db, transfer, originEtab, dest, admission.Patient);
        }

        await db.SaveChangesAsync(ct);
        var pkg = await GetPackageForAdmissionAsync(cmd.OriginAdmissionId, cmd.PatientId, user, ct);
        return (true, null, pkg);
    }

    public async Task<(bool Ok, string? Error, ConsultationTransferPackageDto? Package)> InitiateFromConsultationAsync(
        InitiateConsultationTransferCommand cmd,
        ClaimsPrincipal user,
        IReadOnlyList<TransferAttachmentUpload>? uploads = null,
        CancellationToken ct = default)
    {
        if (!CanEditMedical(GetRoles(user)))
        {
            return (false, "Seul le médecin peut prescrire un transfert.", null);
        }

        if (!await _patients.CanAccessPatientIdAsync(cmd.PatientId, user, ct))
        {
            return (false, "Patient inaccessible.", null);
        }

        if (string.IsNullOrWhiteSpace(cmd.Reason))
        {
            return (false, "Le motif de transfert est obligatoire.", null);
        }

        if (cmd.DestinationServiceHospitalId <= 0)
        {
            return (false, "Le service de destination est obligatoire.", null);
        }

        var urgency = InterEtabTransferUrgencyLevels.Normalize(cmd.UrgencyLevel);
        var isGrave = InterEtabTransferUrgencyLevels.IsGrave(urgency);

        if (!isGrave && cmd.AccompanyingUserId <= 0)
        {
            return (false, "Sélectionnez l'accompagnant (aide-soignant ou infirmier du service).", null);
        }

        if (isGrave && string.IsNullOrWhiteSpace(cmd.AccompanyingManualName))
        {
            return (false, "Saisissez le nom de l'anesthésiste accompagnant (cas grave).", null);
        }
        var originEtabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (originEtabId is null)
        {
            return (false, "Établissement d'origine non résolu.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var admission = await db.PatientAdmissions
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(
                a => a.Id == cmd.OriginAdmissionId
                     && a.PatientId == cmd.PatientId
                     && a.EtablissementId == originEtabId.Value,
                ct);
        if (admission is null)
        {
            return (false, "Admission introuvable.", null);
        }

        if (await db.PatientInterEtabTransfers.AnyAsync(
                t => t.OriginAdmissionId == cmd.OriginAdmissionId
                     && t.Status != PatientInterEtabTransferStatuses.Cancelled
                     && t.Status != PatientInterEtabTransferStatuses.Received,
                ct))
        {
            return (false, "Un transfert est déjà en cours pour cette consultation.", null);
        }

        var dest = await db.Etablissements
            .FirstOrDefaultAsync(e => e.Id == cmd.DestinationEtablissementId && e.IsActive && !e.IsDeleted, ct);
        if (dest is null || dest.Id == originEtabId.Value)
        {
            return (false, "HP de destination invalide.", null);
        }

        var originEtab = await db.Etablissements
            .AsNoTracking()
            .FirstAsync(e => e.Id == originEtabId.Value, ct);

        var destService = await db.ServiceHospitals
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == cmd.DestinationServiceHospitalId, ct);
        if (destService is null)
        {
            return (false, "Service de destination invalide.", null);
        }

        User? accompanyant = null;
        string accompanyRole;
        string accompanyName;
        string? accompanyMatricule;

        if (isGrave)
        {
            accompanyRole = InterEtabAccompanyingRoles.AnesthesisteBloc;
            accompanyName = cmd.AccompanyingManualName!.Trim();
            accompanyMatricule = string.IsNullOrWhiteSpace(cmd.AccompanyingManualMatricule)
                ? null
                : cmd.AccompanyingManualMatricule.Trim();
        }
        else
        {
            accompanyant = await db.Users.AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == cmd.AccompanyingUserId && u.IsActive, ct);
            if (accompanyant is null)
            {
                return (false, "Accompagnant introuvable.", null);
            }

            accompanyRole = accompanyant.Role?.Name == RbacAideSoignant.RoleName
                ? InterEtabAccompanyingRoles.AideSoignantService
                : InterEtabAccompanyingRoles.InfirmierService;
            accompanyName = FormatUserName(accompanyant);
            accompanyMatricule = accompanyant.Cin;
        }

        var uid = PatientService.GetUserId(user);
        var now = DateTime.UtcNow;
        var transfer = new PatientInterEtabTransfer
        {
            PatientId = cmd.PatientId,
            OriginEtablissementId = originEtabId.Value,
            DestinationEtablissementId = dest.Id,
            DestinationServiceHospitalId = destService.Id,
            OriginAdmissionId = cmd.OriginAdmissionId,
            Reason = cmd.Reason.Trim(),
            ClinicalSummary = string.IsNullOrWhiteSpace(cmd.MedicalNotes) ? null : cmd.MedicalNotes.Trim(),
            UrgencyLevel = urgency,
            Status = PatientInterEtabTransferStatuses.PendingValidation,
            InitiatedAtUtc = now,
            UpdatedAtUtc = now,
            InitiatedByUserId = uid,
        };
        InterEtabTransferPatientAccess.ApplyPatientSnapshot(transfer, admission.Patient);

        db.PatientInterEtabTransfers.Add(transfer);
        AddAttachments(db, transfer, cmd.Attachments, uid, now);
        db.InterEtabTransferNurseSheets.Add(new InterEtabTransferNurseSheet
        {
            Transfer = transfer,
            AccompanyingRole = accompanyRole,
            AccompanyingUserId = accompanyant?.Id,
            NurseName = accompanyName,
            NurseMatricule = accompanyMatricule,
            AllergiesAndAlerts = admission.Patient?.Allergies,
            TreatmentInProgress = admission.Patient?.CurrentTreatments,
            CompletedAtUtc = now,
            CompletedByUserId = uid,
        });
        db.InterEtabTransferAmbulanceSheets.Add(new InterEtabTransferAmbulanceSheet
        {
            Transfer = transfer,
            PickupLocation = $"Consultation — {admission.AdmissionNumber}",
            Priority = isGrave ? VehicleMissionPriorities.Urgente : VehicleMissionPriorities.Normale,
            DriverName = string.Empty,
            ParamedicName = string.Empty,
        });

        if (uid is not null)
        {
            db.AuditLogs.Add(new AuditLog
            {
                UserId = uid.Value,
                Action = $"INTER_ETAB_PRESCRIBE dest={dest.Id} patient={cmd.PatientId}",
                ActionDate = now,
            });
        }

        await db.SaveChangesAsync(ct);

        var uploadError = await SaveNewAttachmentFilesAsync(transfer, uploads, ct);
        if (uploadError is not null)
        {
            return (false, uploadError, null);
        }

        if (uploads is { Count: > 0 })
        {
            await db.SaveChangesAsync(ct);
        }

        _notifications.QueueTransferOriginPendingValidation(db, transfer, originEtab, dest, admission.Patient);

        await db.SaveChangesAsync(ct);
        var pkg = await GetPackageForAdmissionAsync(cmd.OriginAdmissionId, cmd.PatientId, user, ct);
        return (true, null, pkg);
    }

    public async Task<(bool Ok, string? Error)> RequestValidationAsync(
        RequestTransferValidationCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanManageParkAuto(GetRoles(user)))
        {
            return (false, "Accès réservé au gestionnaire Parc Automobile.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .Include(t => t.DestinationEtablissement)
            .Include(t => t.DestinationServiceHospital)
            .Include(t => t.OriginEtablissement)
            .FirstOrDefaultAsync(t => t.Id == cmd.TransferId, ct);

        if (transfer is null)
        {
            return (false, "Transfert introuvable.");
        }

        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null || transfer.OriginEtablissementId != etabId.Value)
        {
            return (false, "Accès refusé.");
        }

        if (transfer.Status != PatientInterEtabTransferStatuses.PendingValidation)
        {
            return (false, "Ce transfert n'est pas en attente de demande de validation.");
        }

        var uid = PatientService.GetUserId(user);
        var now = DateTime.UtcNow;
        transfer.Status = PatientInterEtabTransferStatuses.ValidationRequested;
        transfer.ValidationRequestedAtUtc = now;
        transfer.ValidationRequestedByUserId = uid;
        transfer.UpdatedAtUtc = now;

        if (transfer.OriginEtablissement is not null && transfer.DestinationEtablissement is not null)
        {
            _notifications.QueueTransferValidationRequested(
                db,
                transfer,
                transfer.OriginEtablissement,
                transfer.DestinationEtablissement,
                transfer.Patient,
                transfer.DestinationServiceHospital?.Name);
            _notifications.MarkTransferNotificationsRead(
                db,
                transfer.Id,
                transfer.OriginEtablissementId,
                uid,
                EtablissementNotificationTypes.TransferOriginPendingValidation);
        }

        if (uid is not null)
        {
            db.AuditLogs.Add(new AuditLog
            {
                UserId = uid.Value,
                Action = $"INTER_ETAB_VALIDATION_REQUEST transfer={transfer.Id}",
                ActionDate = now,
            });
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> AcceptTransferAsync(
        AcceptTransferValidationCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanManageParkAuto(GetRoles(user)))
        {
            return (false, "Accès réservé au gestionnaire Parc Automobile.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationEtablissement)
            .FirstOrDefaultAsync(t => t.Id == cmd.TransferId, ct);

        if (transfer is null)
        {
            return (false, "Transfert introuvable.");
        }

        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null || transfer.DestinationEtablissementId != etabId.Value)
        {
            return (false, "Accès refusé.");
        }

        if (transfer.Status != PatientInterEtabTransferStatuses.ValidationRequested)
        {
            return (false, "Ce transfert n'est pas en attente de décision.");
        }

        var uid = PatientService.GetUserId(user);
        var now = DateTime.UtcNow;
        transfer.Status = PatientInterEtabTransferStatuses.Accepted;
        transfer.DecisionAtUtc = now;
        transfer.DecisionByUserId = uid;
        transfer.DecisionNotes = string.IsNullOrWhiteSpace(cmd.Notes) ? null : cmd.Notes.Trim();
        transfer.RefusalReason = null;
        transfer.UpdatedAtUtc = now;

        if (transfer.OriginEtablissement is not null && transfer.DestinationEtablissement is not null)
        {
            _notifications.MarkTransferNotificationsRead(
                db,
                transfer.Id,
                transfer.DestinationEtablissementId,
                uid,
                EtablissementNotificationTypes.TransferValidationRequested);
            _notifications.QueueTransferAccepted(
                db,
                transfer,
                transfer.OriginEtablissement,
                transfer.DestinationEtablissement,
                transfer.Patient,
                transfer.DecisionNotes);
            _notifications.QueueTransferOriginPendingAmbulance(
                db,
                transfer,
                transfer.OriginEtablissement,
                transfer.DestinationEtablissement,
                transfer.Patient);
        }

        if (uid is not null)
        {
            db.AuditLogs.Add(new AuditLog
            {
                UserId = uid.Value,
                Action = $"INTER_ETAB_ACCEPTED transfer={transfer.Id}",
                ActionDate = now,
            });
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> RefuseTransferAsync(
        RefuseTransferValidationCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanManageParkAuto(GetRoles(user)))
        {
            return (false, "Accès réservé au gestionnaire Parc Automobile.");
        }

        if (string.IsNullOrWhiteSpace(cmd.RefusalReason))
        {
            return (false, "Le motif de refus est obligatoire.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationEtablissement)
            .FirstOrDefaultAsync(t => t.Id == cmd.TransferId, ct);

        if (transfer is null)
        {
            return (false, "Transfert introuvable.");
        }

        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null || transfer.DestinationEtablissementId != etabId.Value)
        {
            return (false, "Accès refusé.");
        }

        if (transfer.Status != PatientInterEtabTransferStatuses.ValidationRequested)
        {
            return (false, "Ce transfert n'est pas en attente de décision.");
        }

        var uid = PatientService.GetUserId(user);
        var now = DateTime.UtcNow;
        transfer.Status = PatientInterEtabTransferStatuses.Refused;
        transfer.DecisionAtUtc = now;
        transfer.DecisionByUserId = uid;
        transfer.RefusalReason = cmd.RefusalReason.Trim();
        transfer.DecisionNotes = null;
        transfer.UpdatedAtUtc = now;

        if (transfer.OriginEtablissement is not null && transfer.DestinationEtablissement is not null)
        {
            _notifications.MarkTransferNotificationsRead(
                db,
                transfer.Id,
                transfer.DestinationEtablissementId,
                uid,
                EtablissementNotificationTypes.TransferValidationRequested);
            _notifications.QueueTransferRefused(
                db,
                transfer,
                transfer.OriginEtablissement,
                transfer.DestinationEtablissement,
                transfer.Patient,
                transfer.RefusalReason);
        }

        if (uid is not null)
        {
            db.AuditLogs.Add(new AuditLog
            {
                UserId = uid.Value,
                Action = $"INTER_ETAB_REFUSED transfer={transfer.Id}",
                ActionDate = now,
            });
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ResendValidationAsync(
        ResendTransferValidationCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanManageParkAuto(GetRoles(user)))
        {
            return (false, "Accès réservé au gestionnaire Parc Automobile.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationEtablissement)
            .Include(t => t.DestinationServiceHospital)
            .FirstOrDefaultAsync(t => t.Id == cmd.TransferId, ct);

        if (transfer is null)
        {
            return (false, "Transfert introuvable.");
        }

        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null || transfer.OriginEtablissementId != etabId.Value)
        {
            return (false, "Accès refusé.");
        }

        if (transfer.Status != PatientInterEtabTransferStatuses.Refused)
        {
            return (false, "Seuls les transferts refusés peuvent être renvoyés en validation.");
        }

        var uid = PatientService.GetUserId(user);
        var now = DateTime.UtcNow;
        transfer.Status = PatientInterEtabTransferStatuses.ValidationRequested;
        transfer.ValidationRequestedAtUtc = now;
        transfer.ValidationRequestedByUserId = uid;
        transfer.DecisionAtUtc = null;
        transfer.DecisionByUserId = null;
        transfer.RefusalReason = null;
        transfer.DecisionNotes = null;
        transfer.UpdatedAtUtc = now;

        if (transfer.OriginEtablissement is not null && transfer.DestinationEtablissement is not null)
        {
            _notifications.QueueTransferValidationRequested(
                db,
                transfer,
                transfer.OriginEtablissement,
                transfer.DestinationEtablissement,
                transfer.Patient,
                transfer.DestinationServiceHospital?.Name);
        }

        if (uid is not null)
        {
            db.AuditLogs.Add(new AuditLog
            {
                UserId = uid.Value,
                Action = $"INTER_ETAB_VALIDATION_RESEND transfer={transfer.Id}",
                ActionDate = now,
            });
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ChangeDestinationAndRequestValidationAsync(
        ChangeTransferDestinationCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanManageParkAuto(GetRoles(user)))
        {
            return (false, "Accès réservé au gestionnaire Parc Automobile.");
        }

        if (cmd.DestinationEtablissementId <= 0 || cmd.DestinationServiceHospitalId <= 0)
        {
            return (false, "HP et service de destination sont obligatoires.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationEtablissement)
            .Include(t => t.DestinationServiceHospital)
            .FirstOrDefaultAsync(t => t.Id == cmd.TransferId, ct);

        if (transfer is null)
        {
            return (false, "Transfert introuvable.");
        }

        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null || transfer.OriginEtablissementId != etabId.Value)
        {
            return (false, "Accès refusé.");
        }

        if (transfer.Status != PatientInterEtabTransferStatuses.Refused)
        {
            return (false, "Seuls les transferts refusés peuvent être renvoyés vers un autre HP.");
        }

        var dest = await db.Etablissements
            .FirstOrDefaultAsync(e => e.Id == cmd.DestinationEtablissementId && e.IsActive && !e.IsDeleted, ct);
        if (dest is null || dest.Id == etabId.Value)
        {
            return (false, "HP de destination invalide.");
        }

        var destService = await db.ServiceHospitals.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == cmd.DestinationServiceHospitalId, ct);
        if (destService is null)
        {
            return (false, "Service de destination invalide.");
        }

        var uid = PatientService.GetUserId(user);
        var now = DateTime.UtcNow;
        transfer.DestinationEtablissementId = dest.Id;
        transfer.DestinationServiceHospitalId = destService.Id;
        transfer.Status = PatientInterEtabTransferStatuses.ValidationRequested;
        transfer.ValidationRequestedAtUtc = now;
        transfer.ValidationRequestedByUserId = uid;
        transfer.DecisionAtUtc = null;
        transfer.DecisionByUserId = null;
        transfer.RefusalReason = null;
        transfer.DecisionNotes = null;
        transfer.DestinationNotifiedAtUtc = null;
        transfer.UpdatedAtUtc = now;

        if (transfer.OriginEtablissement is not null)
        {
            _notifications.MarkTransferNotificationsRead(
                db,
                transfer.Id,
                transfer.OriginEtablissementId,
                uid,
                EtablissementNotificationTypes.TransferRefused,
                EtablissementNotificationTypes.TransferOriginPendingValidation);

            _notifications.QueueTransferValidationRequested(
                db,
                transfer,
                transfer.OriginEtablissement,
                dest,
                transfer.Patient,
                destService.Name);
        }

        if (uid is not null)
        {
            db.AuditLogs.Add(new AuditLog
            {
                UserId = uid.Value,
                Action = $"INTER_ETAB_CHANGE_DEST transfer={transfer.Id} dest={dest.Id}",
                ActionDate = now,
            });
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<int> CountParkAutoInboxAsync(ClaimsPrincipal user, CancellationToken ct = default)
    {
        var items = await ListParkAutoInboxAsync(user, ct);
        return items.Count;
    }

    public async Task<IReadOnlyList<ParkTransferInboxItemDto>> ListParkAutoInboxAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null || !CanManageParkAuto(GetRoles(user)))
        {
            return Array.Empty<ParkTransferInboxItemDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var rows = await db.PatientInterEtabTransfers.AsNoTracking()
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationEtablissement)
            .Include(t => t.DestinationServiceHospital)
            .Include(t => t.AmbulanceSheet)
            .Where(t =>
                (t.OriginEtablissementId == etabId.Value
                 && (t.Status == PatientInterEtabTransferStatuses.PendingValidation
                     || t.Status == PatientInterEtabTransferStatuses.Refused
                     || (t.Status == PatientInterEtabTransferStatuses.Accepted
                         && t.AmbulanceSheet != null
                         && t.AmbulanceSheet.CompletedAtUtc == null)
                     || (t.Status == PatientInterEtabTransferStatuses.Initiated
                         && t.AmbulanceSheet != null
                         && t.AmbulanceSheet.CompletedAtUtc == null)))
                || (t.DestinationEtablissementId == etabId.Value
                    && (t.Status == PatientInterEtabTransferStatuses.ValidationRequested
                        || t.Status == PatientInterEtabTransferStatuses.InTransit)))
            .OrderByDescending(t => t.UpdatedAtUtc ?? t.InitiatedAtUtc)
            .ToListAsync(ct);

        var items = new List<ParkTransferInboxItemDto>();
        foreach (var t in rows)
        {
            var isOrigin = t.OriginEtablissementId == etabId.Value;
            var item = MapInboxItem(t, etabId.Value, isOrigin);
            if (item is not null)
            {
                items.Add(item);
            }
        }

        return items.OrderByDescending(i => i.SortAtUtc).ToList();
    }

    public async Task<IReadOnlyList<ParkTransferHistoryItemDto>> ListParkAutoHistoryAsync(
        ParkTransferHistoryFilters filters,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null || !CanManageParkAuto(GetRoles(user)))
        {
            return Array.Empty<ParkTransferHistoryItemDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.PatientInterEtabTransfers.AsNoTracking()
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationEtablissement)
            .Include(t => t.AmbulanceSheet)
            .Where(t => t.OriginEtablissementId == etabId.Value
                        || t.DestinationEtablissementId == etabId.Value);

        q = q.Where(t =>
            t.Status == PatientInterEtabTransferStatuses.Received
            || t.Status == PatientInterEtabTransferStatuses.Cancelled
            || t.Status == PatientInterEtabTransferStatuses.InTransit
            || t.Status == PatientInterEtabTransferStatuses.Refused
            || (t.Status == PatientInterEtabTransferStatuses.ValidationRequested
                && t.OriginEtablissementId == etabId.Value)
            || (t.Status == PatientInterEtabTransferStatuses.Accepted
                && t.AmbulanceSheet != null
                && t.AmbulanceSheet.CompletedAtUtc != null));

        if (filters.FromUtc is { } from)
        {
            q = q.Where(t => t.InitiatedAtUtc >= from);
        }

        if (filters.ToUtc is { } to)
        {
            q = q.Where(t => t.InitiatedAtUtc <= to);
        }

        if (!string.IsNullOrWhiteSpace(filters.Status))
        {
            q = q.Where(t => t.Status == filters.Status);
        }

        var rows = await q
            .OrderByDescending(t => t.UpdatedAtUtc ?? t.InitiatedAtUtc)
            .Take(200)
            .ToListAsync(ct);

        var patientQ = (filters.PatientQuery ?? string.Empty).Trim();
        var originQ = (filters.OriginQuery ?? string.Empty).Trim();
        var destQ = (filters.DestinationQuery ?? string.Empty).Trim();

        return rows
            .Select(t => MapHistoryItem(t, etabId.Value))
            .Where(h =>
            {
                if (patientQ.Length > 0
                    && !h.PatientName.Contains(patientQ, StringComparison.OrdinalIgnoreCase)
                    && !h.PatientCin.Contains(patientQ, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (originQ.Length > 0
                    && !h.OriginName.Contains(originQ, StringComparison.OrdinalIgnoreCase)
                    && !h.OriginCity.Contains(originQ, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (destQ.Length > 0
                    && !h.DestinationName.Contains(destQ, StringComparison.OrdinalIgnoreCase)
                    && !h.DestinationCity.Contains(destQ, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                return true;
            })
            .ToList();
    }

    public async Task<ParkTransferDetailDto?> GetTransferDetailForParkAutoAsync(
        int transferId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null || !CanManageParkAuto(GetRoles(user)))
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var t = await db.PatientInterEtabTransfers.AsNoTracking()
            .Include(x => x.Patient)
            .Include(x => x.OriginEtablissement)
            .Include(x => x.DestinationEtablissement)
            .Include(x => x.DestinationServiceHospital)
            .Include(x => x.NurseSheet)
            .Include(x => x.AmbulanceSheet)
            .Include(x => x.Attachments)
            .FirstOrDefaultAsync(x =>
                x.Id == transferId
                && (x.OriginEtablissementId == etabId.Value || x.DestinationEtablissementId == etabId.Value),
                ct);

        return t is null ? null : MapTransferDetail(t);
    }

    public async Task<IReadOnlyList<DestinationValidationTransferDto>> ListPendingValidationAtDestinationAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var destEtabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (destEtabId is null || !CanManageParkAuto(GetRoles(user)))
        {
            return Array.Empty<DestinationValidationTransferDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var rows = await db.PatientInterEtabTransfers.AsNoTracking()
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationServiceHospital)
            .Include(t => t.Attachments)
            .Where(t => t.DestinationEtablissementId == destEtabId.Value
                        && t.Status == PatientInterEtabTransferStatuses.ValidationRequested)
            .OrderByDescending(t => t.ValidationRequestedAtUtc)
            .ToListAsync(ct);

        return rows.Select(MapDestinationValidation).ToList();
    }

    public async Task<TransferPrintDto?> GetPrintDataAsync(
        int transferId,
        int admissionId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var originEtabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (originEtabId is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.PatientInterEtabTransfers.AsNoTracking()
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationEtablissement)
            .Include(t => t.OriginAdmission)
                .ThenInclude(a => a!.ServiceHospital)
            .Include(t => t.NurseSheet)
            .Include(t => t.InitiatedByUser)
            .FirstOrDefaultAsync(
                t => t.Id == transferId
                     && t.OriginAdmissionId == admissionId
                     && t.OriginEtablissementId == originEtabId.Value,
                ct);
        if (transfer is null)
        {
            return null;
        }

        var nurse = transfer.NurseSheet;
        return new TransferPrintDto
        {
            TransferId = transfer.Id,
            PatientName = InterEtabTransferPatientAccess.ResolvePatientName(transfer),
            PatientCin = InterEtabTransferPatientAccess.ResolvePatientCin(transfer),
            PatientAge = transfer.Patient is { } p
                ? (int?)(DateOnly.FromDateTime(DateTime.UtcNow).Year - p.BirthDate.Year)
                : null,
            OriginEtablissementName = transfer.OriginEtablissement?.Name ?? "—",
            DestinationEtablissementName = transfer.DestinationEtablissement is null
                ? "—"
                : $"{transfer.DestinationEtablissement.Name} — {transfer.DestinationEtablissement.City}",
            DestinationName = transfer.DestinationEtablissement?.Name ?? "—",
            DestinationCity = transfer.DestinationEtablissement?.City ?? "—",
            Reason = transfer.Reason,
            UrgencyLabel = InterEtabTransferUrgencyLevels.Label(transfer.UrgencyLevel ?? InterEtabTransferUrgencyLevels.CasStandard),
            AccompanyingRoleLabel = InterEtabAccompanyingRoles.Label(nurse?.AccompanyingRole ?? string.Empty),
            AccompanyingName = nurse?.NurseName ?? "—",
            AccompanyingMatricule = nurse?.NurseMatricule,
            DoctorName = transfer.InitiatedByUser is null ? "—" : FormatUserName(transfer.InitiatedByUser),
            OriginCity = transfer.OriginEtablissement?.City ?? "—",
            OriginAdmissionNumber = transfer.OriginAdmission?.AdmissionNumber ?? "—",
            OriginServiceName = transfer.OriginAdmission?.ServiceHospital?.Name ?? "—",
            UrgencyLevel = transfer.UrgencyLevel ?? InterEtabTransferUrgencyLevels.CasStandard,
            InitiatedAt = transfer.InitiatedAtUtc.ToLocalTime(),
            PrintedAt = DateTime.Now,
        };
    }

    public async Task<IReadOnlyList<ParkPendingTransferDto>> ListPendingForParkAutoAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null || !CanManageParkAuto(GetRoles(user)))
        {
            return Array.Empty<ParkPendingTransferDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var rows = await db.PatientInterEtabTransfers.AsNoTracking()
            .Include(t => t.Patient)
            .Include(t => t.DestinationEtablissement)
            .Include(t => t.DestinationServiceHospital)
            .Include(t => t.NurseSheet)
            .Include(t => t.AmbulanceSheet)
            .Include(t => t.OriginAdmission)
            .Include(t => t.Attachments)
            .Where(t => t.OriginEtablissementId == etabId.Value
                        && (t.Status == PatientInterEtabTransferStatuses.Accepted
                            || (t.Status == PatientInterEtabTransferStatuses.Initiated
                                && t.AmbulanceSheet != null
                                && t.AmbulanceSheet.CompletedAtUtc == null)))
            .OrderBy(t => t.InitiatedAtUtc)
            .ToListAsync(ct);

        return rows.Select(t => new ParkPendingTransferDto
        {
            TransferId = t.Id,
            PatientId = t.PatientId,
            PatientName = FormatPatientName(t.Patient),
            PatientCin = InterEtabTransferPatientAccess.ResolvePatientCin(t),
            DestinationName = t.DestinationEtablissement is null
                ? "—"
                : $"{t.DestinationEtablissement.Name} — {t.DestinationEtablissement.City}",
            DestinationServiceName = t.DestinationServiceHospital?.Name,
            Reason = t.Reason,
            MedicalNotes = t.ClinicalSummary,
            UrgencyLabel = InterEtabTransferUrgencyLevels.Label(t.UrgencyLevel),
            AccompanyingName = t.NurseSheet?.NurseName ?? "—",
            AccompanyingRoleLabel = InterEtabAccompanyingRoles.Label(t.NurseSheet?.AccompanyingRole ?? string.Empty),
            InitiatedAtUtc = t.InitiatedAtUtc,
            AdmissionNumber = t.OriginAdmission?.AdmissionNumber ?? "—",
            RawStatus = t.Status,
            StatusLabel = MapStatusLabel(t.Status, t.AmbulanceSheet?.CompletedAtUtc, t.DestinationAdmissionId),
            RefusalReason = t.RefusalReason,
            RequiresValidationRequest = t.Status == PatientInterEtabTransferStatuses.PendingValidation,
            CanAssignAmbulance = PatientInterEtabTransferStatuses.IsAwaitingAmbulance(t.Status)
                                 && t.AmbulanceSheet?.CompletedAtUtc is null,
            Attachments = MapAttachments(t.Attachments),
        }).ToList();
    }

    public async Task<IReadOnlyList<ParkPendingTransferDto>> ListOriginInitiationWorkflowAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null || !CanManageParkAuto(GetRoles(user)))
        {
            return Array.Empty<ParkPendingTransferDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var rows = await db.PatientInterEtabTransfers.AsNoTracking()
            .Include(t => t.Patient)
            .Include(t => t.DestinationEtablissement)
            .Include(t => t.DestinationServiceHospital)
            .Include(t => t.NurseSheet)
            .Include(t => t.AmbulanceSheet)
            .Include(t => t.OriginAdmission)
            .Include(t => t.Attachments)
            .Where(t => t.OriginEtablissementId == etabId.Value
                        && (t.Status == PatientInterEtabTransferStatuses.PendingValidation
                            || t.Status == PatientInterEtabTransferStatuses.Refused))
            .OrderByDescending(t => t.UpdatedAtUtc ?? t.InitiatedAtUtc)
            .ToListAsync(ct);

        return rows.Select(t => new ParkPendingTransferDto
        {
            TransferId = t.Id,
            PatientId = t.PatientId,
            PatientName = InterEtabTransferPatientAccess.ResolvePatientName(t),
            PatientCin = InterEtabTransferPatientAccess.ResolvePatientCin(t),
            DestinationName = t.DestinationEtablissement is null
                ? "—"
                : $"{t.DestinationEtablissement.Name} — {t.DestinationEtablissement.City}",
            DestinationServiceName = t.DestinationServiceHospital?.Name,
            DestinationEtablissementId = t.DestinationEtablissementId,
            DestinationServiceHospitalId = t.DestinationServiceHospitalId,
            Reason = t.Reason,
            MedicalNotes = t.ClinicalSummary,
            UrgencyLabel = InterEtabTransferUrgencyLevels.Label(t.UrgencyLevel),
            AccompanyingName = t.NurseSheet?.NurseName ?? "—",
            AccompanyingRoleLabel = InterEtabAccompanyingRoles.Label(t.NurseSheet?.AccompanyingRole ?? string.Empty),
            InitiatedAtUtc = t.InitiatedAtUtc,
            AdmissionNumber = t.OriginAdmission?.AdmissionNumber ?? "—",
            RawStatus = t.Status,
            StatusLabel = MapStatusLabel(t.Status, t.AmbulanceSheet?.CompletedAtUtc, t.DestinationAdmissionId),
            RefusalReason = t.RefusalReason,
            RequiresValidationRequest = t.Status == PatientInterEtabTransferStatuses.PendingValidation,
            CanAssignAmbulance = false,
            Attachments = MapAttachments(t.Attachments),
        }).ToList();
    }

    public async Task<IReadOnlyList<VehicleOptionDto>> ListAmbulancesAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<VehicleOptionDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Vehicles.AsNoTracking()
            .Where(v => v.EtablissementId == etabId.Value && v.Type == VehicleTypes.Ambulance)
            .OrderBy(v => v.Matricule)
            .Select(v => new VehicleOptionDto { Id = v.Id, Label = $"{v.Matricule} — {v.Brand} {v.Model}" })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> AssignAmbulanceAndDispatchAsync(
        AssignParkAmbulanceCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanManageParkAuto(GetRoles(user)))
        {
            return (false, "Accès réservé au gestionnaire Parc Automobile.");
        }

        if (cmd.VehicleId <= 0
            || (string.IsNullOrWhiteSpace(cmd.ParamedicName) && string.IsNullOrWhiteSpace(cmd.DriverName)))
        {
            return (false, "Véhicule et ambulancier / chauffeur sont obligatoires.");
        }

        var crewName = string.IsNullOrWhiteSpace(cmd.ParamedicName)
            ? cmd.DriverName.Trim()
            : cmd.ParamedicName.Trim();
        var driverName = string.IsNullOrWhiteSpace(cmd.DriverName) ? crewName : cmd.DriverName.Trim();
        var paramedicName = string.IsNullOrWhiteSpace(cmd.ParamedicName) ? driverName : cmd.ParamedicName.Trim();

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .Include(t => t.DestinationEtablissement)
            .Include(t => t.NurseSheet)
            .Include(t => t.AmbulanceSheet)
            .FirstOrDefaultAsync(t => t.Id == cmd.TransferId, ct);

        if (transfer is null)
        {
            return (false, "Transfert introuvable.");
        }

        var etabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null || transfer.OriginEtablissementId != etabId.Value)
        {
            return (false, "Accès refusé.");
        }

        if (!PatientInterEtabTransferStatuses.IsAwaitingAmbulance(transfer.Status))
        {
            return (false, "Ce transfert n'est pas encore accepté par le HP destination.");
        }

        var sheet = transfer.AmbulanceSheet;
        if (sheet is null)
        {
            sheet = new InterEtabTransferAmbulanceSheet { TransferId = transfer.Id };
            db.InterEtabTransferAmbulanceSheets.Add(sheet);
        }

        sheet.VehicleId = cmd.VehicleId;
        sheet.DriverName = driverName;
        sheet.ParamedicName = paramedicName;
        sheet.ParamedicMatricule = string.IsNullOrWhiteSpace(cmd.ParamedicMatricule) ? null : cmd.ParamedicMatricule.Trim();
        sheet.Priority = string.IsNullOrWhiteSpace(cmd.Priority) ? VehicleMissionPriorities.Normale : cmd.Priority.Trim();
        sheet.TransportObservations = cmd.TransportNotes?.Trim();
        var departure = DateTime.UtcNow;
        sheet.DepartureTimeUtc = departure;
        var eta = cmd.ExpectedArrivalAtUtc;
        if (eta is null || eta <= departure)
        {
            eta = departure.AddMinutes(45);
        }

        sheet.EstimatedArrivalUtc = eta;
        sheet.CompletedAtUtc = DateTime.UtcNow;
        sheet.CompletedByUserId = PatientService.GetUserId(user);

        await db.SaveChangesAsync(ct);

        var dispatchResult = await DispatchTransferInternalAsync(transfer.Id, user, eta, ct);
        if (!dispatchResult.Ok)
        {
            return dispatchResult;
        }

        await using var db2 = await _dbFactory.CreateDbContextAsync(ct);
        var tracked = await db2.PatientInterEtabTransfers.FirstAsync(t => t.Id == cmd.TransferId, ct);
        tracked.MissionCreatedByUserId = PatientService.GetUserId(user);
        tracked.UpdatedAtUtc = DateTime.UtcNow;
        await db2.SaveChangesAsync(ct);
        return (true, null);
    }

    /// <summary>
    /// Parc Auto destination : notification lue + alerte orale du service.
    /// La réception clinique du patient reste hors système (pas d'admission).
    /// </summary>
    public async Task<(bool Ok, string? Error)> ConfirmLogisticHandoffAsync(
        ConfirmLogisticHandoffCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!CanManageParkAuto(GetRoles(user)))
        {
            return (false, "Accès réservé au gestionnaire Parc Automobile.");
        }

        var destEtabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (destEtabId is null)
        {
            return (false, "Établissement non résolu.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.PatientInterEtabTransfers
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationEtablissement)
            .FirstOrDefaultAsync(t => t.Id == cmd.TransferId, ct);

        if (transfer is null)
        {
            return (false, "Transfert introuvable.");
        }

        if (transfer.DestinationEtablissementId != destEtabId.Value)
        {
            return (false, "Ce transfert n'est pas destiné à votre établissement.");
        }

        if (transfer.Status == PatientInterEtabTransferStatuses.Received)
        {
            return (true, null);
        }

        if (transfer.Status != PatientInterEtabTransferStatuses.InTransit)
        {
            return (false, "Seuls les transferts en route peuvent être clôturés côté logistique.");
        }

        var uid = PatientService.GetUserId(user);
        var now = DateTime.UtcNow;
        transfer.Status = PatientInterEtabTransferStatuses.Received;
        transfer.ReceivedAtUtc = now;
        transfer.ReceivedByUserId = uid;
        transfer.UpdatedAtUtc = now;

        if (transfer.OriginEtablissement is not null && transfer.DestinationEtablissement is not null)
        {
            _notifications.MarkTransferNotificationsRead(
                db,
                transfer.Id,
                transfer.DestinationEtablissementId,
                uid,
                EtablissementNotificationTypes.TransferDispatched,
                EtablissementNotificationTypes.TransferAnnounced);
        }

        if (transfer.VehicleMissionId is int mid)
        {
            var mission = await db.VehicleMissions.Include(m => m.Vehicle)
                .FirstOrDefaultAsync(m => m.Id == mid, ct);
            if (mission is not null && mission.Status == VehicleMissionStatuses.EnCours)
            {
                var returnKm = mission.DepartureKm + 120;
                mission.ReturnKm = returnKm;
                mission.ReturnDate = now;
                mission.Status = VehicleMissionStatuses.Terminee;
                if (mission.Vehicle is not null)
                {
                    mission.Vehicle.Kilometrage = returnKm;
                    mission.Vehicle.Status = VehicleStatuses.Disponible;
                }
            }
        }

        if (uid is not null)
        {
            db.AuditLogs.Add(new AuditLog
            {
                UserId = uid.Value,
                Action = $"INTER_ETAB_HANDOFF_ACK transfer={transfer.Id} (alerte service, sans admission)",
                ActionDate = now,
            });
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<IReadOnlyList<IncomingInterEtabTransferDto>> ListIncomingForDestinationAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var destEtabId = await _patients.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (destEtabId is null)
        {
            return Array.Empty<IncomingInterEtabTransferDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var rows = await db.PatientInterEtabTransfers.AsNoTracking()
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationServiceHospital)
            .Include(t => t.AmbulanceSheet)
            .Include(t => t.NurseSheet)
            .Include(t => t.Attachments)
            .Where(t => t.DestinationEtablissementId == destEtabId.Value
                        && (t.Status == PatientInterEtabTransferStatuses.Accepted
                            || t.Status == PatientInterEtabTransferStatuses.Initiated
                            || t.Status == PatientInterEtabTransferStatuses.InTransit))
            .OrderByDescending(t => t.InitiatedAtUtc)
            .ToListAsync(ct);

        return rows.Select(t => new IncomingInterEtabTransferDto
        {
            TransferId = t.Id,
            PatientId = t.PatientId,
            PatientName = InterEtabTransferPatientAccess.ResolvePatientName(t),
            PatientCin = InterEtabTransferPatientAccess.ResolvePatientCin(t),
            OriginEtablissementName = t.OriginEtablissement?.Name ?? "—",
            OriginCity = t.OriginEtablissement?.City ?? "—",
            DestinationServiceName = t.DestinationServiceHospital?.Name,
            Reason = t.Reason,
            ClinicalSummary = t.ClinicalSummary,
            MedicalNotes = t.ClinicalSummary,
            Status = MapStatusLabel(t.Status, t.AmbulanceSheet?.CompletedAtUtc, t.DestinationAdmissionId),
            RawStatus = t.Status,
            InitiatedAtUtc = t.InitiatedAtUtc,
            DispatchedAtUtc = t.DispatchedAtUtc,
            ExpectedArrivalAtUtc = t.ExpectedArrivalAtUtc ?? t.AmbulanceSheet?.EstimatedArrivalUtc,
            NurseSheetComplete = t.NurseSheet?.CompletedAtUtc is not null,
            AmbulanceSheetComplete = t.AmbulanceSheet?.CompletedAtUtc is not null,
            Priority = t.AmbulanceSheet?.Priority ?? VehicleMissionPriorities.Normale,
            AccompanyingName = t.NurseSheet?.NurseName ?? "—",
            IsNewAnnouncement = t.DispatchedAtUtc is not null || t.DestinationNotifiedAtUtc is not null,
            Attachments = MapAttachments(t.Attachments),
        }).ToList();
    }

    private async Task<(bool Ok, string? Error)> DispatchTransferInternalAsync(
        int transferId,
        ClaimsPrincipal user,
        DateTime? expectedArrivalUtc,
        CancellationToken ct)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var transfer = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.AmbulanceSheet)
            .Include(t => t.NurseSheet)
            .Include(t => t.DestinationEtablissement)
            .FirstOrDefaultAsync(t => t.Id == transferId, ct);

        if (transfer?.AmbulanceSheet is not { CompletedAtUtc: not null } amb || amb.VehicleId is not int vid)
        {
            return (false, "Fiche ambulancier incomplète.");
        }

        var destLabel = transfer.DestinationEtablissement is null
            ? "Destination"
            : $"{transfer.DestinationEtablissement.Name} — {transfer.DestinationEtablissement.City}";

        var missionForm = new VehicleMissionFormModel
        {
            VehicleId = vid,
            PatientId = transfer.PatientId,
            OriginEtablissementId = transfer.OriginEtablissementId,
            DestinationEtablissementId = transfer.DestinationEtablissementId,
            TransferReason = transfer.Reason,
            DriverName = amb.DriverName,
            PatientName = FormatPatientName(transfer.Patient),
            Destination = destLabel,
            DepartureDate = amb.DepartureTimeUtc ?? DateTime.UtcNow,
            Priority = amb.Priority,
            Status = VehicleMissionStatuses.EnCours,
            Notes = BuildMissionNotes(transfer),
        };

        var (missionOk, missionErr, missionId) = await _missions.SaveAsync(missionForm, user, ct);
        if (!missionOk || missionId is null)
        {
            return (false, missionErr ?? "Mission non créée.");
        }

        transfer = await db.PatientInterEtabTransfers
            .Include(t => t.Patient)
            .Include(t => t.OriginEtablissement)
            .Include(t => t.DestinationEtablissement)
            .FirstAsync(t => t.Id == transferId, ct);
        transfer.VehicleMissionId = missionId;
        transfer.Status = PatientInterEtabTransferStatuses.InTransit;
        transfer.DispatchedAtUtc = DateTime.UtcNow;
        transfer.DestinationNotifiedAtUtc = transfer.DispatchedAtUtc;
        transfer.UpdatedAtUtc = DateTime.UtcNow;
        transfer.ExpectedArrivalAtUtc = expectedArrivalUtc
            ?? amb.EstimatedArrivalUtc
            ?? transfer.DispatchedAtUtc.Value.AddMinutes(45);

        var uid = PatientService.GetUserId(user);
        if (uid is not null)
        {
            db.AuditLogs.Add(new AuditLog
            {
                UserId = uid.Value,
                Action = $"INTER_ETAB_DISPATCH transfer={transferId} mission={missionId}",
                ActionDate = DateTime.UtcNow,
            });
        }

        if (transfer.OriginEtablissement is not null && transfer.DestinationEtablissement is not null)
        {
            _notifications.MarkOriginPendingAmbulanceRead(
                db,
                transfer.Id,
                transfer.OriginEtablissementId,
                uid);

            _notifications.MarkTransferNotificationsRead(
                db,
                transfer.Id,
                transfer.DestinationEtablissementId,
                uid,
                EtablissementNotificationTypes.TransferValidationRequested,
                EtablissementNotificationTypes.TransferAnnounced);

            _notifications.QueueTransferDispatched(
                db,
                transfer,
                transfer.OriginEtablissement,
                transfer.DestinationEtablissement,
                transfer.Patient,
                missionId.Value,
                transfer.DispatchedAtUtc.Value,
                transfer.ExpectedArrivalAtUtc);
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    private static async Task<List<AccompanyingStaffOptionDto>> ListServiceAccompanyingStaffAsync(
        ApplicationDbContext db,
        int serviceHospitalId,
        int etabId,
        CancellationToken ct)
    {
        var roleNames = new[] { RbacAideSoignant.RoleName, Rbac.Infirmier, Rbac.InfirmierChef };
        var roleIds = await db.Roles.AsNoTracking()
            .Where(r => roleNames.Contains(r.Name))
            .ToDictionaryAsync(r => r.Name, r => r.Id, ct);

        var users = await db.Users.AsNoTracking()
            .Include(u => u.Role)
            .Where(u => u.IsActive
                        && u.EtablissementId == etabId
                        && u.ServiceHospitalId == serviceHospitalId
                        && roleIds.Values.Contains(u.RoleId))
            .OrderBy(u => u.LastName)
            .ToListAsync(ct);

        return users.Select(u =>
        {
            var roleName = u.Role?.Name ?? string.Empty;
            var isAide = roleName == RbacAideSoignant.RoleName;
            return new AccompanyingStaffOptionDto
            {
                UserId = u.Id,
                DisplayName = FormatUserName(u),
                Matricule = u.Cin,
                RoleHint = InterEtabAccompanyingRoles.LabelForUserRole(roleName),
                StaffKind = isAide
                    ? InterEtabAccompanyingRoles.AideSoignantService
                    : InterEtabAccompanyingRoles.InfirmierService,
            };
        }).ToList();
    }

    private static ConsultationTransferPackageDto MapPackage(
        PatientInterEtabTransfer transfer,
        PatientAdmission admission,
        bool userCanEditMedical)
    {
        var nurse = transfer.NurseSheet;
        var awaitingValidationRequest = transfer.Status == PatientInterEtabTransferStatuses.PendingValidation;
        var awaitingPark = PatientInterEtabTransferStatuses.IsAwaitingAmbulance(transfer.Status)
                           && transfer.AmbulanceSheet?.CompletedAtUtc is null;

        return new ConsultationTransferPackageDto
        {
            TransferId = transfer.Id,
            Status = MapStatusLabel(transfer.Status, transfer.AmbulanceSheet?.CompletedAtUtc, transfer.DestinationAdmissionId),
            RawStatus = transfer.Status,
            PatientId = transfer.PatientId,
            PatientName = FormatPatientName(admission.Patient),
            PatientCin = admission.Patient?.Cin ?? "—",
            OriginAdmissionId = admission.Id,
            OriginEtablissementName = transfer.OriginEtablissement?.Name ?? "—",
            DestinationEtablissementName = transfer.DestinationEtablissement is null
                ? "—"
                : $"{transfer.DestinationEtablissement.Name} — {transfer.DestinationEtablissement.City}",
            DestinationEtablissementId = transfer.DestinationEtablissementId,
            DestinationServiceHospitalId = transfer.DestinationServiceHospitalId,
            DestinationServiceName = transfer.DestinationServiceHospital?.Name,
            Reason = transfer.Reason,
            MedicalNotes = transfer.ClinicalSummary,
            UrgencyLevel = transfer.UrgencyLevel,
            UrgencyLabel = InterEtabTransferUrgencyLevels.Label(transfer.UrgencyLevel ?? InterEtabTransferUrgencyLevels.CasStandard),
            AccompanyingRoleLabel = InterEtabAccompanyingRoles.Label(nurse?.AccompanyingRole ?? string.Empty),
            AccompanyingName = nurse?.NurseName ?? "—",
            AccompanyingUserId = nurse?.AccompanyingUserId,
            AccompanyingMatricule = nurse?.NurseMatricule,
            DestinationNotifiedAtUtc = transfer.DestinationNotifiedAtUtc,
            DispatchedAtUtc = transfer.DispatchedAtUtc,
            ValidationRequestedAtUtc = transfer.ValidationRequestedAtUtc,
            DecisionAtUtc = transfer.DecisionAtUtc,
            DecisionNotes = transfer.DecisionNotes,
            RefusalReason = transfer.RefusalReason,
            AwaitingParkAuto = awaitingPark,
            AwaitingValidationRequest = awaitingValidationRequest,
            AwaitingDestinationDecision = transfer.Status == PatientInterEtabTransferStatuses.ValidationRequested,
            CanPrint = nurse?.CompletedAtUtc is not null
                       && transfer.Status != PatientInterEtabTransferStatuses.Refused,
            CanEditMedical = userCanEditMedical && IsPrescriptionEditable(transfer),
            CanResendValidation = transfer.Status == PatientInterEtabTransferStatuses.Refused,
            Attachments = MapAttachments(transfer.Attachments),
        };
    }

    private static DestinationValidationTransferDto MapDestinationValidation(PatientInterEtabTransfer t) =>
        new()
        {
            TransferId = t.Id,
            PatientId = t.PatientId,
            PatientName = InterEtabTransferPatientAccess.ResolvePatientName(t),
            PatientCin = InterEtabTransferPatientAccess.ResolvePatientCin(t),
            OriginEtablissementName = t.OriginEtablissement?.Name ?? "—",
            OriginCity = t.OriginEtablissement?.City ?? "—",
            DestinationServiceName = t.DestinationServiceHospital?.Name,
            Reason = t.Reason,
            MedicalNotes = t.ClinicalSummary,
            UrgencyLabel = InterEtabTransferUrgencyLevels.Label(t.UrgencyLevel),
            InitiatedAtUtc = t.InitiatedAtUtc,
            ValidationRequestedAtUtc = t.ValidationRequestedAtUtc,
            Attachments = MapAttachments(t.Attachments),
        };

    private static IReadOnlyList<TransferAttachmentDto> MapAttachments(
        IEnumerable<InterEtabTransferAttachment>? attachments) =>
        (attachments ?? Array.Empty<InterEtabTransferAttachment>())
            .OrderBy(a => a.Id)
            .Select(a => new TransferAttachmentDto
            {
                Id = a.Id,
                Category = a.Category,
                CategoryLabel = InterEtabTransferAttachmentCategories.Label(a.Category),
                Title = a.Title,
                FileName = a.FileName,
                RelativePath = a.RelativePath,
            })
            .ToList();

    private async Task<string?> SaveNewAttachmentFilesAsync(
        PatientInterEtabTransfer transfer,
        IReadOnlyList<TransferAttachmentUpload>? uploads,
        CancellationToken ct)
    {
        if (uploads is null || uploads.Count == 0)
        {
            return null;
        }

        var pending = transfer.Attachments
            .Where(a => string.IsNullOrWhiteSpace(a.RelativePath))
            .OrderBy(a => a.Id)
            .ToList();
        if (pending.Count != uploads.Count)
        {
            return "Les pièces jointes n'ont pas pu être associées aux fichiers.";
        }

        for (var i = 0; i < uploads.Count; i++)
        {
            var upload = uploads[i];
            if (!InterEtabTransferAttachmentStorage.IsAllowedFileName(upload.OriginalFileName))
            {
                return "Seuls les fichiers PDF et images (JPG, PNG, WEBP) sont acceptés.";
            }

            var attachment = pending[i];
            attachment.FileName = string.IsNullOrWhiteSpace(upload.OriginalFileName)
                ? attachment.FileName
                : Path.GetFileName(upload.OriginalFileName);
            if (string.IsNullOrWhiteSpace(attachment.Title))
            {
                attachment.Title = Path.GetFileNameWithoutExtension(upload.OriginalFileName);
            }

            var relativePath = await _attachmentStorage.SaveFileAsync(
                transfer.Id,
                attachment.Id,
                upload.OriginalFileName,
                upload.Content,
                ct);
            if (relativePath is null)
            {
                return "Enregistrement du fichier impossible.";
            }

            attachment.RelativePath = relativePath;
        }

        return null;
    }

    private static void AddAttachments(
        ApplicationDbContext db,
        PatientInterEtabTransfer transfer,
        IReadOnlyList<TransferAttachmentInput> inputs,
        int? uid,
        DateTime now)
    {
        foreach (var input in inputs.Where(ShouldPersistAttachmentInput))
        {
            db.InterEtabTransferAttachments.Add(new InterEtabTransferAttachment
            {
                Transfer = transfer,
                Category = string.IsNullOrWhiteSpace(input.Category)
                    ? InterEtabTransferAttachmentCategories.Pdf
                    : input.Category.Trim(),
                Title = input.Title.Trim(),
                FileName = string.IsNullOrWhiteSpace(input.FileName) ? null : input.FileName.Trim(),
                RelativePath = string.IsNullOrWhiteSpace(input.RelativePath) ? null : input.RelativePath.Trim(),
                CreatedAtUtc = now,
                CreatedByUserId = uid,
            });
        }
    }

    private void ReplaceAttachments(
        ApplicationDbContext db,
        PatientInterEtabTransfer transfer,
        IReadOnlyList<TransferAttachmentInput> inputs,
        int? uid,
        DateTime now)
    {
        var keptIds = inputs
            .Where(i => i.ExistingAttachmentId is > 0)
            .Select(i => i.ExistingAttachmentId!.Value)
            .ToHashSet();

        foreach (var removed in transfer.Attachments.Where(a => !keptIds.Contains(a.Id)).ToList())
        {
            _attachmentStorage.DeleteIfExists(removed.RelativePath);
            db.InterEtabTransferAttachments.Remove(removed);
            transfer.Attachments.Remove(removed);
        }

        foreach (var input in inputs.Where(i => i.ExistingAttachmentId is > 0))
        {
            var existing = transfer.Attachments.FirstOrDefault(a => a.Id == input.ExistingAttachmentId);
            if (existing is null)
            {
                continue;
            }

            existing.Category = string.IsNullOrWhiteSpace(input.Category)
                ? InterEtabTransferAttachmentCategories.Pdf
                : input.Category.Trim();
            existing.Title = input.Title.Trim();
            existing.FileName = string.IsNullOrWhiteSpace(input.FileName) ? existing.FileName : input.FileName.Trim();
        }

        AddAttachments(
            db,
            transfer,
            inputs.Where(i => i.ExistingAttachmentId is null or <= 0).ToList(),
            uid,
            now);
    }

    private static bool ShouldPersistAttachmentInput(TransferAttachmentInput input) =>
        !string.IsNullOrWhiteSpace(input.Title)
        || !string.IsNullOrWhiteSpace(input.RelativePath)
        || input.ExistingAttachmentId is > 0;

    private static bool IsPrescriptionEditable(PatientInterEtabTransfer transfer) =>
        transfer.AmbulanceSheet?.CompletedAtUtc is null
        && transfer.Status is not PatientInterEtabTransferStatuses.InTransit
            and not PatientInterEtabTransferStatuses.Received
            and not PatientInterEtabTransferStatuses.Cancelled;

    private static void ResetWorkflowAfterDoctorDestinationChange(PatientInterEtabTransfer transfer)
    {
        transfer.Status = PatientInterEtabTransferStatuses.PendingValidation;
        transfer.ValidationRequestedAtUtc = null;
        transfer.ValidationRequestedByUserId = null;
        transfer.DecisionAtUtc = null;
        transfer.DecisionByUserId = null;
        transfer.RefusalReason = null;
        transfer.DecisionNotes = null;
        transfer.DestinationNotifiedAtUtc = null;
    }

    private static string BuildMissionNotes(PatientInterEtabTransfer transfer)
    {
        var parts = new List<string> { $"Transfert #{transfer.Id}" };
        if (transfer.NurseSheet?.NurseName is { Length: > 0 } n)
        {
            parts.Add($"Accompagnant : {n} ({InterEtabAccompanyingRoles.Label(transfer.NurseSheet.AccompanyingRole)})");
        }

        return string.Join(" | ", parts);
    }

    private static string MapStatusLabel(string status, DateTime? ambulanceCompleted, int? destinationAdmissionId = null) => status switch
    {
        PatientInterEtabTransferStatuses.PendingValidation => "Prescrit — attente Parc Auto",
        PatientInterEtabTransferStatuses.ValidationRequested => "Validation demandée — attente HP destination",
        PatientInterEtabTransferStatuses.Accepted when ambulanceCompleted is null => "Accepté — affecter ambulance",
        PatientInterEtabTransferStatuses.Accepted => "Accepté — ambulance affectée",
        PatientInterEtabTransferStatuses.Refused => "Refusé par HP destination",
        PatientInterEtabTransferStatuses.Initiated when ambulanceCompleted is null => "Prescrit — attente Parc Auto",
        PatientInterEtabTransferStatuses.Initiated => "Ambulance affectée — prêt au départ",
        PatientInterEtabTransferStatuses.InTransit => "En route — alerter le service",
        PatientInterEtabTransferStatuses.Received when destinationAdmissionId is null => "Circuit logistique clos",
        PatientInterEtabTransferStatuses.Received => "Reçu (admission)",
        PatientInterEtabTransferStatuses.Cancelled => "Annulé",
        _ => status,
    };

    private static ParkTransferInboxItemDto? MapInboxItem(
        PatientInterEtabTransfer t,
        int etabId,
        bool isOrigin)
    {
        var patientName = InterEtabTransferPatientAccess.ResolvePatientName(t);
        var patientCin = InterEtabTransferPatientAccess.ResolvePatientCin(t);
        var urgency = InterEtabTransferUrgencyLevels.Label(t.UrgencyLevel);
        var statusLabel = MapStatusLabel(t.Status, t.AmbulanceSheet?.CompletedAtUtc, t.DestinationAdmissionId);

        if (isOrigin)
        {
            var destLabel = t.DestinationEtablissement is null
                ? "—"
                : $"{t.DestinationEtablissement.Name} — {t.DestinationEtablissement.City}";

            return t.Status switch
            {
                PatientInterEtabTransferStatuses.PendingValidation => new ParkTransferInboxItemDto
                {
                    TransferId = t.Id,
                    ActionKind = ParkTransferInboxActionKinds.PendingValidationRequest,
                    Title = "Transfert en attente de validation",
                    Summary = $"Prescription vers {destLabel}. Motif : {t.Reason}",
                    PatientName = patientName,
                    PatientCin = patientCin,
                    CounterpartyLabel = destLabel,
                    StatusLabel = statusLabel,
                    UrgencyLabel = urgency,
                    SortAtUtc = t.InitiatedAtUtc,
                    PrimaryActionLabel = "Demander validation",
                    PrimaryActionHref = $"/mod/park-auto/initier-transfert?transferId={t.Id}",
                    IsOriginPerspective = true,
                },
                PatientInterEtabTransferStatuses.Refused => new ParkTransferInboxItemDto
                {
                    TransferId = t.Id,
                    ActionKind = ParkTransferInboxActionKinds.RefusedChangeDestination,
                    Title = "Transfert refusé — choisir un autre HP",
                    Summary = $"Refus : {t.RefusalReason}. Patient : {patientName}.",
                    PatientName = patientName,
                    PatientCin = patientCin,
                    CounterpartyLabel = destLabel,
                    StatusLabel = statusLabel,
                    UrgencyLabel = urgency,
                    SortAtUtc = t.DecisionAtUtc ?? t.UpdatedAtUtc ?? t.InitiatedAtUtc,
                    PrimaryActionLabel = "Changer destination",
                    PrimaryActionHref = $"/mod/park-auto/initier-transfert?transferId={t.Id}",
                    IsOriginPerspective = true,
                },
                PatientInterEtabTransferStatuses.Accepted or PatientInterEtabTransferStatuses.Initiated
                    when t.AmbulanceSheet?.CompletedAtUtc is null => new ParkTransferInboxItemDto
                {
                    TransferId = t.Id,
                    ActionKind = ParkTransferInboxActionKinds.AwaitingAmbulance,
                    Title = "Transfert accepté — affecter ambulance",
                    Summary = $"Destination {destLabel}. Patient : {patientName}.",
                    PatientName = patientName,
                    PatientCin = patientCin,
                    CounterpartyLabel = destLabel,
                    StatusLabel = statusLabel,
                    UrgencyLabel = urgency,
                    SortAtUtc = t.DecisionAtUtc ?? t.UpdatedAtUtc ?? t.InitiatedAtUtc,
                    PrimaryActionLabel = "Affecter ambulance",
                    PrimaryActionHref = $"/mod/park-auto/transferts?transferId={t.Id}",
                    IsOriginPerspective = true,
                },
                _ => null,
            };
        }

        var originLabel = t.OriginEtablissement is null
            ? "—"
            : $"{t.OriginEtablissement.Name} — {t.OriginEtablissement.City}";

        return t.Status switch
        {
            PatientInterEtabTransferStatuses.ValidationRequested => new ParkTransferInboxItemDto
            {
                TransferId = t.Id,
                ActionKind = ParkTransferInboxActionKinds.IncomingValidation,
                Title = "Demande de validation entrante",
                Summary = $"Depuis {originLabel}. Service : {t.DestinationServiceHospital?.Name ?? "—"}.",
                PatientName = patientName,
                PatientCin = patientCin,
                CounterpartyLabel = originLabel,
                StatusLabel = statusLabel,
                UrgencyLabel = urgency,
                SortAtUtc = t.ValidationRequestedAtUtc ?? t.InitiatedAtUtc,
                PrimaryActionLabel = "Valider ou refuser",
                PrimaryActionHref = $"/mod/park-auto/initier-transfert?transferId={t.Id}",
                IsOriginPerspective = false,
            },
            PatientInterEtabTransferStatuses.InTransit => new ParkTransferInboxItemDto
            {
                TransferId = t.Id,
                ActionKind = ParkTransferInboxActionKinds.AwaitingServiceAlert,
                Title = "Ambulance en route — alerter le service",
                Summary = $"Patient {patientName} depuis {originLabel}. "
                          + "Marquez comme lu puis alertez oralement le service clinique (réception hors système).",
                PatientName = patientName,
                PatientCin = patientCin,
                CounterpartyLabel = originLabel,
                StatusLabel = statusLabel,
                UrgencyLabel = urgency,
                SortAtUtc = t.DispatchedAtUtc ?? t.UpdatedAtUtc ?? t.InitiatedAtUtc,
                PrimaryActionLabel = "Service alerté",
                PrimaryActionHref = $"/mod/park-auto/notifications-entrantes?handoff={t.Id}",
                IsOriginPerspective = false,
            },
            _ => null,
        };
    }

    private static ParkTransferHistoryItemDto MapHistoryItem(PatientInterEtabTransfer t, int etabId) =>
        new()
        {
            TransferId = t.Id,
            PatientName = InterEtabTransferPatientAccess.ResolvePatientName(t),
            PatientCin = InterEtabTransferPatientAccess.ResolvePatientCin(t),
            OriginName = t.OriginEtablissement?.Name ?? "—",
            OriginCity = t.OriginEtablissement?.City ?? "—",
            DestinationName = t.DestinationEtablissement?.Name ?? "—",
            DestinationCity = t.DestinationEtablissement?.City ?? "—",
            RawStatus = t.Status,
            StatusLabel = MapStatusLabel(t.Status, t.AmbulanceSheet?.CompletedAtUtc, t.DestinationAdmissionId),
            InitiatedAtUtc = t.InitiatedAtUtc,
            ClosedAtUtc = t.ReceivedAtUtc ?? t.DecisionAtUtc ?? t.DispatchedAtUtc ?? t.UpdatedAtUtc,
            RefusalReason = t.RefusalReason,
            DecisionNotes = t.DecisionNotes,
            IsOriginPerspective = t.OriginEtablissementId == etabId,
        };

    private static ParkTransferDetailDto MapTransferDetail(PatientInterEtabTransfer t)
    {
        var nurse = t.NurseSheet;
        return new ParkTransferDetailDto
        {
            TransferId = t.Id,
            PatientName = InterEtabTransferPatientAccess.ResolvePatientName(t),
            PatientCin = InterEtabTransferPatientAccess.ResolvePatientCin(t),
            OriginName = t.OriginEtablissement?.Name ?? "—",
            OriginCity = t.OriginEtablissement?.City ?? "—",
            DestinationName = t.DestinationEtablissement?.Name ?? "—",
            DestinationCity = t.DestinationEtablissement?.City ?? "—",
            DestinationServiceName = t.DestinationServiceHospital?.Name,
            Reason = t.Reason,
            MedicalNotes = t.ClinicalSummary,
            UrgencyLabel = InterEtabTransferUrgencyLevels.Label(t.UrgencyLevel),
            StatusLabel = MapStatusLabel(t.Status, t.AmbulanceSheet?.CompletedAtUtc, t.DestinationAdmissionId),
            RawStatus = t.Status,
            AccompanyingName = nurse?.NurseName ?? "—",
            AccompanyingRoleLabel = InterEtabAccompanyingRoles.Label(nurse?.AccompanyingRole ?? string.Empty),
            InitiatedAtUtc = t.InitiatedAtUtc,
            ValidationRequestedAtUtc = t.ValidationRequestedAtUtc,
            DecisionAtUtc = t.DecisionAtUtc,
            DispatchedAtUtc = t.DispatchedAtUtc,
            ReceivedAtUtc = t.ReceivedAtUtc,
            ExpectedArrivalAtUtc = t.ExpectedArrivalAtUtc ?? t.AmbulanceSheet?.EstimatedArrivalUtc,
            RefusalReason = t.RefusalReason,
            DecisionNotes = t.DecisionNotes,
            Attachments = MapAttachments(t.Attachments),
        };
    }

    private static string FormatPatientName(Patient? p) =>
        p is null ? "Patient" : $"{p.FirstName} {p.LastName}".Trim();

    private static string FormatUserName(User u) =>
        $"{u.FirstName} {u.LastName}".Trim();

    private static HashSet<string> GetRoles(ClaimsPrincipal user) =>
        user.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    private static bool CanEditMedical(HashSet<string> roles) =>
        roles.Contains(Rbac.AdminNational) || roles.Contains(Rbac.AdminLocal) || roles.Contains(Rbac.Medecin);

    private static bool CanManageParkAuto(HashSet<string> roles) =>
        roles.Any(Rbac.CanManageParkAuto);
}
