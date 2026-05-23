namespace SIH_ENOVA_PFE.Components.Hospitalisation;

public sealed record HospitalTransfusionMeta(
    string? BagNumber = null,
    string? ExpiryDate = null,
    string? BloodGroup = null,
    string? Rhesus = null,
    string? Phenotype = null,
    string? AuthorizedBy = null,
    string? PerformedBy = null,
    string? Details = null);

public static class HospitalTransfusionNotes
{
    public static string Format(HospitalTransfusionMeta meta)
    {
        var parts = new List<string>();
        Add(parts, "Poche", meta.BagNumber);
        Add(parts, "Expiry", meta.ExpiryDate);
        Add(parts, "Groupe", meta.BloodGroup);
        Add(parts, "Rhesus", meta.Rhesus);
        Add(parts, "Phenotype", meta.Phenotype);
        Add(parts, "Autorise", meta.AuthorizedBy);
        Add(parts, "Realise", meta.PerformedBy);
        Add(parts, "Details", meta.Details);
        return string.Join("|", parts);
    }

    public static HospitalTransfusionMeta Parse(string? notes)
    {
        var meta = new HospitalTransfusionMeta();
        if (string.IsNullOrWhiteSpace(notes))
        {
            return meta;
        }

        if (notes.StartsWith("Poche ", StringComparison.OrdinalIgnoreCase) && !notes.Contains('='))
        {
            return new HospitalTransfusionMeta(BagNumber: notes["Poche ".Length..].Trim());
        }

        foreach (var segment in notes.Split('|', StringSplitOptions.RemoveEmptyEntries))
        {
            var eq = segment.IndexOf('=');
            if (eq <= 0)
            {
                continue;
            }

            var key = segment[..eq].Trim();
            var value = segment[(eq + 1)..].Trim();
            switch (key.ToUpperInvariant())
            {
                case "POCHE": meta = meta with { BagNumber = value }; break;
                case "EXPIRY": meta = meta with { ExpiryDate = value }; break;
                case "GROUPE": meta = meta with { BloodGroup = value }; break;
                case "RHESUS": meta = meta with { Rhesus = value }; break;
                case "PHENOTYPE": meta = meta with { Phenotype = value }; break;
                case "AUTORISE": meta = meta with { AuthorizedBy = value }; break;
                case "REALISE": meta = meta with { PerformedBy = value }; break;
                case "DETAILS": meta = meta with { Details = value }; break;
            }
        }

        return meta;
    }

    public static string DisplayBloodGroup(string? patientBloodGroup, HospitalTransfusionMeta meta)
    {
        if (!string.IsNullOrWhiteSpace(patientBloodGroup))
        {
            return patientBloodGroup;
        }

        var g = meta.BloodGroup;
        var r = meta.Rhesus;
        if (string.IsNullOrWhiteSpace(g) && string.IsNullOrWhiteSpace(r))
        {
            return "—";
        }

        return string.IsNullOrWhiteSpace(r) ? g! : $"{g} / {r}";
    }

    private static void Add(List<string> parts, string key, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            parts.Add($"{key}={value.Trim()}");
        }
    }
}
