using SIH_ENOVA_PFE.Services.Patients;

namespace SIH_ENOVA_PFE.Services.Consultations;

public sealed class TodayAdmissionForDoctorDto
{
    public int AdmissionId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public int AgeYears { get; init; }
    public string AdmissionNumber { get; init; } = string.Empty;
    public DateOnly AdmissionDate { get; init; }
    public DateTime CreatedAt { get; init; }
    public string Status { get; init; } = string.Empty;
    public int WaitingMinutes { get; init; }
    public string DoctorName { get; init; } = string.Empty;
}

public sealed class ConsultationSessionDto
{
    public int AdmissionId { get; init; }
    public string AdmissionNumber { get; init; } = string.Empty;
    public string AdmissionStatus { get; init; } = string.Empty;
    public string ConsultationStatus { get; init; } = string.Empty;
    public string ServiceName { get; init; } = string.Empty;
    public string UnitName { get; init; } = string.Empty;
    public string DoctorName { get; init; } = string.Empty;
    public PatientSummaryDto Patient { get; init; } = new();
    public AntecedentsDto Antecedents { get; init; } = new();
    public PatientMedicalHistoryDto? MedicalHistory { get; init; }
    public IReadOnlyList<PatientTimelineEventDto> Timeline { get; init; } = Array.Empty<PatientTimelineEventDto>();
    public IReadOnlyList<PreviousConsultationDto> PreviousConsultations { get; init; } = Array.Empty<PreviousConsultationDto>();
    public IReadOnlyList<ClinicalBilanDto> Bilans { get; init; } = Array.Empty<ClinicalBilanDto>();
    public IReadOnlyList<ClinicalOrdonnanceDto> Ordonnances { get; init; } = Array.Empty<ClinicalOrdonnanceDto>();
    public IReadOnlyList<ClinicalAvisDto> AvisSpecialises { get; init; } = Array.Empty<ClinicalAvisDto>();
}

public sealed class PatientSummaryDto
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public int AgeYears { get; init; }
    public string Gender { get; init; } = string.Empty;
    public string? Cin { get; init; }
    public string IdentityDisplay { get; init; } = string.Empty;
    public string? Ipp { get; init; }
}

public sealed class AntecedentsDto
{
    public string? HistoryNotes { get; init; }
    public string? Allergies { get; init; }
    public string? ChronicDiseases { get; init; }
    public string? SurgicalHistory { get; init; }
    public string? CurrentTreatments { get; init; }
    public string? MedicalObservations { get; init; }
    public IReadOnlyList<PatientMedicalHistoryEntryDto> Entries { get; init; } = Array.Empty<PatientMedicalHistoryEntryDto>();
}

public sealed class AntecedentsSaveRequest
{
    public int AdmissionId { get; init; }
    public int? SourceAdmissionId { get; init; }
    public string? Allergies { get; init; }
    public string? ChronicDiseases { get; init; }
    public string? SurgicalHistory { get; init; }
    public string? CurrentTreatments { get; init; }
    public string? MedicalObservations { get; init; }
}

public sealed class PatientTimelineEventDto
{
    public DateTime EventDateUtc { get; init; }
    public string Type { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
}

public sealed class PreviousConsultationDto
{
    public DateTime ConsultedAtUtc { get; init; }
    public string Motif { get; init; } = string.Empty;
    public string? Symptoms { get; init; }
    public string Diagnostic { get; init; } = string.Empty;
    public string? DiagnosticSeverity { get; init; }
    public string? Observation { get; init; }
    public string DecisionCode { get; init; } = string.Empty;
}

public sealed class ConsultationSaveRequest
{
    public int AdmissionId { get; init; }
    public string Motif { get; init; } = string.Empty;
    public string? Symptoms { get; init; }
    public string Diagnostic { get; init; } = string.Empty;
    public string? DiagnosticSeverity { get; init; }
    public string? Observation { get; init; }
    public string DecisionCode { get; init; } = string.Empty;
    public string? DecisionNotes { get; init; }
    public IReadOnlyList<PrescriptionLineRequest> PrescriptionLines { get; init; } = Array.Empty<PrescriptionLineRequest>();
    public IReadOnlyList<RequestedExamLineRequest> RequestedExams { get; init; } = Array.Empty<RequestedExamLineRequest>();
    public IReadOnlyList<SpecialistOpinionRequestLine> SpecialistOpinions { get; init; } = Array.Empty<SpecialistOpinionRequestLine>();
}

public sealed class PrescriptionLineRequest
{
    public string MedicineName { get; init; } = string.Empty;
    public string Dosage { get; init; } = string.Empty;
    public string? Frequency { get; init; }
    public string Duration { get; init; } = string.Empty;
}

public sealed class RequestedExamLineRequest
{
    public string Category { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}

public sealed class SpecialistOpinionRequestLine
{
    public int? RequestedServiceHospitalId { get; init; }
    public int? RequestedDoctorId { get; init; }
    public string Reason { get; init; } = string.Empty;
}

public sealed class ClinicalBilanDto
{
    public int Id { get; init; }
    public DateTime ConsultedAtUtc { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string AdmissionNumber { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string? Result { get; init; }
    public int AdmissionId { get; init; }
}

public sealed class ClinicalOrdonnanceDto
{
    public DateTime ConsultedAtUtc { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string AdmissionNumber { get; init; } = string.Empty;
    public string MedicineName { get; init; } = string.Empty;
    public string Dosage { get; init; } = string.Empty;
    public string? Frequency { get; init; }
    public string Duration { get; init; } = string.Empty;
    public int AdmissionId { get; init; }
}

public sealed class ClinicalAvisDto
{
    public int Id { get; init; }
    public DateTime ConsultedAtUtc { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string AdmissionNumber { get; init; } = string.Empty;
    public string Diagnostic { get; init; } = string.Empty;
    public string DecisionNotes { get; init; } = string.Empty;
    public string RequestedServiceName { get; init; } = string.Empty;
    public string RequestedDoctorName { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string? Response { get; init; }
    public int AdmissionId { get; init; }
}
