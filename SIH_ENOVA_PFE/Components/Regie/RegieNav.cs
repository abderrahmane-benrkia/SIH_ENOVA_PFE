namespace SIH_ENOVA_PFE.Components.Regie;

public static class RegieNav
{
    public const string Base = "/mod/regie";
    public const string Encaissements = "/mod/regie";
    public const string Transferts = "/mod/regie/transferts";
    public const string Receptions = "/mod/regie/receptions";
    public const string Remboursements = "/mod/regie/remboursements";
    public const string Versements = "/mod/regie/versements";

    public static bool IsInModule(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        path = path.TrimEnd('/');
        return path.Equals(Base, StringComparison.OrdinalIgnoreCase)
            || path.StartsWith(Base + "/", StringComparison.OrdinalIgnoreCase);
    }
}
