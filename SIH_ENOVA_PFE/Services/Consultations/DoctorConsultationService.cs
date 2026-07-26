using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.Consultations;

public sealed class DoctorConsultationService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patientService;
    private readonly PatientMedicalHistoryService _medicalHistory;

    public DoctorConsultationService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        PatientService patientService,
        PatientMedicalHistoryService medicalHistory)
    {
        _dbFactory = dbFactory;
        _patientService = patientService;
        _medicalHistory = medicalHistory;
    }

    public async Task<IReadOnlyList<TodayAdmissionForDoctorDto>> ListTodayAdmissionsForMyServiceAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (userId, etabId, roleName) = await ResolveClinicalScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return Array.Empty<TodayAdmissionForDoctorDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var doctorId = IsMedecinRole(roleName)
            ? await ResolveDoctorIdForUserAsync(db, userId.Value, ct)
            : null;

        if (IsMedecinRole(roleName) && doctorId is null)
        {
            return Array.Empty<TodayAdmissionForDoctorDto>();
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var now = DateTime.UtcNow;

        var q = db.PatientAdmissions.AsNoTracking()
            .Where(a => a.EtablissementId == etabId.Value && a.RealAdmissionDate == today);

        if (doctorId is int did)
        {
            q = q.Where(a => a.TreatingDoctorId == did);
        }

        var rows = await q
            .OrderBy(a => a.ConsultationStatus)
            .ThenBy(a => a.CreatedAt)
            .Select(a => new
            {
                a.Id,
                a.AdmissionNumber,
                a.RealAdmissionDate,
                a.CreatedAt,
                a.ConsultationStatus,
                a.ConsultationStartedAtUtc,
                PatientFirst = a.Patient!.FirstName,
                PatientLast = a.Patient.LastName,
                Birth = a.Patient.BirthDate,
                DoctorFirst = a.TreatingDoctor!.User!.FirstName,
                DoctorLast = a.TreatingDoctor.User.LastName,
            })
            .ToListAsync(ct);

        return rows.Select(r => new TodayAdmissionForDoctorDto
            {
                AdmissionId = r.Id,
                PatientName = $"{r.PatientFirst} {r.PatientLast}".Trim(),
                AgeYears = AgeYears(r.Birth, today),
                AdmissionNumber = r.AdmissionNumber,
                AdmissionDate = r.RealAdmissionDate,
                CreatedAt = r.CreatedAt,
                Status = NormalizeConsultationStatus(r.ConsultationStatus),
                WaitingMinutes = ComputeWaitingMinutes(r.CreatedAt, now, r.ConsultationStatus, r.ConsultationStartedAtUtc),
                DoctorName = $"Dr. {r.DoctorFirst} {r.DoctorLast}".Trim(),
            })
            .ToList();
    }

    public async Task<ConsultationSessionDto?> GetConsultationSessionAsync(
        int admissionId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await CanDoctorAccessAdmissionAsync(admissionId, user, ct))
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var admission = await db.PatientAdmissions
            .Include(a => a.Patient)
            .Include(a => a.ServiceHospital)
            .Include(a => a.HospitalUnit)
            .Include(a => a.TreatingDoctor)!.ThenInclude(d => d!.User)
            .FirstOrDefaultAsync(a => a.Id == admissionId, ct);

        if (admission?.Patient is null)
        {
            return null;
        }

        if (NormalizeConsultationStatus(admission.ConsultationStatus) == "En attente")
        {
            admission.ConsultationStatus = "En cours";
            admission.ConsultationStartedAtUtc ??= DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
        }

        var p = admission.Patient;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var patientId = p.Id;

        var previous = await db.Consultations.AsNoTracking()
            .Where(c => db.PatientAdmissions.Any(a => a.Id == c.PatientAdmissionId && a.PatientId == patientId))
            .OrderByDescending(c => c.ConsultedAtUtc)
            .Take(20)
            .Select(c => new PreviousConsultationDto
            {
                ConsultedAtUtc = c.ConsultedAtUtc,
                Motif = c.Motif,
                Symptoms = c.Symptoms,
                Diagnostic = c.Diagnostic,
                DiagnosticSeverity = c.DiagnosticSeverity,
                Observation = c.Observation,
                DecisionCode = c.DecisionCode,
            })
            .ToListAsync(ct);

        var timeline = await BuildTimelineAsync(db, patientId, ct);
        var bilans = await ListBilansForPatientAsync(db, patientId, ct);
        var ordonnances = await ListOrdonnancesForPatientAsync(db, patientId, ct);
        var avis = await ListAvisForPatientAsync(db, patientId, ct);
        var medicalHistory = await _medicalHistory.GetForPatientAsync(patientId, user, includeResolved: true, ct);

        return new ConsultationSessionDto
        {
            AdmissionId = admission.Id,
            AdmissionNumber = admission.AdmissionNumber,
            AdmissionStatus = admission.AdmissionStatus,
            ConsultationStatus = NormalizeConsultationStatus(admission.ConsultationStatus),
            ServiceName = admission.ServiceHospital?.Name ?? string.Empty,
            UnitName = admission.HospitalUnit?.Name ?? string.Empty,
            DoctorName = admission.TreatingDoctor?.User is null
                ? string.Empty
                : $"Dr. {admission.TreatingDoctor.User.FirstName} {admission.TreatingDoctor.User.LastName}".Trim(),
            Patient = new PatientSummaryDto
            {
                Id = p.Id,
                FullName = $"{p.FirstName} {p.LastName}".Trim(),
                AgeYears = AgeYears(p.BirthDate, today),
                Gender = p.Gender,
                Cin = p.Cin ?? string.Empty,
                IdentityDisplay = PatientIdentityRules.FormatDisplay(p),
                Ipp = p.Ipp,
            },
            Antecedents = new AntecedentsDto
            {
                HistoryNotes = string.IsNullOrWhiteSpace(p.Notes) ? p.Commentaire : p.Notes,
                Allergies = medicalHistory?.LegacyAllergies ?? p.Allergies,
                ChronicDiseases = medicalHistory?.LegacyChronicDiseases ?? p.ChronicDiseases,
                SurgicalHistory = medicalHistory?.LegacySurgicalHistory ?? p.SurgicalHistory,
                CurrentTreatments = medicalHistory?.LegacyCurrentTreatments ?? p.CurrentTreatments,
                MedicalObservations = medicalHistory?.LegacyMedicalObservations
                    ?? (string.IsNullOrWhiteSpace(p.Commentaire) ? p.Notes : p.Commentaire),
                Entries = medicalHistory?.Entries ?? Array.Empty<PatientMedicalHistoryEntryDto>(),
            },
            MedicalHistory = medicalHistory,
            Timeline = timeline,
            PreviousConsultations = previous,
            Bilans = bilans,
            Ordonnances = ordonnances,
            AvisSpecialises = avis,
        };
    }

    public async Task<(bool Ok, string? Error)> SaveAntecedentsAsync(
        AntecedentsSaveRequest request,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await CanDoctorAccessAdmissionAsync(request.AdmissionId, user, ct))
        {
            return (false, "Admission inaccessible ou hors périmètre.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var admission = await db.PatientAdmissions
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(a => a.Id == request.AdmissionId, ct);

        if (admission?.Patient is null)
        {
            return (false, "Patient introuvable.");
        }

        var patientId = admission.PatientId;
        var (ok, err) = await _medicalHistory.SyncLegacyTextFieldsAsync(
            patientId,
            request.SourceAdmissionId ?? request.AdmissionId,
            request.Allergies,
            request.ChronicDiseases,
            request.SurgicalHistory,
            request.CurrentTreatments,
            request.MedicalObservations,
            user,
            ct);

        return ok ? (true, null) : (false, err);
    }

    public async Task<(bool Ok, string? Error)> SaveConsultationAsync(
        ConsultationSaveRequest request,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await CanDoctorAccessAdmissionAsync(request.AdmissionId, user, ct))
        {
            return (false, "Admission inaccessible ou hors service.");
        }

        var userId = PatientService.GetUserId(user);
        if (userId is null)
        {
            return (false, "Utilisateur invalide.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var admission = await db.PatientAdmissions
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(a => a.Id == request.AdmissionId, ct);

        if (admission is null)
        {
            return (false, "Admission introuvable.");
        }

        var roleName = user.FindFirstValue(ClaimTypes.Role);
        var doctorId = await ResolveDoctorIdForUserAsync(db, userId.Value, ct);
        var authorDoctorId = IsAdminRole(roleName) ? admission.TreatingDoctorId : doctorId;

        if (authorDoctorId is null || (IsMedecinRole(roleName) && admission.TreatingDoctorId != authorDoctorId.Value))
        {
            return (false, "Cette admission n’est pas assignée à ce médecin.");
        }

        var motif = (request.Motif ?? string.Empty).Trim();
        var diagnostic = (request.Diagnostic ?? string.Empty).Trim();
        if (motif.Length == 0 || diagnostic.Length == 0)
        {
            return (false, "Motif et diagnostic sont obligatoires.");
        }

        var decision = (request.DecisionCode ?? string.Empty).Trim();
        if (decision.Length == 0)
        {
            return (false, "La décision est obligatoire.");
        }

        var consultation = new Consultation
        {
            PatientAdmissionId = admission.Id,
            DoctorId = authorDoctorId.Value,
            ConsultedAtUtc = DateTime.UtcNow,
            Motif = motif,
            Symptoms = string.IsNullOrWhiteSpace(request.Symptoms) ? null : request.Symptoms.Trim(),
            Diagnostic = diagnostic,
            DiagnosticSeverity = string.IsNullOrWhiteSpace(request.DiagnosticSeverity) ? null : request.DiagnosticSeverity.Trim(),
            Observation = string.IsNullOrWhiteSpace(request.Observation) ? null : request.Observation.Trim(),
            DecisionCode = decision,
            DecisionNotes = string.IsNullOrWhiteSpace(request.DecisionNotes) ? null : request.DecisionNotes.Trim(),
        };

        db.Consultations.Add(consultation);
        await db.SaveChangesAsync(ct);

        var lines = request.PrescriptionLines
            .Where(l => !string.IsNullOrWhiteSpace(l.MedicineName))
            .Select(l => new PrescriptionItem
            {
                MedicineName = l.MedicineName.Trim(),
                Dosage = (l.Dosage ?? string.Empty).Trim(),
                Frequency = string.IsNullOrWhiteSpace(l.Frequency) ? null : l.Frequency.Trim(),
                Duration = (l.Duration ?? string.Empty).Trim(),
            })
            .ToList();

        if (lines.Count > 0)
        {
            var rx = new Prescription { ConsultationId = consultation.Id, Items = lines };
            db.Prescriptions.Add(rx);
        }

        foreach (var ex in request.RequestedExams)
        {
            var cat = (ex.Category ?? string.Empty).Trim();
            var desc = (ex.Description ?? string.Empty).Trim();
            if (cat.Length == 0 || desc.Length == 0)
            {
                continue;
            }

            db.RequestedExams.Add(new RequestedExam
            {
                ConsultationId = consultation.Id,
                Category = cat,
                Description = desc,
                Status = "Demandé",
            });
        }

        foreach (var av in request.SpecialistOpinions)
        {
            var reason = (av.Reason ?? string.Empty).Trim();
            if (reason.Length == 0)
            {
                continue;
            }

            db.SpecialistOpinionRequests.Add(new SpecialistOpinionRequest
            {
                ConsultationId = consultation.Id,
                RequestedServiceHospitalId = av.RequestedServiceHospitalId,
                RequestedDoctorId = av.RequestedDoctorId,
                Reason = reason,
                Status = "Demandé",
                RequestedAtUtc = DateTime.UtcNow,
            });
        }

        admission.ConsultationStatus = "Terminé";

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<IReadOnlyList<ClinicalBilanDto>> ListRecentBilansAsync(ClaimsPrincipal user, CancellationToken ct = default)
    {
        var (userId, etabId, roleName) = await ResolveClinicalScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return Array.Empty<ClinicalBilanDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.RequestedExams.AsNoTracking()
            .Where(e => e.Consultation!.PatientAdmission!.EtablissementId == etabId.Value);

        if (IsMedecinRole(roleName))
        {
            q = q.Where(e => e.Consultation!.Doctor!.UserId == userId.Value);
        }

        return await q
            .OrderByDescending(e => e.Consultation!.ConsultedAtUtc)
            .Take(80)
            .Select(e => new ClinicalBilanDto
            {
                Id = e.Id,
                ConsultedAtUtc = e.Consultation!.ConsultedAtUtc,
                PatientName = (e.Consultation.PatientAdmission!.Patient!.FirstName + " " + e.Consultation.PatientAdmission.Patient.LastName).Trim(),
                AdmissionNumber = e.Consultation.PatientAdmission.AdmissionNumber,
                Category = e.Category,
                Description = e.Description,
                Status = e.Status,
                Result = e.Result,
                AdmissionId = e.Consultation.PatientAdmissionId,
            })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ClinicalOrdonnanceDto>> ListRecentOrdonnancesAsync(ClaimsPrincipal user, CancellationToken ct = default)
    {
        var (userId, etabId, roleName) = await ResolveClinicalScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return Array.Empty<ClinicalOrdonnanceDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.PrescriptionItems.AsNoTracking()
            .Where(i => i.Prescription!.Consultation!.PatientAdmission!.EtablissementId == etabId.Value);

        if (IsMedecinRole(roleName))
        {
            q = q.Where(i => i.Prescription!.Consultation!.Doctor!.UserId == userId.Value);
        }

        return await q
            .OrderByDescending(i => i.Prescription!.Consultation!.ConsultedAtUtc)
            .Take(80)
            .Select(i => new ClinicalOrdonnanceDto
            {
                ConsultedAtUtc = i.Prescription!.Consultation!.ConsultedAtUtc,
                PatientName = (i.Prescription.Consultation.PatientAdmission!.Patient!.FirstName + " " + i.Prescription.Consultation.PatientAdmission.Patient.LastName).Trim(),
                AdmissionNumber = i.Prescription.Consultation.PatientAdmission.AdmissionNumber,
                MedicineName = i.MedicineName,
                Dosage = i.Dosage,
                Frequency = i.Frequency,
                Duration = i.Duration,
                AdmissionId = i.Prescription.Consultation.PatientAdmissionId,
            })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ClinicalAvisDto>> ListRecentAvisSpecialisesAsync(ClaimsPrincipal user, CancellationToken ct = default)
    {
        var (userId, etabId, roleName) = await ResolveClinicalScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return Array.Empty<ClinicalAvisDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.SpecialistOpinionRequests.AsNoTracking()
            .Where(a => a.Consultation!.PatientAdmission!.EtablissementId == etabId.Value);

        if (IsMedecinRole(roleName))
        {
            q = q.Where(a => a.Consultation!.Doctor!.UserId == userId.Value || a.RequestedDoctor!.UserId == userId.Value);
        }

        return await q
            .OrderByDescending(a => a.RequestedAtUtc)
            .Take(80)
            .Select(a => new ClinicalAvisDto
            {
                Id = a.Id,
                ConsultedAtUtc = a.RequestedAtUtc,
                PatientName = (a.Consultation!.PatientAdmission!.Patient!.FirstName + " " + a.Consultation.PatientAdmission.Patient.LastName).Trim(),
                AdmissionNumber = a.Consultation.PatientAdmission.AdmissionNumber,
                Diagnostic = a.Consultation.Diagnostic,
                DecisionNotes = a.Reason,
                RequestedServiceName = a.RequestedServiceHospital == null ? string.Empty : a.RequestedServiceHospital.Name,
                RequestedDoctorName = a.RequestedDoctor == null || a.RequestedDoctor.User == null
                    ? string.Empty
                    : ("Dr. " + a.RequestedDoctor.User.FirstName + " " + a.RequestedDoctor.User.LastName).Trim(),
                Status = a.Status,
                Response = a.Response,
                AdmissionId = a.Consultation.PatientAdmissionId,
            })
            .ToListAsync(ct);
    }

    public async Task<(bool Ok, string? Error)> UpdateBilanResultAsync(
        int requestedExamId,
        string? result,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (userId, etabId, roleName) = await ResolveClinicalScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var exam = await db.RequestedExams
            .Include(e => e.Consultation)!.ThenInclude(c => c!.PatientAdmission)
            .FirstOrDefaultAsync(e => e.Id == requestedExamId, ct);

        if (exam?.Consultation?.PatientAdmission is null || exam.Consultation.PatientAdmission.EtablissementId != etabId.Value)
        {
            return (false, "Bilan introuvable.");
        }

        if (IsMedecinRole(roleName))
        {
            var doctorId = await ResolveDoctorIdForUserAsync(db, userId.Value, ct);
            if (doctorId is null || exam.Consultation.PatientAdmission.TreatingDoctorId != doctorId.Value)
            {
                return (false, "Ce bilan n’est pas rattaché à vos patients.");
            }
        }

        exam.Result = Clean(result, 2000);
        exam.Status = string.IsNullOrWhiteSpace(result) ? "Demandé" : "Résultat saisi";
        exam.ResultUpdatedAtUtc = string.IsNullOrWhiteSpace(result) ? null : DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateAvisResponseAsync(
        int avisId,
        string? response,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var (userId, etabId, roleName) = await ResolveClinicalScopeAsync(user, ct);
        if (userId is null || etabId is null)
        {
            return (false, "Accès refusé.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var avis = await db.SpecialistOpinionRequests
            .Include(a => a.Consultation)!.ThenInclude(c => c!.PatientAdmission)
            .FirstOrDefaultAsync(a => a.Id == avisId, ct);

        if (avis?.Consultation?.PatientAdmission is null || avis.Consultation.PatientAdmission.EtablissementId != etabId.Value)
        {
            return (false, "Avis introuvable.");
        }

        if (IsMedecinRole(roleName))
        {
            var doctorId = await ResolveDoctorIdForUserAsync(db, userId.Value, ct);
            if (doctorId is null
                || (avis.RequestedDoctorId is int requestedDoctorId && requestedDoctorId != doctorId.Value)
                || (avis.RequestedDoctorId is null && avis.Consultation.PatientAdmission.TreatingDoctorId != doctorId.Value))
            {
                return (false, "Cet avis n’est pas rattaché à votre périmètre.");
            }
        }

        avis.Response = Clean(response, 2000);
        avis.Status = string.IsNullOrWhiteSpace(response) ? "Demandé" : "Répondu";
        avis.RespondedAtUtc = string.IsNullOrWhiteSpace(response) ? null : DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    private async Task<bool> CanDoctorAccessAdmissionAsync(int admissionId, ClaimsPrincipal user, CancellationToken ct)
    {
        var roleName = user.FindFirstValue(ClaimTypes.Role);

        var userId = PatientService.GetUserId(user);
        if (userId is null)
        {
            return false;
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return false;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        if (IsAdminRole(roleName))
        {
            return await db.PatientAdmissions.AsNoTracking()
                .AnyAsync(a => a.Id == admissionId && a.EtablissementId == etabId.Value, ct);
        }

        if (!IsMedecinRole(roleName))
        {
            return false;
        }

        var doctorId = await ResolveDoctorIdForUserAsync(db, userId.Value, ct);
        if (doctorId is null)
        {
            return false;
        }

        return await db.PatientAdmissions.AsNoTracking()
            .AnyAsync(a =>
                    a.Id == admissionId
                    && a.EtablissementId == etabId.Value
                    && a.TreatingDoctorId == doctorId.Value,
                ct);
    }

    private static async Task<IReadOnlyList<PatientTimelineEventDto>> BuildTimelineAsync(
        ApplicationDbContext db,
        int patientId,
        CancellationToken ct)
    {
        var admissions = await db.PatientAdmissions.AsNoTracking()
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.RealAdmissionDate)
            .ThenByDescending(a => a.CreatedAt)
            .Take(20)
            .Select(a => new PatientTimelineEventDto
            {
                EventDateUtc = a.CreatedAt,
                Type = "Admission",
                Title = a.AdmissionNumber,
                Description = a.MotifAdmission,
                Status = a.AdmissionStatus,
            })
            .ToListAsync(ct);

        var consultations = await db.Consultations.AsNoTracking()
            .Where(c => c.PatientAdmission!.PatientId == patientId)
            .OrderByDescending(c => c.ConsultedAtUtc)
            .Take(20)
            .Select(c => new PatientTimelineEventDto
            {
                EventDateUtc = c.ConsultedAtUtc,
                Type = "Consultation",
                Title = c.Motif,
                Description = c.Diagnostic,
                Status = c.DecisionCode,
            })
            .ToListAsync(ct);

        return admissions.Concat(consultations)
            .OrderByDescending(e => e.EventDateUtc)
            .Take(30)
            .ToList();
    }

    private static async Task<IReadOnlyList<ClinicalBilanDto>> ListBilansForPatientAsync(
        ApplicationDbContext db,
        int patientId,
        CancellationToken ct)
    {
        return await db.RequestedExams.AsNoTracking()
            .Where(e => e.Consultation!.PatientAdmission!.PatientId == patientId)
            .OrderByDescending(e => e.Consultation!.ConsultedAtUtc)
            .Take(30)
            .Select(e => new ClinicalBilanDto
            {
                Id = e.Id,
                ConsultedAtUtc = e.Consultation!.ConsultedAtUtc,
                PatientName = (e.Consultation.PatientAdmission!.Patient!.FirstName + " " + e.Consultation.PatientAdmission.Patient.LastName).Trim(),
                AdmissionNumber = e.Consultation.PatientAdmission.AdmissionNumber,
                Category = e.Category,
                Description = e.Description,
                Status = e.Status,
                Result = e.Result,
                AdmissionId = e.Consultation.PatientAdmissionId,
            })
            .ToListAsync(ct);
    }

    private static async Task<IReadOnlyList<ClinicalOrdonnanceDto>> ListOrdonnancesForPatientAsync(
        ApplicationDbContext db,
        int patientId,
        CancellationToken ct)
    {
        return await db.PrescriptionItems.AsNoTracking()
            .Where(i => i.Prescription!.Consultation!.PatientAdmission!.PatientId == patientId)
            .OrderByDescending(i => i.Prescription!.Consultation!.ConsultedAtUtc)
            .Take(30)
            .Select(i => new ClinicalOrdonnanceDto
            {
                ConsultedAtUtc = i.Prescription!.Consultation!.ConsultedAtUtc,
                PatientName = (i.Prescription.Consultation.PatientAdmission!.Patient!.FirstName + " " + i.Prescription.Consultation.PatientAdmission.Patient.LastName).Trim(),
                AdmissionNumber = i.Prescription.Consultation.PatientAdmission.AdmissionNumber,
                MedicineName = i.MedicineName,
                Dosage = i.Dosage,
                Frequency = i.Frequency,
                Duration = i.Duration,
                AdmissionId = i.Prescription.Consultation.PatientAdmissionId,
            })
            .ToListAsync(ct);
    }

    private static async Task<IReadOnlyList<ClinicalAvisDto>> ListAvisForPatientAsync(
        ApplicationDbContext db,
        int patientId,
        CancellationToken ct)
    {
        return await db.SpecialistOpinionRequests.AsNoTracking()
            .Where(a => a.Consultation!.PatientAdmission!.PatientId == patientId)
            .OrderByDescending(a => a.RequestedAtUtc)
            .Take(30)
            .Select(a => new ClinicalAvisDto
            {
                Id = a.Id,
                ConsultedAtUtc = a.RequestedAtUtc,
                PatientName = (a.Consultation!.PatientAdmission!.Patient!.FirstName + " " + a.Consultation.PatientAdmission.Patient.LastName).Trim(),
                AdmissionNumber = a.Consultation.PatientAdmission.AdmissionNumber,
                Diagnostic = a.Consultation.Diagnostic,
                DecisionNotes = a.Reason,
                RequestedServiceName = a.RequestedServiceHospital == null ? string.Empty : a.RequestedServiceHospital.Name,
                RequestedDoctorName = a.RequestedDoctor == null || a.RequestedDoctor.User == null
                    ? string.Empty
                    : ("Dr. " + a.RequestedDoctor.User.FirstName + " " + a.RequestedDoctor.User.LastName).Trim(),
                Status = a.Status,
                Response = a.Response,
                AdmissionId = a.Consultation.PatientAdmissionId,
            })
            .ToListAsync(ct);
    }

    private static async Task<int?> ResolveDoctorIdForUserAsync(ApplicationDbContext db, int userId, CancellationToken ct)
    {
        return await db.Doctors.AsNoTracking()
            .Where(d => d.UserId == userId)
            .Select(d => (int?)d.Id)
            .FirstOrDefaultAsync(ct);
    }

    private async Task<(int? UserId, int? EtabId, string RoleName)> ResolveClinicalScopeAsync(ClaimsPrincipal user, CancellationToken ct)
    {
        var roleName = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        if (!IsMedecinRole(roleName) && !IsAdminRole(roleName))
        {
            return (null, null, roleName);
        }

        return (PatientService.GetUserId(user), await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct), roleName);
    }

    private static bool IsMedecinRole(string? roleName) =>
        string.Equals(roleName, "Medecin", StringComparison.OrdinalIgnoreCase)
        || string.Equals(roleName, "Médecin", StringComparison.OrdinalIgnoreCase)
        || string.Equals(roleName, "Doctor", StringComparison.OrdinalIgnoreCase);

    private static bool IsAdminRole(string? roleName) =>
        string.Equals(roleName, "AdminNational", StringComparison.OrdinalIgnoreCase)
        || string.Equals(roleName, "AdminLocal", StringComparison.OrdinalIgnoreCase)
        || string.Equals(roleName, "Admin", StringComparison.OrdinalIgnoreCase);

    private static int ComputeWaitingMinutes(
        DateTime createdAtUtc,
        DateTime nowUtc,
        string? consultationStatus,
        DateTime? consultationStartedAtUtc)
    {
        if (NormalizeConsultationStatus(consultationStatus) == "En attente")
        {
            return Math.Max(0, (int)Math.Round((nowUtc - createdAtUtc).TotalMinutes));
        }

        var endUtc = consultationStartedAtUtc ?? createdAtUtc;
        return Math.Max(0, (int)Math.Round((endUtc - createdAtUtc).TotalMinutes));
    }

    private static string NormalizeConsultationStatus(string? status)
    {
        if (string.Equals(status, "Terminé", StringComparison.OrdinalIgnoreCase)
            || string.Equals(status, "Terminee", StringComparison.OrdinalIgnoreCase)
            || string.Equals(status, "Terminé", StringComparison.OrdinalIgnoreCase))
        {
            return "Terminé";
        }

        if (string.Equals(status, "En cours", StringComparison.OrdinalIgnoreCase))
        {
            return "En cours";
        }

        return "En attente";
    }

    private static string? Clean(string? value, int maxLength)
    {
        var clean = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        return clean is not null && clean.Length > maxLength ? clean[..maxLength] : clean;
    }

    private static int AgeYears(DateOnly birth, DateOnly today)
    {
        var age = today.Year - birth.Year;
        if (today < birth.AddYears(age))
        {
            age--;
        }

        return Math.Max(0, age);
    }
}
