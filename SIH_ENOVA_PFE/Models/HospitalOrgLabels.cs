namespace SIH_ENOVA_PFE.Models;



/// <summary>

/// Libellés officiels et reconnaissance des services / unités / rôles (y compris valeurs historiques en base).

/// </summary>

public static class HospitalOrgLabels

{

    public const string SaaServiceDisplayName = "Service d'Accueil et Admission (SAA)";



    public const string SaaLegacyShortName = "SAA";

    public const string ParkAutoServiceDisplayName = "Gestion du parc automobile";

    public const string ParkAutoUnitDisplayName = "Parc automobile";



    public const string SaaUnitSaa = "SAA";



    public const string SaaUnitRegie = "Régie";



    public const string SaaUnitRecouvrement = "Recouvrement";



    public const string SaaUnitRdv = "RDV";



    /// <summary>Libellé historique (id 4) — alias de <see cref="SaaUnitRegie"/>.</summary>

    public const string SaaGuichetUnitDisplayName = "Guichet — encaissement & accueil";



    /// <summary>Unité SAA par défaut (liste déroulante création utilisateur).</summary>

    public const string SaaDefaultUnitName = SaaUnitSaa;



    /// <summary>Unités officielles du service SAA (ordre d’affichage).</summary>

    public static readonly string[] SaaOrderedUnitNames =

    [

        SaaUnitSaa,

        SaaUnitRegie,

        SaaUnitRecouvrement,

        SaaUnitRdv,

    ];



    /// <summary>Ancienne unité conservée en base (id 40), masquée des listes.</summary>

    public const string SaaLegacyArchivedAccueilUnitName = "Accueil (archivé)";



    public static bool IsSaaService(string? serviceHospitalName)

    {

        var n = (serviceHospitalName ?? string.Empty).Trim();

        if (n.Length == 0)

        {

            return false;

        }



        if (string.Equals(n, SaaLegacyShortName, StringComparison.OrdinalIgnoreCase))

        {

            return true;

        }



        if (string.Equals(n, SaaServiceDisplayName, StringComparison.OrdinalIgnoreCase))

        {

            return true;

        }



        var compact = n.Replace("’", "'", StringComparison.Ordinal);

        return compact.Contains("Accueil", StringComparison.OrdinalIgnoreCase)

               && compact.Contains("Admission", StringComparison.OrdinalIgnoreCase)

               && compact.Contains("SAA", StringComparison.OrdinalIgnoreCase);

    }

    public static bool IsParkAutoService(string? serviceHospitalName) =>
        string.Equals((serviceHospitalName ?? string.Empty).Trim(), ParkAutoServiceDisplayName, StringComparison.OrdinalIgnoreCase)
        || string.Equals((serviceHospitalName ?? string.Empty).Trim(), "Gestion du parcAuto", StringComparison.OrdinalIgnoreCase);



    public static bool IsSaaGuichetUnit(string? hospitalUnitName)

    {

        var n = (hospitalUnitName ?? string.Empty).Trim();

        if (n.Length == 0)

        {

            return false;

        }



        if (string.Equals(n, SaaUnitRegie, StringComparison.OrdinalIgnoreCase)

            || string.Equals(n, SaaGuichetUnitDisplayName, StringComparison.OrdinalIgnoreCase))

        {

            return true;

        }



        return string.Equals(n, "Régie Centrale", StringComparison.OrdinalIgnoreCase);

    }



    public static bool IsLegacyAdministratifRoleName(string? roleName)

    {

        var n = (roleName ?? string.Empty).Trim();

        return string.Equals(n, "Agent", StringComparison.OrdinalIgnoreCase);

    }



    /// <summary>Rôle SAA accueil / admissions / facturation (nom canonique <c>Administratif</c>).</summary>

    public static bool IsAdministratifRoleName(string? roleName)

    {

        var n = (roleName ?? string.Empty).Trim();

        return string.Equals(n, "Administratif", StringComparison.OrdinalIgnoreCase)

               || string.Equals(n, "AgentDeSaisie", StringComparison.OrdinalIgnoreCase)

               || string.Equals(n, "Agent de saisie", StringComparison.OrdinalIgnoreCase)

               || IsLegacyAdministratifRoleName(n);

    }



    /// <summary>Alias — profil portail agent de saisie SAA.</summary>

    public static bool IsAgentDeSaisieRole(string? roleName) => IsAdministratifRoleName(roleName);



    /// <summary>Libellé affiché (formulaires admin, listes, paramètres).</summary>

    public static string FormatRoleDisplayName(string? roleName)

    {

        if (string.IsNullOrWhiteSpace(roleName))

        {

            return "—";

        }



        return roleName.Trim() switch

        {

            "Administratif" or "AgentDeSaisie" => "Administratif",

            "AdminLocal" => "Admin local",

            "AdminNational" => "Admin national",

            "InfirmierChef" => "Infirmier chef",

            "Regisseur" or "Régisseur" => "Régisseur",

            _ => roleName.Trim(),

        };

    }



    public static bool IsRegisseurRole(string? roleName) =>

        string.Equals((roleName ?? string.Empty).Trim(), "Regisseur", StringComparison.OrdinalIgnoreCase)

        || string.Equals((roleName ?? string.Empty).Trim(), "Régisseur", StringComparison.OrdinalIgnoreCase);



    public const string PortalProfileAgentSaisie = "AgentSaisie";

    public const string PortalProfileRegie = "Regie";

    public const string PortalProfileAdministratifStandard = "AdministratifStandard";

    public const string PortalProfileNone = "None";



    /// <summary>Profil portail dérivé du rôle SQL (plus de déduction par unité pour SAA).</summary>

    public static string ResolvePortalProfile(string? roleName, string? hospitalUnitName)

    {

        if (IsRegisseurRole(roleName))

        {

            return PortalProfileRegie;

        }



        if (IsAgentDeSaisieRole(roleName))

        {

            var unit = (hospitalUnitName ?? string.Empty).Trim();

            if (string.Equals(unit, SaaUnitRecouvrement, StringComparison.OrdinalIgnoreCase)

                || string.Equals(unit, SaaUnitRdv, StringComparison.OrdinalIgnoreCase))

            {

                return PortalProfileAdministratifStandard;

            }



            return PortalProfileAgentSaisie;

        }



        return PortalProfileNone;

    }



    public static bool IsAgentSaisiePortalProfile(string? portalProfile) =>

        string.Equals(portalProfile, PortalProfileAgentSaisie, StringComparison.OrdinalIgnoreCase);



    public static bool IsRegiePortalProfile(string? portalProfile) =>

        string.Equals(portalProfile, PortalProfileRegie, StringComparison.OrdinalIgnoreCase);

}


