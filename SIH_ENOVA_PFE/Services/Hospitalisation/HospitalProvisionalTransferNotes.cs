namespace SIH_ENOVA_PFE.Services.Hospitalisation;

public static class HospitalProvisionalTransferNotes
{
    private const string Prefix = "PROV";
    private const string EndPrefix = "END";

    public static string FormatStart(int fromUnitId, int toUnitId, string motif, string? clinicalSummary)
    {
        return string.Join("|",
            Prefix,
            $"fromUnit={fromUnitId}",
            $"toUnit={toUnitId}",
            Escape(motif),
            Escape(clinicalSummary ?? string.Empty));
    }

    public static string FormatEnd(string motif, string? clinicalSummary) =>
        string.Join("|", EndPrefix, Escape(motif), Escape(clinicalSummary ?? string.Empty));

    public static (int FromUnitId, int ToUnitId, string Motif, string Summary)? TryParseStart(string? notes)
    {
        if (string.IsNullOrWhiteSpace(notes) || !notes.StartsWith(Prefix + "|", StringComparison.Ordinal))
        {
            return null;
        }

        var parts = notes.Split('|');
        if (parts.Length < 5)
        {
            return null;
        }

        var fromUnit = ParseIntPart(parts[1]);
        var toUnit = ParseIntPart(parts[2]);
        if (fromUnit is null || toUnit is null)
        {
            return null;
        }

        return (fromUnit.Value, toUnit.Value, Unescape(parts[3]), Unescape(parts[4]));
    }

    public static ProvisionalTransferViewState? ResolveState(IReadOnlyList<HospitalStayMovementDto> movements)
    {
        if (movements.Count == 0)
        {
            return null;
        }

        var ordered = movements.OrderBy(m => m.OccurredAtUtc).ToList();
        var lastStart = ordered.LastOrDefault(m =>
            string.Equals(m.MovementType, "ProvisionalTransfer", StringComparison.OrdinalIgnoreCase));
        if (lastStart is null)
        {
            return null;
        }

        var lastEnd = ordered.LastOrDefault(m =>
            string.Equals(m.MovementType, "ProvisionalTransferEnd", StringComparison.OrdinalIgnoreCase));
        if (lastEnd is not null && lastEnd.OccurredAtUtc >= lastStart.OccurredAtUtc)
        {
            return null;
        }

        var parsed = TryParseStart(lastStart.Notes);
        return new ProvisionalTransferViewState(
            true,
            lastStart.FromServiceName ?? "—",
            lastStart.ToServiceName ?? "—",
            lastStart.FromRoomCode,
            lastStart.FromBedCode,
            lastStart.ToRoomCode,
            lastStart.ToBedCode,
            parsed?.Motif,
            parsed?.Summary,
            lastStart.OccurredAtUtc);
    }

    private static int? ParseIntPart(string segment)
    {
        var eq = segment.IndexOf('=');
        if (eq < 0 || !int.TryParse(segment[(eq + 1)..], out var id))
        {
            return null;
        }

        return id;
    }

    private static string Escape(string value) => value.Replace("|", "¦").Replace("\r", " ").Replace("\n", " ");

    private static string Unescape(string value) => value.Replace("¦", "|");
}

public sealed record ProvisionalTransferViewState(
    bool IsActive,
    string OriginServiceName,
    string DestinationServiceName,
    string? OriginRoom,
    string? OriginBed,
    string? DestinationRoom,
    string? DestinationBed,
    string? Motif,
    string? ClinicalSummary,
    DateTime StartedAtUtc);
