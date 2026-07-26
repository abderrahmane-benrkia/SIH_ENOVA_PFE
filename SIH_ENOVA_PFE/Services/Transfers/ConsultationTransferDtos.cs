namespace SIH_ENOVA_PFE.Services.Transfers;

public sealed class ConsultationTransferPackageDto
{
    public int? TransferId { get; init; }
    public string Status { get; init; } = string.Empty;
    public string RawStatus { get; init; } = string.Empty;
    public int PatientId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string PatientCin { get; init; } = string.Empty;
    public int OriginAdmissionId { get; init; }
    public string OriginEtablissementName { get; init; } = string.Empty;
    public string DestinationEtablissementName { get; init; } = string.Empty;
    public int DestinationEtablissementId { get; init; }
    public int? DestinationServiceHospitalId { get; init; }
    public string? DestinationServiceName { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string? MedicalNotes { get; init; }
    public string UrgencyLevel { get; init; } = string.Empty;
    public string UrgencyLabel { get; init; } = string.Empty;
    public string AccompanyingRoleLabel { get; init; } = string.Empty;
    public string AccompanyingName { get; init; } = string.Empty;
    public int? AccompanyingUserId { get; init; }
    public string? AccompanyingMatricule { get; init; }
    public DateTime? DestinationNotifiedAtUtc { get; init; }
    public DateTime? DispatchedAtUtc { get; init; }
    public DateTime? ValidationRequestedAtUtc { get; init; }
    public DateTime? DecisionAtUtc { get; init; }
    public string? DecisionNotes { get; init; }
    public string? RefusalReason { get; init; }
    public bool AwaitingParkAuto { get; init; }
    public bool AwaitingValidationRequest { get; init; }
    public bool AwaitingDestinationDecision { get; init; }
    public bool CanPrint { get; init; }
    public bool CanEditMedical { get; init; }
    public bool CanResendValidation { get; init; }
    public IReadOnlyList<TransferAttachmentDto> Attachments { get; init; } = Array.Empty<TransferAttachmentDto>();
}

public sealed class TransferAttachmentDto
{
    public int Id { get; init; }
    public string Category { get; init; } = string.Empty;
    public string CategoryLabel { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string? FileName { get; init; }
    public string? RelativePath { get; init; }
    public bool HasFile => !string.IsNullOrWhiteSpace(RelativePath);
}

public sealed class TransferAttachmentInput
{
    public int? ExistingAttachmentId { get; init; }
    public string Category { get; init; } = Models.InterEtabTransferAttachmentCategories.Pdf;
    public string Title { get; init; } = string.Empty;
    public string? FileName { get; init; }
    public string? RelativePath { get; init; }
}

public sealed class TransferAttachmentUpload
{
    public string Category { get; init; } = Models.InterEtabTransferAttachmentCategories.Pdf;
    public string Title { get; init; } = string.Empty;
    public string OriginalFileName { get; init; } = string.Empty;
    public Stream Content { get; init; } = Stream.Null;
}

public sealed class InitiateConsultationTransferCommand
{
    public int PatientId { get; init; }
    public int OriginAdmissionId { get; init; }
    public int DestinationEtablissementId { get; init; }
    public int DestinationServiceHospitalId { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string? MedicalNotes { get; init; }
    public string UrgencyLevel { get; init; } = Models.InterEtabTransferUrgencyLevels.CasStandard;
    /// <summary>Cas standard : personnel du service (liste).</summary>
    public int AccompanyingUserId { get; init; }
    /// <summary>Cas grave : saisie manuelle anesthésiste bloc.</summary>
    public string? AccompanyingManualName { get; init; }
    public string? AccompanyingManualMatricule { get; init; }
    public IReadOnlyList<TransferAttachmentInput> Attachments { get; init; } = Array.Empty<TransferAttachmentInput>();
}

public sealed class UpdateConsultationTransferCommand
{
    public int TransferId { get; init; }
    public int PatientId { get; init; }
    public int OriginAdmissionId { get; init; }
    public int DestinationEtablissementId { get; init; }
    public int DestinationServiceHospitalId { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string? MedicalNotes { get; init; }
    public string UrgencyLevel { get; init; } = Models.InterEtabTransferUrgencyLevels.CasStandard;
    public int AccompanyingUserId { get; init; }
    public string? AccompanyingManualName { get; init; }
    public string? AccompanyingManualMatricule { get; init; }
    public IReadOnlyList<TransferAttachmentInput> Attachments { get; init; } = Array.Empty<TransferAttachmentInput>();
}

public sealed class AccompanyingStaffOptionDto
{
    public int UserId { get; init; }
    public string DisplayName { get; init; } = string.Empty;
    public string? Matricule { get; init; }
    public string RoleHint { get; init; } = string.Empty;
    public string StaffKind { get; init; } = string.Empty;
}

public sealed class TransferPrintDto
{
    public int TransferId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string PatientCin { get; init; } = string.Empty;
    public int? PatientAge { get; init; }
    public string OriginEtablissementName { get; init; } = string.Empty;
    public string DestinationEtablissementName { get; init; } = string.Empty;
    public string DestinationName { get; init; } = string.Empty;
    public string DestinationCity { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public string UrgencyLabel { get; init; } = string.Empty;
    public string AccompanyingRoleLabel { get; init; } = string.Empty;
    public string AccompanyingName { get; init; } = string.Empty;
    public string? AccompanyingMatricule { get; init; }
    public string DoctorName { get; init; } = string.Empty;
    public string OriginCity { get; init; } = string.Empty;
    public string OriginAdmissionNumber { get; init; } = string.Empty;
    public string OriginServiceName { get; init; } = string.Empty;
    public string UrgencyLevel { get; init; } = string.Empty;
    public DateTime InitiatedAt { get; init; }
    public DateTime PrintedAt { get; init; }
}

public sealed class ParkPendingTransferDto
{
    public int TransferId { get; init; }
    public int PatientId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string PatientCin { get; init; } = string.Empty;
    public string DestinationName { get; init; } = string.Empty;
    public int DestinationEtablissementId { get; init; }
    public int? DestinationServiceHospitalId { get; init; }
    public string? DestinationServiceName { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string? MedicalNotes { get; init; }
    public string UrgencyLabel { get; init; } = string.Empty;
    public string AccompanyingName { get; init; } = string.Empty;
    public string AccompanyingRoleLabel { get; init; } = string.Empty;
    public DateTime InitiatedAtUtc { get; init; }
    public string AdmissionNumber { get; init; } = string.Empty;
    public string RawStatus { get; init; } = string.Empty;
    public string StatusLabel { get; init; } = string.Empty;
    public string? RefusalReason { get; init; }
    public bool RequiresValidationRequest { get; init; }
    public bool CanAssignAmbulance { get; init; }
    public IReadOnlyList<TransferAttachmentDto> Attachments { get; init; } = Array.Empty<TransferAttachmentDto>();
}

public sealed class DestinationValidationTransferDto
{
    public int TransferId { get; init; }
    public int PatientId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string PatientCin { get; init; } = string.Empty;
    public string OriginEtablissementName { get; init; } = string.Empty;
    public string OriginCity { get; init; } = string.Empty;
    public string? DestinationServiceName { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string? MedicalNotes { get; init; }
    public string UrgencyLabel { get; init; } = string.Empty;
    public DateTime InitiatedAtUtc { get; init; }
    public DateTime? ValidationRequestedAtUtc { get; init; }
    public IReadOnlyList<TransferAttachmentDto> Attachments { get; init; } = Array.Empty<TransferAttachmentDto>();
}

public sealed class RequestTransferValidationCommand
{
    public int TransferId { get; init; }
}

public sealed class AcceptTransferValidationCommand
{
    public int TransferId { get; init; }
    public string? Notes { get; init; }
}

public sealed class RefuseTransferValidationCommand
{
    public int TransferId { get; init; }
    public string RefusalReason { get; init; } = string.Empty;
}

public sealed class ResendTransferValidationCommand
{
    public int TransferId { get; init; }
}

public sealed class AssignParkAmbulanceCommand
{
    public int TransferId { get; init; }
    public int VehicleId { get; init; }
    public string DriverName { get; init; } = string.Empty;
    public string ParamedicName { get; init; } = string.Empty;
    public string? ParamedicMatricule { get; init; }
    public string Priority { get; init; } = Models.VehicleMissionPriorities.Normale;
    public string? TransportNotes { get; init; }
    /// <summary>Heure d'arrivée prévue au HP destination (UTC).</summary>
    public DateTime? ExpectedArrivalAtUtc { get; init; }
}

public sealed class IncomingInterEtabTransferDto
{
    public int TransferId { get; init; }
    public int PatientId { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public string PatientCin { get; init; } = string.Empty;
    public string OriginEtablissementName { get; init; } = string.Empty;
    public string OriginCity { get; init; } = string.Empty;
    public string? DestinationServiceName { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string? ClinicalSummary { get; init; }
    public string? MedicalNotes { get; init; }
    public string Status { get; init; } = string.Empty;
    public string RawStatus { get; init; } = string.Empty;
    public DateTime InitiatedAtUtc { get; init; }
    public DateTime? ExpectedArrivalAtUtc { get; init; }
    public DateTime? DispatchedAtUtc { get; init; }
    public bool NurseSheetComplete { get; init; }
    public bool AmbulanceSheetComplete { get; init; }
    public string Priority { get; init; } = string.Empty;
    public string AccompanyingName { get; init; } = string.Empty;
    public bool IsNewAnnouncement { get; init; }
    public IReadOnlyList<TransferAttachmentDto> Attachments { get; init; } = Array.Empty<TransferAttachmentDto>();
}

public sealed class EtablissementOptionDto
{
    public int Id { get; init; }
    public string Label { get; init; } = string.Empty;
}

public sealed class VehicleOptionDto
{
    public int Id { get; init; }
    public string Label { get; init; } = string.Empty;
}

// Conservé pour compatibilité service ambulance interne
public sealed class AmbulanceSheetDto
{
    public string ParamedicName { get; set; } = string.Empty;
    public string? ParamedicMatricule { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public int? VehicleId { get; set; }
    public string Priority { get; set; } = Models.VehicleMissionPriorities.Normale;
    public string? TransportObservations { get; set; }
}

public sealed class SaveAmbulanceSheetCommand
{
    public int TransferId { get; init; }
    public AmbulanceSheetDto Sheet { get; init; } = new();
}
