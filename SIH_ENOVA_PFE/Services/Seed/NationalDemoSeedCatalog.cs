using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Seed;

internal static class NationalDemoSeedCatalog
{
    public const string DemoPatientMarker = "ESANTE_DEMO_V1";
    public const string DemoAdmissionMarker = "ESANTE_DEMO_ADM";

    public static readonly string[] ExtendedServiceNames =
    [
        "Cardiologie",
        "Pédiatrie",
        "Gynécologie",
        "Réanimation",
    ];

    public static readonly (string Service, string Unit)[] ExtendedUnits =
    [
        ("Médecine", "Chambre A"),
        ("Médecine", "Chambre B"),
        ("Médecine", "Soins Intensifs"),
        ("Médecine", "Post-opératoire"),
        ("Cardiologie", "Consultation cardiologie"),
        ("Cardiologie", "Unité coronarienne"),
        ("Pédiatrie", "Consultation pédiatrique"),
        ("Pédiatrie", "Hospitalisation pédiatrique"),
        ("Gynécologie", "Consultation gynécologie"),
        ("Gynécologie", "Maternité clinique"),
        ("Réanimation", "Réanimation médicale"),
        ("Réanimation", "Réanimation chirurgicale"),
        ("Urgences", "Accueil urgences"),
        ("Urgences", "Observation courte"),
    ];

    public static readonly EtablissementSeed[] Establishments =
    [
        new("HP_OUJDA", "Hôpital Provincial d'Oujda", "Oujda", "HP", "Avenue Mohammed V, Oujda", "36"),
        new("CHU_FES", "CHU Hassan II de Fès", "Fès", "CHU", "Route Sidi Harazem, Fès", "35"),
        new("H_RABAT", "Hôpital Militaire Instruction Rabat", "Rabat", "Hôpital", "Avenue Allal Ben Abdellah, Rabat", "37"),
        new("CHU_TNG", "CHU Mohammed VI Tanger", "Tanger", "CHU", "Route de Rabat, Tanger", "39"),
        new("CHU_CASA", "CHU Ibn Rochd Casablanca", "Casablanca", "CHU", "Rue Lahbabi, Casablanca", "22"),
        new("CHU_MARR", "CHU Mohammed VI Marrakech", "Marrakech", "CHU", "Avenue Ibn Sina, Marrakech", "24"),
        new("HP_AGA", "Hôpital Hassan II Agadir", "Agadir", "HP", "Boulevard Hassan II, Agadir", "28"),
        new("CHU_MEKN", "CHU Moulay Ismail Meknès", "Meknès", "CHU", "Route de Fès, Meknès", "35"),
        new("HP_NADOR", "Hôpital Al Hassani Nador", "Nador", "HP", "Avenue Ennakhil, Nador", "36"),
        new("HP_TET", "Hôpital Saniat Rmel Tétouan", "Tétouan", "HP", "Avenue Saniat Rmel, Tétouan", "39"),
        new("HP_ELJAD", "Hôpital Farhat Hached El Jadida", "El Jadida", "HP", "Route de Casablanca, El Jadida", "23"),
        new("HP_KEN", "Hôpital Provincial Kénitra", "Kénitra", "HP", "Avenue Mohamed Diouri, Kénitra", "37"),
        new("HP_SAFI", "Hôpital Mohammed V Safi", "Safi", "HP", "Quartier Industriel, Safi", "24"),
        new("HP_BM", "Hôpital Provincial Béni Mellal", "Béni Mellal", "HP", "Avenue Hassan II, Béni Mellal", "23"),
        new("HP_ERR", "Hôpital Provincial Errachidia", "Errachidia", "HP", "Avenue Moulay Ali Cherif, Errachidia", "35"),
        new("HP_OUZ", "Hôpital Provincial Ouarzazate", "Ouarzazate", "HP", "Avenue Mohammed VI, Ouarzazate", "24"),
        new("HP_HOC", "Hôpital Mohammed V Al Hoceima", "Al Hoceima", "HP", "Avenue des FAR, Al Hoceima", "39"),
        new("HP_DAK", "Hôpital Régional Dakhla", "Dakhla", "HP", "Avenue El Wahda, Dakhla", "28"),
        new("HP_LAY", "Hôpital Laâyoune", "Laâyoune", "HP", "Avenue Smara, Laâyoune", "28"),
    ];

    public static readonly HashSet<string> CanonicalEstablishmentCodes =
        Establishments.Select(e => e.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);

