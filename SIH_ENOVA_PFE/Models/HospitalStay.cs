using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

/// <summary>Séjour d'hospitalisation lié à une admission administrative.</summary>
public class HospitalStay
{
    public int Id { get; set; }

    public int EtablissementId { get; set; }
    public Etablissement? Etablissement { get; set; }

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public int PatientAdmissionId { get; set; }
    public PatientAdmission? PatientAdmission { get; set; }

    public int ServiceHospitalId { get; set; }
    public ServiceHospital? ServiceHospital { get; set; }

    public int HospitalUnitId { get; set; }
    public HospitalUnit? HospitalUnit { get; set; }

    [Required]
    [MaxLength(40)]
    public string RoomCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string BedCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string HospitalizationType { get; set; } = "Médical";

    [Required]
    [MaxLength(500)]
    public string Motif { get; set; } = string.Empty;

    public DateTime EntryDateUtc { get; set; }

    public DateTime? ExpectedDischargeDateUtc { get; set; }

    public DateTime? ActualDischargeDateUtc { get; set; }

    /// <summary>Active, Discharged, Cancelled.</summary>
    [Required]
    [MaxLength(40)]
    public string Status { get; set; } = "Active";

    public int? TreatingDoctorId { get; set; }
    public Doctor? TreatingDoctor { get; set; }

    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<HospitalStayMovement> Movements { get; set; } = new List<HospitalStayMovement>();

    public ICollection<HospitalObservation> Observations { get; set; } = new List<HospitalObservation>();

    public ICollection<HospitalPrescription> Prescriptions { get; set; } = new List<HospitalPrescription>();

    public ICollection<HospitalBiologyOrder> BiologyOrders { get; set; } = new List<HospitalBiologyOrder>();

    public ICollection<HospitalTransfusion> Transfusions { get; set; } = new List<HospitalTransfusion>();

    public HospitalDischargeSummary? DischargeSummary { get; set; }

    public ICollection<VehicleMission> AmbulanceMissions { get; set; } = new List<VehicleMission>();
}
