using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Patients;

public sealed class PatientSearchFilters
{
    public string? Ipp { get; set; }
    public string? Cin { get; set; }
    public string? Nom { get; set; }
    public string? Prenom { get; set; }
    public string? Sexe { get; set; }
    public DateOnly? DateNaissance { get; set; }
    public string? Telephone { get; set; }
    public string? Ville { get; set; }

    /// <summary>Limiter au périmètre local : propriétaire HP courant + dossiers importés manuellement.</summary>
    public bool IntraEtablissement { get; set; } = true;

    /// <summary>Recherche hors périmètre local (critères obligatoires, badge / import).</summary>
    public bool InterEtablissement { get; set; }
}

public sealed class PatientListItemDto
{
    public int Id { get; set; }
    public string? Ipp { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string? Phone { get; set; }
    public string? City { get; set; }
    public int EtablissementId { get; set; }
    public string EtablissementName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    /// <summary>Dossier créé dans cet établissement.</summary>
    public bool IsPrimaryOwner { get; set; }

    /// <summary>Dossier accessible localement (propriétaire ou import).</summary>
    public bool IsVisibleLocally { get; set; }

    /// <summary>Patient principal dans un autre établissement et pas encore importé localement.</summary>
    public bool ShowForeignBadge { get; set; }

    /// <summary>Dossier importé localement (partage manuel) — propriétaire dans un autre HP.</summary>
    public bool ShowImportedBadge { get; set; }

    public string? ForeignEtablissementName { get; set; }
}

public sealed class PatientSearchPageResult
{
    public IReadOnlyList<PatientListItemDto> Items { get; init; } = Array.Empty<PatientListItemDto>();
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public string? ContextMessage { get; init; }
}

public sealed class PatientDetailDto
{
    public int Id { get; set; }
    public string? Ipp { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Cin { get; set; }
    public string IdentityType { get; set; } = PatientIdentityTypes.CinMarocaine;
    public string? IdentityReference { get; set; }
    public string IdentityDisplay { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public int AgeYears { get; set; }
    public string? Nationality { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? Insurance { get; set; }
    public string? Organisme { get; set; }
    public string? DebtorType { get; set; }

    /// <summary>Profil débiteur par défaut (préremplissage admissions).</summary>
    public string? DefaultDebtorType { get; set; }
    public string? DefaultConvention { get; set; }
    public string? DefaultOrganisme { get; set; }
    public string? DefaultNumeroImmatriculation { get; set; }
    public string? DefaultAssureNom { get; set; }
    public string? Notes { get; set; }
    public string? Commentaire { get; set; }
    public string? Allergies { get; set; }
    public string? ChronicDiseases { get; set; }
    public string? PhotoPath { get; set; }
    public int EtablissementId { get; set; }
    public string EtablissementName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool CanImportLocally { get; set; }
    public string? ForeignEtablissementLabel { get; set; }
}

public sealed class PatientCinCheckResult
{
    public bool Exists { get; init; }
    public int? PatientId { get; init; }
    public string? PatientFullName { get; init; }
    public string? Ipp { get; init; }
}
