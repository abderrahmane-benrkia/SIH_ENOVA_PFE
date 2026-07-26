using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admin;
using SIH_ENOVA_PFE.Services.Auth;
using SIH_ENOVA_PFE.Services.ParkAuto;

namespace SIH_ENOVA_PFE.Services.Seed;

/// <summary>Jeu de données national marocain (établissements, personnel, patients, clinique, parc) — idempotent.</summary>
public static class NationalDemoDataBootstrap
{
    private static readonly DateTime SeedCreatedAt = new(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc);

    public static async Task<NationalDemoSeedResult> EnsureAsync(
        ApplicationDbContext db,
        ILogger logger,
        CancellationToken ct = default)
    {
        var result = new NationalDemoSeedResult();

        if (!await db.Database.CanConnectAsync(ct))
        {
            logger.LogWarning("[NATIONAL_DEMO] database_unreachable");
            return result;
        }

        if (!await db.Roles.AnyAsync(ct))
        {
            logger.LogWarning("[NATIONAL_DEMO] skipped — roles missing");
            return result;
        }

        var modules = await db.Modules.AsNoTracking().ToListAsync(ct);
        var officialModules = OfficialModuleCatalog.FilterAndOrder(modules).ToList();

        await EnsureExtendedServicesAndUnitsAsync(db, result, ct);

        var etabByCode = await EnsureEstablishmentsAsync(db, result, ct);
        if (etabByCode.Count == 0)
        {
            return result;
        }

        var serviceMap = await db.ServiceHospitals.AsNoTracking()
            .ToDictionaryAsync(s => s.Name.Trim(), s => s.Id, StringComparer.OrdinalIgnoreCase, ct);
        var units = await db.HospitalUnits.AsNoTracking().ToListAsync(ct);

        foreach (var seed in NationalDemoSeedCatalog.Establishments)
        {
            if (!etabByCode.TryGetValue(seed.Code, out var etabId))
            {
                continue;
            }

            await EnsureStaffForEstablishmentAsync(
                db, result, seed, etabId, serviceMap, units, officialModules, ct);
            await EnsurePrestationsAsync(db, result, seed.Code, etabId, serviceMap, ct);
            await EnsurePatientsAndClinicalAsync(
                db, result, seed, etabId, serviceMap, units, ct);
            await EnsureParkAutoForEstablishmentAsync(db, result, seed, etabId, ct);
        }

        logger.LogInformation(
            "[NATIONAL_DEMO] complete etabs={Etabs} users={Users} patients={Patients} prestations={Prest} admissions={Adm} vehicles={Veh} total={Total}",
            result.EstablishmentsEnsured,
            result.UsersCreated,
            result.PatientsCreated,
            result.PrestationsCreated,
            result.AdmissionsCreated,
            result.VehiclesCreated,
            result.TotalRecords);

        return result;
    }

    private static async Task<Dictionary<string, int>> EnsureEstablishmentsAsync(
        ApplicationDbContext db,
        NationalDemoSeedResult result,
        CancellationToken ct)
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var existing = await db.Etablissements.AsNoTracking().ToListAsync(ct);

        foreach (var seed in NationalDemoSeedCatalog.Establishments)
        {
            var row = existing.FirstOrDefault(e =>
                string.Equals(e.Code, seed.Code, StringComparison.OrdinalIgnoreCase));

            if (row is not null)
            {
                map[seed.Code] = row.Id;
                continue;
            }

            var phone = $"+212-5-{seed.PhoneArea}-10-20-30";
            db.Etablissements.Add(new Etablissement
            {
                Name = seed.Name,
                Code = seed.Code,
                City = seed.City,
                Type = seed.Type,
                Address = seed.Address,
                Phone = phone,
                IsActive = true,
                IsDeleted = false,
            });
            result.EstablishmentsEnsured++;
        }

        if (result.EstablishmentsEnsured > 0)
        {
            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear();
            existing = await db.Etablissements.AsNoTracking().ToListAsync(ct);
        }

        foreach (var seed in NationalDemoSeedCatalog.Establishments)
        {
            var row = existing.First(e => string.Equals(e.Code, seed.Code, StringComparison.OrdinalIgnoreCase));
            map[seed.Code] = row.Id;
        }

