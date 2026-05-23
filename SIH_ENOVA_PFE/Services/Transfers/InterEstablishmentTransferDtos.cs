namespace SIH_ENOVA_PFE.Services.Transfers;

public sealed class InitiateInterEtabTransferCommand
{
    public int PatientId { get; set; }
    public int OriginHospitalStayId { get; set; }
    public int DestinationEtablissementId { get; set; }
    public int VehicleId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string? ClinicalSummary { get; set; }
    public string? SimulationMarker { get; set; }
}

public sealed class ReceiveInterEtabTransferCommand
{
    public int TransferId { get; set; }
    public int ServiceHospitalId { get; set; }
    public int HospitalUnitId { get; set; }
    public int? TreatingDoctorId { get; set; }
    public string MotifReception { get; set; } = string.Empty;
}

public sealed class InterEtabTransferResultDto
{
    public int TransferId { get; set; }
    public int PatientId { get; set; }
    public int? VehicleMissionId { get; set; }
    public int? DestinationAdmissionId { get; set; }
    public string Status { get; set; } = string.Empty;
}
