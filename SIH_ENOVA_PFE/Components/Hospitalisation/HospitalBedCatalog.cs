namespace SIH_ENOVA_PFE.Components.Hospitalisation;

/// <summary>Référentiel lits/chambres (aligné maquettes Enova).</summary>
public static class HospitalBedCatalog
{
    public const string NonDefini = "<< Non défini >>";

    public sealed record RoomOption(string Code, string Label);

    public sealed record BedOption(string BedCode, string BedLabel, string RoomCode, string RoomLabel);

    public static readonly IReadOnlyList<RoomOption> Rooms =
    [
        new("CH1", "Chambre d'hospitalisation 1"),
        new("CH2", "Chambre d'hospitalisation 2"),
        new("CH3", "Chambre d'hospitalisation 3"),
        new("GREFFE", "Salle pour greffe"),
    ];

    public static readonly IReadOnlyList<BedOption> Beds =
    [
        new("3", "Lit 3", "CH1", "Chambre d'hospitalisation 1"),
        new("4", "Lit 4", "GREFFE", "Salle pour greffe"),
        new("5", "Lit 5", "GREFFE", "Salle pour greffe"),
        new("6", "Lit 6", "CH2", "Chambre d'hospitalisation 2"),
        new("7", "Lit 7", "CH3", "Chambre d'hospitalisation 3"),
    ];

    public static string RoomLabel(string? roomCode) =>
        Rooms.FirstOrDefault(r => r.Code == roomCode)?.Label ?? roomCode ?? NonDefini;

    public static IEnumerable<BedOption> BedsForRoom(string? roomCode) =>
        string.IsNullOrWhiteSpace(roomCode)
            ? Beds
            : Beds.Where(b => b.RoomCode == roomCode);
}
