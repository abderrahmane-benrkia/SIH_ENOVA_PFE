namespace SIH_ENOVA_PFE.Services.Admin;

/// <summary>Politique de renouvellement : 3 mois, alerte 10 jours avant expiration.</summary>
public static class PasswordExpirationPolicy
{
    public const int MaxAgeDays = 90;
    public const int WarningDaysBeforeExpiry = 10;

    /// <summary>Cycle 90 jours : uniquement après un mot de passe personnel défini (pas à la 1ʳᵉ connexion).</summary>
    public static bool TracksPasswordAge(bool mustChangePassword, DateTime? passwordChangedAt) =>
        !mustChangePassword && passwordChangedAt.HasValue;

    public static DateTime GetExpiresAtUtc(DateTime passwordChangedAtUtc) =>
        passwordChangedAtUtc.AddDays(MaxAgeDays);

    public static PasswordExpirationStatus Evaluate(
        DateTime? passwordChangedAt,
        DateTime createdAt,
        bool mustChangePassword)
    {
        _ = createdAt;

        if (!TracksPasswordAge(mustChangePassword, passwordChangedAt))
        {
            return new PasswordExpirationStatus(
                IsExpired: false,
                IsExpiringSoon: false,
                DaysRemaining: null,
                ExpiresAtUtc: DateTime.UtcNow.AddDays(MaxAgeDays));
        }

        var expiresAt = GetExpiresAtUtc(passwordChangedAt!.Value);
        var now = DateTime.UtcNow;
        if (now >= expiresAt)
        {
            return new PasswordExpirationStatus(
                IsExpired: true,
                IsExpiringSoon: false,
                DaysRemaining: 0,
                ExpiresAtUtc: expiresAt);
        }

        var daysRemaining = (int)Math.Ceiling((expiresAt - now).TotalDays);
        var expiringSoon = daysRemaining <= WarningDaysBeforeExpiry;

        return new PasswordExpirationStatus(
            IsExpired: false,
            IsExpiringSoon: expiringSoon,
            DaysRemaining: daysRemaining,
            ExpiresAtUtc: expiresAt);
    }

    public static string FormatExpiryWarningMessage(int daysRemaining, DateTime expiresAtUtc)
    {
        var dateFr = expiresAtUtc.ToLocalTime().ToString("dd/MM/yyyy");
        return daysRemaining <= 1
            ? $"Votre mot de passe expire demain ({dateFr}). Renouvelez-le dans Paramètres."
            : $"Votre mot de passe expire dans {daysRemaining} jours ({dateFr}). Renouvelez-le dans Paramètres.";
    }
}

public readonly record struct PasswordExpirationStatus(
    bool IsExpired,
    bool IsExpiringSoon,
    int? DaysRemaining,
    DateTime ExpiresAtUtc);
