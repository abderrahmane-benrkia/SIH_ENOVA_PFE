using System.Linq;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Auth;
using SIH_ENOVA_PFE.Services.Security;

namespace SIH_ENOVA_PFE.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Etablissement> Etablissements => Set<Etablissement>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<PatientEstablishmentShare> PatientEstablishmentShares => Set<PatientEstablishmentShare>();
    public DbSet<PatientInterEtabTransfer> PatientInterEtabTransfers => Set<PatientInterEtabTransfer>();
    public DbSet<InterEtabTransferAmbulanceSheet> InterEtabTransferAmbulanceSheets => Set<InterEtabTransferAmbulanceSheet>();
    public DbSet<InterEtabTransferNurseSheet> InterEtabTransferNurseSheets => Set<InterEtabTransferNurseSheet>();
    public DbSet<InterEtabTransferAttachment> InterEtabTransferAttachments => Set<InterEtabTransferAttachment>();
    public DbSet<EtablissementNotification> EtablissementNotifications => Set<EtablissementNotification>();
    public DbSet<ServiceHospital> ServiceHospitals => Set<ServiceHospital>();
    public DbSet<HospitalUnit> HospitalUnits => Set<HospitalUnit>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<RoleModule> RoleModules => Set<RoleModule>();
    public DbSet<UserModule> UserModules => Set<UserModule>();
    public DbSet<LoginHistory> LoginHistories => Set<LoginHistory>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<PatientAdmission> PatientAdmissions => Set<PatientAdmission>();
    public DbSet<PrestationCatalog> PrestationCatalogs => Set<PrestationCatalog>();
    public DbSet<AdmissionPrestation> AdmissionPrestations => Set<AdmissionPrestation>();
    public DbSet<Facture> Factures => Set<Facture>();
    public DbSet<FactureLine> FactureLines => Set<FactureLine>();
    public DbSet<Encaissement> Encaissements => Set<Encaissement>();
    public DbSet<EncaissementTransfer> EncaissementTransfers => Set<EncaissementTransfer>();
    public DbSet<RegieVersement> RegieVersements => Set<RegieVersement>();
    public DbSet<AdmissionMovement> AdmissionMovements => Set<AdmissionMovement>();
    public DbSet<AdmissionStayLine> AdmissionStayLines => Set<AdmissionStayLine>();
    public DbSet<AdmissionPharmacyLine> AdmissionPharmacyLines => Set<AdmissionPharmacyLine>();
    public DbSet<AdmissionAdvance> AdmissionAdvances => Set<AdmissionAdvance>();
    public DbSet<AdmissionCompanion> AdmissionCompanions => Set<AdmissionCompanion>();
    public DbSet<AdmissionDiagnostic> AdmissionDiagnostics => Set<AdmissionDiagnostic>();
    public DbSet<AdmissionDocument> AdmissionDocuments => Set<AdmissionDocument>();
    public DbSet<AdmissionRefund> AdmissionRefunds => Set<AdmissionRefund>();
    public DbSet<Consultation> Consultations => Set<Consultation>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();
    public DbSet<RequestedExam> RequestedExams => Set<RequestedExam>();
    public DbSet<SpecialistOpinionRequest> SpecialistOpinionRequests => Set<SpecialistOpinionRequest>();
    public DbSet<HospitalStay> HospitalStays => Set<HospitalStay>();
    public DbSet<HospitalStayMovement> HospitalStayMovements => Set<HospitalStayMovement>();
    public DbSet<HospitalObservation> HospitalObservations => Set<HospitalObservation>();
    public DbSet<HospitalPrescription> HospitalPrescriptions => Set<HospitalPrescription>();
    public DbSet<HospitalPrescriptionLine> HospitalPrescriptionLines => Set<HospitalPrescriptionLine>();
    public DbSet<HospitalBiologyOrder> HospitalBiologyOrders => Set<HospitalBiologyOrder>();
    public DbSet<HospitalTransfusion> HospitalTransfusions => Set<HospitalTransfusion>();
    public DbSet<HospitalDischargeSummary> HospitalDischargeSummaries => Set<HospitalDischargeSummary>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleMission> VehicleMissions => Set<VehicleMission>();
    public DbSet<VehicleMaintenance> VehicleMaintenances => Set<VehicleMaintenance>();
    public DbSet<FuelLog> FuelLogs => Set<FuelLog>();
    public DbSet<PatientMedicalHistoryEntry> PatientMedicalHistoryEntries => Set<PatientMedicalHistoryEntry>();
    public DbSet<PatientClinicalRecord> PatientClinicalRecords => Set<PatientClinicalRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Etablissement>(entity =>
        {
            entity.HasIndex(x => x.Code)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Module>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<RoleModule>(entity =>
        {
            entity.HasIndex(x => new { x.RoleId, x.ModuleId }).IsUnique();

            entity.HasOne(x => x.Role)
                .WithMany(x => x.RoleModules)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Module)
                .WithMany(x => x.RoleModules)
                .HasForeignKey(x => x.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserModule>(entity =>
        {
            entity.HasIndex(x => new { x.UserId, x.ModuleId }).IsUnique();

            entity.HasOne(x => x.User)
                .WithMany(x => x.UserModules)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Module)
                .WithMany()
                .HasForeignKey(x => x.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(x => x.Username).IsUnique();

            entity.HasOne(x => x.Role)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ServiceHospital)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.ServiceHospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.HospitalUnit)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.HospitalUnitId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Etablissement)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.EtablissementId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.Property(x => x.WeightKg).HasPrecision(9, 2);
            entity.Property(x => x.HeightCm).HasPrecision(9, 2);
            entity.Property(x => x.IdentityType).HasDefaultValue(PatientIdentityTypes.CinMarocaine);

            entity.HasIndex(x => new { x.EtablissementId, x.Cin })
                .IsUnique()
                .HasFilter("[Cin] IS NOT NULL AND [Cin] <> N''");

            entity.HasIndex(x => new { x.EtablissementId, x.IdentityType, x.IdentityReference })
                .IsUnique()
                .HasFilter("[IdentityReference] IS NOT NULL AND [IdentityType] = N'Passport'");

            entity.HasIndex(x => new { x.EtablissementId, x.Ipp })
                .IsUnique()
                .HasFilter("[Ipp] IS NOT NULL AND [Ipp] <> N''");

            entity.HasOne(x => x.Etablissement)
                .WithMany(x => x.Patients)
                .HasForeignKey(x => x.EtablissementId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PatientMedicalHistoryEntry>(entity =>
        {
            entity.HasIndex(x => new { x.PatientId, x.Category, x.Status });

            entity.HasOne(x => x.Patient)
                .WithMany(x => x.MedicalHistoryEntries)
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.RecordedByUser)
                .WithMany()
                .HasForeignKey(x => x.RecordedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(x => x.SourceAdmission)
                .WithMany()
                .HasForeignKey(x => x.SourceAdmissionId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<PatientClinicalRecord>(entity =>
        {
            entity.HasIndex(x => new { x.PatientId, x.RecordType });

            entity.HasOne(x => x.Patient)
                .WithMany(x => x.ClinicalRecords)
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.SourceConsultation)
                .WithMany()
                .HasForeignKey(x => x.SourceConsultationId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(x => x.SourceAdmission)
                .WithMany()
                .HasForeignKey(x => x.SourceAdmissionId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(x => x.SourceHospitalStay)
                .WithMany()
                .HasForeignKey(x => x.SourceHospitalStayId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<PatientInterEtabTransfer>(entity =>
        {
            entity.HasIndex(x => x.PatientId);
            entity.HasIndex(x => x.SimulationMarker)
                .IsUnique()
                .HasFilter("[SimulationMarker] IS NOT NULL");

            entity.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.OriginEtablissement)
                .WithMany()
                .HasForeignKey(x => x.OriginEtablissementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.DestinationEtablissement)
                .WithMany()
                .HasForeignKey(x => x.DestinationEtablissementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.OriginAdmission)
                .WithMany()
                .HasForeignKey(x => x.OriginAdmissionId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.OriginHospitalStay)
                .WithMany()
                .HasForeignKey(x => x.OriginHospitalStayId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.DestinationAdmission)
                .WithMany()
                .HasForeignKey(x => x.DestinationAdmissionId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.VehicleMission)
                .WithMany()
                .HasForeignKey(x => x.VehicleMissionId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.InitiatedByUser)
                .WithMany()
                .HasForeignKey(x => x.InitiatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.DestinationServiceHospital)
                .WithMany()
                .HasForeignKey(x => x.DestinationServiceHospitalId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.ValidationRequestedByUser)
                .WithMany()
                .HasForeignKey(x => x.ValidationRequestedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.DecisionByUser)
                .WithMany()
                .HasForeignKey(x => x.DecisionByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.MissionCreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.MissionCreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.ReceivedByUser)
                .WithMany()
                .HasForeignKey(x => x.ReceivedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(x => x.DestinationEtablissementId);
            entity.HasIndex(x => new { x.OriginAdmissionId, x.Status });
        });

        modelBuilder.Entity<InterEtabTransferAttachment>(entity =>
        {
            entity.HasIndex(x => x.TransferId);
            entity.HasOne(x => x.Transfer)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.TransferId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<InterEtabTransferAmbulanceSheet>(entity =>
        {
            entity.HasIndex(x => x.TransferId).IsUnique();
            entity.HasOne(x => x.Transfer)
                .WithOne(x => x.AmbulanceSheet)
                .HasForeignKey<InterEtabTransferAmbulanceSheet>(x => x.TransferId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Vehicle)
                .WithMany()
                .HasForeignKey(x => x.VehicleId)
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(x => x.CompletedByUser)
                .WithMany()
                .HasForeignKey(x => x.CompletedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<EtablissementNotification>(entity =>
        {
            entity.HasIndex(x => new { x.DestinationEtablissementId, x.ReadAtUtc, x.CreatedAtUtc });
            entity.HasIndex(x => x.TransferId);

            entity.HasOne(x => x.DestinationEtablissement)
                .WithMany()
                .HasForeignKey(x => x.DestinationEtablissementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.OriginEtablissement)
                .WithMany()
                .HasForeignKey(x => x.OriginEtablissementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Transfer)
                .WithMany()
                .HasForeignKey(x => x.TransferId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(x => x.VehicleMission)
                .WithMany()
                .HasForeignKey(x => x.VehicleMissionId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(x => x.ReadByUser)
                .WithMany()
                .HasForeignKey(x => x.ReadByUserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<InterEtabTransferNurseSheet>(entity =>
        {
            entity.HasIndex(x => x.TransferId).IsUnique();
            entity.HasOne(x => x.Transfer)
                .WithOne(x => x.NurseSheet)
                .HasForeignKey<InterEtabTransferNurseSheet>(x => x.TransferId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.CompletedByUser)
                .WithMany()
                .HasForeignKey(x => x.CompletedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.AccompanyingUser)
                .WithMany()
                .HasForeignKey(x => x.AccompanyingUserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<PatientEstablishmentShare>(entity =>
        {
            entity.HasIndex(x => new { x.PatientId, x.EtablissementId }).IsUnique();

            entity.HasOne(x => x.Patient)
                .WithMany(x => x.EstablishmentShares)
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Etablissement)
                .WithMany()
                .HasForeignKey(x => x.EtablissementId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PatientAdmission>(entity =>
        {
            entity.Property(x => x.TotalPatient).HasPrecision(18, 2);
            entity.Property(x => x.TotalOrganisme).HasPrecision(18, 2);
            entity.Property(x => x.TotalGlobal).HasPrecision(18, 2);
            entity.Property(x => x.MontantPecDemande).HasPrecision(18, 2);
            entity.Property(x => x.MontantPecAccorde).HasPrecision(18, 2);
            entity.Property(x => x.TauxPecComplementaire).HasPrecision(18, 2);

            entity.HasIndex(x => new { x.EtablissementId, x.AdmissionNumber }).IsUnique();
            entity.HasIndex(x => new { x.PatientId, x.EtablissementId });

            entity.HasOne(x => x.Patient)
                .WithMany(x => x.Admissions)
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Etablissement)
                .WithMany()
                .HasForeignKey(x => x.EtablissementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ServiceHospital)
                .WithMany()
                .HasForeignKey(x => x.ServiceHospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.HospitalUnit)
                .WithMany()
                .HasForeignKey(x => x.HospitalUnitId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.TreatingDoctor)
                .WithMany()
                .HasForeignKey(x => x.TreatingDoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.PrescriberDoctor)
                .WithMany()
                .HasForeignKey(x => x.PrescriberDoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PrestationCatalog>(entity =>
        {
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.HasIndex(x => new { x.EtablissementId, x.Code }).IsUnique();

            entity.HasOne(x => x.Etablissement)
                .WithMany()
                .HasForeignKey(x => x.EtablissementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ServiceHospital)
                .WithMany()
                .HasForeignKey(x => x.ServiceHospitalId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AdmissionPrestation>(entity =>
        {
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);

            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.AdmissionPrestations)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.PrestationCatalog)
                .WithMany(x => x.AdmissionLines)
                .HasForeignKey(x => x.PrestationCatalogId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Facture>(entity =>
        {
            entity.Property(x => x.TotalGlobal).HasPrecision(18, 2);
            entity.Property(x => x.TotalPatient).HasPrecision(18, 2);
            entity.Property(x => x.TotalOrganisme).HasPrecision(18, 2);

            entity.HasIndex(x => new { x.EtablissementId, x.FactureNumber }).IsUnique();

            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.Factures)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Etablissement)
                .WithMany()
                .HasForeignKey(x => x.EtablissementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.GeneratedByUser)
                .WithMany()
                .HasForeignKey(x => x.GeneratedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FactureLine>(entity =>
        {
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.Property(x => x.LineTotal).HasPrecision(18, 2);

            entity.HasIndex(x => new { x.FactureId, x.LineOrder }).IsUnique();

            entity.HasOne(x => x.Facture)
                .WithMany(x => x.Lines)
                .HasForeignKey(x => x.FactureId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Encaissement>(entity =>
        {
            entity.Property(x => x.Amount).HasPrecision(18, 2);

            entity.HasOne(x => x.Facture)
                .WithMany(x => x.Encaissements)
                .HasForeignKey(x => x.FactureId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            entity.HasOne(x => x.PatientAdmission)
                .WithMany()
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Transfer)
                .WithMany(x => x.Encaissements)
                .HasForeignKey(x => x.TransferId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(x => x.Versement)
                .WithMany(x => x.Encaissements)
                .HasForeignKey(x => x.VersementId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<RegieVersement>(entity =>
        {
            entity.Property(x => x.AmountCash).HasPrecision(18, 2);
            entity.Property(x => x.AmountCheque).HasPrecision(18, 2);
            entity.Property(x => x.AmountTpe).HasPrecision(18, 2);
            entity.Property(x => x.AmountVirement).HasPrecision(18, 2);

            entity.HasOne(x => x.Etablissement)
                .WithMany()
                .HasForeignKey(x => x.EtablissementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EncaissementTransfer>(entity =>
        {
            entity.Property(x => x.AmountCash).HasPrecision(18, 2);
            entity.Property(x => x.AmountCheque).HasPrecision(18, 2);
            entity.Property(x => x.AmountTpe).HasPrecision(18, 2);
            entity.Property(x => x.AmountVirement).HasPrecision(18, 2);

            entity.HasOne(x => x.Etablissement)
                .WithMany()
                .HasForeignKey(x => x.EtablissementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ReceivedByUser)
                .WithMany()
                .HasForeignKey(x => x.ReceivedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AdmissionMovement>(entity =>
        {
            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.AdmissionMovements)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AdmissionStayLine>(entity =>
        {
            entity.Property(x => x.Tariff).HasPrecision(18, 2);
            entity.Property(x => x.Total).HasPrecision(18, 2);
            entity.Property(x => x.PecPercent).HasPrecision(5, 2);
            entity.Property(x => x.PecComplementPercent).HasPrecision(5, 2);
            entity.Property(x => x.PartPatient).HasPrecision(18, 2);
            entity.Property(x => x.PartOrganisme).HasPrecision(18, 2);
            entity.Property(x => x.PartOrganismeComplementaire).HasPrecision(18, 2);

            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.AdmissionStayLines)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.AdmissionMovement)
                .WithMany()
                .HasForeignKey(x => x.AdmissionMovementId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);
        });

        modelBuilder.Entity<AdmissionPharmacyLine>(entity =>
        {
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.Property(x => x.Total).HasPrecision(18, 2);
            entity.Property(x => x.PecPercent).HasPrecision(5, 2);
            entity.Property(x => x.PartPatient).HasPrecision(18, 2);
            entity.Property(x => x.PartOrganisme).HasPrecision(18, 2);

            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.AdmissionPharmacyLines)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AdmissionAdvance>(entity =>
        {
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.HasIndex(x => new { x.EtablissementId, x.AdvanceNumber }).IsUnique();

            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.AdmissionAdvances)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Facture)
                .WithMany()
                .HasForeignKey(x => x.FactureId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            entity.HasOne(x => x.Encaissement)
                .WithMany()
                .HasForeignKey(x => x.EncaissementId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AdmissionCompanion>(entity =>
        {
            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.AdmissionCompanions)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AdmissionDiagnostic>(entity =>
        {
            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.AdmissionDiagnostics)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AdmissionDocument>(entity =>
        {
            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.AdmissionDocuments)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AdmissionRefund>(entity =>
        {
            entity.Property(x => x.Amount).HasPrecision(18, 2);

            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.AdmissionRefunds)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Consultation>(entity =>
        {
            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.Consultations)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Doctor)
                .WithMany(x => x.Consultations)
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Prescription)
                .WithOne(x => x.Consultation)
                .HasForeignKey<Prescription>(x => x.ConsultationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(x => x.RequestedExams)
                .WithOne(x => x.Consultation)
                .HasForeignKey(x => x.ConsultationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(x => x.SpecialistOpinionRequests)
                .WithOne(x => x.Consultation)
                .HasForeignKey(x => x.ConsultationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SpecialistOpinionRequest>(entity =>
        {
            entity.HasOne(x => x.RequestedServiceHospital)
                .WithMany()
                .HasForeignKey(x => x.RequestedServiceHospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.RequestedDoctor)
                .WithMany()
                .HasForeignKey(x => x.RequestedDoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Prescription>(entity =>
        {
            entity.HasIndex(x => x.ConsultationId).IsUnique();

            entity.HasMany(x => x.Items)
                .WithOne(x => x.Prescription)
                .HasForeignKey(x => x.PrescriptionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ServiceHospital>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<HospitalUnit>(entity =>
        {
            entity.HasIndex(x => new { x.ServiceHospitalId, x.Name }).IsUnique();

            entity.HasOne(x => x.ServiceHospital)
                .WithMany(x => x.Units)
                .HasForeignKey(x => x.ServiceHospitalId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasIndex(x => x.UserId).IsUnique();

            entity.HasOne(x => x.User)
                .WithOne(x => x.Doctor)
                .HasForeignKey<Doctor>(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ServiceHospital)
                .WithMany(x => x.Doctors)
                .HasForeignKey(x => x.ServiceHospitalId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LoginHistory>(entity =>
        {
            entity.HasOne(x => x.User)
                .WithMany(x => x.LoginHistories)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasOne(x => x.User)
                .WithMany(x => x.AuditLogs)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HospitalStay>(entity =>
        {
            entity.HasIndex(x => new { x.EtablissementId, x.RoomCode, x.BedCode })
                .IsUnique()
                .HasFilter("[Status] = N'Active'");

            entity.HasIndex(x => new { x.PatientAdmissionId, x.Status });

            entity.HasOne(x => x.Etablissement)
                .WithMany()
                .HasForeignKey(x => x.EtablissementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.PatientAdmission)
                .WithMany(x => x.HospitalStays)
                .HasForeignKey(x => x.PatientAdmissionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ServiceHospital)
                .WithMany()
                .HasForeignKey(x => x.ServiceHospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.HospitalUnit)
                .WithMany()
                .HasForeignKey(x => x.HospitalUnitId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.TreatingDoctor)
                .WithMany()
                .HasForeignKey(x => x.TreatingDoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HospitalStayMovement>(entity =>
        {
            entity.HasOne(x => x.HospitalStay)
                .WithMany(x => x.Movements)
                .HasForeignKey(x => x.HospitalStayId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.FromServiceHospital)
                .WithMany()
                .HasForeignKey(x => x.FromServiceHospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ToServiceHospital)
                .WithMany()
                .HasForeignKey(x => x.ToServiceHospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.PerformedByUser)
                .WithMany()
                .HasForeignKey(x => x.PerformedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HospitalObservation>(entity =>
        {
            entity.HasOne(x => x.HospitalStay)
                .WithMany(x => x.Observations)
                .HasForeignKey(x => x.HospitalStayId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.AuthorUser)
                .WithMany()
                .HasForeignKey(x => x.AuthorUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HospitalPrescription>(entity =>
        {
            entity.HasOne(x => x.HospitalStay)
                .WithMany(x => x.Prescriptions)
                .HasForeignKey(x => x.HospitalStayId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.AuthorDoctor)
                .WithMany()
                .HasForeignKey(x => x.AuthorDoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HospitalPrescriptionLine>(entity =>
        {
            entity.HasOne(x => x.HospitalPrescription)
                .WithMany(x => x.Lines)
                .HasForeignKey(x => x.HospitalPrescriptionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HospitalBiologyOrder>(entity =>
        {
            entity.HasOne(x => x.HospitalStay)
                .WithMany(x => x.BiologyOrders)
                .HasForeignKey(x => x.HospitalStayId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.AuthorDoctor)
                .WithMany()
                .HasForeignKey(x => x.AuthorDoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HospitalTransfusion>(entity =>
        {
            entity.HasOne(x => x.HospitalStay)
                .WithMany(x => x.Transfusions)
                .HasForeignKey(x => x.HospitalStayId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.AuthorDoctor)
                .WithMany()
                .HasForeignKey(x => x.AuthorDoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HospitalDischargeSummary>(entity =>
        {
            entity.HasIndex(x => x.HospitalStayId).IsUnique();

            entity.HasOne(x => x.HospitalStay)
                .WithOne(x => x.DischargeSummary)
                .HasForeignKey<HospitalDischargeSummary>(x => x.HospitalStayId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.AuthorDoctor)
                .WithMany()
                .HasForeignKey(x => x.AuthorDoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ValidatedByDoctor)
                .WithMany()
                .HasForeignKey(x => x.ValidatedByDoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasIndex(x => new { x.EtablissementId, x.Matricule }).IsUnique();
            entity.Property(x => x.Year).HasDefaultValue(2020);
            entity.Property(x => x.Kilometrage).HasDefaultValue(0);
            entity.HasOne(x => x.Etablissement)
                .WithMany()
                .HasForeignKey(x => x.EtablissementId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VehicleMission>(entity =>
        {
            entity.HasIndex(x => x.HospitalStayId);
            entity.HasIndex(x => x.PatientId);
            entity.HasIndex(x => x.DestinationEtablissementId);

            entity.HasOne(x => x.Vehicle)
                .WithMany(x => x.Missions)
                .HasForeignKey(x => x.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.HospitalStay)
                .WithMany(x => x.AmbulanceMissions)
                .HasForeignKey(x => x.HospitalStayId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.OriginEtablissement)
                .WithMany()
                .HasForeignKey(x => x.OriginEtablissementId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(x => x.DestinationEtablissement)
                .WithMany()
                .HasForeignKey(x => x.DestinationEtablissementId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<VehicleMaintenance>(entity =>
        {
            entity.Property(x => x.Cost).HasPrecision(18, 2);
            entity.HasOne(x => x.Vehicle)
                .WithMany(x => x.Maintenances)
                .HasForeignKey(x => x.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FuelLog>(entity =>
        {
            entity.Property(x => x.Quantity).HasPrecision(18, 2);
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.HasOne(x => x.Vehicle)
                .WithMany(x => x.FuelLogs)
                .HasForeignKey(x => x.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        var adminLocal = new Role { Id = 1, Name = "AdminLocal" };
        var administratif = new Role { Id = 2, Name = "Administratif" };
        var medecin = new Role { Id = 3, Name = "Medecin" };
        var infirmierChef = new Role { Id = 4, Name = "InfirmierChef" };
        var infirmier = new Role { Id = 5, Name = "Infirmier" };
        var adminNational = new Role { Id = 6, Name = "AdminNational" };
        var pharmacien = new Role { Id = 7, Name = "Pharmacien" };
        var regisseur = new Role { Id = 8, Name = "Regisseur" };

        modelBuilder.Entity<Role>().HasData(
            adminLocal,
            administratif,
            medecin,
            infirmierChef,
            infirmier,
            adminNational,
            pharmacien,
            regisseur);

        var etabOujda = new Etablissement
        {
            Id = 1,
            Name = "HP Oujda",
            Code = "HP_OUJDA",
            City = "Oujda",
            Type = "HP",
            Address = "Centre-ville",
            Phone = "+212-5-36-00-00-00",
            IsActive = true,
            IsDeleted = false,
            DeletedAt = null,
        };
        var etabTanger = new Etablissement
        {
            Id = 2,
            Name = "CHU Tanger",
            Code = "CHU_TNG",
            City = "Tanger",
            Type = "CHU",
            Address = "Route de l’hôpital",
            Phone = "+212-5-39-00-00-00",
            IsActive = true,
            IsDeleted = false,
            DeletedAt = null,
        };
        var etabRabat = new Etablissement
        {
            Id = 3,
            Name = "Hôpital Rabat",
            Code = "H_RABAT",
            City = "Rabat",
            Type = "Hôpital",
            Address = "Quartier administratif",
            Phone = "+212-5-37-00-00-00",
            IsActive = true,
            IsDeleted = false,
            DeletedAt = null,
        };
        var etabFes = new Etablissement
        {
            Id = 4,
            Name = "CHU Fès",
            Code = "CHU_FES",
            City = "Fès",
            Type = "CHU",
            Address = "Quartier médical",
            Phone = "+212-5-35-00-00-00",
            IsActive = true,
            IsDeleted = false,
            DeletedAt = null,
        };

        modelBuilder.Entity<Etablissement>().HasData(etabOujda, etabTanger, etabRabat, etabFes);

        var svcAdministration = new ServiceHospital { Id = 1, Name = "Administration" };
        var svcMedecine = new ServiceHospital { Id = 2, Name = "Médecine" };
        var svcSaa = new ServiceHospital { Id = 3, Name = HospitalOrgLabels.SaaServiceDisplayName };
        var svcPharmacie = new ServiceHospital { Id = 4, Name = "Pharmacie" };
        var svcChirurgie = new ServiceHospital { Id = 5, Name = "Chirurgie" };
        var svcUrgences = new ServiceHospital { Id = 7, Name = "Urgences" };
        var svcBlocOp = new ServiceHospital { Id = 8, Name = "Bloc Opératoire" };
        var svcMaternite = new ServiceHospital { Id = 9, Name = "Maternité" };
        var svcLaboratoire = new ServiceHospital { Id = 10, Name = "Laboratoire" };
        var svcRadiologie = new ServiceHospital { Id = 11, Name = "Radiologie" };

        modelBuilder.Entity<ServiceHospital>().HasData(
            svcAdministration,
            svcMedecine,
            svcSaa,
            svcPharmacie,
            svcChirurgie,
            svcUrgences,
            svcBlocOp,
            svcMaternite,
            svcLaboratoire,
            svcRadiologie);

        var unitCentrale = new HospitalUnit { Id = 1, Name = "Unité Centrale", ServiceHospitalId = svcAdministration.Id };
        var unitConsultation = new HospitalUnit { Id = 2, Name = "Consultation", ServiceHospitalId = svcMedecine.Id };
        var unitHospitalisation = new HospitalUnit { Id = 3, Name = "Hospitalisation", ServiceHospitalId = svcMedecine.Id };
        var unitSaaRegie = new HospitalUnit { Id = 4, Name = HospitalOrgLabels.SaaUnitRegie, ServiceHospitalId = svcSaa.Id };
        var unitStock = new HospitalUnit { Id = 5, Name = "Stock", ServiceHospitalId = svcPharmacie.Id };
        var unitBlocChir = new HospitalUnit { Id = 6, Name = "Bloc A", ServiceHospitalId = svcChirurgie.Id };
        var unitSaaCore = new HospitalUnit { Id = 7, Name = HospitalOrgLabels.SaaUnitSaa, ServiceHospitalId = svcSaa.Id };
        var unitSaaRecouvrement = new HospitalUnit { Id = 38, Name = HospitalOrgLabels.SaaUnitRecouvrement, ServiceHospitalId = svcSaa.Id };
        var unitSaaRdv = new HospitalUnit { Id = 39, Name = HospitalOrgLabels.SaaUnitRdv, ServiceHospitalId = svcSaa.Id };
        var unitSaaLegacyAccueil = new HospitalUnit { Id = 40, Name = HospitalOrgLabels.SaaLegacyArchivedAccueilUnitName, ServiceHospitalId = svcSaa.Id };
        var unitBlocOp = new HospitalUnit { Id = 8, Name = "Bloc principal", ServiceHospitalId = svcBlocOp.Id };
        var unitMaternite = new HospitalUnit { Id = 9, Name = "Bloc maternité", ServiceHospitalId = svcMaternite.Id };
        var unitLabo = new HospitalUnit { Id = 10, Name = "Laboratoire central", ServiceHospitalId = svcLaboratoire.Id };
        var unitRadioEcho = new HospitalUnit { Id = 11, Name = "Echo", ServiceHospitalId = svcRadiologie.Id };
        var unitRadioRx = new HospitalUnit { Id = 12, Name = "RX", ServiceHospitalId = svcRadiologie.Id };
        var unitRadioTdm = new HospitalUnit { Id = 13, Name = "TDM", ServiceHospitalId = svcRadiologie.Id };
        var unitRadioIrm = new HospitalUnit { Id = 14, Name = "IRM", ServiceHospitalId = svcRadiologie.Id };
        var unitMatConsult = new HospitalUnit { Id = 15, Name = "Consultation maternité", ServiceHospitalId = svcMaternite.Id };
        var unitMatHosp = new HospitalUnit { Id = 16, Name = "Hospitalisation maternité", ServiceHospitalId = svcMaternite.Id };
        var unitBiologie = new HospitalUnit { Id = 17, Name = "Biologie", ServiceHospitalId = svcLaboratoire.Id };

        modelBuilder.Entity<HospitalUnit>().HasData(
            unitCentrale,
            unitConsultation,
            unitHospitalisation,
            unitSaaRegie,
            unitStock,
            unitBlocChir,
            unitSaaCore,
            unitSaaRecouvrement,
            unitSaaRdv,
            unitSaaLegacyAccueil,
            unitBlocOp,
            unitMaternite,
            unitLabo,
            unitRadioEcho,
            unitRadioRx,
            unitRadioTdm,
            unitRadioIrm,
            unitMatConsult,
            unitMatHosp,
            unitBiologie);

        var m1 = new Module { Id = 1, Name = "Tableau de bord BI", Route = "/menu" };
        var m2 = new Module { Id = 2, Name = "Gestion de Facturation", Route = "/mod/facturation" };
        var m3 = new Module { Id = 3, Name = "Recouvrement", Route = "/mod/recouvrement" };
        var m4 = new Module { Id = 4, Name = "R\u00e9gie", Route = "/mod/regie" };
        var m5 = new Module { Id = 5, Name = "Pharmacie", Route = "/mod/pharmacie" };
        var m6 = new Module { Id = 6, Name = "Dossier de Consultation", Route = "/mod/dossier-consultation" };
        var m7 = new Module { Id = 7, Name = "Hospitalisation", Route = "/mod/hospitalisations" };
        var m8 = new Module { Id = 8, Name = "Bloc Op\u00e9ratoire", Route = "/mod/bloc-operatoire" };
        var m9 = new Module { Id = 9, Name = "Planification Hospitali\u00e8re (Gestion RDV)", Route = "/mod/rdv" };
        var m11 = new Module { Id = 11, Name = "Urgence", Route = "/mod/urgence" };
        var m12 = new Module { Id = 12, Name = "Parc Automobile", Route = "/mod/park-auto" };

        modelBuilder.Entity<Module>().HasData(m1, m2, m3, m4, m5, m6, m7, m8, m9, m11, m12);

        var seedCreated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var today = DateOnly.FromDateTime(new DateTime(2026, 5, 19));

        modelBuilder.Entity<Vehicle>().HasData(
            new Vehicle
            {
                Id = 1,
                EtablissementId = 1,
                Matricule = "A-102",
                Type = VehicleTypes.Ambulance,
                Brand = "Mercedes",
                Model = "Sprinter Ambulance",
                Year = 2022,
                Kilometrage = 45200,
                Status = VehicleStatuses.Disponible,
                FuelType = VehicleFuelTypes.Diesel,
                LastMaintenanceDate = today.AddMonths(-2),
                InsuranceExpiration = today.AddMonths(4),
                TechnicalVisitExpiration = today.AddMonths(2),
                Notes = "Ambulance SMUR — équipement complet",
                CreatedAt = seedCreated,
            },
            new Vehicle
            {
                Id = 2,
                EtablissementId = 1,
                Matricule = "ADM-4587",
                Type = VehicleTypes.Administratif,
                Brand = "Renault",
                Model = "Master",
                Year = 2021,
                Kilometrage = 78500,
                Status = VehicleStatuses.Disponible,
                FuelType = VehicleFuelTypes.Diesel,
                LastMaintenanceDate = today.AddMonths(-4),
                InsuranceExpiration = today.AddDays(20),
                TechnicalVisitExpiration = today.AddMonths(6),
                CreatedAt = seedCreated,
            },
            new Vehicle
            {
                Id = 3,
                EtablissementId = 1,
                Matricule = "UT-3310",
                Type = VehicleTypes.Utilitaire,
                Brand = "Ford",
                Model = "Transit",
                Year = 2020,
                Kilometrage = 112300,
                Status = VehicleStatuses.Maintenance,
                FuelType = VehicleFuelTypes.Diesel,
                LastMaintenanceDate = today.AddDays(-5),
                InsuranceExpiration = today.AddMonths(8),
                TechnicalVisitExpiration = today.AddMonths(3),
                CreatedAt = seedCreated,
            },
            new Vehicle
            {
                Id = 4,
                EtablissementId = 1,
                Matricule = "ADM-9021",
                Type = VehicleTypes.Administratif,
                Brand = "Dacia",
                Model = "Duster",
                Year = 2023,
                Kilometrage = 22100,
                Status = VehicleStatuses.EnMission,
                FuelType = VehicleFuelTypes.Essence,
                LastMaintenanceDate = today.AddMonths(-1),
                InsuranceExpiration = today.AddMonths(10),
                TechnicalVisitExpiration = today.AddDays(15),
                CreatedAt = seedCreated,
            });

        var dep1 = new DateTime(2026, 5, 18, 8, 30, 0, DateTimeKind.Utc);
        modelBuilder.Entity<VehicleMission>().HasData(
            new VehicleMission
            {
                Id = 1,
                VehicleId = 4,
                DriverName = "BENRKIA ABDERRAHMANE",
                PatientName = "ALAMI Fatima",
                Destination = "CHU Tanger — transfert",
                DepartureDate = dep1,
                DepartureKm = 22000,
                Priority = VehicleMissionPriorities.Urgente,
                Status = VehicleMissionStatuses.EnCours,
                Notes = "Transfert inter-établissement",
            },
            new VehicleMission
            {
                Id = 2,
                VehicleId = 1,
                DriverName = "EL IDRISSI Youssef",
                PatientName = "BENALI Ahmed",
                Destination = "Laboratoire ville — prélèvement",
                DepartureDate = new DateTime(2026, 5, 17, 14, 0, 0, DateTimeKind.Utc),
                ReturnDate = new DateTime(2026, 5, 17, 16, 20, 0, DateTimeKind.Utc),
                DepartureKm = 44800,
                ReturnKm = 45120,
                Priority = VehicleMissionPriorities.Normale,
                Status = VehicleMissionStatuses.Terminee,
            });

        modelBuilder.Entity<VehicleMaintenance>().HasData(
            new VehicleMaintenance
            {
                Id = 1,
                VehicleId = 3,
                MaintenanceType = "Révision générale",
                Description = "Vidange, filtres, freins",
                Cost = 4200m,
                MaintenanceDate = today.AddDays(-5),
                NextMaintenanceDate = today.AddMonths(6),
                ProviderName = "Garage HP Oujda",
                Status = VehicleMaintenanceStatuses.Terminee,
            },
            new VehicleMaintenance
            {
                Id = 2,
                VehicleId = 1,
                MaintenanceType = "Contrôle technique",
                Description = "Visite technique annuelle",
                Cost = 850m,
                MaintenanceDate = today.AddMonths(1),
                ProviderName = "Centre agréé Oujda",
                Status = VehicleMaintenanceStatuses.Planifiee,
            });

        modelBuilder.Entity<FuelLog>().HasData(
            new FuelLog
            {
                Id = 1,
                VehicleId = 1,
                Quantity = 65m,
                Price = 1040m,
                Station = "Afriquia Oujda Centre",
                DriverName = "EL IDRISSI Youssef",
                Date = new DateTime(2026, 5, 10, 9, 15, 0, DateTimeKind.Utc),
                Kilometrage = 44500,
            },
            new FuelLog
            {
                Id = 2,
                VehicleId = 2,
                Quantity = 48m,
                Price = 768m,
                Station = "Shell Oujda",
                DriverName = "CHAKIR Nadia",
                Date = new DateTime(2026, 5, 12, 11, 0, 0, DateTimeKind.Utc),
                Kilometrage = 78000,
            },
            new FuelLog
            {
                Id = 3,
                VehicleId = 4,
                Quantity = 42m,
                Price = 672m,
                Station = "Total Energies",
                DriverName = "BENRKIA ABDERRAHMANE",
                Date = new DateTime(2026, 5, 18, 7, 45, 0, DateTimeKind.Utc),
                Kilometrage = 21950,
            });

        var testPasswordHash = AuthSeedDefaults.TestPasswordHash;
        var adminPasswordHash = AuthSeedDefaults.AdminPasswordHash;
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var adminUser = new User
        {
            Id = 1,
            Username = "admin",
            FirstName = "Administrator",
            LastName = "Système",
            FullName = "Administrator",
            RoleId = adminLocal.Id,
            IsActive = true,
            PasswordHash = AuthSeedDefaults.AdminPasswordHash,
            ServiceHospitalId = svcAdministration.Id,
            HospitalUnitId = unitCentrale.Id,
            EtablissementId = etabOujda.Id,
            CreatedAt = createdAt,
        };

        var medecin1 = new User
        {
            Id = 2,
            Username = "medecin1",
            FirstName = "Amine",
            LastName = "Médecin",
            FullName = "Dr Amine",
            RoleId = medecin.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcMedecine.Id,
            HospitalUnitId = unitConsultation.Id,
            EtablissementId = etabOujda.Id,
            CreatedAt = createdAt,
        };

        var infirmierChef1 = new User
        {
            Id = 3,
            Username = "infirmierchef1",
            FirstName = "Sara",
            LastName = "Chef",
            FullName = "Sara Chef",
            RoleId = infirmierChef.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcMedecine.Id,
            HospitalUnitId = unitHospitalisation.Id,
            EtablissementId = etabOujda.Id,
            CreatedAt = createdAt,
        };

        var regie1 = new User
        {
            Id = 4,
            Username = "regie1",
            FirstName = "Karim",
            LastName = "Guichet",
            FullName = "Karim Guichet",
            RoleId = regisseur.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcSaa.Id,
            HospitalUnitId = unitSaaRegie.Id,
            EtablissementId = etabOujda.Id,
            CreatedAt = createdAt,
        };

        var pharma1 = new User
        {
            Id = 5,
            Username = "pharma1",
            FirstName = "Yassine",
            LastName = "Pharmacien",
            FullName = "Pharmacien Yassine",
            RoleId = pharmacien.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcPharmacie.Id,
            HospitalUnitId = unitStock.Id,
            EtablissementId = etabOujda.Id,
            CreatedAt = createdAt,
        };

        var infirmier1 = new User
        {
            Id = 6,
            Username = "infirmier1",
            FirstName = "Omar",
            LastName = "Infirmier",
            FullName = "Omar Infirmier",
            RoleId = infirmier.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcChirurgie.Id,
            HospitalUnitId = unitBlocChir.Id,
            EtablissementId = etabOujda.Id,
            CreatedAt = createdAt,
        };

        var superAdmin = new User
        {
            Id = 7,
            Username = "superadmin",
            FirstName = "Super",
            LastName = "Administrateur",
            FullName = "Super Administrateur National",
            RoleId = adminNational.Id,
            IsActive = true,
            PasswordHash = adminPasswordHash,
            ServiceHospitalId = svcAdministration.Id,
            HospitalUnitId = unitCentrale.Id,
            EtablissementId = null,
            CreatedAt = createdAt,
        };

        var adminOujda = new User
        {
            Id = 8,
            Username = "admin_oujda",
            FirstName = "Admin",
            LastName = "HP Oujda",
            FullName = "Admin HP Oujda",
            RoleId = adminLocal.Id,
            IsActive = true,
            PasswordHash = adminPasswordHash,
            ServiceHospitalId = svcAdministration.Id,
            HospitalUnitId = unitCentrale.Id,
            EtablissementId = etabOujda.Id,
            CreatedAt = createdAt,
        };

        var adminTanger = new User
        {
            Id = 9,
            Username = "admin_tanger",
            FirstName = "Admin",
            LastName = "CHU Tanger",
            FullName = "Admin CHU Tanger",
            Email = "admin.tanger@chu.ma",
            RoleId = adminLocal.Id,
            IsActive = true,
            PasswordHash = adminPasswordHash,
            ServiceHospitalId = svcAdministration.Id,
            HospitalUnitId = unitCentrale.Id,
            EtablissementId = etabTanger.Id,
            CreatedAt = createdAt,
        };

        var adminRabat = new User
        {
            Id = 10,
            Username = "admin_rabat",
            FirstName = "Admin",
            LastName = "Hôpital Rabat",
            FullName = "Admin Hôpital Rabat",
            Email = "admin.rabat@hopital.ma",
            RoleId = adminLocal.Id,
            IsActive = true,
            PasswordHash = adminPasswordHash,
            ServiceHospitalId = svcAdministration.Id,
            HospitalUnitId = unitCentrale.Id,
            EtablissementId = etabRabat.Id,
            CreatedAt = createdAt,
        };

        var medOujda = new User
        {
            Id = 11,
            Username = "med_oujda",
            FirstName = "Amine",
            LastName = "Médecin Oujda",
            FullName = "Dr Amine (Oujda)",
            RoleId = medecin.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcMedecine.Id,
            HospitalUnitId = unitConsultation.Id,
            EtablissementId = etabOujda.Id,
            CreatedAt = createdAt,
        };

        var infOujda = new User
        {
            Id = 12,
            Username = "inf_oujda",
            FirstName = "Omar",
            LastName = "Infirmier Oujda",
            FullName = "Omar Infirmier (Oujda)",
            RoleId = infirmier.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcMedecine.Id,
            HospitalUnitId = unitHospitalisation.Id,
            EtablissementId = etabOujda.Id,
            CreatedAt = createdAt,
        };

        var agentOujda = new User
        {
            Id = 13,
            Username = "agent_oujda",
            FirstName = "Sara",
            LastName = "Agent Oujda",
            FullName = "Sara Agent (Oujda)",
            RoleId = administratif.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcSaa.Id,
            HospitalUnitId = unitSaaCore.Id,
            EtablissementId = etabOujda.Id,
            CreatedAt = createdAt,
        };

        modelBuilder.Entity<User>().HasData(
            adminUser,
            medecin1,
            infirmierChef1,
            regie1,
            pharma1,
            infirmier1,
            superAdmin,
            adminOujda,
            adminTanger,
            adminRabat,
            medOujda,
            infOujda,
            agentOujda);
    }
}
