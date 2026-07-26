using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Security;
using SIH_ENOVA_PFE.Services.Admissions;
using SIH_ENOVA_PFE.Services.Patients;
using SIH_ENOVA_PFE.Services.ParkAuto;

namespace SIH_ENOVA_PFE.Services.Hospitalisation;

public sealed class HospitalisationService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patientService;

    public HospitalisationService(IDbContextFactory<ApplicationDbContext> dbFactory, PatientService patientService)
    {
        _dbFactory = dbFactory;
        _patientService = patientService;
    }

    public static HospitalStayUiPermissions ResolvePermissions(string? roleName)
    {
        var isAdmin = Rbac.IsIn(roleName, Rbac.Admins);
        var isMed = IsMedecinRole(roleName);
        var isChef = string.Equals(roleName, Rbac.InfirmierChef, StringComparison.OrdinalIgnoreCase);
        var isInf = string.Equals(roleName, Rbac.Infirmier, StringComparison.OrdinalIgnoreCase);
        var canHospitalizeAdmission = Rbac.CanHospitalizeFromAdmission(roleName);

        return new HospitalStayUiPermissions(
            CanCreateStay: isAdmin || canHospitalizeAdmission,
            CanTransferOrDischarge: isAdmin || isChef,
            ShowClinicalTabs: isAdmin || isMed || isChef || isInf,
            CanWriteClinical: isAdmin || isMed,
            CanPrescribeCare: isAdmin || isMed || isChef || isInf,
            CanAddObservation: isAdmin || isMed || isChef || isInf);
    }

    public async Task<IReadOnlyList<HospitalStayListItemDto>> ListStaysAsync(
        ClaimsPrincipal user,
        string? statusFilter,
        string? search,
        string? hospitalizationTypeFilter = null,
        string? organismeFilter = null,
        CancellationToken ct = default)
    {
        var (userId, etabId, roleName) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null || !Rbac.IsIn(roleName, Rbac.HospitalizationModule))
        {
            return Array.Empty<HospitalStayListItemDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.HospitalStays.AsNoTracking()
            .Where(s => s.EtablissementId == etabId.Value);

        if (!string.IsNullOrWhiteSpace(statusFilter)
            && !string.Equals(statusFilter, "Tous", StringComparison.OrdinalIgnoreCase))
        {
            q = q.Where(s => s.Status == statusFilter);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var t = search.Trim();
            q = q.Where(s =>
                (s.Patient!.LastName + " " + s.Patient.FirstName).Contains(t)
                || (s.Patient.FirstName + " " + s.Patient.LastName).Contains(t)
                || (s.Patient.Ipp != null && s.Patient.Ipp.Contains(t))
                || (s.PatientAdmission != null && s.PatientAdmission.AdmissionNumber.Contains(t))
                || s.RoomCode.Contains(t)
                || s.BedCode.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(hospitalizationTypeFilter)
            && !string.Equals(hospitalizationTypeFilter, "Tous", StringComparison.OrdinalIgnoreCase))
        {
            var ht = hospitalizationTypeFilter.Trim();
            q = q.Where(s => s.HospitalizationType == ht);
        }

        if (!string.IsNullOrWhiteSpace(organismeFilter)
            && !string.Equals(organismeFilter, "Tous", StringComparison.OrdinalIgnoreCase))
        {
            var org = organismeFilter.Trim();
            q = q.Where(s => s.Patient != null && s.Patient.Organisme != null && s.Patient.Organisme.Contains(org));
        }

        var rows = await q
            .OrderByDescending(s => s.EntryDateUtc)
            .Take(200)
            .Select(s => new
            {
                s.Id,
                s.PatientId,
                PatientFirst = s.Patient!.FirstName,
                PatientLast = s.Patient.LastName,
                s.Patient.Ipp,
                s.Patient.Gender,
                s.Patient.BirthDate,
                s.Patient.Organisme,
                s.Patient.Phone,
                s.RoomCode,
                s.BedCode,
                ServiceName = s.ServiceHospital!.Name,
                UnitName = s.HospitalUnit!.Name,
                s.Status,
                s.HospitalizationType,
                s.EntryDateUtc,
                s.ActualDischargeDateUtc,
                TreatingFirst = s.TreatingDoctor != null && s.TreatingDoctor.User != null ? s.TreatingDoctor.User.FirstName : null,
                TreatingLast = s.TreatingDoctor != null && s.TreatingDoctor.User != null ? s.TreatingDoctor.User.LastName : null,
                AdmissionNumber = s.PatientAdmission!.AdmissionNumber,
                s.PatientAdmissionId,
                AdmissionStatus = s.PatientAdmission!.AdmissionStatus,
                AdmissionCommentaire = s.PatientAdmission.Commentaire,
            })
            .ToListAsync(ct);

        var nowDate = DateTime.UtcNow.Date;
        return rows.Select(r =>
        {
            var end = r.Status == "Active" ? nowDate : (r.ActualDischargeDateUtc ?? r.EntryDateUtc).Date;
            var los = Math.Max(0, (end - r.EntryDateUtc.Date).Days);
            var age = Math.Max(0, (int)((nowDate - r.BirthDate.ToDateTime(TimeOnly.MinValue)).TotalDays / 365.25));
            return new HospitalStayListItemDto
            {
                StayId = r.Id,
                PatientId = r.PatientId,
                PatientName = $"{r.PatientFirst} {r.PatientLast}".Trim(),
                Ipp = r.Ipp,
                RoomCode = r.RoomCode,
                BedCode = r.BedCode,
                ServiceName = r.ServiceName,
                UnitName = r.UnitName,
                Status = r.Status,
                HospitalizationType = r.HospitalizationType,
                EntryDateUtc = r.EntryDateUtc,
                LengthOfStayDays = los,
                TreatingDoctorName = r.TreatingFirst is null ? null : $"Dr. {r.TreatingFirst} {r.TreatingLast}".Trim(),
                AdmissionNumber = r.AdmissionNumber,
                PatientAdmissionId = r.PatientAdmissionId,
                Gender = r.Gender,
                AgeYears = age,
                Organisme = r.Organisme,
                Phone = r.Phone,
                MedicalDischargeDateUtc = r.ActualDischargeDateUtc,
                AdmissionStatus = r.AdmissionStatus,
                PrestationReleveStatus = r.AdmissionCommentaire?.Contains("[PRESTA_RELEVE_VALIDATED]", StringComparison.Ordinal) == true
                    ? "Validé"
                    : "à valider",
                CanConfirmPatientExit = r.AdmissionCommentaire?.Contains("[PRESTA_RELEVE_VALIDATED]", StringComparison.Ordinal) == true
                    && (r.AdmissionStatus == AdmissionWorkflowStatuses.Ouverte
                        || r.AdmissionStatus == AdmissionWorkflowStatuses.EnCours),
            };
        }).ToList();
    }

    public async Task<HospitalStayCreatePrefillDto?> GetAdmissionPrefillAsync(int admissionId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanCreateStay)
        {
            return null;
        }

        var (userId, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var a = await db.PatientAdmissions
            .Include(x => x.Patient)
            .Include(x => x.ServiceHospital)
            .Include(x => x.HospitalUnit)
            .FirstOrDefaultAsync(x => x.Id == admissionId && x.EtablissementId == etabId.Value, ct);

        if (a?.Patient is null)
        {
            return null;
        }

        if (string.Equals(a.AdmissionStatus, "Annulée", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var hasActive = await db.HospitalStays.AnyAsync(
            s => s.PatientAdmissionId == admissionId && s.Status == "Active",
            ct);
        if (hasActive)
        {
            return null;
        }

        var serviceName = a.ServiceHospital?.Name ?? string.Empty;
        return new HospitalStayCreatePrefillDto
        {
            PatientAdmissionId = a.Id,
            PatientId = a.PatientId,
            PatientName = $"{a.Patient.FirstName} {a.Patient.LastName}".Trim(),
            Ipp = a.Patient.Ipp,
            AdmissionNumber = a.AdmissionNumber,
            MotifAdmission = a.MotifAdmission,
            ServiceHospitalId = a.ServiceHospitalId,
            ServiceName = serviceName,
            OriginServiceName = serviceName,
            HospitalUnitId = a.HospitalUnitId,
            UnitName = a.HospitalUnit?.Name ?? string.Empty,
            TreatingDoctorId = a.TreatingDoctorId,
        };
    }

    public async Task<IReadOnlySet<string>> GetOccupiedBedKeysAsync(ClaimsPrincipal user, CancellationToken ct = default)
    {
        var (_, etabId, roleName) = await ResolveHospitalisationScopeAsync(user, ct);
        if (etabId is null || !Rbac.IsIn(roleName, Rbac.HospitalizationModule))
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var rows = await db.HospitalStays.AsNoTracking()
            .Where(s => s.EtablissementId == etabId.Value && s.Status == "Active")
            .Select(s => new { s.RoomCode, s.BedCode })
            .ToListAsync(ct);

        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in rows)
        {
            var roomKey = ResolveRoomCatalogCode(r.RoomCode);
            if (roomKey is not null && !string.IsNullOrWhiteSpace(r.BedCode))
            {
                keys.Add($"{roomKey}|{r.BedCode.Trim()}");
            }
        }

        return keys;
    }

    private static string? ResolveRoomCatalogCode(string roomCode)
    {
        if (string.IsNullOrWhiteSpace(roomCode))
        {
            return null;
        }

        var t = roomCode.Trim();
        if (t.Contains("hospitalisation 1", StringComparison.OrdinalIgnoreCase))
        {
            return "CH1";
        }

        if (t.Contains("hospitalisation 2", StringComparison.OrdinalIgnoreCase))
        {
            return "CH2";
        }

        if (t.Contains("hospitalisation 3", StringComparison.OrdinalIgnoreCase))
        {
            return "CH3";
        }

        if (t.Contains("greffe", StringComparison.OrdinalIgnoreCase))
        {
            return "GREFFE";
        }

        return t.Length <= 8 ? t : null;
    }

    public async Task<IReadOnlyList<HospitalEntryRequestDto>> ListEntryRequestsAsync(
        ClaimsPrincipal user,
        string? ipp,
        string? patientName,
        int? originServiceId,
        DateOnly? dateFrom,
        DateOnly? dateTo,
        CancellationToken ct = default)
    {
        var (userId, etabId, roleName) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null || !Rbac.IsIn(roleName, Rbac.HospitalizationModule))
        {
            return Array.Empty<HospitalEntryRequestDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var activeAdmissionIds = db.HospitalStays.AsNoTracking()
            .Where(s => s.EtablissementId == etabId.Value && s.Status == "Active")
            .Select(s => s.PatientAdmissionId);

        var q = db.PatientAdmissions.AsNoTracking()
            .Where(a => a.EtablissementId == etabId.Value)
            .Where(a => a.AdmissionStatus != "Annulée")
            .Where(a => !activeAdmissionIds.Contains(a.Id));

        if (!string.IsNullOrWhiteSpace(ipp))
        {
            var t = ipp.Trim();
            q = q.Where(a => a.Patient != null && a.Patient.Ipp != null && a.Patient.Ipp.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(patientName))
        {
            var t = patientName.Trim();
            q = q.Where(a => a.Patient != null && (
                (a.Patient.LastName + " " + a.Patient.FirstName).Contains(t)
                || (a.Patient.FirstName + " " + a.Patient.LastName).Contains(t)));
        }

        if (originServiceId is int sid)
        {
            q = q.Where(a => a.ServiceHospitalId == sid);
        }

        if (dateFrom is not null)
        {
            var fromUtc = DateTime.SpecifyKind(dateFrom.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
            q = q.Where(a => a.CreatedAt >= fromUtc);
        }

        if (dateTo is not null)
        {
            var toUtc = DateTime.SpecifyKind(dateTo.Value.ToDateTime(TimeOnly.MaxValue), DateTimeKind.Utc);
            q = q.Where(a => a.CreatedAt <= toUtc);
        }

        var rows = await q
            .OrderByDescending(a => a.CreatedAt)
            .Take(200)
            .Select(a => new
            {
                a.Id,
                a.CreatedAt,
                PatientFirst = a.Patient!.FirstName,
                PatientLast = a.Patient.LastName,
                a.Patient.Ipp,
                a.MotifAdmission,
                OriginService = a.ServiceHospital!.Name,
            })
            .ToListAsync(ct);

        return rows.Select(r => new HospitalEntryRequestDto
        {
            AdmissionId = r.Id,
            RequestDateUtc = r.CreatedAt,
            PatientName = $"{r.PatientFirst} {r.PatientLast}".Trim(),
            Ipp = r.Ipp,
            MotifAdmission = r.MotifAdmission,
            OriginServiceName = r.OriginService,
        }).ToList();
    }

    public async Task<(bool Ok, string? Error, int? StayId)> CreateStayAsync(CreateHospitalStayCommand cmd, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanCreateStay)
        {
            return (false, "Droits insuffisants pour créer une hospitalisation.", null);
        }

        var (userId, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Établissement non résolu.", null);
        }

        var room = (cmd.RoomCode ?? string.Empty).Trim();
        var bed = (cmd.BedCode ?? string.Empty).Trim();
        if (room.Length == 0 || bed.Length == 0)
        {
            return (false, "Chambre et lit sont obligatoires.", null);
        }

        if (string.IsNullOrWhiteSpace(cmd.Motif))
        {
            return (false, "Le motif est obligatoire.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var admission = await db.PatientAdmissions
            .FirstOrDefaultAsync(a => a.Id == cmd.PatientAdmissionId && a.EtablissementId == etabId.Value, ct);

        if (admission is null)
        {
            return (false, "Admission introuvable.", null);
        }

        if (string.Equals(admission.AdmissionStatus, "Annulée", StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Admission annulée.", null);
        }

        var activeSameAdmission = await db.HospitalStays.AnyAsync(
            s => s.PatientAdmissionId == cmd.PatientAdmissionId && s.Status == "Active",
            ct);
        if (activeSameAdmission)
        {
            return (false, "Un séjour actif existe déjà pour cette admission.", null);
        }

        var unitOk = await db.HospitalUnits.AnyAsync(
            u => u.Id == cmd.HospitalUnitId && u.ServiceHospitalId == cmd.ServiceHospitalId,
            ct);
        if (!unitOk)
        {
            return (false, "Unité incohérente avec le service.", null);
        }

        var bedTaken = await db.HospitalStays.AnyAsync(
            s => s.EtablissementId == etabId.Value
                 && s.Status == "Active"
                 && s.RoomCode == room
                 && s.BedCode == bed,
            ct);
        if (bedTaken)
        {
            return (false, "Ce lit est déjà occupé.", null);
        }

        int? treatingId = cmd.TreatingDoctorId ?? admission.TreatingDoctorId;
        if (treatingId is int tid)
        {
            var docOk = await db.Doctors.AsNoTracking()
                .Where(d => d.Id == tid && d.ServiceHospitalId == cmd.ServiceHospitalId)
                .Join(
                    db.Users.AsNoTracking(),
                    d => d.UserId,
                    u => u.Id,
                    (d, u) => u.EtablissementId)
                .AnyAsync(eid => eid == etabId.Value, ct);
            if (!docOk)
            {
                return (false, "Médecin traitant invalide pour ce service et cet établissement.", null);
            }
        }

        var now = DateTime.UtcNow;
        var stay = new HospitalStay
        {
            EtablissementId = etabId.Value,
            PatientId = admission.PatientId,
            PatientAdmissionId = admission.Id,
            ServiceHospitalId = cmd.ServiceHospitalId,
            HospitalUnitId = cmd.HospitalUnitId,
            RoomCode = room,
            BedCode = bed,
            HospitalizationType = string.IsNullOrWhiteSpace(cmd.HospitalizationType) ? "Médical" : cmd.HospitalizationType.Trim(),
            Motif = cmd.Motif.Trim(),
            EntryDateUtc = cmd.EntryDateUtc == default ? now : cmd.EntryDateUtc,
            ExpectedDischargeDateUtc = cmd.ExpectedDischargeDateUtc,
            Status = "Active",
            TreatingDoctorId = treatingId,
            CreatedByUserId = userId.Value,
            CreatedAtUtc = now,
        };

        db.HospitalStays.Add(stay);
        await db.SaveChangesAsync(ct);

        db.HospitalStayMovements.Add(new HospitalStayMovement
        {
            HospitalStayId = stay.Id,
            MovementType = "AdmissionToWard",
            ToRoomCode = room,
            ToBedCode = bed,
            ToServiceHospitalId = cmd.ServiceHospitalId,
            OccurredAtUtc = now,
            PerformedByUserId = userId.Value,
            Notes = "Entrée en hospitalisation",
        });

        if (!string.IsNullOrWhiteSpace(cmd.InitialObservation))
        {
            db.HospitalObservations.Add(new HospitalObservation
            {
                HospitalStayId = stay.Id,
                AuthorUserId = userId.Value,
                Category = "Nursing",
                Text = cmd.InitialObservation!.Trim(),
                CreatedAtUtc = now,
            });
        }

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return (true, null, stay.Id);
    }

    public async Task<HospitalStayDossierDto?> GetDossierAsync(int stayId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var (userId, etabId, roleName) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null || !Rbac.IsIn(roleName, Rbac.HospitalizationModule))
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var s = await db.HospitalStays
            .Include(x => x.Patient)
            .Include(x => x.ServiceHospital)
            .Include(x => x.HospitalUnit)
            .Include(x => x.TreatingDoctor)!.ThenInclude(d => d!.User)
            .Include(x => x.Movements).ThenInclude(m => m.PerformedByUser)
            .Include(x => x.Movements).ThenInclude(m => m.FromServiceHospital)
            .Include(x => x.Movements).ThenInclude(m => m.ToServiceHospital)
            .Include(x => x.Observations).ThenInclude(o => o.AuthorUser)
            .Include(x => x.Prescriptions).ThenInclude(p => p.AuthorDoctor)!.ThenInclude(d => d!.User)
            .Include(x => x.Prescriptions).ThenInclude(p => p.Lines)
            .Include(x => x.BiologyOrders).ThenInclude(b => b.AuthorDoctor)!.ThenInclude(d => d!.User)
            .Include(x => x.Transfusions).ThenInclude(t => t.AuthorDoctor)!.ThenInclude(d => d!.User)
            .Include(x => x.DischargeSummary)!.ThenInclude(c => c!.AuthorDoctor)!.ThenInclude(d => d!.User)
            .FirstOrDefaultAsync(x => x.Id == stayId && x.EtablissementId == etabId.Value, ct);

        if (s?.Patient is null)
        {
            return null;
        }

        var perms = ResolvePermissions(roleName);
        var now = DateTime.UtcNow.Date;
        var end = s.Status == "Active" ? now : (s.ActualDischargeDateUtc ?? s.EntryDateUtc).Date;
        var los = Math.Max(0, (end - s.EntryDateUtc.Date).Days);

        var movements = s.Movements
            .OrderBy(m => m.OccurredAtUtc)
            .Select(m => new HospitalStayMovementDto
            {
                OccurredAtUtc = m.OccurredAtUtc,
                MovementType = m.MovementType,
                FromRoomCode = m.FromRoomCode,
                FromBedCode = m.FromBedCode,
                ToRoomCode = m.ToRoomCode,
                ToBedCode = m.ToBedCode,
                FromServiceName = m.FromServiceHospital?.Name,
                ToServiceName = m.ToServiceHospital?.Name,
                PerformedByName = m.PerformedByUser is null
                    ? string.Empty
                    : $"{m.PerformedByUser.FirstName} {m.PerformedByUser.LastName}".Trim(),
                Notes = m.Notes,
            }).ToList();

        var obs = s.Observations
            .OrderByDescending(o => o.CreatedAtUtc)
            .Select(o => new HospitalObservationDto
            {
                Id = o.Id,
                Category = o.Category,
                Text = o.Text,
                CreatedAtUtc = o.CreatedAtUtc,
                AuthorName = o.AuthorUser is null ? string.Empty : $"{o.AuthorUser.FirstName} {o.AuthorUser.LastName}".Trim(),
            }).ToList();

        var rx = s.Prescriptions
            .OrderByDescending(p => p.CreatedAtUtc)
            .Select(p => new HospitalPrescriptionListDto
            {
                Id = p.Id,
                Section = p.Section,
                Status = p.Status,
                CreatedAtUtc = p.CreatedAtUtc,
                AuthorName = p.AuthorDoctor?.User is null
                    ? string.Empty
                    : $"Dr. {p.AuthorDoctor.User.FirstName} {p.AuthorDoctor.User.LastName}".Trim(),
                LineSummaries = p.Lines.Select(l =>
                    $"{l.DrugName} — {l.Dosage} {l.Frequency}".Trim()).ToList(),
            }).ToList();

        var rxLines = s.Prescriptions
            .OrderByDescending(p => p.CreatedAtUtc)
            .SelectMany(p => p.Lines.Select(l => new HospitalPrescriptionLineViewDto
            {
                PrescriptionId = p.Id,
                Section = p.Section,
                Status = p.Status,
                CreatedAtUtc = p.CreatedAtUtc,
                AuthorName = p.AuthorDoctor?.User is null
                    ? string.Empty
                    : $"Dr. {p.AuthorDoctor.User.FirstName} {p.AuthorDoctor.User.LastName}".Trim(),
                DrugName = l.DrugName,
                Dosage = l.Dosage,
                Route = l.Route,
                Frequency = l.Frequency,
                Duration = l.Duration,
            }))
            .ToList();

        var bio = s.BiologyOrders
            .OrderByDescending(b => b.OrderedAtUtc)
            .Select(b => new HospitalBiologyOrderDto
            {
                Id = b.Id,
                AnalysisType = b.AnalysisType,
                Priority = b.Priority,
                Status = b.Status,
                Notes = b.Notes,
                ResultText = b.ResultText,
                OrderedAtUtc = b.OrderedAtUtc,
                AuthorName = b.AuthorDoctor?.User is null
                    ? string.Empty
                    : $"Dr. {b.AuthorDoctor.User.FirstName} {b.AuthorDoctor.User.LastName}".Trim(),
            }).ToList();

        var txf = s.Transfusions
            .OrderByDescending(t => t.PerformedAtUtc)
            .Select(t => new HospitalTransfusionDto
            {
                Id = t.Id,
                ProductType = t.ProductType,
                PatientBloodGroup = t.PatientBloodGroup,
                PerformedAtUtc = t.PerformedAtUtc,
                Incidents = t.Incidents,
                Notes = t.Notes,
                AuthorName = t.AuthorDoctor?.User is null
                    ? string.Empty
                    : $"Dr. {t.AuthorDoctor.User.FirstName} {t.AuthorDoctor.User.LastName}".Trim(),
            }).ToList();

        HospitalCrhDto? crhDto = null;
        if (s.DischargeSummary is { } crh)
        {
            crhDto = new HospitalCrhDto
            {
                Id = crh.Id,
                Status = crh.Status,
                ClinicalSummary = crh.ClinicalSummary,
                Diagnosis = crh.Diagnosis,
                Interventions = crh.Interventions,
                DischargePrescription = crh.DischargePrescription,
                Recommendations = crh.Recommendations,
                Orientation = crh.Orientation,
                FollowUpAppointment = crh.FollowUpAppointment,
                ValidatedAtUtc = crh.ValidatedAtUtc,
                AuthorName = crh.AuthorDoctor?.User is null
                    ? string.Empty
                    : $"Dr. {crh.AuthorDoctor.User.FirstName} {crh.AuthorDoctor.User.LastName}".Trim(),
            };
        }

        var admissionMeta = await db.PatientAdmissions.AsNoTracking()
            .Where(a => a.Id == s.PatientAdmissionId)
            .Select(a => new { a.AdmissionNumber, a.Commentaire })
            .FirstOrDefaultAsync(ct);
        var admissionNumber = admissionMeta?.AdmissionNumber ?? string.Empty;
        var prestationReleveValidated = admissionMeta?.Commentaire?.Contains("[PRESTA_RELEVE_VALIDATED]", StringComparison.Ordinal) == true;

        var ambulanceMissions = await db.VehicleMissions.AsNoTracking()
            .Include(m => m.Vehicle)
            .Where(m => m.HospitalStayId == stayId)
            .OrderByDescending(m => m.DepartureDate)
            .Select(m => new HospitalAmbulanceMissionDto(
                m.Id,
                m.Vehicle!.Matricule,
                m.DriverName,
                m.Destination,
                m.DepartureDate,
                m.ReturnDate,
                m.ReturnKm != null ? Math.Max(0, m.ReturnKm.Value - m.DepartureKm) : (int?)null,
                m.Priority,
                m.Status))
            .ToListAsync(ct);

        return new HospitalStayDossierDto
        {
            StayId = s.Id,
            PatientId = s.PatientId,
            Status = s.Status,
            RoomCode = s.RoomCode,
            BedCode = s.BedCode,
            HospitalizationType = s.HospitalizationType,
            Motif = s.Motif,
            EntryDateUtc = s.EntryDateUtc,
            ExpectedDischargeDateUtc = s.ExpectedDischargeDateUtc,
            ActualDischargeDateUtc = s.ActualDischargeDateUtc,
            LengthOfStayDays = los,
            ServiceName = s.ServiceHospital?.Name ?? string.Empty,
            UnitName = s.HospitalUnit?.Name ?? string.Empty,
            PatientName = $"{s.Patient.FirstName} {s.Patient.LastName}".Trim(),
            Ipp = s.Patient.Ipp,
            Cin = s.Patient.Cin,
            BirthDate = s.Patient.BirthDate,
            Gender = s.Patient.Gender,
            Insurance = s.Patient.Insurance,
            Organisme = s.Patient.Organisme,
            Allergies = s.Patient.Allergies,
            BloodGroup = s.Patient.BloodGroup,
            WeightKg = s.Patient.WeightKg,
            HeightCm = s.Patient.HeightCm,
            AdmissionNumber = admissionNumber,
            PatientAdmissionId = s.PatientAdmissionId,
            ServiceHospitalId = s.ServiceHospitalId,
            HospitalUnitId = s.HospitalUnitId,
            TreatingDoctorName = s.TreatingDoctor?.User is null
                ? null
                : $"Dr. {s.TreatingDoctor.User.FirstName} {s.TreatingDoctor.User.LastName}".Trim(),
            Phone = s.Patient.Phone,
            Movements = movements,
            Observations = obs,
            Prescriptions = rx,
            PrescriptionLines = rxLines,
            BiologyOrders = bio,
            Transfusions = txf,
            Crh = crhDto,
            UiPermissions = perms,
            PrestationReleveValidated = prestationReleveValidated,
            AmbulanceMissions = ambulanceMissions,
        };
    }

    public async Task<(bool Ok, string? Error)> UpdateStaySummaryAsync(
        int stayId,
        string hospitalizationType,
        string motif,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanWriteClinical && !perms.CanAddObservation)
        {
            return (false, "Accès refusé.");
        }

        var (userId, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays.FirstOrDefaultAsync(
            s => s.Id == stayId && s.EtablissementId == etabId.Value && s.Status == "Active",
            ct);
        if (stay is null)
        {
            return (false, "Séjour introuvable ou clôturé.");
        }

        stay.HospitalizationType = string.IsNullOrWhiteSpace(hospitalizationType) ? stay.HospitalizationType : hospitalizationType.Trim();
        stay.Motif = string.IsNullOrWhiteSpace(motif) ? stay.Motif : motif.Trim();
        stay.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> AddObservationAsync(
        int stayId,
        string category,
        string text,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanAddObservation)
        {
            return (false, "Accès refusé.");
        }

        var cat = NormalizeObservationCategory(category, perms);
        if (string.IsNullOrWhiteSpace(text))
        {
            return (false, "Texte obligatoire.");
        }

        var (userId, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays.FirstOrDefaultAsync(
            s => s.Id == stayId && s.EtablissementId == etabId.Value && s.Status == "Active",
            ct);
        if (stay is null)
        {
            return (false, "Séjour introuvable ou clôturé.");
        }

        db.HospitalObservations.Add(new HospitalObservation
        {
            HospitalStayId = stayId,
            AuthorUserId = userId.Value,
            Category = cat,
            Text = text.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdatePatientCarteAsync(
        int stayId,
        string? bloodGroup,
        decimal? weightKg,
        decimal? heightCm,
        string? allergies,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanAddObservation && !perms.CanWriteClinical)
        {
            return (false, "Accès refusé.");
        }

        var (userId, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays
            .Include(s => s.Patient)
            .FirstOrDefaultAsync(s => s.Id == stayId && s.EtablissementId == etabId.Value, ct);
        if (stay?.Patient is null)
        {
            return (false, "Séjour introuvable.");
        }

        var p = stay.Patient;
        p.BloodGroup = string.IsNullOrWhiteSpace(bloodGroup) ? null : bloodGroup.Trim()[..Math.Min(20, bloodGroup.Trim().Length)];
        p.WeightKg = weightKg;
        p.HeightCm = heightCm;
        if (allergies is not null)
        {
            p.Allergies = allergies.Length > 500 ? allergies[..500] : allergies;
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> TransferStayAsync(TransferHospitalStayCommand cmd, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanTransferOrDischarge)
        {
            return (false, "Accès refusé.");
        }

        var (userId, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        var room = cmd.ToRoomCode.Trim();
        var bed = cmd.ToBedCode.Trim();
        if (room.Length == 0 || bed.Length == 0)
        {
            return (false, "Chambre et lit requis.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var stay = await db.HospitalStays.FirstOrDefaultAsync(
            s => s.Id == cmd.StayId && s.EtablissementId == etabId.Value && s.Status == "Active",
            ct);
        if (stay is null)
        {
            return (false, "Séjour introuvable.");
        }

        var unitOk = await db.HospitalUnits.AnyAsync(
            u => u.Id == cmd.ToHospitalUnitId && u.ServiceHospitalId == cmd.ToServiceHospitalId,
            ct);
        if (!unitOk)
        {
            return (false, "Unité incohérente.");
        }

        var taken = await db.HospitalStays.AnyAsync(
            s => s.EtablissementId == etabId.Value
                 && s.Status == "Active"
                 && s.Id != stay.Id
                 && s.RoomCode == room
                 && s.BedCode == bed,
            ct);
        if (taken)
        {
            return (false, "Lit déjà occupé.");
        }

        var now = DateTime.UtcNow;
        db.HospitalStayMovements.Add(new HospitalStayMovement
        {
            HospitalStayId = stay.Id,
            MovementType = "Transfer",
            FromRoomCode = stay.RoomCode,
            FromBedCode = stay.BedCode,
            ToRoomCode = room,
            ToBedCode = bed,
            FromServiceHospitalId = stay.ServiceHospitalId,
            ToServiceHospitalId = cmd.ToServiceHospitalId,
            OccurredAtUtc = now,
            PerformedByUserId = userId.Value,
            Notes = cmd.Notes,
        });

        stay.ServiceHospitalId = cmd.ToServiceHospitalId;
        stay.HospitalUnitId = cmd.ToHospitalUnitId;
        stay.RoomCode = room;
        stay.BedCode = bed;
        stay.UpdatedAtUtc = now;

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ProvisionalTransferStayAsync(
        ProvisionalTransferStayCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanTransferOrDischarge)
        {
            return (false, "Accès refusé.");
        }

        if (string.IsNullOrWhiteSpace(cmd.Motif))
        {
            return (false, "Motif de transfert obligatoire.");
        }

        var (userId, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays.FirstOrDefaultAsync(
            s => s.Id == cmd.StayId && s.EtablissementId == etabId.Value && s.Status == "Active",
            ct);
        if (stay is null)
        {
            return (false, "Séjour introuvable.");
        }

        var unitOk = await db.HospitalUnits.AnyAsync(
            u => u.Id == cmd.ToHospitalUnitId && u.ServiceHospitalId == cmd.ToServiceHospitalId,
            ct);
        if (!unitOk)
        {
            return (false, "Unité incohérente.");
        }

        var now = cmd.RequestedAtUtc == default ? DateTime.UtcNow : cmd.RequestedAtUtc;
        var notes = HospitalProvisionalTransferNotes.FormatStart(
            stay.HospitalUnitId,
            cmd.ToHospitalUnitId,
            cmd.Motif.Trim(),
            cmd.ClinicalSummary);

        db.HospitalStayMovements.Add(new HospitalStayMovement
        {
            HospitalStayId = stay.Id,
            MovementType = "ProvisionalTransfer",
            FromRoomCode = stay.RoomCode,
            FromBedCode = stay.BedCode,
            ToRoomCode = "TP",
            ToBedCode = "1",
            FromServiceHospitalId = stay.ServiceHospitalId,
            ToServiceHospitalId = cmd.ToServiceHospitalId,
            OccurredAtUtc = now,
            PerformedByUserId = userId.Value,
            Notes = notes,
        });

        stay.ServiceHospitalId = cmd.ToServiceHospitalId;
        stay.HospitalUnitId = cmd.ToHospitalUnitId;
        stay.RoomCode = "TP";
        stay.BedCode = "1";
        stay.Motif = cmd.Motif.Trim();
        stay.UpdatedAtUtc = now;

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> EndProvisionalTransferAsync(
        EndProvisionalTransferCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanTransferOrDischarge)
        {
            return (false, "Accès refusé.");
        }

        if (string.IsNullOrWhiteSpace(cmd.Motif))
        {
            return (false, "Motif obligatoire.");
        }

        var (userId, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays
            .Include(s => s.Movements)
            .FirstOrDefaultAsync(
                s => s.Id == cmd.StayId && s.EtablissementId == etabId.Value && s.Status == "Active",
                ct);
        if (stay is null)
        {
            return (false, "Séjour introuvable.");
        }

        var lastProv = stay.Movements
            .Where(m => m.MovementType == "ProvisionalTransfer")
            .OrderByDescending(m => m.OccurredAtUtc)
            .FirstOrDefault();
        if (lastProv is null)
        {
            return (false, "Aucun transfert provisoire en cours.");
        }

        var hasEnd = stay.Movements.Any(m =>
            m.MovementType == "ProvisionalTransferEnd" && m.OccurredAtUtc >= lastProv.OccurredAtUtc);
        if (hasEnd)
        {
            return (false, "Le transfert provisoire est déjà clos.");
        }

        var parsed = HospitalProvisionalTransferNotes.TryParseStart(lastProv.Notes);
        var fromUnitId = parsed?.FromUnitId ?? stay.HospitalUnitId;
        var fromServiceId = lastProv.FromServiceHospitalId ?? stay.ServiceHospitalId;
        var toRoom = lastProv.FromRoomCode ?? stay.RoomCode;
        var toBed = lastProv.FromBedCode ?? stay.BedCode;

        var now = cmd.RequestedAtUtc == default ? DateTime.UtcNow : cmd.RequestedAtUtc;
        db.HospitalStayMovements.Add(new HospitalStayMovement
        {
            HospitalStayId = stay.Id,
            MovementType = "ProvisionalTransferEnd",
            FromRoomCode = stay.RoomCode,
            FromBedCode = stay.BedCode,
            ToRoomCode = toRoom,
            ToBedCode = toBed,
            FromServiceHospitalId = stay.ServiceHospitalId,
            ToServiceHospitalId = fromServiceId,
            OccurredAtUtc = now,
            PerformedByUserId = userId.Value,
            Notes = HospitalProvisionalTransferNotes.FormatEnd(cmd.Motif.Trim(), cmd.ClinicalSummary),
        });

        stay.ServiceHospitalId = fromServiceId;
        stay.HospitalUnitId = fromUnitId;
        stay.RoomCode = toRoom;
        stay.BedCode = toBed;
        stay.Motif = cmd.Motif.Trim();
        stay.UpdatedAtUtc = now;

        if (cmd.PatientDeceased)
        {
            stay.Status = "Discharged";
            stay.ActualDischargeDateUtc = now;
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ValidatePrestationReleveAsync(
        int patientAdmissionId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (_, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var admission = await db.PatientAdmissions.FirstOrDefaultAsync(
            a => a.Id == patientAdmissionId && a.EtablissementId == etabId.Value,
            ct);
        if (admission is null)
        {
            return (false, "Admission introuvable.");
        }

        const string marker = "[PRESTA_RELEVE_VALIDATED]";
        if (admission.Commentaire?.Contains(marker, StringComparison.Ordinal) != true)
        {
            admission.Commentaire = string.IsNullOrWhiteSpace(admission.Commentaire)
                ? marker
                : $"{admission.Commentaire.Trim()} {marker}";
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ConfirmPatientExitAsync(
        ConfirmPatientExitCommand cmd,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanTransferOrDischarge)
        {
            return (false, "Accès refusé.");
        }

        var (userId, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays
            .Include(s => s.PatientAdmission)
            .FirstOrDefaultAsync(s => s.Id == cmd.StayId && s.EtablissementId == etabId.Value, ct);
        if (stay is null)
        {
            return (false, "Séjour introuvable.");
        }

        if (stay.Status != "Discharged")
        {
            return (false, "La sortie médicale doit être enregistrée avant la sortie administrative.");
        }

        var admission = stay.PatientAdmission;
        if (admission is null)
        {
            return (false, "Admission introuvable.");
        }

        if (admission.Commentaire?.Contains("[PRESTA_RELEVE_VALIDATED]", StringComparison.Ordinal) != true)
        {
            return (false, "Validez d'abord le relevé de prestation.");
        }

        if (admission.AdmissionStatus == AdmissionWorkflowStatuses.Cloturee)
        {
            return (false, "L'admission est déjà clôturée.");
        }

        if (admission.AdmissionStatus == AdmissionWorkflowStatuses.Annulee)
        {
            return (false, "Admission annulée.");
        }

        var when = cmd.DischargeDateUtc == default ? DateTime.UtcNow : cmd.DischargeDateUtc;
        admission.AdmissionStatus = AdmissionWorkflowStatuses.Cloturee;
        if (!string.IsNullOrWhiteSpace(cmd.Observations))
        {
            admission.Commentaire = $"{admission.Commentaire?.Trim()} [SORTIE:{cmd.DischargeType.Trim()}] {cmd.Observations.Trim()}".Trim();
        }
        else
        {
            admission.Commentaire = $"{admission.Commentaire?.Trim()} [SORTIE:{cmd.DischargeType.Trim()}]".Trim();
        }

        db.HospitalStayMovements.Add(new HospitalStayMovement
        {
            HospitalStayId = stay.Id,
            MovementType = "AdministrativeDischarge",
            FromRoomCode = stay.RoomCode,
            FromBedCode = stay.BedCode,
            OccurredAtUtc = when,
            PerformedByUserId = userId.Value,
            Notes = cmd.DischargeType.Trim(),
        });

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> DischargeStayAsync(int stayId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanTransferOrDischarge)
        {
            return (false, "Accès refusé.");
        }

        var (userId, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays.FirstOrDefaultAsync(
            s => s.Id == stayId && s.EtablissementId == etabId.Value && s.Status == "Active",
            ct);
        if (stay is null)
        {
            return (false, "Séjour introuvable.");
        }

        var now = DateTime.UtcNow;
        stay.Status = "Discharged";
        stay.ActualDischargeDateUtc = now;
        stay.UpdatedAtUtc = now;

        db.HospitalStayMovements.Add(new HospitalStayMovement
        {
            HospitalStayId = stay.Id,
            MovementType = "Discharge",
            FromRoomCode = stay.RoomCode,
            FromBedCode = stay.BedCode,
            OccurredAtUtc = now,
            PerformedByUserId = userId.Value,
            Notes = "Sortie hospitalisation",
        });

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> AddPrescriptionAsync(
        int stayId,
        string section,
        IReadOnlyList<(string Drug, string? Dosage, string? Route, string? Freq, string? Duration, string? Notes)> lines,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        var secCheck = string.IsNullOrWhiteSpace(section) ? "Medication" : section.Trim();
        var isCareLike = string.Equals(secCheck, "Care", StringComparison.OrdinalIgnoreCase)
            || string.Equals(secCheck, "Surveillance", StringComparison.OrdinalIgnoreCase);
        if (!perms.CanWriteClinical && !(perms.CanPrescribeCare && isCareLike))
        {
            return (false, "Accès refusé.");
        }

        var (userId, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        if (lines.Count == 0 || lines.All(l => string.IsNullOrWhiteSpace(l.Drug)))
        {
            return (false, "Au moins une ligne est requise.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays.FirstOrDefaultAsync(
            s => s.Id == stayId && s.EtablissementId == etabId.Value && s.Status == "Active",
            ct);
        if (stay is null)
        {
            return (false, "Séjour introuvable.");
        }

        var docId = await ResolveWriterDoctorIdAsync(stayId, user, db, ct);
        if (docId is null)
        {
            return (false, "Médecin traitant ou profil médecin requis.");
        }

        var sec = string.IsNullOrWhiteSpace(section) ? "Medication" : section.Trim();
        var now = DateTime.UtcNow;
        var rx = new HospitalPrescription
        {
            HospitalStayId = stayId,
            AuthorDoctorId = docId.Value,
            Section = sec,
            Status = "Active",
            CreatedAtUtc = now,
        };
        db.HospitalPrescriptions.Add(rx);
        await db.SaveChangesAsync(ct);

        foreach (var l in lines)
        {
            if (string.IsNullOrWhiteSpace(l.Drug))
            {
                continue;
            }

            db.HospitalPrescriptionLines.Add(new HospitalPrescriptionLine
            {
                HospitalPrescriptionId = rx.Id,
                DrugName = l.Drug.Trim(),
                Dosage = l.Dosage,
                Route = l.Route,
                Frequency = l.Freq,
                Duration = l.Duration,
                Notes = l.Notes,
            });
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> AddBiologyOrderAsync(
        int stayId,
        string analysisType,
        string priority,
        string? notes,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanWriteClinical)
        {
            return (false, "Accès refusé.");
        }

        var (_, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays.FirstOrDefaultAsync(
            s => s.Id == stayId && s.EtablissementId == etabId.Value && s.Status == "Active",
            ct);
        if (stay is null)
        {
            return (false, "Séjour introuvable.");
        }

        var docId = await ResolveWriterDoctorIdAsync(stayId, user, db, ct);
        if (docId is null)
        {
            return (false, "Médecin traitant ou profil médecin requis.");
        }

        db.HospitalBiologyOrders.Add(new HospitalBiologyOrder
        {
            HospitalStayId = stayId,
            AuthorDoctorId = docId.Value,
            AnalysisType = string.IsNullOrWhiteSpace(analysisType) ? "Laboratoire" : analysisType.Trim(),
            Priority = string.IsNullOrWhiteSpace(priority) ? "Normal" : priority.Trim(),
            Status = "Ordered",
            Notes = notes,
            OrderedAtUtc = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> AddTransfusionAsync(
        int stayId,
        string productType,
        string? bloodGroup,
        DateTime performedAtUtc,
        string? incidents,
        string? notes,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanWriteClinical)
        {
            return (false, "Accès refusé.");
        }

        var (_, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Accès refusé.");
        }

        if (string.IsNullOrWhiteSpace(productType))
        {
            return (false, "Type de produit obligatoire.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays.FirstOrDefaultAsync(
            s => s.Id == stayId && s.EtablissementId == etabId.Value && s.Status == "Active",
            ct);
        if (stay is null)
        {
            return (false, "Séjour introuvable.");
        }

        var docId = await ResolveWriterDoctorIdAsync(stayId, user, db, ct);
        if (docId is null)
        {
            return (false, "Médecin traitant ou profil médecin requis.");
        }

        db.HospitalTransfusions.Add(new HospitalTransfusion
        {
            HospitalStayId = stayId,
            AuthorDoctorId = docId.Value,
            ProductType = productType.Trim(),
            PatientBloodGroup = bloodGroup,
            PerformedAtUtc = performedAtUtc == default ? DateTime.UtcNow : performedAtUtc,
            Incidents = incidents,
            Notes = notes,
        });
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> SaveCrhDraftAsync(
        int stayId,
        string? clinicalSummary,
        string? diagnosis,
        string? interventions,
        string? dischargePrescription,
        string? recommendations,
        string? orientation,
        string? followUp,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanWriteClinical)
        {
            return (false, "Accès refusé.");
        }

        var (_, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays
            .Include(s => s.DischargeSummary)
            .FirstOrDefaultAsync(s => s.Id == stayId && s.EtablissementId == etabId.Value, ct);
        if (stay is null)
        {
            return (false, "Séjour introuvable.");
        }

        var docId = await ResolveWriterDoctorIdAsync(stayId, user, db, ct);
        if (docId is null)
        {
            return (false, "Médecin traitant ou profil médecin requis.");
        }

        var now = DateTime.UtcNow;
        if (stay.DischargeSummary is null)
        {
            stay.DischargeSummary = new HospitalDischargeSummary
            {
                HospitalStayId = stay.Id,
                AuthorDoctorId = docId.Value,
                Status = "Draft",
                UpdatedAtUtc = now,
            };
            db.HospitalDischargeSummaries.Add(stay.DischargeSummary);
        }
        else if (string.Equals(stay.DischargeSummary.Status, "Validated", StringComparison.OrdinalIgnoreCase))
        {
            return (false, "CRH déjà validé.");
        }

        var crh = stay.DischargeSummary!;
        crh.ClinicalSummary = clinicalSummary;
        crh.Diagnosis = diagnosis;
        crh.Interventions = interventions;
        crh.DischargePrescription = dischargePrescription;
        crh.Recommendations = recommendations;
        crh.Orientation = orientation;
        crh.FollowUpAppointment = followUp;
        crh.Status = "Draft";
        crh.UpdatedAtUtc = now;

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ValidateCrhAsync(int stayId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var perms = ResolvePermissions(user.FindFirstValue(ClaimTypes.Role));
        if (!perms.CanWriteClinical)
        {
            return (false, "Accès refusé.");
        }

        var (_, etabId, _) = await ResolveHospitalisationScopeAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var stay = await db.HospitalStays
            .Include(s => s.DischargeSummary)
            .FirstOrDefaultAsync(s => s.Id == stayId && s.EtablissementId == etabId.Value, ct);
        if (stay?.DischargeSummary is null)
        {
            return (false, "CRH absent — enregistrez un brouillon d'abord.");
        }

        var docId = await ResolveWriterDoctorIdAsync(stayId, user, db, ct);
        if (docId is null)
        {
            return (false, "Médecin traitant ou profil médecin requis.");
        }

        var crh = stay.DischargeSummary;
        if (string.Equals(crh.Status, "Validated", StringComparison.OrdinalIgnoreCase))
        {
            return (true, null);
        }

        var now = DateTime.UtcNow;
        crh.Status = "Validated";
        crh.ValidatedAtUtc = now;
        crh.ValidatedByDoctorId = docId.Value;
        crh.UpdatedAtUtc = now;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    private async Task<(int? UserId, int? EtabId, string RoleName)> ResolveHospitalisationScopeAsync(
        ClaimsPrincipal user,
        CancellationToken ct)
    {
        var roleName = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        if (!Rbac.IsIn(roleName, Rbac.HospitalizationModule))
        {
            return (null, null, roleName);
        }

        var userId = PatientService.GetUserId(user);
        if (userId is null)
        {
            return (null, null, roleName);
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        return (userId, etabId, roleName);
    }

    private static async Task<int?> ResolveWriterDoctorIdAsync(int stayId, ClaimsPrincipal user, ApplicationDbContext db, CancellationToken ct)
    {
        var role = user.FindFirstValue(ClaimTypes.Role);
        if (Rbac.IsIn(role, Rbac.Admins)
            || string.Equals(role, Rbac.Infirmier, StringComparison.OrdinalIgnoreCase)
            || string.Equals(role, Rbac.InfirmierChef, StringComparison.OrdinalIgnoreCase))
        {
            return await db.HospitalStays.AsNoTracking()
                .Where(s => s.Id == stayId)
                .Select(s => s.TreatingDoctorId)
                .FirstOrDefaultAsync(ct);
        }

        var userId = PatientService.GetUserId(user);
        if (userId is null)
        {
            return null;
        }

        return await db.Doctors.AsNoTracking()
            .Where(d => d.UserId == userId.Value)
            .Select(d => (int?)d.Id)
            .FirstOrDefaultAsync(ct);
    }

    private static string NormalizeObservationCategory(string category, HospitalStayUiPermissions perms)
    {
        var c = (category ?? "Consignes").Trim();
        if (string.Equals(c, "Observation", StringComparison.OrdinalIgnoreCase))
        {
            return perms.CanWriteClinical ? "Observation" : "Consignes";
        }

        if (string.Equals(c, "Consignes", StringComparison.OrdinalIgnoreCase))
        {
            return "Consignes";
        }

        if (string.Equals(c, "Pancarte", StringComparison.OrdinalIgnoreCase))
        {
            return "Pancarte";
        }

        if (string.Equals(c, "Transmission", StringComparison.OrdinalIgnoreCase))
        {
            return "Transmission";
        }

        if (string.Equals(c, "Acte", StringComparison.OrdinalIgnoreCase))
        {
            return perms.CanWriteClinical ? "Acte" : "Consignes";
        }

        if (!perms.CanWriteClinical && string.Equals(c, "Medical", StringComparison.OrdinalIgnoreCase))
        {
            return "Consignes";
        }

        if (string.Equals(c, "Medical", StringComparison.OrdinalIgnoreCase)
            || string.Equals(c, "Administrative", StringComparison.OrdinalIgnoreCase))
        {
            return c.Length == 0 ? "Consignes" : char.ToUpperInvariant(c[0]) + c[1..].ToLowerInvariant();
        }

        return "Consignes";
    }

    private static bool IsMedecinRole(string? roleName) =>
        string.Equals(roleName, Rbac.Medecin, StringComparison.OrdinalIgnoreCase)
        || string.Equals(roleName, "Médecin", StringComparison.OrdinalIgnoreCase)
        || string.Equals(roleName, "Doctor", StringComparison.OrdinalIgnoreCase);
}
