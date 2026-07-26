using System.ComponentModel.DataAnnotations;

namespace SIH_ENOVA_PFE.Models;

public static class InterEtabTransferAttachmentCategories
{
    public const string Pdf = "Pdf";
    public const string Scanner = "Scanner";
    public const string Radiology = "Radiology";
    public const string MedicalReport = "MedicalReport";

    public static readonly string[] All = [Pdf, Scanner, Radiology, MedicalReport];

    public static string Label(string category) => category switch
    {
        Pdf => "PDF",
        Scanner => "Scanner",
        Radiology => "Radiologie",
        MedicalReport => "Compte-rendu médical",
        _ => category,
    };
}

/// <summary>Pièce jointe optionnelle liée à une demande de transfert inter-établissement.</summary>
public class InterEtabTransferAttachment
{
    public int Id { get; set; }

    public int TransferId { get; set; }
    public PatientInterEtabTransfer? Transfer { get; set; }

    [Required]
    [MaxLength(40)]
    public string Category { get; set; } = InterEtabTransferAttachmentCategories.Pdf;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(260)]
    public string? FileName { get; set; }

    /// <summary>Chemin relatif sous wwwroot (ex. /uploads/transferts/12/3_abc.pdf).</summary>
    [MaxLength(300)]
    public string? RelativePath { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public int? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
}
