using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Security;

namespace SIH_ENOVA_PFE.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<ServiceHospital> ServiceHospitals => Set<ServiceHospital>();
    public DbSet<HospitalUnit> HospitalUnits => Set<HospitalUnit>();
    public DbSet<Doctor> Doctors => Set<Doctor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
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
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasIndex(x => x.Cin).IsUnique();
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

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        var adminRole = new Role { Id = 1, Name = "Admin" };
        var agentRole = new Role { Id = 2, Name = "Agent" };
        var doctorRole = new Role { Id = 3, Name = "Doctor" };
        var infirmierChefRole = new Role { Id = 4, Name = "Infirmier Chef" };
        var infirmierRole = new Role { Id = 5, Name = "Infirmier" };

        modelBuilder.Entity<Role>().HasData(
            adminRole,
            agentRole,
            doctorRole,
            infirmierChefRole,
            infirmierRole);

        var svcAdministration = new ServiceHospital { Id = 1, Name = "Administration" };
        var svcMedecin = new ServiceHospital { Id = 2, Name = "Médecin" };
        var svcSaa = new ServiceHospital { Id = 3, Name = "SAA" };
        var svcPharmacie = new ServiceHospital { Id = 4, Name = "Pharmacie" };
        var svcChirurgie = new ServiceHospital { Id = 5, Name = "Chirurgie" };

        modelBuilder.Entity<ServiceHospital>().HasData(
            svcAdministration,
            svcMedecin,
            svcSaa,
            svcPharmacie,
            svcChirurgie);

        var unitCentrale = new HospitalUnit { Id = 1, Name = "Unité Centrale", ServiceHospitalId = svcAdministration.Id };
        var unitConsultation = new HospitalUnit { Id = 2, Name = "Consultation", ServiceHospitalId = svcMedecin.Id };
        var unitHospitalisation = new HospitalUnit { Id = 3, Name = "Hospitalisation", ServiceHospitalId = svcMedecin.Id };
        var unitRegie = new HospitalUnit { Id = 4, Name = "Régie", ServiceHospitalId = svcSaa.Id };
        var unitStock = new HospitalUnit { Id = 5, Name = "Stock", ServiceHospitalId = svcPharmacie.Id };
        var unitBloc = new HospitalUnit { Id = 6, Name = "Bloc", ServiceHospitalId = svcChirurgie.Id };

        modelBuilder.Entity<HospitalUnit>().HasData(
            unitCentrale,
            unitConsultation,
            unitHospitalisation,
            unitRegie,
            unitStock,
            unitBloc);

        var testPasswordHash = PasswordHasher.HashForSeed("Test123*");

        var adminUser = new User
        {
            Id = 1,
            Username = "admin",
            FullName = "Administrator",
            RoleId = adminRole.Id,
            IsActive = true,
            PasswordHash = PasswordHasher.HashForSeed("Admin123*"),
            ServiceHospitalId = svcAdministration.Id,
            HospitalUnitId = unitCentrale.Id,
        };

        var medecin1 = new User
        {
            Id = 2,
            Username = "medecin1",
            FullName = "Dr Amine",
            RoleId = doctorRole.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcMedecin.Id,
            HospitalUnitId = unitConsultation.Id,
        };

        var infirmierChef1 = new User
        {
            Id = 3,
            Username = "infirmierchef1",
            FullName = "Sara Chef",
            RoleId = infirmierChefRole.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcMedecin.Id,
            HospitalUnitId = unitHospitalisation.Id,
        };

        var regie1 = new User
        {
            Id = 4,
            Username = "regie1",
            FullName = "Agent Régie",
            RoleId = agentRole.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcSaa.Id,
            HospitalUnitId = unitRegie.Id,
        };

        var pharma1 = new User
        {
            Id = 5,
            Username = "pharma1",
            FullName = "Pharmacien Yassine",
            RoleId = agentRole.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcPharmacie.Id,
            HospitalUnitId = unitStock.Id,
        };

        var infirmier1 = new User
        {
            Id = 6,
            Username = "infirmier1",
            FullName = "Omar Infirmier",
            RoleId = infirmierRole.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcChirurgie.Id,
            HospitalUnitId = unitBloc.Id,
        };

        modelBuilder.Entity<User>().HasData(
            adminUser,
            medecin1,
            infirmierChef1,
            regie1,
            pharma1,
            infirmier1);
    }
}