        return map;
    }

    private static async Task EnsureExtendedServicesAndUnitsAsync(
        ApplicationDbContext db,
        NationalDemoSeedResult result,
        CancellationToken ct)
    {
        var names = await db.ServiceHospitals.Select(s => s.Name).ToListAsync(ct);
        var known = new HashSet<string>(names, StringComparer.OrdinalIgnoreCase);

        foreach (var svcName in NationalDemoSeedCatalog.ExtendedServiceNames)
        {
            if (known.Contains(svcName))
            {
                continue;
            }

            db.ServiceHospitals.Add(new ServiceHospital { Name = svcName });
            result.ServicesAdded++;
            known.Add(svcName);
        }

        if (result.ServicesAdded > 0)
        {
            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear();
        }

        var services = await db.ServiceHospitals.ToDictionaryAsync(
            s => s.Name.Trim(), s => s.Id, StringComparer.OrdinalIgnoreCase, ct);
        var existingUnits = await db.HospitalUnits
            .Select(u => new { u.Name, ServiceId = u.ServiceHospitalId })
            .ToListAsync(ct);
        var unitKeys = existingUnits
            .Select(u => UnitKey(u.ServiceId, u.Name))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var (serviceName, unitName) in NationalDemoSeedCatalog.ExtendedUnits)
        {
            if (!services.TryGetValue(serviceName, out var serviceId))
            {
                continue;
            }

            var key = UnitKey(serviceId, unitName);
            if (unitKeys.Contains(key))
            {
                continue;
            }

            db.HospitalUnits.Add(new HospitalUnit
            {
                Name = unitName,
                ServiceHospitalId = serviceId,
            });
            result.UnitsAdded++;
            unitKeys.Add(key);
        }

        if (result.UnitsAdded > 0)
        {
            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear();
        }
    }

    private static async Task EnsureStaffForEstablishmentAsync(
        ApplicationDbContext db,
        NationalDemoSeedResult result,
        NationalDemoSeedCatalog.EtablissementSeed seed,
        int etabId,
        IReadOnlyDictionary<string, int> serviceMap,
        IReadOnlyList<HospitalUnit> units,
        IReadOnlyList<Module> officialModules,
        CancellationToken ct)
    {
        var codeKey = seed.Code.ToLowerInvariant();
        foreach (var tpl in NationalDemoSeedCatalog.StaffForEtab(seed.Code))
        {
            if (tpl.UsernameSuffix == "admin")
            {
                var legacy = ResolveLegacyAdminUsername(seed.Code);
                if (legacy is not null && await db.Users.AnyAsync(u => u.Username == legacy, ct))
                {
                    continue;
                }
            }

            var username = NationalDemoSeedCatalog.UsernameFor(seed.Code, tpl.UsernameSuffix);
            if (await db.Users.AnyAsync(u => u.Username == username, ct))
            {
                continue;
            }

            if (!TryResolveServiceUnit(tpl.ServiceName, tpl.UnitName, serviceMap, units, out var serviceId, out var unitId))
            {
                serviceId = serviceMap.GetValueOrDefault("Administration");
                unitId = units.FirstOrDefault(u => u.Name == "Unité Centrale")?.Id ?? 1;
            }

            var user = new User
            {
                Username = username,
                FirstName = tpl.FirstName,
                LastName = tpl.LastName,
                FullName = $"{tpl.FirstName} {tpl.LastName}".Trim(),
                PasswordHash = ResolvePasswordHash(tpl.PasswordHashKey),
                RoleId = tpl.RoleId,
                ServiceHospitalId = serviceId,
                HospitalUnitId = unitId,
                EtablissementId = etabId,
                IsActive = true,
                CreatedAt = SeedCreatedAt,
                Phone = $"+212-6-{seed.PhoneArea}-{(10 + tpl.RoleId):D2}-{(20 + tpl.RoleId):D2}-{(30 + tpl.RoleId):D2}",
                Email = $"{username}@demo.esante.ma",
            };

            db.Users.Add(user);
            await db.SaveChangesAsync(ct);
            result.UsersCreated++;

            if (tpl.RoleId == 3 && tpl.Specialty is not null)
            {
                if (!await db.Doctors.AnyAsync(d => d.UserId == user.Id, ct))
                {
                    db.Doctors.Add(new Doctor
                    {
                        UserId = user.Id,
                        Specialty = tpl.Specialty,
                        ServiceHospitalId = serviceId,
                    });
                    result.DoctorsCreated++;
                    await db.SaveChangesAsync(ct);
                }
            }

            var svcName = await db.ServiceHospitals.AsNoTracking()
                .Where(s => s.Id == serviceId)
                .Select(s => s.Name)
                .FirstOrDefaultAsync(ct);

            var allowed = HospitalServiceModulePolicy.GetAllowedModuleIds(svcName, officialModules);
            if (tpl.RoleId == 1)
            {
                allowed = officialModules.Select(m => m.Id).ToHashSet();
            }

            var assignedBy = await db.Users.AsNoTracking()
                .Where(u => u.Username == "admin" || u.Username == "superadmin")
                .Select(u => u.Id)
                .FirstOrDefaultAsync(ct);

            if (assignedBy == 0)
            {
                assignedBy = 1;
            }

            var now = DateTime.UtcNow;
            foreach (var mid in allowed)
            {
                db.UserModules.Add(new UserModule
                {
                    UserId = user.Id,
                    ModuleId = mid,
                    IsActive = true,
                    AssignedAt = now,
                    AssignedByUserId = assignedBy,
                });
                result.UserModulesAssigned++;
            }

            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear();
        }
    }

    private static string? ResolveLegacyAdminUsername(string code) => code switch
    {
        "HP_OUJDA" => "admin_oujda",
        "CHU_TNG" => "admin_tanger",
        "H_RABAT" => "admin_rabat",
        "CHU_FES" => "admin_fes",
        _ => null,
    };

    private static async Task EnsurePrestationsAsync(
        ApplicationDbContext db,
        NationalDemoSeedResult result,
        string etabCode,
        int etabId,
        IReadOnlyDictionary<string, int> serviceMap,
        CancellationToken ct)
    {
        var added = 0;
        foreach (var tpl in NationalDemoSeedCatalog.PrestationTemplates)
        {
            var code = $"{tpl.Code}-{etabCode}";
            if (await db.PrestationCatalogs.AnyAsync(
                    p => p.EtablissementId == etabId && p.Code == code, ct))
            {
                continue;
            }

            if (!serviceMap.TryGetValue(tpl.ServiceName, out var serviceId))
            {
                serviceId = serviceMap.GetValueOrDefault("Médecine", 2);
            }

            db.PrestationCatalogs.Add(new PrestationCatalog
            {
                EtablissementId = etabId,
                ServiceHospitalId = serviceId,
                Code = code,
                Label = tpl.Label,
                UnitPrice = tpl.Price,
                IsActive = true,
            });
            added++;
            result.PrestationsCreated++;
        }

        if (added > 0)
        {
            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear();
        }
    }

    private static async Task EnsurePatientsAndClinicalAsync(
        ApplicationDbContext db,
        NationalDemoSeedResult result,
        NationalDemoSeedCatalog.EtablissementSeed seed,
        int etabId,
        IReadOnlyDictionary<string, int> serviceMap,
        IReadOnlyList<HospitalUnit> units,
        CancellationToken ct)
    {
        if (await db.PatientAdmissions.AnyAsync(
                a => a.EtablissementId == etabId && a.Commentaire != null
                     && a.Commentaire.Contains(NationalDemoSeedCatalog.DemoAdmissionMarker),
                ct))
        {
            return;
        }

        var medServiceId = serviceMap.GetValueOrDefault("Médecine", 2);
        var urgServiceId = serviceMap.GetValueOrDefault("Urgences", 7);
        var consultUnit = units.FirstOrDefault(u =>
            u.ServiceHospitalId == medServiceId && u.Name.Contains("Consultation", StringComparison.OrdinalIgnoreCase));
        var hospUnit = units.FirstOrDefault(u =>
            u.ServiceHospitalId == medServiceId && u.Name.Contains("Hospitalisation", StringComparison.OrdinalIgnoreCase))
            ?? consultUnit;
        var urgUnit = units.FirstOrDefault(u => u.ServiceHospitalId == urgServiceId)
            ?? consultUnit;

        if (consultUnit is null || urgUnit is null)
        {
            return;
        }

        var doctorId = await db.Doctors.AsNoTracking()
            .Join(db.Users.AsNoTracking(), d => d.UserId, u => u.Id, (d, u) => new { d.Id, u.EtablissementId })
            .Where(x => x.EtablissementId == etabId)
            .Select(x => x.Id)
            .FirstOrDefaultAsync(ct);

        var agentUserId = await db.Users.AsNoTracking()
            .Where(u => u.EtablissementId == etabId && u.RoleId == 2)
            .Select(u => u.Id)
            .FirstOrDefaultAsync(ct);

        var prestations = await db.PrestationCatalogs.AsNoTracking()
            .Where(p => p.EtablissementId == etabId)
            .ToListAsync(ct);

        var patients = new List<Patient>();
        const int patientCount = 12;

        for (var i = 1; i <= patientCount; i++)
        {
            var cin = $"DEMO-{seed.Code}-{i:D2}";
            if (await db.Patients.AnyAsync(p => p.EtablissementId == etabId && p.Cin == cin, ct))
            {
                continue;
            }

            var female = i % 2 == 0;
            var firstName = female
                ? NationalDemoSeedCatalog.FemaleFirstNames[i % NationalDemoSeedCatalog.FemaleFirstNames.Length]
                : NationalDemoSeedCatalog.MaleFirstNames[i % NationalDemoSeedCatalog.MaleFirstNames.Length];
            var lastName = NationalDemoSeedCatalog.LastNames[(i + etabId) % NationalDemoSeedCatalog.LastNames.Length];
            var birthYear = 1955 + (i * 3) % 45;

            var patient = new Patient
            {
                Ipp = $"IPP-{seed.Code}-{i:D4}",
                FirstName = firstName,
                LastName = lastName,
                Cin = cin,
                BirthDate = new DateOnly(birthYear, (i % 12) + 1, (i % 27) + 1),
                Gender = female ? "F" : "M",
                Nationality = "Marocaine",
                Phone = $"+212-6-{seed.PhoneArea}-{(40 + i):D2}-{(50 + i):D2}-{(60 + i):D2}",
                Address = $"{seed.Address}",
                City = seed.City,
                Region = seed.City,
                Insurance = NationalDemoSeedCatalog.Insurers[i % NationalDemoSeedCatalog.Insurers.Length],
                Organisme = NationalDemoSeedCatalog.Insurers[i % NationalDemoSeedCatalog.Insurers.Length],
                BloodGroup = NationalDemoSeedCatalog.BloodGroups[i % NationalDemoSeedCatalog.BloodGroups.Length],
                Notes = $"{NationalDemoSeedCatalog.DemoPatientMarker}|Contact urgence: {lastName} {(female ? "Mohamed" : "Fatima")} +212-6-61-00-00-{i:D2}",
                EtablissementId = etabId,
                CreatedAt = SeedCreatedAt.AddDays(-i),
            };
            db.Patients.Add(patient);
            patients.Add(patient);
            result.PatientsCreated++;
        }

        if (result.PatientsCreated > 0)
        {
            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear();
            patients = await db.Patients
                .Where(p => p.EtablissementId == etabId && p.Cin != null && p.Cin.StartsWith("DEMO-"))
                .OrderBy(p => p.Cin)
                .ToListAsync(ct);
        }
        else
        {
            patients = await db.Patients
                .Where(p => p.EtablissementId == etabId && p.Cin != null && p.Cin.StartsWith("DEMO-"))
                .OrderBy(p => p.Cin)
                .ToListAsync(ct);
            if (patients.Count == 0)
            {
                return;
            }
        }

        var admissionIndex = 0;
        foreach (var patient in patients)
        {
            admissionIndex++;
            var isUrgence = admissionIndex % 4 == 0;
            var serviceId = isUrgence ? urgServiceId : medServiceId;
            var unitId = isUrgence ? urgUnit.Id : (hospUnit?.Id ?? consultUnit.Id);
            var admissionNumber = $"ADM-{seed.Code}-{2026:D4}-{admissionIndex:D3}";

            if (await db.PatientAdmissions.AnyAsync(
                    a => a.EtablissementId == etabId && a.AdmissionNumber == admissionNumber, ct))
            {
                continue;
            }

            var consultPrest = prestations.FirstOrDefault(p => p.Code.Contains("CONS-GEN", StringComparison.Ordinal));
            var urgPrest = prestations.FirstOrDefault(p => p.Code.Contains("URG-ACC", StringComparison.Ordinal));
            var linePrest = isUrgence ? urgPrest : consultPrest;
            var unitPrice = linePrest?.UnitPrice ?? 200m;
            var total = unitPrice;

            var admission = new PatientAdmission
            {
                PatientId = patient.Id,
                EtablissementId = etabId,
                AdmissionNumber = admissionNumber,
                ServiceHospitalId = serviceId,
                HospitalUnitId = unitId,
                MotifAdmission = isUrgence ? "Douleur thoracique aiguë" : "Suivi et bilan de santé",
                TypeAdmission = isUrgence ? "Urgence" : "Consultation externe",
                RealAdmissionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-admissionIndex)),
                TreatingDoctorId = doctorId > 0 ? doctorId : null,
                DebtorType = patient.Insurance == "Payant direct" ? "PayantDirect" : "Mutuelles",
                Organisme = patient.Organisme,
                MontantPecDemande = total * 0.8m,
                MontantPecAccorde = total * 0.7m,
                TotalGlobal = total,
                TotalPatient = total * 0.3m,
                TotalOrganisme = total * 0.7m,
                PaymentStatus = admissionIndex % 3 == 0 ? "Facturé" : "Non facturé",
                AdmissionStatus = admissionIndex % 5 == 0 ? "Clôturée" : "Ouverte",
                ConsultationStatus = doctorId > 0 ? "Terminée" : "En attente",
                Commentaire = NationalDemoSeedCatalog.DemoAdmissionMarker,
                CreatedAt = SeedCreatedAt.AddDays(-admissionIndex),
                CreatedByUserId = agentUserId > 0 ? agentUserId : null,
            };
            db.PatientAdmissions.Add(admission);
            await db.SaveChangesAsync(ct);
            result.AdmissionsCreated++;

            if (linePrest is not null)
            {
                db.AdmissionPrestations.Add(new AdmissionPrestation
                {
                    PatientAdmissionId = admission.Id,
                    PrestationCatalogId = linePrest.Id,
                    Quantity = 1,
                    UnitPrice = linePrest.UnitPrice,
                });
            }

            if (doctorId > 0 && admissionIndex % 2 == 1)
            {
                var consultation = new Consultation
                {
                    PatientAdmissionId = admission.Id,
                    DoctorId = doctorId,
                    ConsultedAtUtc = SeedCreatedAt.AddDays(-admissionIndex).AddHours(10),
                    Motif = admission.MotifAdmission,
                    Symptoms = isUrgence ? "Dyspnée, palpitations" : "Asthénie modérée",
                    Diagnostic = isUrgence
                        ? "Suspicion syndrome coronarien — bilan en cours"
                        : "État général stable — surveillance",
                    DiagnosticSeverity = isUrgence ? "Modéré" : "Faible",
                    DecisionCode = admissionIndex % 5 == 0 ? "Hospitalisation" : "Suivi",
                    Observation = "Examen clinique complet. Constantes stabilisées.",
                };
                db.Consultations.Add(consultation);
                await db.SaveChangesAsync(ct);
                result.ConsultationsCreated++;

                var prescription = new Prescription { ConsultationId = consultation.Id };
                db.Prescriptions.Add(prescription);
                await db.SaveChangesAsync(ct);
                result.PrescriptionsCreated++;

                db.PrescriptionItems.AddRange(
                    new PrescriptionItem
                    {
                        PrescriptionId = prescription.Id,
                        MedicineName = "Paracétamol 1g",
                        Dosage = "1 comprimé",
                        Frequency = "3 fois / jour",
                        Duration = "5 jours",
                    },
                    new PrescriptionItem
                    {
                        PrescriptionId = prescription.Id,
                        MedicineName = "Amoxicilline 1g",
                        Dosage = "1 gélule",
                        Frequency = "2 fois / jour",
                        Duration = "7 jours",
                    });
                await db.SaveChangesAsync(ct);

                if (admissionIndex % 5 == 0)
                {
                    db.HospitalStays.Add(new HospitalStay
                    {
                        EtablissementId = etabId,
                        PatientId = patient.Id,
                        PatientAdmissionId = admission.Id,
                        ServiceHospitalId = medServiceId,
                        HospitalUnitId = hospUnit?.Id ?? consultUnit.Id,
                        RoomCode = $"A-{admissionIndex:D2}",
                        BedCode = $"LIT-{admissionIndex}",
                        HospitalizationType = "Médical",
                        Motif = "Surveillance post-urgence",
                        EntryDateUtc = SeedCreatedAt.AddDays(-admissionIndex),
                        Status = admissionIndex % 10 == 0 ? "Discharged" : "Active",
                        TreatingDoctorId = doctorId,
                        CreatedByUserId = agentUserId > 0 ? agentUserId : 1,
                        CreatedAtUtc = SeedCreatedAt.AddDays(-admissionIndex),
                    });
                    result.HospitalStaysCreated++;
                }
            }

            if (admissionIndex % 3 == 0 && agentUserId > 0)
            {
                var factureNumber = $"FAC-{seed.Code}-{admissionIndex:D4}";
                if (!await db.Factures.AnyAsync(f => f.EtablissementId == etabId && f.FactureNumber == factureNumber, ct))
                {
                    var facture = new Facture
                    {
                        FactureNumber = factureNumber,
                        PatientAdmissionId = admission.Id,
                        PatientId = patient.Id,
                        EtablissementId = etabId,
                        DateCreation = SeedCreatedAt.AddDays(-admissionIndex + 1),
                        TotalGlobal = total,
                        TotalPatient = admission.TotalPatient,
                        TotalOrganisme = admission.TotalOrganisme,
                        Status = FactureStatuses.Generee,
                        GeneratedByUserId = agentUserId,
                        IsPrinted = admissionIndex % 6 == 0,
                    };
                    db.Factures.Add(facture);
                    await db.SaveChangesAsync(ct);
                    result.FacturesCreated++;

                    if (linePrest is not null)
                    {
                        db.FactureLines.Add(new FactureLine
                        {
                            FactureId = facture.Id,
                            LineOrder = 1,
                            Code = linePrest.Code,
                            Label = linePrest.Label,
                            Quantity = 1,
                            UnitPrice = linePrest.UnitPrice,
                            LineTotal = linePrest.UnitPrice,
                        });
                    }
                }
            }

            if (admissionIndex % 4 == 0)
            {
                db.AdmissionPharmacyLines.Add(new AdmissionPharmacyLine
                {
                    PatientAdmissionId = admission.Id,
                    Code = "PHAR-PARA",
                    Label = "Paracétamol 500 mg",
                    Family = "Antalgique",
                    Quantity = 2,
                    UnitPrice = 35m,
                    Total = 70m,
                    PecPercent = 70m,
                    PartPatient = 21m,
                    PartOrganisme = 49m,
                    DispenseDate = SeedCreatedAt.AddDays(-admissionIndex),
                    IsInvoiced = admissionIndex % 3 == 0,
                });
                result.PharmacyLinesCreated++;
            }

            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear();
        }
    }

    private static async Task EnsureParkAutoForEstablishmentAsync(
        ApplicationDbContext db,
        NationalDemoSeedResult result,
        NationalDemoSeedCatalog.EtablissementSeed seed,
        int etabId,
        CancellationToken ct)
    {
        if (!await db.Modules.AnyAsync(m => m.Id == ParkAutoDataBootstrap.ParkAutoModuleId, ct))
        {
            return;
        }

        var ambMatricule = $"NAT-{seed.Code}-AMB1";
        if (await db.Vehicles.AnyAsync(v => v.Matricule == ambMatricule, ct))
        {
            return;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var vehicle = new Vehicle
        {
            EtablissementId = etabId,
            Matricule = ambMatricule,
            Type = VehicleTypes.Ambulance,
            Brand = "Mercedes",
            Model = "Sprinter",
            Year = 2021 + (etabId % 4),
            Kilometrage = 20000 + etabId * 500,
            Status = VehicleStatuses.Disponible,
            FuelType = VehicleFuelTypes.Diesel,
            LastMaintenanceDate = today.AddMonths(-3),
            InsuranceExpiration = today.AddMonths(8),
            TechnicalVisitExpiration = today.AddMonths(4),
            Notes = $"Ambulance SMUR — {seed.City}",
            CreatedAt = SeedCreatedAt,
        };
        db.Vehicles.Add(vehicle);

        var adminVehicle = new Vehicle
        {
            EtablissementId = etabId,
            Matricule = $"NAT-{seed.Code}-ADM1",
            Type = VehicleTypes.Administratif,
            Brand = "Dacia",
            Model = "Duster",
            Year = 2022,
            Kilometrage = 15000 + etabId * 300,
            Status = VehicleStatuses.Disponible,
            FuelType = VehicleFuelTypes.Essence,
            LastMaintenanceDate = today.AddMonths(-2),
            InsuranceExpiration = today.AddMonths(10),
            TechnicalVisitExpiration = today.AddMonths(5),
            CreatedAt = SeedCreatedAt,
        };
        db.Vehicles.Add(adminVehicle);
        await db.SaveChangesAsync(ct);
        result.VehiclesCreated += 2;

        db.VehicleMissions.Add(new VehicleMission
        {
            VehicleId = vehicle.Id,
            DriverName = $"CHAUFFEUR {seed.City.ToUpperInvariant()}",
            PatientName = "Patient démo transfert",
            Destination = $"Laboratoire {seed.City}",
            DepartureDate = DateTime.UtcNow.AddDays(-2),
            ReturnDate = DateTime.UtcNow.AddDays(-2).AddHours(1),
            DepartureKm = vehicle.Kilometrage,
            ReturnKm = vehicle.Kilometrage + 45,
            Priority = VehicleMissionPriorities.Normale,
            Status = VehicleMissionStatuses.Terminee,
        });
        result.VehicleMissionsCreated++;

        db.VehicleMaintenances.Add(new VehicleMaintenance
        {
            VehicleId = vehicle.Id,
            MaintenanceType = "Révision",
            Description = "Vidange et filtres",
            Cost = 2800m,
            MaintenanceDate = today.AddMonths(-3),
            NextMaintenanceDate = today.AddMonths(3),
            ProviderName = $"Garage {seed.City}",
            Status = VehicleMaintenanceStatuses.Terminee,
        });
        result.VehicleMaintenancesCreated++;

        db.FuelLogs.Add(new FuelLog
        {
            VehicleId = vehicle.Id,
            Quantity = 55m,
            Price = 880m,
            Station = $"Afriquia {seed.City}",
            DriverName = $"CHAUFFEUR {seed.City.ToUpperInvariant()}",
            Date = DateTime.UtcNow.AddDays(-5),
            Kilometrage = vehicle.Kilometrage - 200,
        });
        result.FuelLogsCreated++;

        await db.SaveChangesAsync(ct);
        db.ChangeTracker.Clear();
    }

    private static bool TryResolveServiceUnit(
        string serviceName,
        string unitName,
        IReadOnlyDictionary<string, int> serviceMap,
        IReadOnlyList<HospitalUnit> units,
        out int serviceId,
        out int unitId)
    {
        serviceId = 0;
        unitId = 0;

        if (!serviceMap.TryGetValue(serviceName, out var resolvedServiceId))
        {
            if (HospitalOrgLabels.IsSaaService(serviceName)
                && serviceMap.TryGetValue(HospitalOrgLabels.SaaServiceDisplayName, out resolvedServiceId))
            {
                // ok
            }
            else
            {
                return false;
            }
        }

        serviceId = resolvedServiceId;

        var unit = units.FirstOrDefault(u =>
            u.ServiceHospitalId == resolvedServiceId
            && string.Equals(u.Name, unitName, StringComparison.OrdinalIgnoreCase));

        if (unit is null)
        {
            unit = units.FirstOrDefault(u => u.ServiceHospitalId == resolvedServiceId);
        }

        if (unit is null)
        {
            return false;
        }

        unitId = unit.Id;
        return true;
    }

    private static string ResolvePasswordHash(string key) => key switch
    {
        "admin" => AuthSeedDefaults.AdminPasswordHash,
        "med" => AuthSeedDefaults.MedPasswordHash,
        "inf" => AuthSeedDefaults.InfPasswordHash,
        _ => AuthSeedDefaults.RegiePasswordHash,
    };

    private static string UnitKey(int serviceId, string unitName) => $"{serviceId}|{unitName}";
}
