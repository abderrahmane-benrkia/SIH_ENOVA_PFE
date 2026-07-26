namespace SIH_ENOVA_PFE.Models;

public static class FactureStatuses
{
    public const string Brouillon = "Brouillon";
    public const string Generee = "Générée";
    public const string PayeePartiellement = "PayéePartiellement";
    public const string Payee = "Payée";
    public const string Annulee = "Annulée";

    public static readonly string[] BlockingGeneration =
    [
        Generee,
        PayeePartiellement,
        Payee,
    ];

    public static bool BlocksNewGeneration(string? status)
    {
        var s = (status ?? string.Empty).Trim();
        return BlockingGeneration.Contains(s, StringComparer.Ordinal);
    }
}
