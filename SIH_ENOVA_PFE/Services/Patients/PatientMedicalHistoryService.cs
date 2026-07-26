using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Patients;

public sealed class PatientMedicalHistoryService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patients;

    public PatientMedicalHistoryService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        PatientService patients)
    {
        _dbFactory = dbFactory;
        _patients = patients;
    }

    public async Task<PatientMedicalHistoryDto?> GetForPatientAsync(
        int patientId,
        ClaimsPrincipal user,
        bool includeResolved = true,
        CancellationToken ct = default)
    {
        if (!await _patients.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var patient = await db.Patients.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == patientId, ct);
        if (patient is null)
        {
            return null;
        }

        await EnsureLegacyMigratedAsync(db, patient, ct);

        var q = db.PatientMedicalHistoryEntries.AsNoTracking()
            .Include(e => e.RecordedByUser)
            .Where(e => e.PatientId == patientId && !e.IsDeleted);

        if (!includeResolved)
        {
            q = q.Where(e => e.Status == PatientMedicalHistoryStatuses.Active);
        }

        var entries = await q
            .OrderByDescending(e => e.RecordedAtUtc)
            .ToListAsync(ct);

        var records = await db.PatientClinicalRecords.AsNoTracking()
            .Where(r => r.PatientId == patientId && !r.IsDeleted)
            .OrderByDescending(r => r.RecordDateUtc)
            .Take(100)
            .ToListAsync(ct);

        var legacyBilans = await LoadLegacyBilanRecordsAsync(db, patientId, ct);

        return new PatientMedicalHistoryDto
        {
            PatientId = patientId,
            Entries = entries.Select(MapEntry).ToList(),
            ClinicalRecords = records.Select(MapRecord).Concat(legacyBilans).OrderByDescending(r => r.RecordDateUtc).ToList(),
            LegacyAllergies = patient.Allergies,
            LegacyChronicDiseases = patient.ChronicDiseases,
            LegacySurgicalHistory = patient.SurgicalHistory,
            LegacyCurrentTreatments = patient.CurrentTreatments,
            LegacyMedicalObservations = string.IsNullOrWhiteSpace(patient.Commentaire) ? patient.Notes : patient.Commentaire,
        };
    }

    public async Task<(bool Ok, string? Error, int? Id)> SaveEntryAsync(
        PatientMedicalHistorySaveRequest request,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patients.CanAccessPatientIdAsync(request.PatientId, user, ct))
        {
            return (false, "Patient inaccessible.", null);
        }

        var category = (request.Category ?? string.Empty).Trim();
        if (!PatientMedicalHistoryCategories.All.Contains(category, StringComparer.Ordinal))
        {
            return (false, "Catégorie invalide.", null);
        }

        var title = (request.Title ?? string.Empty).Trim();
        if (title.Length == 0)
        {
            return (false, "Le libellé est obligatoire.", null);
        }

        var status = NormalizeStatus(request.Status);
        var uid = PatientService.GetUserId(user);
        var now = DateTime.UtcNow;

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var patient = await db.Patients.FirstOrDefaultAsync(p => p.Id == request.PatientId, ct);
        if (patient is null)
        {
            return (false, "Patient introuvable.", null);
        }

        PatientMedicalHistoryEntry entry;
        if (request.Id is > 0)
        {
            entry = await db.PatientMedicalHistoryEntries
                .FirstOrDefaultAsync(e => e.Id == request.Id && e.PatientId == request.PatientId && !e.IsDeleted, ct)
                ?? throw new InvalidOperationException("Entrée introuvable.");
            entry.UpdatedAtUtc = now;
            entry.UpdatedByUserId = uid;
        }
        else
        {
            entry = new PatientMedicalHistoryEntry
            {
                PatientId = request.PatientId,
                RecordedAtUtc = now,
                RecordedByUserId = uid,
                SourceAdmissionId = request.SourceAdmissionId,
            };
            db.PatientMedicalHistoryEntries.Add(entry);
        }

        entry.Category = category;
        entry.Title = Truncate(title, 200) ?? title;
        entry.Details = Truncate((request.Details ?? string.Empty).Trim(), 2000);
        entry.Status = status;
        entry.ResolvedAtUtc = status is PatientMedicalHistoryStatuses.Resolved or PatientMedicalHistoryStatuses.Inactive
            ? now
            : null;

        await db.SaveChangesAsync(ct);
        await SyncLegacyPatientSummaryAsync(db, patient.Id, ct);
        return (true, null, entry.Id);
    }

    public async Task<(bool Ok, string? Error)> SetEntryStatusAsync(
        int entryId,
        string status,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var normalized = NormalizeStatus(status);
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entry = await db.PatientMedicalHistoryEntries
            .Include(e => e.Patient)
            .FirstOrDefaultAsync(e => e.Id == entryId && !e.IsDeleted, ct);
        if (entry is null)
        {
            return (false, "Antécédent introuvable.");
        }

        if (!await _patients.CanAccessPatientIdAsync(entry.PatientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        var now = DateTime.UtcNow;
        entry.Status = normalized;
        entry.UpdatedAtUtc = now;
        entry.UpdatedByUserId = PatientService.GetUserId(user);
        entry.ResolvedAtUtc = normalized is PatientMedicalHistoryStatuses.Resolved or PatientMedicalHistoryStatuses.Inactive
            ? now
            : null;

        await db.SaveChangesAsync(ct);
        await SyncLegacyPatientSummaryAsync(db, entry.PatientId, ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> DeleteEntryAsync(
        int entryId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entry = await db.PatientMedicalHistoryEntries
            .FirstOrDefaultAsync(e => e.Id == entryId && !e.IsDeleted, ct);
        if (entry is null)
        {
            return (false, "Antécédent introuvable.");
        }

        if (!await _patients.CanAccessPatientIdAsync(entry.PatientId, user, ct))
        {
            return (false, "Accès refusé.");
        }

        entry.IsDeleted = true;
        entry.UpdatedAtUtc = DateTime.UtcNow;
        entry.UpdatedByUserId = PatientService.GetUserId(user);
        await db.SaveChangesAsync(ct);
        await SyncLegacyPatientSummaryAsync(db, entry.PatientId, ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error, int? Id)> SaveClinicalRecordAsync(
        PatientClinicalRecordSaveRequest request,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patients.CanAccessPatientIdAsync(request.PatientId, user, ct))
        {
            return (false, "Patient inaccessible.", null);
        }

        var title = (request.Title ?? string.Empty).Trim();
        if (title.Length == 0)
        {
            return (false, "Le titre est obligatoire.", null);
        }

        var type = (request.RecordType ?? string.Empty).Trim();
        if (type is not (
            PatientClinicalRecordTypes.Bilan
            or PatientClinicalRecordTypes.ExamResult
            or PatientClinicalRecordTypes.Document
            or PatientClinicalRecordTypes.ChronicFollowUp))
        {
            return (false, "Type d'enregistrement invalide.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        PatientClinicalRecord record;
        if (request.Id is > 0)
        {
            record = await db.PatientClinicalRecords
                .FirstOrDefaultAsync(r => r.Id == request.Id && r.PatientId == request.PatientId && !r.IsDeleted, ct)
                ?? throw new InvalidOperationException("Enregistrement introuvable.");
        }
        else
        {
            record = new PatientClinicalRecord
            {
                PatientId = request.PatientId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedByUserId = PatientService.GetUserId(user),
                RecordDateUtc = DateTime.UtcNow,
            };
            db.PatientClinicalRecords.Add(record);
        }

        record.RecordType = type;
        record.Title = Truncate(title, 200) ?? title;
        record.Content = Truncate((request.Content ?? string.Empty).Trim(), 4000);
        record.ResultText = Truncate((request.ResultText ?? string.Empty).Trim(), 4000);
        record.SourceAdmissionId = request.SourceAdmissionId;
        record.SourceConsultationId = request.SourceConsultationId;
        record.SourceHospitalStayId = request.SourceHospitalStayId;

        await db.SaveChangesAsync(ct);
        return (true, null, record.Id);
    }

    public async Task<(bool Ok, string? Error)> SyncLegacyTextFieldsAsync(
        int patientId,
        int sourceAdmissionId,
        string? allergies,
        string? chronicDiseases,
        string? surgicalHistory,
        string? currentTreatments,
        string? medicalObservations,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patients.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return (false, "Patient inaccessible.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var patient = await db.Patients.FirstOrDefaultAsync(p => p.Id == patientId, ct);
        if (patient is null)
        {
            return (false, "Patient introuvable.");
        }

        await EnsureLegacyMigratedAsync(db, patient, ct);
        var uid = PatientService.GetUserId(user);
        var now = DateTime.UtcNow;

        await ReplaceCategoryFromTextAsync(db, patientId, sourceAdmissionId, PatientMedicalHistoryCategories.Allergy, allergies, uid, now, ct);
        await ReplaceCategoryFromTextAsync(db, patientId, sourceAdmissionId, PatientMedicalHistoryCategories.ChronicDisease, chronicDiseases, uid, now, ct);
        await ReplaceCategoryFromTextAsync(db, patientId, sourceAdmissionId, PatientMedicalHistoryCategories.Surgical, surgicalHistory, uid, now, ct);
        await ReplaceCategoryFromTextAsync(db, patientId, sourceAdmissionId, PatientMedicalHistoryCategories.Treatment, currentTreatments, uid, now, ct);
        await ReplaceCategoryFromTextAsync(db, patientId, sourceAdmissionId, PatientMedicalHistoryCategories.ClinicalNote, medicalObservations, uid, now, ct);

        await db.SaveChangesAsync(ct);
        await SyncLegacyPatientSummaryAsync(db, patientId, ct);
        return (true, null);
    }

    private static async Task ReplaceCategoryFromTextAsync(
        ApplicationDbContext db,
        int patientId,
        int sourceAdmissionId,
        string category,
        string? text,
        int? uid,
        DateTime now,
        CancellationToken ct)
    {
        var active = await db.PatientMedicalHistoryEntries
            .Where(e => e.PatientId == patientId && e.Category == category && !e.IsDeleted && e.Status == PatientMedicalHistoryStatuses.Active)
            .ToListAsync(ct);

        foreach (var e in active)
        {
            e.Status = PatientMedicalHistoryStatuses.Inactive;
            e.ResolvedAtUtc = now;
            e.UpdatedAtUtc = now;
            e.UpdatedByUserId = uid;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        var lines = text.Split(['\n', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var line in lines)
        {
            if (line.Length == 0)
            {
                continue;
            }

            db.PatientMedicalHistoryEntries.Add(new PatientMedicalHistoryEntry
            {
                PatientId = patientId,
                Category = category,
                Title = Truncate(line, 200) ?? line,
                Status = PatientMedicalHistoryStatuses.Active,
                RecordedAtUtc = now,
                RecordedByUserId = uid,
                SourceAdmissionId = sourceAdmissionId,
            });
        }
    }

    internal static async Task EnsureLegacyMigratedAsync(
        ApplicationDbContext db,
        Patient patient,
        CancellationToken ct)
    {
        var hasEntries = await db.PatientMedicalHistoryEntries
            .AnyAsync(e => e.PatientId == patient.Id && !e.IsDeleted, ct);
        if (hasEntries)
        {
            return;
        }

        var now = DateTime.UtcNow;
        var added = false;

        added |= AddLegacyLines(db, patient.Id, PatientMedicalHistoryCategories.Allergy, patient.Allergies, now);
        added |= AddLegacyLines(db, patient.Id, PatientMedicalHistoryCategories.ChronicDisease, patient.ChronicDiseases, now);
        added |= AddLegacyLines(db, patient.Id, PatientMedicalHistoryCategories.Surgical, patient.SurgicalHistory, now);
        added |= AddLegacyLines(db, patient.Id, PatientMedicalHistoryCategories.Treatment, patient.CurrentTreatments, now);
        added |= AddLegacyLines(db, patient.Id, PatientMedicalHistoryCategories.ClinicalNote,
            string.IsNullOrWhiteSpace(patient.Commentaire) ? patient.Notes : patient.Commentaire, now);

        if (added)
        {
            await db.SaveChangesAsync(ct);
        }
    }

    private static bool AddLegacyLines(
        ApplicationDbContext db,
        int patientId,
        string category,
        string? text,
        DateTime now)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var lines = text.Split(['\n', ';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var line in lines)
        {
            if (line.Length == 0)
            {
                continue;
            }

            db.PatientMedicalHistoryEntries.Add(new PatientMedicalHistoryEntry
            {
                PatientId = patientId,
                Category = category,
                Title = Truncate(line, 200) ?? line,
                Details = null,
                Status = PatientMedicalHistoryStatuses.Active,
                RecordedAtUtc = now,
            });
        }

        return lines.Length > 0;
    }

    private async Task SyncLegacyPatientSummaryAsync(ApplicationDbContext db, int patientId, CancellationToken ct)
    {
        var patient = await db.Patients.FirstOrDefaultAsync(p => p.Id == patientId, ct);
        if (patient is null)
        {
            return;
        }

        var active = await db.PatientMedicalHistoryEntries.AsNoTracking()
            .Where(e => e.PatientId == patientId && !e.IsDeleted && e.Status == PatientMedicalHistoryStatuses.Active)
            .ToListAsync(ct);

        patient.Allergies = Summarize(active, PatientMedicalHistoryCategories.Allergy, 500);
        patient.ChronicDiseases = Summarize(active, PatientMedicalHistoryCategories.ChronicDisease, 1000);
        patient.SurgicalHistory = Summarize(active, PatientMedicalHistoryCategories.Surgical, 1000);
        patient.CurrentTreatments = Summarize(active, PatientMedicalHistoryCategories.Treatment, 1000);
        patient.Commentaire = Summarize(active, PatientMedicalHistoryCategories.ClinicalNote, 1000);

        await db.SaveChangesAsync(ct);
    }

    private static string? Summarize(IEnumerable<PatientMedicalHistoryEntry> entries, string category, int maxLen)
    {
        var lines = entries
            .Where(e => e.Category == category)
            .Select(e => string.IsNullOrWhiteSpace(e.Details) ? e.Title : $"{e.Title} — {e.Details}")
            .Where(s => s.Length > 0)
            .ToList();
        if (lines.Count == 0)
        {
            return null;
        }

        var joined = string.Join("; ", lines);
        return joined.Length > maxLen ? joined[..maxLen] : joined;
    }

    private static async Task<IReadOnlyList<PatientClinicalRecordDto>> LoadLegacyBilanRecordsAsync(
        ApplicationDbContext db,
        int patientId,
        CancellationToken ct)
    {
        var consultationRows = await db.RequestedExams.AsNoTracking()
            .Where(e => db.Consultations.Any(c =>
                c.Id == e.ConsultationId
                && db.PatientAdmissions.Any(a => a.Id == c.PatientAdmissionId && a.PatientId == patientId)))
            .Join(db.Consultations.AsNoTracking(), e => e.ConsultationId, c => c.Id, (e, c) => new { e, c })
            .OrderByDescending(x => x.c.ConsultedAtUtc)
            .Take(50)
            .Select(x => new PatientClinicalRecordDto
            {
                Id = -x.e.Id,
                RecordType = PatientClinicalRecordTypes.Bilan,
                RecordTypeLabel = PatientClinicalRecordTypes.Label(PatientClinicalRecordTypes.Bilan),
                Title = x.e.Description,
                Content = x.e.Category,
                ResultText = x.e.Result,
                Status = x.e.Status,
                RecordDateUtc = x.c.ConsultedAtUtc,
                SourceLabel = "Consultation",
            })
            .ToListAsync(ct);

        var hospitalRows = await db.HospitalBiologyOrders.AsNoTracking()
            .Where(o => db.HospitalStays.Any(s => s.Id == o.HospitalStayId && s.PatientId == patientId))
            .OrderByDescending(o => o.OrderedAtUtc)
            .Take(50)
            .Select(o => new PatientClinicalRecordDto
            {
                Id = -(100000 + o.Id),
                RecordType = PatientClinicalRecordTypes.Bilan,
                RecordTypeLabel = PatientClinicalRecordTypes.Label(PatientClinicalRecordTypes.Bilan),
                Title = o.AnalysisType,
                Content = o.Notes,
                ResultText = o.ResultText,
                Status = o.Status,
                RecordDateUtc = o.OrderedAtUtc,
                SourceLabel = "Hospitalisation",
            })
            .ToListAsync(ct);

        return consultationRows.Concat(hospitalRows).OrderByDescending(r => r.RecordDateUtc).ToList();
    }

    private static PatientMedicalHistoryEntryDto MapEntry(PatientMedicalHistoryEntry e) => new()
    {
        Id = e.Id,
        Category = e.Category,
        CategoryLabel = PatientMedicalHistoryCategories.Label(e.Category),
        Title = e.Title,
        Details = e.Details,
        Status = e.Status,
        StatusLabel = PatientMedicalHistoryStatuses.Label(e.Status),
        RecordedAtUtc = e.RecordedAtUtc,
        UpdatedAtUtc = e.UpdatedAtUtc,
        ResolvedAtUtc = e.ResolvedAtUtc,
        RecordedByName = e.RecordedByUser is null
            ? null
            : $"{e.RecordedByUser.FirstName} {e.RecordedByUser.LastName}".Trim(),
        SourceAdmissionId = e.SourceAdmissionId,
    };

    private static PatientClinicalRecordDto MapRecord(PatientClinicalRecord r) => new()
    {
        Id = r.Id,
        RecordType = r.RecordType,
        RecordTypeLabel = PatientClinicalRecordTypes.Label(r.RecordType),
        Title = r.Title,
        Content = r.Content,
        ResultText = r.ResultText,
        Status = r.Status,
        RecordDateUtc = r.RecordDateUtc,
        SourceLabel = r.SourceHospitalStayId is not null
            ? "Hospitalisation"
            : r.SourceConsultationId is not null || r.SourceAdmissionId is not null
                ? "Consultation"
                : "Dossier patient",
    };

    private static string NormalizeStatus(string? status)
    {
        var s = (status ?? string.Empty).Trim();
        return s is PatientMedicalHistoryStatuses.Active
            or PatientMedicalHistoryStatuses.Resolved
            or PatientMedicalHistoryStatuses.Inactive
            ? s
            : PatientMedicalHistoryStatuses.Active;
    }

    private static string? Truncate(string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var t = value.Trim();
        return t.Length > max ? t[..max] : t;
    }
}
