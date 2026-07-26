namespace SIH_ENOVA_PFE.Security;

/// <summary>Politiques d’autorisation transverses.</summary>
public static class AuthPolicies
{
    /// <summary>Modules retirés du périmètre produit (aucun accès).</summary>
    public const string LegacyModulesRetired = nameof(LegacyModulesRetired);

    /// <summary>Module Régie — rôle Regisseur/admins ou module /mod/regie attribué en base.</summary>
    public const string RegieModuleAccess = nameof(RegieModuleAccess);

    /// <summary>Module Parc Automobile — rôles métier ou module /mod/park-auto attribué en base.</summary>
    public const string ParkAutoModuleAccess = nameof(ParkAutoModuleAccess);

    /// <summary>Transferts entrants — SAA destination ou admins.</summary>
    public const string InterEtabTransferModuleAccess = nameof(InterEtabTransferModuleAccess);
}
