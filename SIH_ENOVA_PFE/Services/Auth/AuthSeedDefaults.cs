using SIH_ENOVA_PFE.Services.Security;

namespace SIH_ENOVA_PFE.Services.Auth;

/// <summary>Canonical passwords for seeded / bootstrap accounts (deterministic PBKDF2 salt).</summary>
public static class AuthSeedDefaults
{
    public const string AdminPassword = "Admin123!";
    public const string TestPassword = "Test123!";
    public const string MedPassword = "Med123!";
    public const string InfPassword = "Inf123!";
    public const string RegiePassword = "Regie123!";

    public static string AdminPasswordHash { get; } = PasswordHasher.HashForSeed(AdminPassword);
    public static string TestPasswordHash { get; } = PasswordHasher.HashForSeed(TestPassword);
    public static string MedPasswordHash { get; } = PasswordHasher.HashForSeed(MedPassword);
    public static string InfPasswordHash { get; } = PasswordHasher.HashForSeed(InfPassword);
    public static string RegiePasswordHash { get; } = PasswordHasher.HashForSeed(RegiePassword);
}
