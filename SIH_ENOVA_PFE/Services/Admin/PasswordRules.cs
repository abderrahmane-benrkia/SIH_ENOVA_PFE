using SIH_ENOVA_PFE.Services.Auth;

namespace SIH_ENOVA_PFE.Services.Admin;

public static class PasswordRules
{
    public static bool IsReservedInitialPassword(string password) =>
        string.Equals(password, AuthSeedDefaults.DefaultNewUserPassword, StringComparison.Ordinal);

    /// <summary>Règles « fortes » : 8+ caractères, majuscule, minuscule, chiffre, symbole.</summary>
    public static bool IsStrong(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
        {
            return false;
        }

        var upper = false;
        var lower = false;
        var digit = false;
        var special = false;
        foreach (var c in password)
        {
            if (char.IsUpper(c)) upper = true;
            else if (char.IsLower(c)) lower = true;
            else if (char.IsDigit(c)) digit = true;
            else if (!char.IsWhiteSpace(c)) special = true;
        }

        return upper && lower && digit && special;
    }

    public static string RequirementsHint =>
        "Au moins 8 caractères, une majuscule, une minuscule, un chiffre et un symbole.";

    public static string ReservedInitialPasswordHint =>
        $"Le mot de passe « {AuthSeedDefaults.DefaultNewUserPassword} » est réservé à la première connexion ; choisissez un mot de passe personnel.";
}
