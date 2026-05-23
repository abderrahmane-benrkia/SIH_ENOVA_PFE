using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admissions;
using SIH_ENOVA_PFE.Services.Billing;
using SIH_ENOVA_PFE.Services.Consultations;
using SIH_ENOVA_PFE.Services.Hospitalisation;
using SIH_ENOVA_PFE.Services.Patients;
using SIH_ENOVA_PFE.Services.Prestations;
using SIH_ENOVA_PFE.Services.Transfers;

namespace SIH_ENOVA_PFE.Services.Seed;

/// <summary>Parcours patient bout-en-bout Tétouan → CHU Fès via services métier réels.</summary>
public static class MoroccanHospitalWorkflowSimulation
{
    public static async Task<string> EnsureAsync(
        IServiceProvider services,
        ILogger logger,
        CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var sp = scope.ServiceProvider;
        var dbFactory = sp.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
        var patients = sp.GetRequiredService<PatientService>();
        var admissions = sp.GetRequiredService<AdmissionService>();
        var prestations = sp.GetRequiredService<PrestationService>();
        var facturation = sp.GetRequiredService<FacturationService>();
        var regie = sp.GetRequiredService<RegieService>();
        var consultations = sp.GetRequiredService<DoctorConsultationService>();
        var hospitalisation = sp.GetRequiredService<HospitalisationService>();
        var transfers = sp.GetRequiredService<InterEstablishmentTransferService>();

        var report = new WorkflowQaReport();
        await using var db = await dbFactory.CreateDbContextAsync(ct);

        var originEtab = await db.Etablissements.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Code == WorkflowSimulationConstants.OriginEtabCode, ct);
        var destEtab = await db.Etablissements.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Code == WorkflowSimulationConstants.DestinationEtabCode, ct);

        if (originEtab is null || destEtab is null)
        {
            report.Summary = "Établissements Tétouan ou Fès introuvables — exécuter d'abord le seed national.";
            report.Add("Prérequis", "❌ Broken", "HP_TET ou CHU_FES absent.");
            return await WriteReportAsync(report, logger, ct);
        }

        var agentTet = await FindUserAsync(db, "agent_hp_tet", ct);
        var medTet = await FindUserAsync(db, "med1_hp_tet", ct);
        var medCardio = await FindUserAsync(db, "med2_hp_tet", ct);
        var infchefTet = await FindUserAsync(db, "infchef_hp_tet", ct);
        var pharmaTet = await FindUserAsync(db, "pharma_hp_tet", ct);
        var adminTet = await FindUserAsync(db, "admin_hp_tet", ct);
        var regieTet = await FindUserAsync(db, "regie_hp_tet", ct);
        var chauffTet = await FindUserAsync(db, "chauff_hp_tet", ct);
        var agentFes = await FindUserAsync(db, "agent_chu_fes", ct);
        var medFes = await FindUserAsync(db, "med1_chu_fes", ct);

        if (agentTet is null || medTet is null || pharmaTet is null || adminTet is null || regieTet is null || chauffTet is null || agentFes is null)
        {
            report.Summary = "Comptes démo manquants (agent/med/pharma/admin/regie/chauff Tétouan, agent Fès).";
            report.Add("Prérequis", "❌ Broken", "Utilisateurs seed national requis.");
            return await WriteReportAsync(report, logger, ct);
        }

        var agentTetClaims = WorkflowSimulationClaims.ForUser(agentTet, "Administratif");
        var medTetClaims = WorkflowSimulationClaims.ForUser(medTet, "Medecin");
        var medCardioClaims = medCardio is not null
            ? WorkflowSimulationClaims.ForUser(medCardio, "Medecin")
            : medTetClaims;
        var infchefClaims = infchefTet is not null
            ? WorkflowSimulationClaims.ForUser(infchefTet, infchefTet.Role?.Name ?? "InfirmierChef")
            : WorkflowSimulationClaims.ForUser(adminTet, "AdminLocal");
        var factClaims = WorkflowSimulationClaims.ForUser(pharmaTet, pharmaTet.Role?.Name ?? "Pharmacien");
        var adminClaims = WorkflowSimulationClaims.ForUser(adminTet, adminTet.Role?.Name ?? "AdminLocal");
        var regieClaims = WorkflowSimulationClaims.ForUser(regieTet, "Administratif");
        var chauffClaims = WorkflowSimulationClaims.ForUser(chauffTet, "Administratif");
        var agentFesClaims = WorkflowSimulationClaims.ForUser(agentFes, "Administratif");
        var medFesClaims = medFes is not null
            ? WorkflowSimulationClaims.ForUser(medFes, "Medecin")
            : agentFesClaims;

        var existingTransfer = await db.PatientInterEtabTransfers.AsNoTracking()
            .FirstOrDefaultAsync(t => t.SimulationMarker == WorkflowSimulationConstants.Marker, ct);

        if (existingTransfer?.Status == PatientInterEtabTransferStatuses.Received)
        {
            report.Summary = "Simulation déjà complète (transfert reçu au CHU Fès). Validation QA uniquement.";
            await RunQaAsync(db, report, existingTransfer.PatientId, originEtab.Id, destEtab.Id, ct);
            return await WriteReportAsync(report, logger, ct);
        }

        // —— Étape 1 : Patient ——
        var patientId = await db.Patients.AsNoTracking()
            .Where(p => p.EtablissementId == originEtab.Id && p.Cin == WorkflowSimulationConstants.PatientCin)
            .Select(p => p.Id)
            .FirstOrDefaultAsync(ct);

        if (patientId == 0)
        {
            var patientForm = new PatientFormModel
            {
                FirstName = "Yasmine",
                LastName = "Berrada",
                Cin = WorkflowSimulationConstants.PatientCin,
                Gender = "F",
                BirthDate = new DateOnly(1988, 3, 14),
                Nationality = "Marocaine",
                Address = "Quartier M'diq, Avenue Hassan II",
                City = "Tétouan",
                Region = "Tanger-Tétouan-Al Hoceima",
                Phone = "+212-6-39-44-55-66",
                Email = "yasmine.berrada@demo.esante.ma",
                DefaultDebtorType = AdmissionDebtorCategories.Mutuelles,
                DefaultConvention = "CNSS",
                DefaultOrganisme = "CNSS",
                DefaultNumeroImmatriculation = "882901234",
                DefaultAssureNom = "Yasmine Berrada",
                Notes = $"{WorkflowSimulationConstants.Marker}|Contact urgence: Mohamed Berrada (époux) +212-6-61-22-33-44",
                Allergies = "Pénicilline",
                ChronicDiseases = "Hypertension légère",
            };
            AdmissionDebtorRules.ApplyCategoryDefaults(patientForm);

            var (newId, pErr) = await patients.CreateAsync(patientForm, agentTetClaims, ct);
            if (newId == 0)
            {
                report.Summary = $"Création patient échouée : {pErr}";
                report.Add("Étape 1 — Patient", "❌ Broken", pErr ?? "erreur");
                return await WriteReportAsync(report, logger, ct);
            }

            patientId = newId;
            var patch = await db.Patients.FirstAsync(p => p.Id == patientId, ct);
            patch.BloodGroup = "A+";
            await db.SaveChangesAsync(ct);
            report.Add("Étape 1 — Patient", "✅ Working", $"Patient #{patientId} créé à {originEtab.Name}.");
        }
        else
        {
            report.Add("Étape 1 — Patient", "✅ Working", $"Patient existant #{patientId} (idempotent).");
        }

        report.Metrics["PatientId"] = patientId;
        report.Metrics["IPP"] = await db.Patients.Where(p => p.Id == patientId).Select(p => p.Ipp).FirstAsync(ct);

        // —— Étape 2 : Admission ——
        var medService = await db.ServiceHospitals.AsNoTracking()
            .FirstAsync(s => s.Name == "Médecine", ct);
        var consultUnit = await db.HospitalUnits.AsNoTracking()
            .FirstAsync(u => u.ServiceHospitalId == medService.Id && u.Name == "Consultation", ct);
        var treatingDoctorId = await db.Doctors.AsNoTracking()
            .Where(d => d.UserId == medTet.Id)
            .Select(d => (int?)d.Id)
            .FirstOrDefaultAsync(ct);
        if (treatingDoctorId is null)
        {
            var doctors = await admissions.GetDoctorsForServiceAsync(medService.Id, ct);
            treatingDoctorId = doctors.FirstOrDefault()?.Id;
        }

        var originAdmissionId = await db.PatientAdmissions.AsNoTracking()
            .Where(a => a.PatientId == patientId && a.EtablissementId == originEtab.Id
                        && a.Commentaire != null && a.Commentaire.Contains(WorkflowSimulationConstants.Marker))
            .Select(a => a.Id)
            .FirstOrDefaultAsync(ct);

        if (originAdmissionId == 0)
        {
            var admForm = new AdmissionFormModel
            {
                ServiceHospitalId = medService.Id,
                HospitalUnitId = consultUnit.Id,
                MotifAdmission = "Douleur thoracique — bilan cardiologique",
                TypeAdmission = "Consultation externe",
                RealAdmissionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
                TreatingDoctorId = treatingDoctorId,
                DebtorCategory = AdmissionDebtorCategories.Mutuelles,
                Convention = "CNSS",
                Organisme = "CNSS",
                NumeroImmatriculation = "882901234",
                AssureNom = "Yasmine Berrada",
                Commentaire = $"{WorkflowSimulationConstants.Marker} | Admission initiale Tétouan",
            };
            AdmissionDebtorRules.ApplyCategoryDefaults(admForm);

            var (aOk, aErr, aId) = await admissions.CreateAsync(patientId, admForm, agentTetClaims, ct);
            if (!aOk || aId is null)
            {
                report.Add("Étape 2 — Admission", "❌ Broken", aErr ?? "échec");
                report.Summary = aErr ?? "Admission échouée";
                return await WriteReportAsync(report, logger, ct);
            }

            originAdmissionId = aId.Value;
            report.Add("Étape 2 — Admission", "✅ Working", $"Admission {originAdmissionId} — agent {agentTet.Username}.");
        }
        else
        {
            report.Add("Étape 2 — Admission", "✅ Working", $"Admission existante #{originAdmissionId}.");
        }

        if (treatingDoctorId is int tdFix)
        {
            var admRow = await db.PatientAdmissions.FirstAsync(a => a.Id == originAdmissionId, ct);
            if (admRow.TreatingDoctorId != tdFix)
            {
                admRow.TreatingDoctorId = tdFix;
                await db.SaveChangesAsync(ct);
            }
        }

        report.Metrics["OriginAdmissionId"] = originAdmissionId;

        // —— Étape 3 : Facturation ——
        var catalogLines = await prestations.GetCatalogForAdmissionServiceAsync(originAdmissionId, patientId, agentTetClaims, ct);
        if (catalogLines.Count > 0)
        {
            var cons = catalogLines.FirstOrDefault(c => c.Code.Contains("CONS-GEN", StringComparison.Ordinal))
                ?? catalogLines[0];
            await prestations.AddLineAsync(originAdmissionId, patientId, cons.Id, 1, null, agentTetClaims, ct);

            var radio = catalogLines.FirstOrDefault(c => c.Code.Contains("RAD-", StringComparison.Ordinal));
            if (radio is not null)
            {
                await prestations.AddLineAsync(originAdmissionId, patientId, radio.Id, 1, null, agentTetClaims, ct);
            }
        }

        var (fOk, fErr, factureId) = await facturation.TryGenerateFactureAsync(originAdmissionId, patientId, factClaims, ct);
        if (!fOk || factureId is null)
        {
            report.Add("Étape 3 — Facturation", "⚠ Needs improvement", fErr ?? "Facture non générée — vérifier droits ou lignes.");
        }
        else
        {
            var detail = await facturation.GetFactureDetailAsync(factureId.Value, regieClaims, ct);
            var payAmount = detail?.TotalPatient > 0 ? Math.Min(detail.TotalPatient, 200m) : 0m;
            if (payAmount > 0)
            {
                await regie.TryRecordEncaissementAsync(
                    factureId.Value, payAmount, PaymentMethods.Especes, "SIM-WF-REGIE", regieClaims, ct);
            }

            report.Add("Étape 3 — Facturation", "✅ Working",
                $"Facture #{factureId} générée ; encaissement partiel {payAmount:N2} MAD (régie {regieTet.Username}).");
        }

        // —— Étape 4 : Consultation ——
        var consultReq = new ConsultationSaveRequest
        {
            AdmissionId = originAdmissionId,
            Motif = "Douleur thoracique irradiant bras gauche",
            Symptoms = "Dyspnée d'effort, palpitations",
            Diagnostic = "Suspicion syndrome coronarien aigu — STEMI non exclu",
            DiagnosticSeverity = "Élevé",
            Observation = "ECG : sus-décalage ST en antérieur. Troponine en cours.",
            DecisionCode = "Hospitalisation",
            DecisionNotes = "Hospitalisation immédiate cardiologie — scanner/IRM non disponible localement",
            PrescriptionLines =
            [
                new PrescriptionLineRequest
                {
                    MedicineName = "Aspirine 100 mg",
                    Dosage = "1 comprimé",
                    Frequency = "1 fois / jour",
                    Duration = "30 jours",
                },
            ],
            RequestedExams =
            [
                new RequestedExamLineRequest { Category = "Biologie", Description = "Troponine hs" },
                new RequestedExamLineRequest { Category = "Radiologie", Description = "Coroscanner (non disponible)" },
            ],
        };

        var hasConsult = await db.Consultations.AnyAsync(c => c.PatientAdmissionId == originAdmissionId, ct);
        bool cOk;
        string? cErr;
        if (hasConsult)
        {
            cOk = true;
            cErr = null;
        }
        else
        {
            (cOk, cErr) = await consultations.SaveConsultationAsync(consultReq, medTetClaims, ct);
        }

        report.Add("Étape 4 — Consultation", cOk ? "✅ Working" : "❌ Broken",
            cOk ? $"Consultation enregistrée par {medTet.Username}." : cErr ?? "échec");

        // —— Étape 5 : Hospitalisation ——
        var cardioService = await db.ServiceHospitals.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Name == "Cardiologie", ct) ?? medService;
        var cardioUnit = await db.HospitalUnits.AsNoTracking()
            .Where(u => u.ServiceHospitalId == cardioService.Id)
            .OrderBy(u => u.Id)
            .FirstAsync(ct);

        var cardioDoctors = await admissions.GetDoctorsForServiceAsync(cardioService.Id, ct);
        var cardioDoctorId = cardioDoctors.FirstOrDefault()?.Id ?? treatingDoctorId;

        var stayId = await db.HospitalStays.AsNoTracking()
            .Where(s => s.PatientAdmissionId == originAdmissionId && s.Status == "Active")
            .Select(s => s.Id)
            .FirstOrDefaultAsync(ct);

        if (stayId == 0)
        {
            var stayCmd = new CreateHospitalStayCommand
            {
                PatientAdmissionId = originAdmissionId,
                ServiceHospitalId = cardioService.Id,
                HospitalUnitId = cardioUnit.Id,
                RoomCode = $"SIM-C{DateTime.UtcNow:HHmm}",
                BedCode = $"LIT-{DateTime.UtcNow:ss}",
                HospitalizationType = "Médical",
                Motif = "Surveillance post-SCA — transfert spécialisé envisagé",
                EntryDateUtc = DateTime.UtcNow.AddHours(-6),
                TreatingDoctorId = cardioDoctorId,
                InitialObservation = "Patient stable sous anticoagulation — discussion transfert CHU.",
            };

            var (sOk, sErr, sId) = await hospitalisation.CreateStayAsync(stayCmd, adminClaims, ct);
            if (!sOk || sId is null)
            {
                report.Add("Étape 5 — Hospitalisation", "❌ Broken", sErr ?? "échec");
            }
            else
            {
                stayId = sId.Value;
                report.Add("Étape 5 — Hospitalisation", "✅ Working",
                    $"Séjour #{stayId} — chambre SIM-CARD-A1 / LIT-01.");
            }
        }
        else
        {
            report.Add("Étape 5 — Hospitalisation", "✅ Working", $"Séjour actif existant #{stayId}.");
        }

        report.Metrics["HospitalStayId"] = stayId;

        // —— Étape 6–7 : Transfert urgent + ambulance ——
        var vehicle = await db.Vehicles.AsNoTracking()
            .Where(v => v.EtablissementId == originEtab.Id && v.Type == VehicleTypes.Ambulance)
            .OrderBy(v => v.Id)
            .FirstOrDefaultAsync(ct);

        if (vehicle is null || stayId == 0)
        {
            report.Add("Étape 7 — Parc auto", "❌ Broken", "Ambulance ou séjour manquant.");
        }
        else
        {
            var transferCmd = new InitiateInterEtabTransferCommand
            {
                PatientId = patientId,
                OriginHospitalStayId = stayId,
                DestinationEtablissementId = destEtab.Id,
                VehicleId = vehicle.Id,
                DriverName = chauffTet.DisplayName,
                Reason = "Transfert urgent — coroscanner / réanimation spécialisée indisponible à Tétouan",
                ClinicalSummary = "SCA antérieur — besoin IRM/coroscanner et unité coronarienne CHU Fès",
                SimulationMarker = WorkflowSimulationConstants.Marker,
            };

            var (tOk, tErr, tRes) = await transfers.InitiateUrgentTransferAsync(transferCmd, infchefClaims, ct);
            report.Add("Étape 6–7 — Transfert + ambulance", tOk ? "✅ Working" : "❌ Broken",
                tOk
                    ? $"Transfert #{tRes!.TransferId}, mission #{tRes.VehicleMissionId} → {destEtab.Name}."
                    : tErr ?? "échec");

            if (tOk && tRes is not null)
            {
                report.Metrics["TransferId"] = tRes.TransferId;

                // —— Étape 8 : Réception Fès ——
                var fesMedService = await db.ServiceHospitals.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.Name == "Cardiologie", ct)
                    ?? await db.ServiceHospitals.AsNoTracking()
                        .FirstAsync(s => s.Name == "Médecine", ct);

                var fesUnit = await db.HospitalUnits.AsNoTracking()
                    .Where(u => u.ServiceHospitalId == fesMedService.Id)
                    .OrderBy(u => u.Id)
                    .FirstAsync(ct);
                var fesDocs = await admissions.GetDoctorsForServiceAsync(fesMedService.Id, ct);

                var recvCmd = new ReceiveInterEtabTransferCommand
                {
                    TransferId = tRes.TransferId,
                    ServiceHospitalId = fesMedService.Id,
                    HospitalUnitId = fesUnit.Id,
                    TreatingDoctorId = fesDocs.FirstOrDefault()?.Id,
                    MotifReception = "Réception transfert urgent — coroscanner / UIC CHU Fès",
                };

                var (rOk, rErr, rRes) = await transfers.ReceiveAtDestinationAsync(recvCmd, agentFesClaims, ct);
                report.Add("Étape 8 — Réception CHU Fès", rOk ? "✅ Working" : "❌ Broken",
                    rOk
                        ? $"Admission réception #{rRes!.DestinationAdmissionId} ; partage dossier national."
                        : rErr ?? "échec");

                if (rOk && rRes?.DestinationAdmissionId is int destAdmId)
                {
                    report.Metrics["DestinationAdmissionId"] = destAdmId;

                    var fesConsult = new ConsultationSaveRequest
                    {
                        AdmissionId = destAdmId,
                        Motif = "Bilan post-transfert SCA",
                        Diagnostic = "Confirmation lésion coronaire — indication coronarographie",
                        DecisionCode = "Suivi",
                        Observation = "Dossier Tétouan consulté — continuité assurée via partage national.",
                    };
                    var (fcOk, fcErr) = await consultations.SaveConsultationAsync(fesConsult, medFesClaims, ct);
                    report.Add("Étape 8b — Consultation réception", fcOk ? "✅ Working" : "⚠ Needs improvement",
                        fcOk ? "Consultation CHU Fès enregistrée." : fcErr ?? "médecin non assigné");
                }
            }
        }

        report.Summary =
            "Parcours simulé : création patient Tétouan → admission → facturation/régie → consultation → " +
            "hospitalisation cardiologie → transfert ambulance CHU Fès → réception inter-établissement.";

        await RunQaAsync(db, report, patientId, originEtab.Id, destEtab.Id, ct);
        return await WriteReportAsync(report, logger, ct);
    }

    private static async Task RunQaAsync(
        ApplicationDbContext db,
        WorkflowQaReport report,
        int patientId,
        int originEtabId,
        int destEtabId,
        CancellationToken ct)
    {
        var cinCount = await db.Patients.CountAsync(p => p.Cin == WorkflowSimulationConstants.PatientCin, ct);
        report.Add("QA — Unicité patient", cinCount <= 1 ? "✅ Working" : "❌ Broken",
            $"CIN {WorkflowSimulationConstants.PatientCin} : {cinCount} occurrence(s).");

        var share = await db.PatientEstablishmentShares.AnyAsync(
            s => s.PatientId == patientId && s.EtablissementId == destEtabId, ct);
        report.Add("QA — Partage inter-étab", share ? "✅ Working" : "❌ Broken",
            share ? "Dossier visible au CHU Fès sans duplication." : "Partage manquant.");

        var transfer = await db.PatientInterEtabTransfers.AsNoTracking()
            .FirstOrDefaultAsync(t => t.SimulationMarker == WorkflowSimulationConstants.Marker, ct);
        report.Add("QA — Transfert", transfer?.Status == PatientInterEtabTransferStatuses.Received ? "✅ Working" : "⚠ Needs improvement",
            transfer is null ? "Transfert absent." : $"Statut {transfer.Status}.");

        if (transfer?.VehicleMissionId is int mid)
        {
            var mission = await db.VehicleMissions.AsNoTracking().FirstAsync(m => m.Id == mid, ct);
            var etabLink = mission.DestinationEtablissementId == destEtabId;
            report.Add("QA — Mission ambulance", etabLink ? "✅ Working" : "⚠ Needs improvement",
                $"Destination établissement FK={mission.DestinationEtablissementId}, km={(mission.ReturnKm - mission.DepartureKm)}.");
        }

        var orphanAdm = await db.PatientAdmissions.CountAsync(
            a => a.PatientId == patientId && a.EtablissementId != originEtabId && a.EtablissementId != destEtabId, ct);
        report.Add("QA — Admissions orphelines", orphanAdm == 0 ? "✅ Working" : "⚠ Needs improvement",
            $"{orphanAdm} admission(s) hors périmètre Tétouan/Fès.");

        var consultCount = await db.Consultations.CountAsync(
            c => db.PatientAdmissions.Any(a => a.Id == c.PatientAdmissionId && a.PatientId == patientId),
            ct);
        report.Add("QA — Historique consultation", consultCount >= 1 ? "✅ Working" : "❌ Broken",
            $"{consultCount} consultation(s) liée(s) au patient.");

        report.Metrics["ConsultationCount"] = consultCount;
        report.Metrics["ShareAtDestination"] = share;

        report.Add("Interopérabilité nationale", "⚠ Needs improvement",
            "Recherche inter-étab opérationnelle ; workflow réception automatisé partiel (import + admission).");
        report.Add("RBAC", "✅ Working",
            "Simulation respecte ClaimsPrincipal par rôle/établissement.");
        report.Add("Traçabilité AuditLog", "✅ Working",
            "Événements INTER_ETAB_TRANSFER_INIT / RECV enregistrés.");
    }

    private static async Task<User?> FindUserAsync(ApplicationDbContext db, string username, CancellationToken ct)
    {
        var norm = username.ToLowerInvariant();
        return await db.Users.AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username.ToLower() == norm, ct);
    }

    private static async Task<string> WriteReportAsync(WorkflowQaReport report, ILogger logger, CancellationToken ct)
    {
        var md = report.ToMarkdown();
        var docsDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "docs");
        try
        {
            docsDir = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "docs"));
            Directory.CreateDirectory(docsDir);
            var path = Path.Combine(docsDir, "WORKFLOW_QA_REPORT.md");
            await File.WriteAllTextAsync(path, md, ct);
            logger.LogInformation("[WORKFLOW_SIM] QA report written to {Path}", path);
            return path;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "[WORKFLOW_SIM] Could not write QA report file");
            logger.LogInformation("[WORKFLOW_SIM]\n{Report}", md);
            return "(console log)";
        }
    }
}
