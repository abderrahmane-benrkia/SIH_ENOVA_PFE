using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Security;

/// <summary>Constantes de rôles alignées sur le référentiel <see cref="Models.Role"/> (seed).</summary>
public static class Rbac
{
    public const string AdminNational = nameof(AdminNational);
    public const string AdminLocal = nameof(AdminLocal);
    public const string Administratif = nameof(Administratif);
    public const string Medecin = nameof(Medecin);
    public const string InfirmierChef = nameof(InfirmierChef);
    public const string Infirmier = nameof(Infirmier);
    public const string Pharmacien = nameof(Pharmacien);

    /// <summary>Tous les rôles métiers seedés (accès portail général).</summary>
    public const string AllStaff =
        $"{AdminNational},{AdminLocal},{Administratif},{Medecin},{InfirmierChef},{Infirmier},{Pharmacien}";

    public const string NationalAdminOnly = AdminNational;
    public const string Admins = $"{AdminNational},{AdminLocal}";
    public const string PatientCareStaff = $"{AdminNational},{AdminLocal},{Administratif},{Medecin}";

    /// <summary>Modules portail hors profil agent de saisie (pas Administratif / agent guichet).</summary>
    public const string PortalExcludingAgentDeSaisie =
        $"{AdminNational},{AdminLocal},{Medecin},{InfirmierChef},{Infirmier},{Pharmacien}";

    /// <summary>Régie — accès guichet sans profil agent de saisie.</summary>
    public const string RegiePortalRoles = $"{AdminNational},{AdminLocal}";

    /// <summary>Recouvrement — inchangé hors agent de saisie.</summary>
    public const string RecouvrementPortalRoles = $"{AdminNational},{AdminLocal},{Pharmacien}";

    /// <summary>DMC / consultation : accès navigation + écran consultation.</summary>
    public const string DossierConsultationModule = $"{AdminNational},{AdminLocal},{Medecin}";

    public const string AdmissionsModule = $"{AdminNational},{AdminLocal},{Administratif}";

    public const string HospitalizationModule =
        $"{AdminNational},{AdminLocal},{Medecin},{InfirmierChef},{Infirmier}";

    public const string PharmacieModule =
        $"{AdminNational},{AdminLocal},{Pharmacien},{InfirmierChef},{Medecin}";

    public const string RegieModule = $"{AdminNational},{AdminLocal},{Administratif}";

    public const string RecouvrementModule = $"{AdminNational},{AdminLocal},{Administratif},{Pharmacien}";

    /// <summary>Gestion RDV (module officiel).</summary>
    public const string RdvPortalRoles =
        $"{AdminNational},{AdminLocal},{Administratif},{Medecin},{InfirmierChef},{Infirmier},{Pharmacien}";

    /// <summary>Accès API facturation technique (écran /mod/facturation/gestion retiré du produit).</summary>
    public const string FacturationGestionBillingRoles = $"{AdminNational},{AdminLocal},{Pharmacien}";

    public const string MedecinOnly = Medecin;

    public const string DashboardAdminRoles = Admins;
    public const string DashboardAgentRoles = Administratif;
    public const string DashboardDoctorRoles = Medecin;

    public const string UrgenceModule =
        $"{AdminNational},{AdminLocal},{Medecin},{InfirmierChef},{Infirmier}";

    public const string BlocOperatoireModule =
        $"{AdminNational},{AdminLocal},{Medecin},{InfirmierChef},{Infirmier}";

    public const string ParkAutoModule =
        $"{AdminNational},{AdminLocal},{Administratif},{Medecin},{InfirmierChef},{Infirmier}";

    // ═══════════════════════════════════════════════════════════════
    // HIGH-LEVEL ROLE CLASSIFICATION
    // ═══════════════════════════════════════════════════════════════

    /// <summary>Medical staff: Medecin and clinical personnel who handle patient care workflow.</summary>
    public static bool IsMedicalStaff(string? role) =>
        IsIn(role, $"{Medecin},{InfirmierChef},{Infirmier}");

    /// <summary>Admission/administrative staff: agent de saisie, accueil, etc.</summary>
    public static bool IsAdmissionStaff(string? role) =>
        HospitalOrgLabels.IsAgentDeSaisieRole(role);

    // ═══════════════════════════════════════════════════════════════

    public static bool IsIn(string? role, string commaSeparatedRoles)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return false;
        }

        foreach (var part in commaSeparatedRoles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (string.Equals(role, part, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    public static bool CanShowPatients(string? role) =>
        IsIn(role, $"{AdminNational},{AdminLocal},{Administratif},{Medecin}");

    public static bool CanShowDossierConsultation(string? role) => IsIn(role, DossierConsultationModule);

    public static bool CanShowFacturationHub(string? role) =>
        IsIn(role, $"{Admins},{Administratif},{Pharmacien}");

    public static bool CanShowFacturationHubSidebar(string? role) => CanShowFacturationHub(role);

    /// <summary>Patients/admissions ne sont pas des modules VitaCore officiels (accès via workflows métier).</summary>
    public static bool CanShowPatientsSidebar(string? role) => false;

    public static bool CanShowAdmissionsSidebar(string? role) => false;

    public static bool CanShowBilans(string? role) => false;

    public static bool CanShowOrdonnances(string? role) => false;

    public static bool CanShowAvisSpecialises(string? role) => false;

    public static bool CanShowHospitalisation(string? role) => IsIn(role, HospitalizationModule);

    public static bool CanShowPharmacie(string? role) => IsIn(role, PharmacieModule);

    public static bool CanShowLaboratoire(string? role) => false;

    public static bool CanShowDossierMedical(string? role) => false;

    public static bool CanShowAdmissions(string? role) => false;

    public static bool CanShowRdv(string? role) => IsIn(role, RdvPortalRoles);

    public static bool CanShowRapports(string? role) => false;

    public static bool CanShowRegie(string? role) => IsIn(role, RegieModule);

    public static bool CanShowRecouvrement(string? role) => IsIn(role, RecouvrementModule);

    public static bool CanShowFacturationGestion(string? role) =>
        IsIn(role, FacturationGestionBillingRoles);

    public static bool CanShowUrgence(string? role) => IsIn(role, UrgenceModule);

    public static bool CanShowBlocOperatoire(string? role) => IsIn(role, BlocOperatoireModule);

    public static bool CanShowParkAuto(string? role) => IsIn(role, ParkAutoModule);

    public static bool IsNationalAdmin(string? role) =>
        string.Equals(role, AdminNational, StringComparison.OrdinalIgnoreCase);

    public static bool IsLocalAdmin(string? role) =>
        string.Equals(role, AdminLocal, StringComparison.OrdinalIgnoreCase);

    public static bool IsAgentDeSaisieNavProfile(string? role) => HospitalOrgLabels.IsAgentDeSaisieRole(role);
}
