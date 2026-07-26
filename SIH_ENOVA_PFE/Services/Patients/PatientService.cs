using System.Security.Claims;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Admin;
using SIH_ENOVA_PFE.Services.Admissions;

namespace SIH_ENOVA_PFE.Services.Patients;

public sealed class PatientService
{
    private const string NationalRole = "AdminNational";
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly CurrentEstablishmentService _currentEtab;
    private readonly IWebHostEnvironment _env;

    public PatientService(
        IDbContextFactory<ApplicationDbContext> dbFactory,
        CurrentEstablishmentService currentEtab,
        IWebHostEnvironment env)
    {
        _dbFactory = dbFactory;
        _currentEtab = currentEtab;
        _env = env;
    }

    public static int? GetUserId(ClaimsPrincipal user)
    {
        var s = user.FindFirstValue("UserId") ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(s, out var id) ? id : null;
    }

    public static bool IsNationalAdmin(ClaimsPrincipal user) =>
        string.Equals(user.FindFirstValue(ClaimTypes.Role), NationalRole, StringComparison.OrdinalIgnoreCase);

    public async Task<int?> ResolveEffectiveEstablishmentIdAsync(ClaimsPrincipal user, CancellationToken ct = default)
    {
        if (IsNationalAdmin(user))
        {
            await _currentEtab.HydrateAsync(ct);
            return _currentEtab.SelectedId;
        }

        var uid = GetUserId(user);
        if (uid is null)
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Users.AsNoTracking()
            .Where(u => u.Id == uid.Value)
            .Select(u => u.EtablissementId)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<PatientSearchPageResult> SearchAsync(
        PatientSearchFilters filters,
        int page,
        int pageSize,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);

        var currentEtabId = await ResolveEffectiveEstablishmentIdAsync(user, ct);
        var inter = filters.InterEtablissement;

        if (currentEtabId is null)
        {
            return new PatientSearchPageResult
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = 0,
                Items = Array.Empty<PatientListItemDto>(),
                ContextMessage = IsNationalAdmin(user)
                    ? "Sélectionnez un établissement dans la barre supérieure pour afficher les patients de ce périmètre."
                    : "Aucun établissement n’est associé à votre compte.",
            };
        }

        if (inter && !HasIdentityCriteria(filters))
        {
            return new PatientSearchPageResult
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = 0,
                Items = Array.Empty<PatientListItemDto>(),
                ContextMessage = "La recherche inter-établissements nécessite au moins un critère (CIN, IPP, nom, prénom, téléphone, ville…).",
            };
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var q = db.Patients.AsNoTracking()
            .Include(p => p.Etablissement)
            .AsQueryable();

        var ce = currentEtabId.Value;
        if (inter)
        {
            q = q.Where(p =>
                p.EtablissementId != ce
                && !db.PatientEstablishmentShares.Any(s => s.PatientId == p.Id && s.EtablissementId == ce));
        }
        else
        {
            q = q.Where(p => p.EtablissementId == ce);
        }

        if (IsDoctor(user))
        {
            var uid = GetUserId(user);
            var doctorId = uid is null
                ? null
                : await db.Doctors.AsNoTracking()
                    .Where(d => d.UserId == uid.Value)
                    .Select(d => (int?)d.Id)
                    .FirstOrDefaultAsync(ct);

            if (doctorId is null)
            {
                return new PatientSearchPageResult
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = 0,
                    Items = Array.Empty<PatientListItemDto>(),
                    ContextMessage = "Aucun profil médecin n’est rattaché à votre compte.",
                };
            }

