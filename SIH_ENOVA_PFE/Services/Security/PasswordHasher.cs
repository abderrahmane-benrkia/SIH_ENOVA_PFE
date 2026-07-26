using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Linq;

namespace SIH_ENOVA_PFE.Services.Security;

public static class PasswordHasher
{
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;

    /// <summary>Same crypto path for <see cref="Hash"/>, <see cref="HashForSeed"/>, and <see cref="Verify"/> — UTF-8 password bytes.</summary>
    public const string AlgorithmLabel =
        "PBKDF2-HMAC-SHA256 via Rfc2898DeriveBytes.Pbkdf2(UTF8 password bytes, ...); envelope PBKDF2$iterations$Base64(salt)$Base64(key)";

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        return HashInternal(password, salt);
    }

    // Used only for seeded accounts to keep migrations stable/deterministic.
    public static string HashForSeed(string password)
    {
        var salt = SHA256.HashData(Encoding.UTF8.GetBytes("SIH_ENOVA_PFE_ADMIN_SALT_v1")).Take(SaltSize).ToArray();
        return HashInternal(password, salt);
    }

    /// <summary>True when the value matches the custom PBKDF2 envelope.</summary>
    public static bool IsPbkdf2Envelope(string? passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            return false;
        }

        return TryParseEnvelopeStrict(passwordHash.Trim(), out _, out _, out _, out _, out _) == Pbkdf2ParseResult.Ok;
    }

    /// <summary>Safe short hint when full envelope must not be logged.</summary>
    public static string DescribeStoredHashForLog(string? passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            return "empty";
        }

        var t = passwordHash.Trim();
        if (TryParseEnvelopeStrict(t, out var iter, out _, out _, out _, out _) == Pbkdf2ParseResult.Ok)
        {
            return $"pbkdf2_len_{t.Length}_iter_{iter}";
        }

        var parts = t.Split('$', StringSplitOptions.RemoveEmptyEntries);
        return $"non_pbkdf2_segments_{parts.Length}_len_{t.Length}";
    }

    /// <summary>
    /// Custom format: <c>PBKDF2$iterations$base64salt$base64key</c>.
    /// Recomputes with the same UTF-8 byte derivation path as <see cref="HashInternal"/>.
    /// </summary>
    public static bool Verify(string? password, string? passwordHash)
    {
        password ??= string.Empty;
        var stored = passwordHash?.Trim();
        if (string.IsNullOrEmpty(stored))
        {
            return false;
        }

        if (TryParseEnvelopeStrict(stored, out var iterations, out var salt, out var expected, out _, out _) != Pbkdf2ParseResult.Ok)
        {
            return false;
        }

        var passwordBytes = Encoding.UTF8.GetBytes(password);
        var actual = Rfc2898DeriveBytes.Pbkdf2(
            passwordBytes,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            expected.Length);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private enum Pbkdf2ParseResult
    {
        Ok,
        BadSegmentCount,
        BadAlgorithm,
        BadIterations,
        BadBase64,
        EmptyMaterial,
    }

    private static Pbkdf2ParseResult TryParseEnvelopeStrict(
        string stored,
        out int iterations,
        out byte[] salt,
        out byte[] expected,
        out string? saltSeg,
        out string? keySeg)
    {
        iterations = 0;
        salt = Array.Empty<byte>();
        expected = Array.Empty<byte>();
        saltSeg = null;
        keySeg = null;

        var parts = stored.Split('$', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 4)
        {
            return Pbkdf2ParseResult.BadSegmentCount;
        }

        var alg = parts[0].Trim();
        var iterPart = parts[1].Trim();
        saltSeg = parts[2].Trim();
        keySeg = parts[3].Trim();

        if (!string.Equals(alg, "PBKDF2", StringComparison.OrdinalIgnoreCase))
        {
            return Pbkdf2ParseResult.BadAlgorithm;
        }

        if (!int.TryParse(iterPart, NumberStyles.Integer, CultureInfo.InvariantCulture, out iterations) || iterations <= 0)
        {
            return Pbkdf2ParseResult.BadIterations;
        }

        try
        {
            salt = Convert.FromBase64String(saltSeg);
            expected = Convert.FromBase64String(keySeg);
        }
        catch
        {
            return Pbkdf2ParseResult.BadBase64;
        }

        if (salt.Length == 0 || expected.Length == 0)
        {
            return Pbkdf2ParseResult.EmptyMaterial;
        }

        return Pbkdf2ParseResult.Ok;
    }

    private static string HashInternal(string password, byte[] salt)
    {
        var passwordBytes = Encoding.UTF8.GetBytes(password);
        var key = Rfc2898DeriveBytes.Pbkdf2(passwordBytes, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
        return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
    }
}
