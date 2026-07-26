namespace SIH_ENOVA_PFE.Models;

public static class PaymentMethods
{
    public const string Especes = "Espèces";
    public const string Carte = "Carte bancaire";
    public const string Cheque = "Chèque";
    public const string Virement = "Virement";

    public static IReadOnlyList<string> All { get; } = [Especes, Carte, Cheque, Virement];
}
