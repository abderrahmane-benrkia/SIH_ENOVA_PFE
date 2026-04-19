using System.Linq;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Models;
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
    public DbSet<ServiceHospital> ServiceHospitals => Set<ServiceHospital>();
    public DbSet<HospitalUnit> HospitalUnits => Set<HospitalUnit>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<RoleModule> RoleModules => Set<RoleModule>();
    public DbSet<LoginHistory> LoginHistories => Set<LoginHistory>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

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
            entity.HasIndex(x => new { x.EtablissementId, x.Cin }).IsUnique();

            entity.HasOne(x => x.Etablissement)
                .WithMany(x => x.Patients)
                .HasForeignKey(x => x.EtablissementId)
                .OnDelete(DeleteBehavior.Restrict);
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

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        var adminLocal = new Role { Id = 1, Name = "AdminLocal" };
        var agent = new Role { Id = 2, Name = "Agent" };
        var medecin = new Role { Id = 3, Name = "Medecin" };
        var infirmierChef = new Role { Id = 4, Name = "InfirmierChef" };
        var infirmier = new Role { Id = 5, Name = "Infirmier" };
        var adminNational = new Role { Id = 6, Name = "AdminNational" };
        var pharmacien = new Role { Id = 7, Name = "Pharmacien" };

        modelBuilder.Entity<Role>().HasData(
            adminLocal,
            agent,
            medecin,
            infirmierChef,
            infirmier,
            adminNational,
            pharmacien);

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
        var svcSaa = new ServiceHospital { Id = 3, Name = "SAA" };
        var svcPharmacie = new ServiceHospital { Id = 4, Name = "Pharmacie" };
        var svcChirurgie = new ServiceHospital { Id = 5, Name = "Chirurgie" };
        var svcRegie = new ServiceHospital { Id = 6, Name = "Régie" };
        var svcUrgences = new ServiceHospital { Id = 7, Name = "Urgences" };
        var svcBlocOp = new ServiceHospital { Id = 8, Name = "Bloc Opératoire" };

        modelBuilder.Entity<ServiceHospital>().HasData(
            svcAdministration,
            svcMedecine,
            svcSaa,
            svcPharmacie,
            svcChirurgie,
            svcRegie,
            svcUrgences,
            svcBlocOp);

        var unitCentrale = new HospitalUnit { Id = 1, Name = "Unité Centrale", ServiceHospitalId = svcAdministration.Id };
        var unitConsultation = new HospitalUnit { Id = 2, Name = "Consultation", ServiceHospitalId = svcMedecine.Id };
        var unitHospitalisation = new HospitalUnit { Id = 3, Name = "Hospitalisation", ServiceHospitalId = svcMedecine.Id };
        var unitRegie = new HospitalUnit { Id = 4, Name = "Régie Centrale", ServiceHospitalId = svcRegie.Id };
        var unitStock = new HospitalUnit { Id = 5, Name = "Stock", ServiceHospitalId = svcPharmacie.Id };
        var unitBlocChir = new HospitalUnit { Id = 6, Name = "Bloc A", ServiceHospitalId = svcChirurgie.Id };
        var unitUrg = new HospitalUnit { Id = 7, Name = "Unité SAA", ServiceHospitalId = svcSaa.Id };
        var unitBlocOp = new HospitalUnit { Id = 8, Name = "Bloc principal", ServiceHospitalId = svcBlocOp.Id };

        modelBuilder.Entity<HospitalUnit>().HasData(
            unitCentrale,
            unitConsultation,
            unitHospitalisation,
            unitRegie,
            unitStock,
            unitBlocChir,
            unitUrg,
            unitBlocOp);

        var m1 = new Module { Id = 1, Name = "Planification Hospitalière", Route = "/mod/planification" };
        var m2 = new Module { Id = 2, Name = "Dossier Consultation", Route = "/mod/dossier-consultation" };
        var m3 = new Module { Id = 3, Name = "Tableaux BI", Route = "/mod/tableaux-bi" };
        var m4 = new Module { Id = 4, Name = "Pharmacie", Route = "/mod/pharmacie" };
        var m5 = new Module { Id = 5, Name = "Hospitalisation", Route = "/mod/hospitalisation" };
        var m6 = new Module { Id = 6, Name = "Urgence", Route = "/mod/urgence" };
        var m7 = new Module { Id = 7, Name = "Bloc Opératoire", Route = "/mod/bloc-operatoire" };
        var m8 = new Module { Id = 8, Name = "Régie", Route = "/mod/regie" };
        var m9 = new Module { Id = 9, Name = "Recouvrement", Route = "/mod/recouvrement" };
        var m10 = new Module { Id = 10, Name = "Gestion Facturation", Route = "/mod/facturation" };

        modelBuilder.Entity<Module>().HasData(m1, m2, m3, m4, m5, m6, m7, m8, m9, m10);

        var roleModules = new List<RoleModule>();
        int rmId = 1;
        void addRm(int roleId, IEnumerable<int> moduleIds)
        {
            foreach (var mid in moduleIds)
            {
                roleModules.Add(new RoleModule { Id = rmId++, RoleId = roleId, ModuleId = mid });
            }
        }

        var allMods = Enumerable.Range(1, 10);
        addRm(adminNational.Id, allMods);
        addRm(adminLocal.Id, allMods);
        addRm(medecin.Id, new[] { 1, 2, 3, 5, 6, 7 });
        addRm(infirmierChef.Id, new[] { 1, 4, 5 });
        addRm(infirmier.Id, new[] { 5, 6 });
        addRm(pharmacien.Id, new[] { 4, 9, 10 });
        addRm(agent.Id, new[] { 1, 3, 8, 9, 10 });

        modelBuilder.Entity<RoleModule>().HasData(roleModules.ToArray());

        var testPasswordHash = PasswordHasher.HashForSeed("Test123*");
        var adminPasswordHash = PasswordHasher.HashForSeed("Admin123*");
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
            PasswordHash = PasswordHasher.HashForSeed("Admin123*"),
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
            FirstName = "Agent",
            LastName = "Régie",
            FullName = "Agent Régie",
            RoleId = agent.Id,
            IsActive = true,
            PasswordHash = testPasswordHash,
            ServiceHospitalId = svcRegie.Id,
            HospitalUnitId = unitRegie.Id,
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
            adminRabat);
    }
}
