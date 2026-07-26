namespace SIH_ENOVA_PFE.Models;

/// <summary>Type de pièce d'identité du patient (CIN marocaine optionnelle).</summary>
public static class PatientIdentityTypes
{
    public const string CinMarocaine = "CinMarocaine";
    public const string Passport = "Passport";
    public const string TutorCin = "TutorCin";
    public const string ProvisionalEmergency = "ProvisionalEmergency";

    public static readonly IReadOnlyList<string> All =
    [
        CinMarocaine,
        Passport,
        TutorCin,
        ProvisionalEmergency,
    ];

    public static string Label(string? type) => (type ?? CinMarocaine) switch
    {
        CinMarocaine => "CIN marocaine",
        Passport => "Passeport / pièce étrangère",
        TutorCin => "CIN du tuteur (mineur)",
        ProvisionalEmergency => "Identité provisoire (urgence)",
        _ => "Identité",
    };

    public static string Normalize(string? type) =>
        All.Contains(type ?? string.Empty, StringComparer.Ordinal)
            ? type!
            : CinMarocaine;
}
