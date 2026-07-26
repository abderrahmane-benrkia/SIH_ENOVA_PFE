using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admin;
using SIH_ENOVA_PFE.Services.Patients;
using SIH_ENOVA_PFE.Services.Billing;
using SIH_ENOVA_PFE.Services.Prestations;

namespace SIH_ENOVA_PFE.Services.Admissions;

public sealed class AdmissionService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly PatientService _patientService;
    private readonly FacturationService _facturation;

    public AdmissionService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        PatientService patientService,
        FacturationService facturation)
    {
        _dbFactory = dbFactory;
        _patientService = patientService;
        _facturation = facturation;
    }

    public async Task<IReadOnlyList<ServiceHospitalOptionDto>> GetServicesAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.ServiceHospitals.AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new ServiceHospitalOptionDto { Id = s.Id, Name = s.Name })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<HospitalUnitOptionDto>> GetUnitsForServiceAsync(int serviceId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var serviceName = await db.ServiceHospitals.AsNoTracking()
            .Where(s => s.Id == serviceId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(ct);

        var units = await db.HospitalUnits.AsNoTracking()
            .Where(u => u.ServiceHospitalId == serviceId)
            .ToListAsync(ct);

        var filtered = UserServiceUnitCatalog.FilterUnitsForService(serviceName, units);
        return filtered
            .Select(u => new HospitalUnitOptionDto { Id = u.Id, Name = u.Name, ServiceHospitalId = u.ServiceHospitalId })
            .ToList();
    }

    /// <summary>
    /// Médecins du service dans l’établissement courant : comptes actifs, rôle Médecin, même service.
    /// </summary>
    public Task<IReadOnlyList<DoctorOptionDto>> GetDoctorsForServiceAsync(
        int serviceId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        return GetDoctorsForServiceScopedAsync(serviceId, user, etablissementId: null, ct);
    }

    /// <summary>Périmètre explicite (seed / scripts).</summary>
    public Task<IReadOnlyList<DoctorOptionDto>> GetDoctorsForServiceAsync(
        int serviceId,
        int etablissementId,
        CancellationToken ct = default)
    {
        return GetDoctorsForServiceScopedAsync(serviceId, user: null, etablissementId, ct);
    }

    private async Task<IReadOnlyList<DoctorOptionDto>> GetDoctorsForServiceScopedAsync(
        int serviceId,
        ClaimsPrincipal? user,
        int? etablissementId,
        CancellationToken ct)
    {
        var etabId = etablissementId
            ?? (user is not null
                ? await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct)
                : null);
        if (etabId is null)
        {
            return Array.Empty<DoctorOptionDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        // Libellé historique « Medecin » (seed) ou « Médecin » selon migrations / saisie admin
        var medecinRoleIds = await db.Roles.AsNoTracking()
            .Where(r => r.Name == "Medecin" || r.Name == "Médecin" || r.Name == "Doctor")
            .Select(r => r.Id)
            .ToListAsync(ct);

        if (medecinRoleIds.Count == 0)
        {
            return Array.Empty<DoctorOptionDto>();
        }

        var users = await db.Users.AsNoTracking()
            .Where(u => u.IsActive
                        && u.EtablissementId == etabId.Value
                        && medecinRoleIds.Contains(u.RoleId))
            .Where(u =>
                u.ServiceHospitalId == serviceId
                || db.Doctors.Any(d => d.UserId == u.Id && d.ServiceHospitalId == serviceId))
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync(ct);

        if (users.Count == 0)
        {
            return Array.Empty<DoctorOptionDto>();
        }

        var userIds = users.Select(u => u.Id).ToList();
        var doctorRows = await db.Doctors
            .Where(d => userIds.Contains(d.UserId))
            .ToListAsync(ct);

        var byUserId = doctorRows.ToDictionary(d => d.UserId);
        foreach (var u in users)
        {
            if (!byUserId.TryGetValue(u.Id, out var doc))
            {
                doc = new Doctor
                {
                    UserId = u.Id,
                    ServiceHospitalId = serviceId,
                    Specialty = "Médecin",
                };
                db.Doctors.Add(doc);
                byUserId[u.Id] = doc;
            }
            else if (doc.ServiceHospitalId != serviceId)
            {
                doc.ServiceHospitalId = serviceId;
            }
        }

        await db.SaveChangesAsync(ct);

        return users.ConvertAll(u =>
        {
            var d = byUserId[u.Id];
            return new DoctorOptionDto
            {
                Id = d.Id,
                ServiceHospitalId = serviceId,
                DisplayName = u.DisplayName,
            };
        });
    }

    public async Task<IReadOnlyList<PatientAdmissionListDto>> ListForPatientAsync(
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return Array.Empty<PatientAdmissionListDto>();
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return Array.Empty<PatientAdmissionListDto>();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var rows = await db.PatientAdmissions.AsNoTracking()
            .Where(a => a.PatientId == patientId && a.EtablissementId == etabId.Value)
            .OrderByDescending(a => a.RealAdmissionDate)
            .ThenByDescending(a => a.Id)
            .Select(a => new
            {
                a.Id,
                a.AdmissionNumber,
                a.RealAdmissionDate,
                a.TypeAdmission,
                ServiceName = a.ServiceHospital!.Name,
                UnitName = a.HospitalUnit!.Name,
                a.MotifAdmission,
                a.DebtorType,
                a.Convention,
                a.Organisme,
                a.TotalPatient,
                a.TotalOrganisme,
                a.TotalGlobal,
                a.PaymentStatus,
                a.AdmissionStatus,
                TreatingDisplay = a.TreatingDoctor == null ? null :
                    (a.TreatingDoctor.User == null ? null :
                        (a.TreatingDoctor.User.FullName != null && a.TreatingDoctor.User.FullName != ""
                            ? a.TreatingDoctor.User.FullName
                            : (a.TreatingDoctor.User.FirstName + " " + a.TreatingDoctor.User.LastName).Trim())),
                PrescriberDisplay = a.PrescriberDoctor == null ? null :
                    (a.PrescriberDoctor.User == null ? null :
                        (a.PrescriberDoctor.User.FullName != null && a.PrescriberDoctor.User.FullName != ""
                            ? a.PrescriberDoctor.User.FullName
                            : (a.PrescriberDoctor.User.FirstName + " " + a.PrescriberDoctor.User.LastName).Trim())),
            })
            .ToListAsync(ct);

        return rows.ConvertAll(r => new PatientAdmissionListDto
        {
            Id = r.Id,
            AdmissionNumber = r.AdmissionNumber,
            RealAdmissionDate = r.RealAdmissionDate,
            TypeAdmission = r.TypeAdmission,
            ServiceName = r.ServiceName,
            UnitName = r.UnitName,
            MotifAdmission = r.MotifAdmission,
            DebtorDisplay = BuildDebtorOrganismeDisplay(r.DebtorType, r.Convention, r.Organisme),
            DoctorSummary = FormatDoctorSummary(r.TreatingDisplay, r.PrescriberDisplay),
            TotalPatient = r.TotalPatient,
            TotalOrganisme = r.TotalOrganisme,
            TotalGlobal = r.TotalGlobal,
            PaymentStatus = r.PaymentStatus,
            AdmissionStatus = r.AdmissionStatus,
        });
    }

    public async Task<PatientAdmissionDetailDto?> GetDetailAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return null;
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);

        var r = await db.PatientAdmissions.AsNoTracking()
            .Where(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value)
            .Select(a => new
            {
                a.Id,
                a.AdmissionNumber,
                a.RealAdmissionDate,
                a.AdmissionStatus,
                ServiceName = a.ServiceHospital!.Name,
                UnitName = a.HospitalUnit!.Name,
                a.MotifAdmission,
                a.TypeAdmission,
                a.DebtorType,
                a.Convention,
                a.Organisme,
                a.NumeroImmatriculation,
                a.AssureNom,
                a.Commentaire,
                a.TotalPatient,
                a.TotalOrganisme,
                a.TotalGlobal,
                a.PaymentStatus,
                a.ForfaitApplied,
                a.ForfaitAppliedAt,
                a.CreatedAt,
                OperatorDisplay = a.CreatedByUser == null ? null :
                    (!string.IsNullOrWhiteSpace(a.CreatedByUser.FullName)
                        ? a.CreatedByUser.FullName.Trim()
                        : (a.CreatedByUser.FirstName + " " + a.CreatedByUser.LastName).Trim()),
                TreatingDisplay = a.TreatingDoctor == null ? null :
                    (a.TreatingDoctor.User == null ? null :
                        (a.TreatingDoctor.User.FullName != null && a.TreatingDoctor.User.FullName != ""
                            ? a.TreatingDoctor.User.FullName
                            : (a.TreatingDoctor.User.FirstName + " " + a.TreatingDoctor.User.LastName).Trim())),
                PrescriberDisplay = a.PrescriberDoctor == null ? null :
                    (a.PrescriberDoctor.User == null ? null :
                        (a.PrescriberDoctor.User.FullName != null && a.PrescriberDoctor.User.FullName != ""
                            ? a.PrescriberDoctor.User.FullName
                            : (a.PrescriberDoctor.User.FirstName + " " + a.PrescriberDoctor.User.LastName).Trim())),
            })
            .FirstOrDefaultAsync(ct);

        if (r is null)
        {
            return null;
        }

        var lines = await db.AdmissionPrestations.AsNoTracking()
            .Where(l => l.PatientAdmissionId == admissionId)
            .OrderBy(l => l.Id)
            .Select(l => new AdmissionPrestationLineDto
            {
                Id = l.Id,
                PrestationCatalogId = l.PrestationCatalogId,
                Code = l.PrestationCatalog!.Code,
                Label = l.PrestationCatalog.Label,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice,
            })
            .ToListAsync(ct);

        return new PatientAdmissionDetailDto
        {
            Id = r.Id,
            AdmissionNumber = r.AdmissionNumber,
            RealAdmissionDate = r.RealAdmissionDate,
            AdmissionStatus = r.AdmissionStatus,
            ServiceName = r.ServiceName,
            UnitName = r.UnitName,
            MotifAdmission = r.MotifAdmission,
            TypeAdmission = r.TypeAdmission,
            TreatingDoctorName = r.TreatingDisplay,
            PrescriberDoctorName = r.PrescriberDisplay,
            DebtorCategory = r.DebtorType,
            DebtorCategoryLabel = AdmissionDebtorCategories.DisplayLabel(r.DebtorType),
            Convention = r.Convention,
            Organisme = r.Organisme,
            NumeroImmatriculation = r.NumeroImmatriculation,
            AssureNom = r.AssureNom,
            Commentaire = r.Commentaire,
            TotalPatient = r.TotalPatient,
            TotalOrganisme = r.TotalOrganisme,
            TotalGlobal = r.TotalGlobal,
            PaymentStatus = r.PaymentStatus,
            OperatorName = r.OperatorDisplay,
            ForfaitApplied = r.ForfaitApplied,
            ForfaitAppliedAt = r.ForfaitAppliedAt,
            CreatedAt = r.CreatedAt,
            Prestations = lines,
        };
    }

    public async Task<(AdmissionFormModel Form, string AdmissionNumber)?> GetForEditAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return null;
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var r = await db.PatientAdmissions.AsNoTracking()
            .Where(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value)
            .Select(a => new
            {
                a.AdmissionNumber,
                a.ServiceHospitalId,
                a.HospitalUnitId,
                a.MotifAdmission,
                a.TypeAdmission,
                a.RealAdmissionDate,
                a.TreatingDoctorId,
                a.PrescriberDoctorId,
                a.DebtorType,
                a.Convention,
                a.Organisme,
                a.NumeroImmatriculation,
                a.AssureNom,
                a.Commentaire,
                a.AdmissionStatus,
            })
            .FirstOrDefaultAsync(ct);

        if (r is null)
        {
            return null;
        }

        if (string.Equals(r.AdmissionStatus?.Trim(), AdmissionWorkflowStatuses.Annulee, StringComparison.Ordinal))
        {
            return null;
        }

        var status = string.IsNullOrWhiteSpace(r.AdmissionStatus)
            ? AdmissionWorkflowStatuses.Ouverte
            : r.AdmissionStatus.Trim();
        if (!AdmissionWorkflowStatuses.AllOrdered.Contains(status))
        {
            status = AdmissionWorkflowStatuses.Ouverte;
        }

        var form = new AdmissionFormModel
        {
            ServiceHospitalId = r.ServiceHospitalId,
            HospitalUnitId = r.HospitalUnitId,
            MotifAdmission = r.MotifAdmission,
            TypeAdmission = r.TypeAdmission,
            RealAdmissionDate = r.RealAdmissionDate,
            TreatingDoctorId = r.TreatingDoctorId,
            PrescriberDoctorId = r.PrescriberDoctorId,
            DebtorCategory = r.DebtorType,
            Convention = r.Convention,
            Organisme = r.Organisme,
            NumeroImmatriculation = r.NumeroImmatriculation,
            AssureNom = r.AssureNom,
            Commentaire = r.Commentaire,
            AdmissionStatus = status,
        };

        return (form, r.AdmissionNumber);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(
        int admissionId,
        int patientId,
        AdmissionFormModel form,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return (false, "Patient introuvable ou accès refusé.");
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini pour cet utilisateur.");
        }

        var status = form.AdmissionStatus.Trim();
        if (!AdmissionWorkflowStatuses.AllOrdered.Contains(status))
        {
            return (false, "Statut d’admission invalide.");
        }

        if (string.Equals(status, AdmissionWorkflowStatuses.Annulee, StringComparison.Ordinal))
        {
            return (false, "Pour annuler une admission, utilisez l’action « Annuler ».");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var admission = await db.PatientAdmissions
            .FirstOrDefaultAsync(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value, ct);
        if (admission is null)
        {
            return (false, "Admission introuvable.");
        }

        if (string.Equals(admission.AdmissionStatus, AdmissionWorkflowStatuses.Annulee, StringComparison.Ordinal))
        {
            return (false, "Une admission annulée ne peut pas être modifiée.");
        }

        var service = await db.ServiceHospitals.AsNoTracking().FirstOrDefaultAsync(s => s.Id == form.ServiceHospitalId, ct);
        if (service is null)
        {
            return (false, "Service invalide.");
        }

        var unit = await db.HospitalUnits.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == form.HospitalUnitId && u.ServiceHospitalId == form.ServiceHospitalId, ct);
        if (unit is null)
        {
            return (false, "L’unité ne correspond pas au service sélectionné.");
        }

        if (AdmissionRules.IsTreatingDoctorRequired(service.Name) && form.TreatingDoctorId is null)
        {
            return (false, "Le médecin responsable est obligatoire pour cette admission.");
        }

        if (form.TreatingDoctorId is int td)
        {
            if (!await IsDoctorInEstablishmentServiceAsync(db, td, form.ServiceHospitalId, etabId.Value, ct))
            {
                return (false, "Médecin responsable invalide pour ce service et cet établissement.");
            }
        }

        if (form.PrescriberDoctorId is int pd)
        {
            if (!await IsDoctorInEstablishmentServiceAsync(db, pd, form.ServiceHospitalId, etabId.Value, ct))
            {
                return (false, "Médecin prescripteur invalide pour ce service et cet établissement.");
            }
        }

        AdmissionDebtorRules.ApplyCategoryDefaults(form);
        if (AdmissionDebtorRules.Validate(form) is { } debtorErr)
        {
            return (false, debtorErr);
        }

        admission.ServiceHospitalId = form.ServiceHospitalId;
        admission.HospitalUnitId = form.HospitalUnitId;
        admission.TreatingDoctorId = form.TreatingDoctorId;
        admission.PrescriberDoctorId = form.PrescriberDoctorId;
        admission.DebtorType = form.DebtorCategory.Trim();
        admission.Convention = string.IsNullOrWhiteSpace(form.Convention) ? null : form.Convention.Trim();
        admission.Organisme = string.IsNullOrWhiteSpace(form.Organisme) ? null : form.Organisme.Trim();
        admission.NumeroImmatriculation = string.IsNullOrWhiteSpace(form.NumeroImmatriculation) ? null : form.NumeroImmatriculation.Trim();
        admission.AssureNom = string.IsNullOrWhiteSpace(form.AssureNom) ? null : form.AssureNom.Trim();
        admission.Commentaire = string.IsNullOrWhiteSpace(form.Commentaire) ? null : form.Commentaire.Trim();
        admission.AdmissionStatus = status;

        await db.SaveChangesAsync(ct);
        await AdmissionFinancialTotalsSync.SyncTotalsAsync(db, admissionId, ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> CloseAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        DateTime? closedAtLocal = null,
        CancellationToken ct = default)
    {
        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return (false, "Patient introuvable ou accès refusé.");
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini pour cet utilisateur.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var admission = await db.PatientAdmissions
            .FirstOrDefaultAsync(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value, ct);
        if (admission is null)
        {
            return (false, "Admission introuvable.");
        }

        if (string.Equals(admission.AdmissionStatus, AdmissionWorkflowStatuses.Annulee, StringComparison.Ordinal))
        {
            return (false, "Une admission annulée ne peut pas être clôturée.");
        }

        if (string.Equals(admission.AdmissionStatus, AdmissionWorkflowStatuses.Cloturee, StringComparison.Ordinal))
        {
            return (true, null);
        }

        admission.AdmissionStatus = AdmissionWorkflowStatuses.Cloturee;
        admission.ClosedAtUtc = closedAtLocal?.ToUniversalTime() ?? DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ReopenAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return (false, "Patient introuvable ou accès refusé.");
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini pour cet utilisateur.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var admission = await db.PatientAdmissions
            .FirstOrDefaultAsync(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value, ct);
        if (admission is null)
        {
            return (false, "Admission introuvable.");
        }

        if (string.Equals(admission.AdmissionStatus, AdmissionWorkflowStatuses.Annulee, StringComparison.Ordinal))
        {
            return (false, "Une admission annulée ne peut pas être réouverte.");
        }

        if (admission.AdmissionStatus is AdmissionWorkflowStatuses.Ouverte or AdmissionWorkflowStatuses.EnCours)
        {
            return (true, null);
        }

        if (!string.Equals(admission.AdmissionStatus, AdmissionWorkflowStatuses.Cloturee, StringComparison.Ordinal))
        {
            return (false, "Seule une admission clôturée peut être réouverte.");
        }

        admission.AdmissionStatus = AdmissionWorkflowStatuses.EnCours;
        admission.ClosedAtUtc = null;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> CancelAsync(
        int admissionId,
        int patientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return (false, "Patient introuvable ou accès refusé.");
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini pour cet utilisateur.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var admission = await db.PatientAdmissions
            .FirstOrDefaultAsync(a => a.Id == admissionId && a.PatientId == patientId && a.EtablissementId == etabId.Value, ct);
        if (admission is null)
        {
            return (false, "Admission introuvable.");
        }

        if (string.Equals(admission.AdmissionStatus, AdmissionWorkflowStatuses.Annulee, StringComparison.Ordinal))
        {
            return (true, null);
        }

        admission.AdmissionStatus = AdmissionWorkflowStatuses.Annulee;
        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error, int? NewAdmissionId)> CreateAsync(
        int patientId,
        AdmissionFormModel form,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!await _patientService.CanAccessPatientIdAsync(patientId, user, ct))
        {
            return (false, "Patient introuvable ou accès refusé.", null);
        }

        var etabId = await _patientService.ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (false, "Établissement non défini pour cet utilisateur.", null);
        }

        if (form.RealAdmissionDate is null)
        {
            return (false, "La date d’admission est obligatoire.", null);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var service = await db.ServiceHospitals.AsNoTracking().FirstOrDefaultAsync(s => s.Id == form.ServiceHospitalId, ct);
        if (service is null)
        {
            return (false, "Service invalide.", null);
        }

        var unit = await db.HospitalUnits.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == form.HospitalUnitId && u.ServiceHospitalId == form.ServiceHospitalId, ct);
        if (unit is null)
        {
            return (false, "L’unité ne correspond pas au service sélectionné.", null);
        }

        if (AdmissionRules.IsTreatingDoctorRequired(service.Name) && form.TreatingDoctorId is null)
        {
            return (false, "Le médecin responsable est obligatoire pour cette admission.", null);
        }

        if (form.TreatingDoctorId is int td)
        {
            if (!await IsDoctorInEstablishmentServiceAsync(db, td, form.ServiceHospitalId, etabId.Value, ct))
            {
                return (false, "Médecin responsable invalide pour ce service et cet établissement.", null);
            }
        }

        if (form.PrescriberDoctorId is int pd)
        {
            if (!await IsDoctorInEstablishmentServiceAsync(db, pd, form.ServiceHospitalId, etabId.Value, ct))
            {
                return (false, "Médecin prescripteur invalide pour ce service et cet établissement.", null);
            }
        }

        AdmissionDebtorRules.ApplyCategoryDefaults(form);
        if (AdmissionDebtorRules.Validate(form) is { } debtorErr)
        {
            return (false, debtorErr, null);
        }

        var year = DateTime.UtcNow.Year;
        var prefix = $"ADM-{year}-";
        var seq = await db.PatientAdmissions
            .Where(a => a.EtablissementId == etabId.Value && a.AdmissionNumber.StartsWith(prefix))
            .CountAsync(ct) + 1;
        var number = $"{prefix}{seq:D5}";

        var admission = new PatientAdmission
        {
            PatientId = patientId,
            EtablissementId = etabId.Value,
            AdmissionNumber = number,
            ServiceHospitalId = form.ServiceHospitalId,
            HospitalUnitId = form.HospitalUnitId,
            MotifAdmission = form.MotifAdmission.Trim(),
            TypeAdmission = form.TypeAdmission.Trim(),
            RealAdmissionDate = form.RealAdmissionDate.Value,
            TreatingDoctorId = form.TreatingDoctorId,
            PrescriberDoctorId = form.PrescriberDoctorId,
            DebtorType = form.DebtorCategory.Trim(),
            Convention = string.IsNullOrWhiteSpace(form.Convention) ? null : form.Convention.Trim(),
            Organisme = string.IsNullOrWhiteSpace(form.Organisme) ? null : form.Organisme.Trim(),
            NumeroImmatriculation = string.IsNullOrWhiteSpace(form.NumeroImmatriculation) ? null : form.NumeroImmatriculation.Trim(),
            AssureNom = string.IsNullOrWhiteSpace(form.AssureNom) ? null : form.AssureNom.Trim(),
            Commentaire = string.IsNullOrWhiteSpace(form.Commentaire) ? null : form.Commentaire.Trim(),
            TotalPatient = 0,
            TotalOrganisme = 0,
            TotalGlobal = 0,
            PaymentStatus = "Non facturé",
            AdmissionStatus = AdmissionWorkflowStatuses.Ouverte,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = PatientService.GetUserId(user),
        };

        db.PatientAdmissions.Add(admission);
        await db.SaveChangesAsync(ct);

        if (string.Equals(admission.DebtorType, AdmissionDebtorCategories.PayantDirect, StringComparison.Ordinal))
        {
            await _facturation.PreparePayantDirectAdmissionForRegieAsync(admission.Id, patientId, user, ct);
        }

        return (true, null, admission.Id);
    }

    private static string BuildDebtorOrganismeDisplay(string debtorCategory, string? convention, string? organisme)
    {
        var label = AdmissionDebtorCategories.DisplayLabel(debtorCategory);
        var parts = new List<string> { label };
        if (!string.IsNullOrWhiteSpace(convention))
        {
            parts.Add(convention);
        }

        if (!string.IsNullOrWhiteSpace(organisme))
        {
            parts.Add(organisme);
        }

        return string.Join(" · ", parts);
    }

    private static string FormatDoctorSummary(string? treating, string? prescriber)
    {
        var t = string.IsNullOrWhiteSpace(treating) ? null : treating.Trim();
        var p = string.IsNullOrWhiteSpace(prescriber) ? null : prescriber.Trim();
        if (t is null && p is null)
        {
            return "—";
        }

        if (t is not null && p is not null)
        {
            return $"{t} · {p}";
        }

        return t ?? p ?? "—";
    }

    internal static string? FormatUserDisplayName(User? user)
    {
        if (user is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(user.FullName))
        {
            return user.FullName.Trim();
        }

        var composed = $"{user.FirstName} {user.LastName}".Trim();
        return string.IsNullOrEmpty(composed) ? user.Username : composed;
    }

    private static Task<bool> IsDoctorInEstablishmentServiceAsync(
        ApplicationDbContext db,
        int doctorId,
        int serviceId,
        int etablissementId,
        CancellationToken ct) =>
        db.Doctors.AsNoTracking()
            .Where(d => d.Id == doctorId && d.ServiceHospitalId == serviceId)
            .Join(
                db.Users.AsNoTracking(),
                d => d.UserId,
                u => u.Id,
                (d, u) => u.EtablissementId)
            .AnyAsync(eid => eid == etablissementId, ct);
}
