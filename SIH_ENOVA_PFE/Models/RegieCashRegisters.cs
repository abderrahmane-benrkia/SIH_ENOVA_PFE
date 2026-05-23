namespace SIH_ENOVA_PFE.Models;

public static class RegieCashRegisters
{
    public const string CentraleMereEnfant = "Centrale hôpital Mère enfant";
    public const string CentraleSpecialites = "Caisse centrale hôpital spécialités";
    public const string Principale = "Caisse principale";

    public static IReadOnlyList<string> All { get; } =
    [
        CentraleMereEnfant,
        CentraleSpecialites,
        Principale,
    ];
}
