namespace SIH_ENOVA_PFE.Security;

/// <summary>Politiques d’autorisation transverses.</summary>
public static class AuthPolicies
{
    /// <summary>Modules retirés du périmètre produit (aucun accès).</summary>
    public const string LegacyModulesRetired = nameof(LegacyModulesRetired);
}
