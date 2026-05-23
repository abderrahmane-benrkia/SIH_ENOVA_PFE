using SIH_ENOVA_PFE.Services.ParkAuto;

namespace SIH_ENOVA_PFE.Services.Hospitalisation;

public sealed record HospitalStayUiPermissions(
    bool CanCreateStay,
    bool CanTransferOrDischarge,
    bool ShowClinicalTabs,
    bool CanWriteClinical,
    bool CanPrescribeCare,
    bool CanAddObservation);

public sealed class HospitalStayListItemDto
{
    public int StayId { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string? Ipp { get; set; }
    public string RoomCode { get; set; } = string.Empty;
    public string BedCode { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string HospitalizationType { get; set; } = string.Empty;
    public DateTime EntryDateUtc { get; set; }
    public int LengthOfStayDays { get; set; }
    public string? TreatingDoctorName { get; set; }
    public string AdmissionNumber { get; set; } = string.Empty;
    public int PatientAdmissionId { get; set; }
    public string Gender { get; set; } = string.Empty;
    public int AgeYears { get; set; }
    public string? Organisme { get; set; }
    public string? Phone { get; set; }
    public DateTime? MedicalDischargeDateUtc { get; set; }
    public string AdmissionStatus { get; set; } = string.Empty;
    public string PrestationReleveStatus { get; set; } = string.Empty;
    public bool CanConfirmPatientExit { get; set; }
}

public sealed class ConfirmPatientExitCommand
{
    public int StayId { get; set; }
    public DateTime DischargeDateUtc { get; set; }
    public string DischargeType { get; set; } = "Sortie Simple";
    public string? Observations { get; set; }
}

public sealed class HospitalPrescriptionLineViewDto
{
    public int PrescriptionId { get; set; }
    public string Section { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string DrugName { get; set; } = string.Empty;
    public string? Dosage { get; set; }
    public string? Route { get; set; }
    public string? Frequency { get; set; }
    public string? Duration { get; set; }
}

public sealed class HospitalStayCreatePrefillDto
{
    public int PatientAdmissionId { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string? Ipp { get; set; }
    public string AdmissionNumber { get; set; } = string.Empty;
    public string MotifAdmission { get; set; } = string.Empty;
    public int ServiceHospitalId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string OriginServiceName { get; set; } = string.Empty;
    public int HospitalUnitId { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public int? TreatingDoctorId { get; set; }
}

/// <summary>Demande d'entrée (admission sans séjour hospitalier actif).</summary>
public sealed class HospitalEntryRequestDto
{
    public int AdmissionId { get; set; }
    public DateTime RequestDateUtc { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string? Ipp { get; set; }
    public string MotifAdmission { get; set; } = string.Empty;
    public string OriginServiceName { get; set; } = string.Empty;
}

public sealed class HospitalStayMovementDto
{
    public DateTime OccurredAtUtc { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public string? FromRoomCode { get; set; }
    public string? FromBedCode { get; set; }
    public string? ToRoomCode { get; set; }
    public string? ToBedCode { get; set; }
    public string? FromServiceName { get; set; }
    public string? ToServiceName { get; set; }
    public string PerformedByName { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public sealed class HospitalObservationDto
{
    public int Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public string AuthorName { get; set; } = string.Empty;
}

public sealed class HospitalPrescriptionListDto
{
    public int Id { get; set; }
    public string Section { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public IReadOnlyList<string> LineSummaries { get; set; } = Array.Empty<string>();
}

public sealed class HospitalBiologyOrderDto
{
    public int Id { get; set; }
    public string AnalysisType { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? ResultText { get; set; }
    public DateTime OrderedAtUtc { get; set; }
    public string AuthorName { get; set; } = string.Empty;
}

public sealed class HospitalTransfusionDto
{
    public int Id { get; set; }
    public string ProductType { get; set; } = string.Empty;
    public string? PatientBloodGroup { get; set; }
    public DateTime PerformedAtUtc { get; set; }
    public string? Incidents { get; set; }
    public string? Notes { get; set; }
    public string AuthorName { get; set; } = string.Empty;
}

public sealed class HospitalCrhDto
{
    public int Id { get; set; }
    public string Status { get; set; } = "Draft";
    public string? ClinicalSummary { get; set; }
    public string? Diagnosis { get; set; }
    public string? Interventions { get; set; }
    public string? DischargePrescription { get; set; }
    public string? Recommendations { get; set; }
    public string? Orientation { get; set; }
    public string? FollowUpAppointment { get; set; }
    public DateTime? ValidatedAtUtc { get; set; }
    public string AuthorName { get; set; } = string.Empty;
}

public sealed class HospitalStayDossierDto
{
    public int StayId { get; set; }
    public int PatientId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string RoomCode { get; set; } = string.Empty;
    public string BedCode { get; set; } = string.Empty;
    public string HospitalizationType { get; set; } = string.Empty;
    public string Motif { get; set; } = string.Empty;
    public DateTime EntryDateUtc { get; set; }
    public DateTime? ExpectedDischargeDateUtc { get; set; }
    public DateTime? ActualDischargeDateUtc { get; set; }
    public int LengthOfStayDays { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string? Ipp { get; set; }
    public string? Cin { get; set; }
    public DateOnly BirthDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string? Insurance { get; set; }
    public string? Organisme { get; set; }
    public string? Allergies { get; set; }
    public string? BloodGroup { get; set; }
    public decimal? WeightKg { get; set; }
    public decimal? HeightCm { get; set; }
    public string AdmissionNumber { get; set; } = string.Empty;
    public int PatientAdmissionId { get; set; }
    public int ServiceHospitalId { get; set; }
    public int HospitalUnitId { get; set; }
    public string? TreatingDoctorName { get; set; }
    public string? Phone { get; set; }
    public IReadOnlyList<HospitalStayMovementDto> Movements { get; set; } = Array.Empty<HospitalStayMovementDto>();
    public IReadOnlyList<HospitalObservationDto> Observations { get; set; } = Array.Empty<HospitalObservationDto>();
    public IReadOnlyList<HospitalPrescriptionListDto> Prescriptions { get; set; } = Array.Empty<HospitalPrescriptionListDto>();
    public IReadOnlyList<HospitalPrescriptionLineViewDto> PrescriptionLines { get; set; } = Array.Empty<HospitalPrescriptionLineViewDto>();
    public IReadOnlyList<HospitalBiologyOrderDto> BiologyOrders { get; set; } = Array.Empty<HospitalBiologyOrderDto>();
    public IReadOnlyList<HospitalTransfusionDto> Transfusions { get; set; } = Array.Empty<HospitalTransfusionDto>();
    public HospitalCrhDto? Crh { get; set; }
    public HospitalStayUiPermissions UiPermissions { get; set; } = null!;
    public bool PrestationReleveValidated { get; set; }
    public IReadOnlyList<HospitalAmbulanceMissionDto> AmbulanceMissions { get; set; } = Array.Empty<HospitalAmbulanceMissionDto>();
}

public sealed class CreateHospitalStayCommand
{
    public int PatientAdmissionId { get; set; }
    public int ServiceHospitalId { get; set; }
    public int HospitalUnitId { get; set; }
    public string RoomCode { get; set; } = string.Empty;
    public string BedCode { get; set; } = string.Empty;
    public string HospitalizationType { get; set; } = "Médical";
    public string Motif { get; set; } = string.Empty;
    public DateTime EntryDateUtc { get; set; }
    public DateTime? ExpectedDischargeDateUtc { get; set; }
    public string? InitialObservation { get; set; }
    public int? TreatingDoctorId { get; set; }
}

public sealed class TransferHospitalStayCommand
{
    public int StayId { get; set; }
    public int ToServiceHospitalId { get; set; }
    public int ToHospitalUnitId { get; set; }
    public string ToRoomCode { get; set; } = string.Empty;
    public string ToBedCode { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public sealed class ProvisionalTransferStayCommand
{
    public int StayId { get; set; }
    public DateTime RequestedAtUtc { get; set; }
    public int ToServiceHospitalId { get; set; }
    public int ToHospitalUnitId { get; set; }
    public string Motif { get; set; } = string.Empty;
    public string? ClinicalSummary { get; set; }
}

public sealed class EndProvisionalTransferCommand
{
    public int StayId { get; set; }
    public DateTime RequestedAtUtc { get; set; }
    public string Motif { get; set; } = string.Empty;
    public string? ClinicalSummary { get; set; }
    public bool PatientDeceased { get; set; }
}
