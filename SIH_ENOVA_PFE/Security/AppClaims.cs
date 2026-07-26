namespace SIH_ENOVA_PFE.Security;

/// <summary>Claims session portail (complément Role / UserId). Valeurs synchrones avec <see cref="Models.HospitalOrgLabels"/>.</summary>
public static class AppClaims
{
    public const string HospitalUnitName = "HospitalUnitName";
    public const string HospitalUnitId = "HospitalUnitId";
    public const string PortalProfile = "PortalProfile";

    public const string ProfileAgentSaisie = "AgentSaisie";
    public const string ProfileRegie = "Regie";
    public const string ProfileAdministratifStandard = "AdministratifStandard";
    public const string ProfileNone = "None";

    /// <summary>Valeur "True" / "False" — changement de mot de passe obligatoire à la première connexion.</summary>
    public const string MustChangePassword = "MustChangePassword";

    /// <summary>Date d'expiration du mot de passe (ISO 8601 UTC).</summary>
    public const string PasswordExpiresAtUtc = "PasswordExpiresAtUtc";

    /// <summary>"True" si expiration dans les 10 prochains jours.</summary>
    public const string PasswordExpiringSoon = "PasswordExpiringSoon";

      /// <summary>Jours restants avant expiration (entier).</summary>
    public const string PasswordDaysRemaining = "PasswordDaysRemaining";

    /// <summary>"True" si l'utilisateur a déjà défini un mot de passe personnel (hors initial).</summary>
    public const string PasswordWasPreviouslySet = "PasswordWasPreviouslySet";

    /// <summary>Route normalisée d'un module attribué (répétable — une claim par module UserModules).</summary>
    public const string AssignedModuleRoute = "AssignedModuleRoute";
}
