namespace SIH_ENOVA_PFE.Services.ParkAuto;

public sealed record ParkAutoChartPointDto(string Label, decimal Value);

public sealed record ParkAutoAlertDto(string Kind, string Title, string Detail, string Severity, int? VehicleId);

public sealed record ParkAutoDashboardDto(
    int AmbulanceCount,
    int AvailableCount,
    int MaintenanceCount,
    int MissionsInProgress,
    int HospitalLinkedTransfers,
    int UrgentActiveMissions,
    int ActiveTransfers,
    decimal FuelMonthlyCost,
    decimal MaintenanceMonthlyCost,
    IReadOnlyList<ParkAutoChartPointDto> MissionsPerMonth,
    IReadOnlyList<ParkAutoChartPointDto> FuelCostPerMonth,
    IReadOnlyList<ParkAutoChartPointDto> MaintenanceCostPerMonth,
    IReadOnlyList<ParkAutoChartPointDto> StatusDistribution,
    IReadOnlyList<VehicleMissionListDto> RecentMissions,
    IReadOnlyList<ParkAutoAlertDto> Alerts);

public sealed record VehicleListDto(
    int Id,
    string Matricule,
    string Type,
    string Brand,
    string Model,
    int Year,
    int Kilometrage,
    string Status,
    string FuelType,
    DateOnly? InsuranceExpiration,
    DateOnly? TechnicalVisitExpiration);

public sealed record VehicleDetailDto(
    int Id,
    string Matricule,
    string Type,
    string Brand,
    string Model,
    int Year,
    int Kilometrage,
    string Status,
    string FuelType,
    DateOnly? LastMaintenanceDate,
    DateOnly? InsuranceExpiration,
    DateOnly? TechnicalVisitExpiration,
    string? Notes,
    DateTime CreatedAt);

public sealed class VehicleFormModel
{
    public int Id { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string Type { get; set; } = Models.VehicleTypes.Ambulance;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; } = DateTime.Today.Year;
    public int Kilometrage { get; set; }
    public string Status { get; set; } = Models.VehicleStatuses.Disponible;
    public string FuelType { get; set; } = Models.VehicleFuelTypes.Diesel;
    public DateOnly? LastMaintenanceDate { get; set; }
    public DateOnly? InsuranceExpiration { get; set; }
    public DateOnly? TechnicalVisitExpiration { get; set; }
    public string? Notes { get; set; }
}

public sealed record VehicleMissionListDto(
    int Id,
    int VehicleId,
    string VehicleMatricule,
    string DriverName,
    string? PatientName,
    string Destination,
    DateTime DepartureDate,
    DateTime? ReturnDate,
    int DepartureKm,
    int? ReturnKm,
    int? DistanceKm,
    string Priority,
    string Status,
    int? HospitalStayId = null,
    string? HospitalStayLabel = null);

public sealed record HospitalAmbulanceMissionDto(
    int Id,
    string VehicleMatricule,
    string DriverName,
    string Destination,
    DateTime DepartureDate,
    DateTime? ReturnDate,
    int? DistanceKm,
    string Priority,
    string Status);

public sealed class HospitalAmbulanceMissionPrefill
{
    public int HospitalStayId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
}

public sealed class VehicleMissionFormModel
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public int? HospitalStayId { get; set; }
    public int? PatientId { get; set; }
    public int? OriginEtablissementId { get; set; }
    public int? DestinationEtablissementId { get; set; }
    public string? TransferReason { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string? PatientName { get; set; }
    public string Destination { get; set; } = string.Empty;
    public DateTime DepartureDate { get; set; } = DateTime.Now;
    public DateTime? ReturnDate { get; set; }
    public int DepartureKm { get; set; }
    public int? ReturnKm { get; set; }
    public string Priority { get; set; } = Models.VehicleMissionPriorities.Normale;
    public string Status { get; set; } = Models.VehicleMissionStatuses.EnCours;
    public string? Notes { get; set; }
}

public sealed record VehicleMaintenanceListDto(
    int Id,
    int VehicleId,
    string VehicleMatricule,
    string MaintenanceType,
    string Description,
    decimal Cost,
    DateOnly MaintenanceDate,
    DateOnly? NextMaintenanceDate,
    string? ProviderName,
    string Status);

public sealed class VehicleMaintenanceFormModel
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string MaintenanceType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public DateOnly MaintenanceDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly? NextMaintenanceDate { get; set; }
    public string? ProviderName { get; set; }
    public string Status { get; set; } = Models.VehicleMaintenanceStatuses.Planifiee;
}

public sealed record FuelLogListDto(
    int Id,
    int VehicleId,
    string VehicleMatricule,
    decimal Quantity,
    decimal Price,
    string Station,
    string DriverName,
    DateTime Date,
    int Kilometrage);

public sealed class FuelLogFormModel
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public string Station { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
    public int Kilometrage { get; set; }
}