    public static readonly (string Code, string Label, decimal Price, string ServiceName)[] PrestationTemplates =
    [
        ("CONS-GEN", "Consultation médecine générale", 180m, "Médecine"),
        ("CONS-CARD", "Consultation cardiologie", 300m, "Cardiologie"),
        ("CONS-PED", "Consultation pédiatrique", 220m, "Pédiatrie"),
        ("CONS-GYN", "Consultation gynécologie", 250m, "Gynécologie"),
        ("BIO-NFS", "Numération formule sanguine", 120m, "Laboratoire"),
        ("BIO-GLY", "Glycémie à jeun", 45m, "Laboratoire"),
        ("BIO-UREE", "Urée / créatinine", 90m, "Laboratoire"),
        ("BIO-IONO", "Ionogramme sanguin", 110m, "Laboratoire"),
        ("RAD-RX", "Radiographie standard", 150m, "Radiologie"),
        ("RAD-ECHO", "Échographie abdominale", 450m, "Radiologie"),
        ("RAD-TDM", "Scanner thoraco-abdominal", 1800m, "Radiologie"),
        ("RAD-IRM", "IRM cérébrale", 2200m, "Radiologie"),
        ("SOIN-PAN", "Pansement simple", 80m, "Médecine"),
        ("SOIN-PER", "Perfusion IV 24h", 320m, "Médecine"),
        ("HOSP-JOUR", "Hospitalisation journée", 850m, "Médecine"),
        ("HOSP-NUIT", "Hospitalisation nuit", 1200m, "Médecine"),
        ("URG-ACC", "Passage urgences", 350m, "Urgences"),
        ("PHAR-ANT", "Antibiotique (amoxicilline)", 65m, "Pharmacie"),
        ("PHAR-ANTID", "Antalgique (paracétamol)", 35m, "Pharmacie"),
        ("BLOC-INT", "Intervention chirurgicale ambulatoire", 4500m, "Chirurgie"),
    ];

    public static readonly string[] MaleFirstNames =
    [
        "Mohamed", "Youssef", "Ahmed", "Hassan", "Omar", "Karim", "Rachid", "Khalid", "Amine", "Mehdi",
    ];

    public static readonly string[] FemaleFirstNames =
    [
        "Fatima", "Aicha", "Khadija", "Sanae", "Nadia", "Salma", "Imane", "Houda", "Zineb", "Meriem",
    ];

    public static readonly string[] LastNames =
    [
        "Alaoui", "Benali", "Chakir", "El Amrani", "Fassi", "Idrissi", "Lahlou", "Mansouri", "Ouazzani", "Tazi",
        "Berrada", "Cherkaoui", "Hajji", "Kettani", "Lamrani", "Naciri", "Rami", "Sefrioui", "Ziani", "Bennani",
    ];

    public static readonly string[] BloodGroups = ["A+", "A-", "B+", "B-", "AB+", "O+", "O-"];

    public static readonly string[] Insurers = ["CNSS", "AMO", "RAMED", "Payant direct", "Mutuelle"];

    internal sealed record EtablissementSeed(
        string Code,
        string Name,
        string City,
        string Type,
        string Address,
        string PhoneArea);

    internal sealed record StaffTemplate(
        string UsernameSuffix,
        int RoleId,
        string FirstName,
        string LastName,
        string ServiceName,
        string UnitName,
        string PasswordHashKey,
        string? Specialty = null);

    public static StaffTemplate[] StaffForEtab(string code) =>
    [
        new("admin", 1, "Admin", $"Local {code}", "Administration", "Unité Centrale", "admin"),
        new("med1", 3, "Dr. Karim", "Bennani", "Médecine", "Consultation", "med", "Médecine générale"),
        new("med2", 3, "Dr. Salma", "Alaoui", "Cardiologie", "Consultation cardiologie", "med", "Cardiologie"),
        new("medurg", 3, "Dr. Rachid", "Mansouri", "Urgences", "Accueil urgences", "med", "Urgences"),
        new("infchef", 4, "Nadia", "Chakir", "Médecine", "Hospitalisation", "inf"),
        new("inf1", 5, "Youssef", "Idrissi", "Médecine", "Chambre A", "inf"),
        new("inf2", 5, "Houda", "Lahlou", "Urgences", "Accueil urgences", "inf"),
        new("agent", 2, "Hassan", "Ouazzani", HospitalOrgLabels.SaaServiceDisplayName, HospitalOrgLabels.SaaUnitSaa, "regie"),
        new("regie", 2, "Meriem", "Tazi", HospitalOrgLabels.SaaServiceDisplayName, HospitalOrgLabels.SaaUnitRegie, "regie"),
        new("fact", 2, "Khalid", "Naciri", HospitalOrgLabels.SaaServiceDisplayName, HospitalOrgLabels.SaaUnitRecouvrement, "regie"),
        new("pharma", 7, "Imane", "Fassi", "Pharmacie", "Stock", "regie"),
        new("chauff", 2, "Omar", "Benali", "Urgences", "Accueil urgences", "regie"),
    ];

    public static string UsernameFor(string code, string suffix) =>
        $"{suffix}_{code.ToLowerInvariant()}";
}
