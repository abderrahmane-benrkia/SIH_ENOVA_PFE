namespace SIH_ENOVA_PFE.Services.Admin;

public static class PasswordRules
{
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
}
