namespace SIH_ENOVA_PFE.Models;

public static class InterEtabTransferUrgencyLevels
{
    public const string CasStandard = "CasStandard";
    public const string CasGrave = "CasGrave";

    /// <summary>Compatibilité données anciennes.</summary>
    public const string CasFroid = "CasFroid";
    public const string CasUrgent = "CasUrgent";

    public static readonly string[] All = [CasStandard, CasGrave];

    public static string Normalize(string? level) =>
        level is CasGrave or CasUrgent ? CasGrave : CasStandard;

    public static string Label(string level) => Normalize(level) switch
    {
        CasGrave => "Cas grave",
        _ => "Cas standard",
    };

    public static bool IsGrave(string? level) => Normalize(level) == CasGrave;
}

public static class InterEtabAccompanyingRoles
{
    public const string AideSoignantService = "AideSoignantService";
    public const string InfirmierService = "InfirmierService";
    public const string AnesthesisteBloc = "AnesthesisteBloc";

    public static string ForUrgency(string urgencyLevel) =>
        InterEtabTransferUrgencyLevels.IsGrave(urgencyLevel)
            ? AnesthesisteBloc
            : AideSoignantService;

    public static string Label(string role) => role switch
    {
        AideSoignantService => "Aide-soignant du service",
        InfirmierService => "Infirmier(ère) du service",
        AnesthesisteBloc => "Anesthésiste du bloc opératoire",
        _ => role,
    };

    public static string LabelForUserRole(string roleName) => roleName switch
    {
        "AideSoignant" => "Aide-soignant",
        "Infirmier" or "InfirmierChef" => "Infirmier(ère)",
        _ => roleName,
    };
}

public static class RbacAideSoignant
{
    public const string RoleName = "AideSoignant";
}