            var assignedDoctorId = doctorId.Value;
            q = currentEtabId is int doctorEtabId
                ? q.Where(p => db.PatientAdmissions.Any(a =>
                    a.PatientId == p.Id
                    && a.TreatingDoctorId == assignedDoctorId
                    && a.EtablissementId == doctorEtabId))
                : q.Where(p => db.PatientAdmissions.Any(a =>
                    a.PatientId == p.Id
                    && a.TreatingDoctorId == assignedDoctorId));
        }

        q = ApplyFilters(q, filters);

        var total = await q.CountAsync(ct);

        var rows = await q
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new
            {
                p.Id,
                p.Ipp,
                p.FirstName,
                p.LastName,
                p.Gender,
                p.BirthDate,
                p.Phone,
                p.City,
                p.EtablissementId,
                EtabName = p.Etablissement!.Name,
                p.CreatedAt,
            })
            .ToListAsync(ct);

        int? ceId = currentEtabId;
        var ids = rows.Select(r => r.Id).ToList();
        HashSet<int>? sharedIds = null;
        if (ceId is int ceShare && ids.Count > 0)
        {
            sharedIds = (await db.PatientEstablishmentShares.AsNoTracking()
                .Where(s => s.EtablissementId == ceShare && ids.Contains(s.PatientId))
                .Select(s => s.PatientId)
                .ToListAsync(ct)).ToHashSet();
        }

        var items = new List<PatientListItemDto>(rows.Count);
        foreach (var r in rows)
        {
            var isOwner = ceId is int c && r.EtablissementId == c;
            var hasShare = sharedIds?.Contains(r.Id) == true;
            var visible = isOwner || hasShare;
            var showForeign = inter && ceId is int c3 && r.EtablissementId != c3 && !hasShare;
            var showImported = !inter && !isOwner && hasShare;

            items.Add(new PatientListItemDto
            {
                Id = r.Id,
                Ipp = r.Ipp,
                FullName = $"{r.FirstName} {r.LastName}".Trim(),
                Gender = r.Gender,
                BirthDate = r.BirthDate,
                Phone = r.Phone,
                City = r.City,
                EtablissementId = r.EtablissementId,
                EtablissementName = r.EtabName,
                CreatedAt = r.CreatedAt,
                IsPrimaryOwner = r.EtablissementId == ceId,
                IsVisibleLocally = visible,
                ShowForeignBadge = showForeign,
                ShowImportedBadge = showImported,
                ForeignEtablissementName = showForeign ? r.EtabName : (showImported ? r.EtabName : null),
            });
        }

        return new PatientSearchPageResult
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize,
        };
    }

    private static bool HasIdentityCriteria(PatientSearchFilters f) =>
        !string.IsNullOrWhiteSpace(f.Ipp)
        || !string.IsNullOrWhiteSpace(f.Cin)
        || !string.IsNullOrWhiteSpace(f.Nom)
        || !string.IsNullOrWhiteSpace(f.Prenom)
        || !string.IsNullOrWhiteSpace(f.Telephone)
        || !string.IsNullOrWhiteSpace(f.Ville)
        || f.DateNaissance is not null
        || !string.IsNullOrWhiteSpace(f.Sexe);

    private static IQueryable<Patient> ApplyFilters(IQueryable<Patient> q, PatientSearchFilters f)
    {
        if (!string.IsNullOrWhiteSpace(f.Ipp))
        {
            var t = f.Ipp.Trim();
            q = q.Where(p => p.Ipp != null && EF.Functions.Like(p.Ipp, $"%{t}%"));
        }

        if (!string.IsNullOrWhiteSpace(f.Cin))
        {
            var t = f.Cin.Trim();
            q = q.Where(p =>
                (p.Cin != null && EF.Functions.Like(p.Cin, $"%{t}%"))
                || (p.IdentityReference != null && EF.Functions.Like(p.IdentityReference, $"%{t}%")));
        }

        if (!string.IsNullOrWhiteSpace(f.Nom))
        {
            var t = f.Nom.Trim();
            q = q.Where(p => EF.Functions.Like(p.LastName, $"%{t}%"));
        }

        if (!string.IsNullOrWhiteSpace(f.Prenom))
        {
            var t = f.Prenom.Trim();
            q = q.Where(p => EF.Functions.Like(p.FirstName, $"%{t}%"));
        }

        if (!string.IsNullOrWhiteSpace(f.Sexe))
        {
            q = q.Where(p => p.Gender == f.Sexe);
        }

        if (f.DateNaissance is { } dn)
        {
            q = q.Where(p => p.BirthDate == dn);
        }

        if (!string.IsNullOrWhiteSpace(f.Telephone))
        {
            var t = f.Telephone.Trim();
            q = q.Where(p => p.Phone != null && EF.Functions.Like(p.Phone, $"%{t}%"));
        }

        if (!string.IsNullOrWhiteSpace(f.Ville))
        {
            var t = f.Ville.Trim();
            q = q.Where(p => p.City != null && EF.Functions.Like(p.City, $"%{t}%"));
        }

        return q;
    }

    public async Task<PatientFormModel?> GetFormForEditAsync(int id, ClaimsPrincipal user, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var p = await db.Patients.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null || !await CanAccessPatientAsync(db, p, user, ct))
        {
            return null;
        }

        return PatientFormModel.FromPatient(p);
    }

    public async Task<bool> CanAccessPatientIdAsync(int patientId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var p = await db.Patients.AsNoTracking().FirstOrDefaultAsync(x => x.Id == patientId, ct);
        return p is not null && await CanAccessPatientAsync(db, p, user, ct);
    }

    public async Task<PatientDetailDto?> GetDetailForUserAsync(int id, ClaimsPrincipal user, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var p = await db.Patients.AsNoTracking()
            .Include(x => x.Etablissement)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (p is null)
        {
            return null;
        }

        if (!await CanAccessPatientAsync(db, p, user, ct))
        {
            return null;
        }

        var currentEtab = await ResolveEffectiveEstablishmentIdAsync(user, ct);
        var showImport = currentEtab is int ce2 && p.EtablissementId != ce2;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age = CalculateAgeYears(p.BirthDate, today);

        return new PatientDetailDto
        {
            Id = p.Id,
            Ipp = p.Ipp,
            FirstName = p.FirstName,
            LastName = p.LastName,
            FullName = $"{p.FirstName} {p.LastName}".Trim(),
            Cin = p.Cin,
            IdentityType = p.IdentityType,
            IdentityReference = p.IdentityReference,
            IdentityDisplay = PatientIdentityRules.FormatDisplay(p),
            Gender = p.Gender,
            BirthDate = p.BirthDate,
            AgeYears = age,
            Nationality = p.Nationality,
            Phone = p.Phone,
            Email = p.Email,
            Address = p.Address,
            City = p.City,
            Region = p.Region,
            Insurance = p.DefaultConvention ?? p.Insurance,
            Organisme = p.DefaultOrganisme ?? p.Organisme,
            DebtorType = p.DefaultDebtorType ?? p.DebtorType,
            DefaultDebtorType = p.DefaultDebtorType,
            DefaultConvention = p.DefaultConvention,
            DefaultOrganisme = p.DefaultOrganisme,
            DefaultNumeroImmatriculation = p.DefaultNumeroImmatriculation,
            DefaultAssureNom = p.DefaultAssureNom,
            Notes = p.Notes,
            Commentaire = p.Commentaire,
            Allergies = p.Allergies,
            ChronicDiseases = p.ChronicDiseases,
            PhotoPath = p.PhotoPath,
            EtablissementId = p.EtablissementId,
            EtablissementName = p.Etablissement?.Name ?? "—",
            CreatedAt = p.CreatedAt,
            CanImportLocally = showImport && currentEtab.HasValue,
            ForeignEtablissementLabel = showImport ? p.Etablissement?.Name : null,
        };
    }

    private static int CalculateAgeYears(DateOnly birthDate, DateOnly today)
    {
        var age = today.Year - birthDate.Year;
        if (birthDate > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }

    private static async Task<bool> CanAccessPatientAsync(ApplicationDbContext db, Patient p, ClaimsPrincipal user, CancellationToken ct)
    {
        if (IsNationalAdmin(user))
        {
            return true;
        }

        var uid = GetUserId(user);
        if (uid is null)
        {
            return false;
        }

        var userEtab = await db.Users.AsNoTracking()
            .Where(u => u.Id == uid.Value)
            .Select(u => u.EtablissementId)
            .FirstOrDefaultAsync(ct);

        if (userEtab is null)
        {
            return false;
        }

        if (IsDoctor(user))
        {
            var doctorId = await db.Doctors.AsNoTracking()
                .Where(d => d.UserId == uid.Value)
                .Select(d => (int?)d.Id)
                .FirstOrDefaultAsync(ct);

            return doctorId is not null
                   && await db.PatientAdmissions.AsNoTracking().AnyAsync(a =>
                       a.PatientId == p.Id
                       && a.EtablissementId == userEtab.Value
                       && a.TreatingDoctorId == doctorId.Value,
                       ct);
        }

        if (p.EtablissementId == userEtab.Value)
        {
            return true;
        }

        return await db.PatientEstablishmentShares.AsNoTracking()
            .AnyAsync(s => s.PatientId == p.Id && s.EtablissementId == userEtab.Value, ct);
    }

    private static bool IsDoctor(ClaimsPrincipal user)
    {
        var role = user.FindFirstValue(ClaimTypes.Role);
        return string.Equals(role, "Medecin", StringComparison.OrdinalIgnoreCase)
               || string.Equals(role, "Médecin", StringComparison.OrdinalIgnoreCase)
               || string.Equals(role, "Doctor", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Vérifie l’accès pour modification (même règle que lecture).</summary>
    public async Task<bool> CanModifyPatientAsync(int patientId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var p = await db.Patients.AsNoTracking().FirstOrDefaultAsync(x => x.Id == patientId, ct);
        return p is not null && await CanAccessPatientAsync(db, p, user, ct);
    }

    /// <summary>Vérifie si une CIN est déjà utilisée dans l’établissement courant (avertissement formulaire).</summary>
    public async Task<PatientCinCheckResult> CheckCinAsync(
        string? cin,
        int? excludePatientId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(cin))
        {
            return new PatientCinCheckResult();
        }

        var normalized = PatientIdentityRules.NormalizeCin(cin);
        if (normalized is null)
        {
            return new PatientCinCheckResult();
        }

        var etabId = await ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return new PatientCinCheckResult();
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var query = db.Patients.AsNoTracking()
            .Where(p => p.EtablissementId == etabId.Value && p.Cin == normalized);

        if (excludePatientId is int patientId)
        {
            query = query.Where(p => p.Id != patientId);
        }

        var match = await query
            .Select(p => new { p.Id, p.FirstName, p.LastName, p.Ipp })
            .FirstOrDefaultAsync(ct);

        if (match is null)
        {
            return new PatientCinCheckResult();
        }

        return new PatientCinCheckResult
        {
            Exists = true,
            PatientId = match.Id,
            PatientFullName = $"{match.FirstName} {match.LastName}".Trim(),
            Ipp = match.Ipp,
        };
    }

    public async Task<(int PatientId, string? Error)> CreateAsync(PatientFormModel model, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var etabId = await ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (etabId is null)
        {
            return (0, IsNationalAdmin(user)
                ? "Sélectionnez un établissement actif avant de créer un patient."
                : "Votre compte n’est pas rattaché à un établissement.");
        }

        if (PatientIdentityRules.ValidateForm(model) is { } identityErr)
        {
            return (0, identityErr);
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        if (await IdentityConflictAsync(db, etabId.Value, model, excludePatientId: null, ct) is { } dupErr)
        {
            return (0, dupErr);
        }

        AdmissionDebtorRules.ApplyCategoryDefaults(model);
        if (AdmissionDebtorRules.ValidatePatientDebtor(model) is { } debtorErr)
        {
            return (0, debtorErr);
        }

        var entity = new Patient
        {
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Gender = model.Gender.Trim(),
            BirthDate = model.BirthDate ?? default,
            Nationality = NullIfEmpty(model.Nationality),
            Address = NullIfEmpty(model.Address),
            City = NullIfEmpty(model.City),
            Region = NullIfEmpty(model.Region),
            Phone = NullIfEmpty(model.Phone),
            Email = NullIfEmpty(model.Email),
            Insurance = NullIfEmpty(model.DefaultConvention),
            Organisme = NullIfEmpty(model.DefaultOrganisme),
            DebtorType = NullIfEmpty(model.DefaultDebtorType),
            DefaultDebtorType = NullIfEmpty(model.DefaultDebtorType),
            DefaultConvention = NullIfEmpty(model.DefaultConvention),
            DefaultOrganisme = NullIfEmpty(model.DefaultOrganisme),
            DefaultNumeroImmatriculation = NullIfEmpty(model.DefaultNumeroImmatriculation),
            DefaultAssureNom = NullIfEmpty(model.DefaultAssureNom),
            Notes = NullIfEmpty(model.Notes),
            Commentaire = NullIfEmpty(model.Commentaire),
            Allergies = NullIfEmpty(model.Allergies),
            ChronicDiseases = NullIfEmpty(model.ChronicDiseases),
            EtablissementId = etabId.Value,
            CreatedAt = DateTime.UtcNow,
        };

        PatientIdentityRules.ApplyToEntity(model, entity);

        db.Patients.Add(entity);
        await db.SaveChangesAsync(ct);

        var etab = await db.Etablissements.AsNoTracking().FirstAsync(e => e.Id == etabId.Value, ct);
        entity.Ipp = $"{etab.Code}-{entity.Id:D6}";
        await db.SaveChangesAsync(ct);

        return (entity.Id, null);
    }

    public async Task<string?> UpdateAsync(PatientFormModel model, ClaimsPrincipal user, CancellationToken ct = default)
    {
        if (model.Id is not int id)
        {
            return "Identifiant patient manquant.";
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.Patients.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity is null)
        {
            return "Patient introuvable.";
        }

        if (!await CanAccessPatientAsync(db, entity, user, ct))
        {
            return "Accès refusé.";
        }

        if (PatientIdentityRules.ValidateForm(model) is { } identityErr)
        {
            return identityErr;
        }

        if (await IdentityConflictAsync(db, entity.EtablissementId, model, excludePatientId: id, ct) is { } dupErr)
        {
            return dupErr;
        }

        AdmissionDebtorRules.ApplyCategoryDefaults(model);
        if (AdmissionDebtorRules.ValidatePatientDebtor(model) is { } debtorErr)
        {
            return debtorErr;
        }

        entity.FirstName = model.FirstName.Trim();
        entity.LastName = model.LastName.Trim();
        entity.Gender = model.Gender.Trim();
        entity.BirthDate = model.BirthDate ?? entity.BirthDate;
        PatientIdentityRules.ApplyToEntity(model, entity);
        entity.Nationality = NullIfEmpty(model.Nationality);
        entity.Address = NullIfEmpty(model.Address);
        entity.City = NullIfEmpty(model.City);
        entity.Region = NullIfEmpty(model.Region);
        entity.Phone = NullIfEmpty(model.Phone);
        entity.Email = NullIfEmpty(model.Email);
        entity.Insurance = NullIfEmpty(model.DefaultConvention);
        entity.Organisme = NullIfEmpty(model.DefaultOrganisme);
        entity.DebtorType = NullIfEmpty(model.DefaultDebtorType);
        entity.DefaultDebtorType = NullIfEmpty(model.DefaultDebtorType);
        entity.DefaultConvention = NullIfEmpty(model.DefaultConvention);
        entity.DefaultOrganisme = NullIfEmpty(model.DefaultOrganisme);
        entity.DefaultNumeroImmatriculation = NullIfEmpty(model.DefaultNumeroImmatriculation);
        entity.DefaultAssureNom = NullIfEmpty(model.DefaultAssureNom);
        entity.Notes = NullIfEmpty(model.Notes);
        entity.Commentaire = NullIfEmpty(model.Commentaire);
        entity.Allergies = NullIfEmpty(model.Allergies);
        entity.ChronicDiseases = NullIfEmpty(model.ChronicDiseases);

        await db.SaveChangesAsync(ct);
        return null;
    }

    public async Task<(bool Ok, string Message)> ImportToCurrentEstablishmentAsync(int patientId, ClaimsPrincipal user, CancellationToken ct = default)
    {
        var currentEtab = await ResolveEffectiveEstablishmentIdAsync(user, ct);
        if (currentEtab is null)
        {
            return (false, "Établissement cible introuvable. Sélectionnez un établissement ou vérifiez votre rattachement.");
        }

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var patient = await db.Patients.FirstOrDefaultAsync(p => p.Id == patientId, ct);
        if (patient is null)
        {
            return (false, "Patient introuvable.");
        }

        if (patient.EtablissementId == currentEtab.Value)
        {
            return (true, "Le dossier est déjà rattaché à cet établissement.");
        }

        if (await ImportIdentityConflictAsync(db, currentEtab.Value, patient, ct) is { } conflict)
        {
            return (false, conflict);
        }

        var sharesAtDestination = await db.PatientEstablishmentShares
            .Where(s => s.PatientId == patientId && s.EtablissementId == currentEtab.Value)
            .ToListAsync(ct);
        if (sharesAtDestination.Count > 0)
        {
            db.PatientEstablishmentShares.RemoveRange(sharesAtDestination);
        }

        patient.EtablissementId = currentEtab.Value;

        await db.SaveChangesAsync(ct);
        return (true, "Dossier importé : votre établissement est désormais propriétaire du dossier national (aucune duplication).");
    }

    public async Task<string?> SavePhotoAsync(int patientId, Stream content, string extension, ClaimsPrincipal user, CancellationToken ct = default)
    {
        if (!await CanModifyPatientAsync(patientId, user, ct))
        {
            return null;
        }

        extension = extension.ToLowerInvariant();
        if (extension is not ".jpg" and not ".jpeg" and not ".png" and not ".webp")
        {
            return null;
        }

        var dir = Path.Combine(_env.WebRootPath, "uploads", "patients");
        Directory.CreateDirectory(dir);
        var file = $"{patientId}_{Guid.NewGuid():N}{extension}";
        var full = Path.Combine(dir, file);
        await using (var fs = File.Create(full))
        {
            await content.CopyToAsync(fs, ct);
        }

        var relative = $"/uploads/patients/{file}";
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var p = await db.Patients.FirstAsync(x => x.Id == patientId, ct);
        p.PhotoPath = relative;
        await db.SaveChangesAsync(ct);
        return relative;
    }

    private static async Task<string?> ImportIdentityConflictAsync(
        ApplicationDbContext db,
        int targetEtabId,
        Patient patient,
        CancellationToken ct)
    {
        var type = PatientIdentityTypes.Normalize(patient.IdentityType);

        if (type == PatientIdentityTypes.CinMarocaine && !string.IsNullOrWhiteSpace(patient.Cin))
        {
            var cin = PatientIdentityRules.NormalizeCin(patient.Cin);
            if (cin is not null
                && await db.Patients.AsNoTracking().AnyAsync(
                    p => p.EtablissementId == targetEtabId && p.Cin == cin && p.Id != patient.Id,
                    ct))
            {
                return "Une identité avec cette CIN existe déjà dans cet établissement.";
            }
        }
        else if (type == PatientIdentityTypes.Passport && !string.IsNullOrWhiteSpace(patient.IdentityReference))
        {
            var reference = PatientIdentityRules.NormalizeReference(patient.IdentityReference);
            if (reference is not null
                && await db.Patients.AsNoTracking().AnyAsync(
                    p => p.EtablissementId == targetEtabId
                         && p.IdentityType == PatientIdentityTypes.Passport
                         && p.IdentityReference == reference
                         && p.Id != patient.Id,
                    ct))
            {
                return "Un patient avec ce numéro de passeport existe déjà dans cet établissement.";
            }
        }

        return null;
    }

    private static async Task<string?> IdentityConflictAsync(
        ApplicationDbContext db,
        int etabId,
        PatientFormModel model,
        int? excludePatientId,
        CancellationToken ct)
    {
        var type = PatientIdentityTypes.Normalize(model.IdentityType);

        if (type == PatientIdentityTypes.CinMarocaine)
        {
            var cin = PatientIdentityRules.NormalizeCin(model.Cin);
            if (cin is null)
            {
                return null;
            }

            var q = db.Patients.AsNoTracking()
                .Where(p => p.EtablissementId == etabId && p.Cin == cin);
            if (excludePatientId is int pid)
            {
                q = q.Where(p => p.Id != pid);
            }

            if (await q.AnyAsync(ct))
            {
                return "Une identité avec cette CIN existe déjà dans cet établissement.";
            }
        }
        else if (type == PatientIdentityTypes.Passport)
        {
            var reference = PatientIdentityRules.NormalizeReference(model.IdentityReference);
            if (reference is null)
            {
                return null;
            }

            var q = db.Patients.AsNoTracking()
                .Where(p => p.EtablissementId == etabId
                            && p.IdentityType == PatientIdentityTypes.Passport
                            && p.IdentityReference == reference);
            if (excludePatientId is int pid)
            {
                q = q.Where(p => p.Id != pid);
            }

            if (await q.AnyAsync(ct))
            {
                return "Un patient avec ce numéro de passeport existe déjà dans cet établissement.";
            }
        }

        return null;
    }

    private static string? NullIfEmpty(string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
