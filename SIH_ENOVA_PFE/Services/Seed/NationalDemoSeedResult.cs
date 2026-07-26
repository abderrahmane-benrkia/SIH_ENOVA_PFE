namespace SIH_ENOVA_PFE.Services.Seed;

public sealed class NationalDemoSeedResult
{
    public int EstablishmentsEnsured { get; set; }
    public int ServicesAdded { get; set; }
    public int UnitsAdded { get; set; }
    public int UsersCreated { get; set; }
    public int UserModulesAssigned { get; set; }
    public int DoctorsCreated { get; set; }
    public int PatientsCreated { get; set; }
    public int PrestationsCreated { get; set; }
    public int AdmissionsCreated { get; set; }
    public int ConsultationsCreated { get; set; }
    public int HospitalStaysCreated { get; set; }
    public int PrescriptionsCreated { get; set; }
    public int FacturesCreated { get; set; }
    public int PharmacyLinesCreated { get; set; }
    public int VehiclesCreated { get; set; }
    public int VehicleMissionsCreated { get; set; }
    public int VehicleMaintenancesCreated { get; set; }
    public int FuelLogsCreated { get; set; }

    public int TotalRecords =>
        EstablishmentsEnsured
        + ServicesAdded
        + UnitsAdded
        + UsersCreated
        + UserModulesAssigned
        + DoctorsCreated
        + PatientsCreated
        + PrestationsCreated
        + AdmissionsCreated
        + ConsultationsCreated
        + HospitalStaysCreated
        + PrescriptionsCreated
        + FacturesCreated
        + PharmacyLinesCreated
        + VehiclesCreated
        + VehicleMissionsCreated
        + VehicleMaintenancesCreated
        + FuelLogsCreated;
}
