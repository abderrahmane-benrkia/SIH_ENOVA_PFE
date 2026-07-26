namespace SIH_ENOVA_PFE.Services.Patients;

public sealed class PatientMedicalHistoryEntryDto
{
    public int Id { get; init; }
    public string Category { get; init; } = string.Empty;
    public string CategoryLabel { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string? Details { get; init; }
    public string Status { get; init; } = string.Empty;
    public string StatusLabel { get; init; } = string.Empty;
    public DateTime RecordedAtUtc { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
    public DateTime? ResolvedAtUtc { get; init; }
    public string? RecordedByName { get; init; }
    public int? SourceAdmissionId { get; init; }
}

public sealed class PatientMedicalHistoryDto
{
    public int PatientId { get; init; }
    public IReadOnlyList<PatientMedicalHistoryEntryDto> Entries { get; init; } = Array.Empty<PatientMedicalHistoryEntryDto>();
    public IReadOnlyList<PatientClinicalRecordDto> ClinicalRecords { get; init; } = Array.Empty<PatientClinicalRecordDto>();

    public string? LegacyAllergies { get; init; }
    public string? LegacyChronicDiseases { get; init; }
    public string? LegacySurgicalHistory { get; init; }
    public string? LegacyCurrentTreatments { get; init; }
    public string? LegacyMedicalObservations { get; init; }
}

public sealed class PatientClinicalRecordDto
{
    public int Id { get; init; }
    public string RecordType { get; init; } = string.Empty;
    public string RecordTypeLabel { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string? Content { get; init; }
    public string? ResultText { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime RecordDateUtc { get; init; }
    public string SourceLabel { get; init; } = string.Empty;
}

public sealed class PatientMedicalHistorySaveRequest
{
    public int? Id { get; set; }
    public int PatientId { get; set; }
    public int? SourceAdmissionId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Details { get; set; }
    public string Status { get; set; } = Models.PatientMedicalHistoryStatuses.Active;
}

public sealed class PatientClinicalRecordSaveRequest
{
    public int? Id { get; set; }
    public int PatientId { get; set; }
    public string RecordType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? ResultText { get; set; }
    public int? SourceAdmissionId { get; set; }
    public int? SourceConsultationId { get; set; }
    public int? SourceHospitalStayId { get; set; }
}
