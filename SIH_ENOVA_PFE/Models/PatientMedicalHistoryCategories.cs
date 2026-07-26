namespace SIH_ENOVA_PFE.Models;

public static class PatientMedicalHistoryCategories
{
    public const string Medical = "Medical";
    public const string Surgical = "Surgical";
    public const string Allergy = "Allergy";
    public const string ChronicDisease = "ChronicDisease";
    public const string FamilyHistory = "FamilyHistory";
    public const string Treatment = "Treatment";
    public const string ClinicalNote = "ClinicalNote";

    public static readonly string[] All =
    [
        Medical,
        Surgical,
        Allergy,
        ChronicDisease,
        FamilyHistory,
        Treatment,
        ClinicalNote,
    ];

    public static string Label(string category) => category switch
    {
        Medical => "Antécédent médical",
        Surgical => "Antécédent chirurgical",
        Allergy => "Allergie",
        ChronicDisease => "Maladie chronique",
        FamilyHistory => "Antécédent familial",
        Treatment => "Traitement en cours",
        ClinicalNote => "Note clinique importante",
        _ => category,
    };
}

public static class PatientMedicalHistoryStatuses
{
    public const string Active = "Active";
    public const string Resolved = "Resolved";
    public const string Inactive = "Inactive";

    public static string Label(string status) => status switch
    {
        Active => "Actif",
        Resolved => "Résolu",
        Inactive => "Inactif",
        _ => status,
    };
}

public static class PatientClinicalRecordTypes
{
    public const string Bilan = "Bilan";
    public const string ExamResult = "ExamResult";
    public const string Document = "Document";
    public const string ChronicFollowUp = "ChronicFollowUp";

    public static string Label(string type) => type switch
    {
        Bilan => "Bilan médical",
        ExamResult => "Résultat d'examen",
        Document => "Document médical",
        ChronicFollowUp => "Suivi chronique",
        _ => type,
    };
}
