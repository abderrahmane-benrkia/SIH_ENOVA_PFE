using SIH_ENOVA_PFE.Services.Prestations;

namespace SIH_ENOVA_PFE.Services.Admissions;

public sealed class PatientAdmissionListDto
{
    public int Id { get; init; }
    public string AdmissionNumber { get; init; } = string.Empty;
    public DateOnly RealAdmissionDate { get; init; }
    public string ServiceName { get; init; } = string.Empty;
    public string UnitName { get; init; } = string.Empty;
    /// <summary>Libellé débiteur + organisme / convention si présents.</summary>
    public string DebtorDisplay { get; init; } = string.Empty;
    public string DoctorSummary { get; init; } = string.Empty;
    public string AdmissionStatus { get; init; } = string.Empty;

    /// <summary>Champs additionnels pour filtrage / exports.</summary>
    public string TypeAdmission { get; init; } = string.Empty;
    public string MotifAdmission { get; init; } = string.Empty;
    public decimal TotalPatient { get; init; }
    public decimal TotalOrganisme { get; init; }
    public decimal TotalGlobal { get; init; }
    public string PaymentStatus { get; init; } = string.Empty;
}

public sealed class PatientAdmissionDetailDto
{
    public int Id { get; init; }
    public string AdmissionNumber { get; init; } = string.Empty;
    public DateOnly RealAdmissionDate { get; init; }
    public string AdmissionStatus { get; init; } = string.Empty;
    public string ServiceName { get; init; } = string.Empty;
    public string UnitName { get; init; } = string.Empty;
    public string MotifAdmission { get; init; } = string.Empty;
    public string TypeAdmission { get; init; } = string.Empty;
    public string? TreatingDoctorName { get; init; }
    public string? PrescriberDoctorName { get; init; }
    public string DebtorCategory { get; init; } = string.Empty;
    public string DebtorCategoryLabel { get; init; } = string.Empty;
    public string? Convention { get; init; }
    public string? Organisme { get; init; }
    public string? NumeroImmatriculation { get; init; }
    public string? AssureNom { get; init; }
    public string? Commentaire { get; init; }
    public decimal TotalPatient { get; init; }
    public decimal TotalOrganisme { get; init; }
    public decimal TotalGlobal { get; init; }
    public string PaymentStatus { get; init; } = string.Empty;
    public string? OperatorName { get; init; }
    public bool ForfaitApplied { get; init; }
    public DateTime? ForfaitAppliedAt { get; init; }
    public DateTime CreatedAt { get; init; }
    public IReadOnlyList<AdmissionPrestationLineDto> Prestations { get; init; } = Array.Empty<AdmissionPrestationLineDto>();
}

public sealed class ServiceHospitalOptionDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public sealed class HospitalUnitOptionDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int ServiceHospitalId { get; init; }
}

public sealed class DoctorOptionDto
{
    public int Id { get; init; }
    public string DisplayName { get; init; } = string.Empty;
    public int ServiceHospitalId { get; init; }
}
