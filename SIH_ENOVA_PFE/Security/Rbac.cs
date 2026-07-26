using System.Security.Claims;

using SIH_ENOVA_PFE.Models;



namespace SIH_ENOVA_PFE.Security;



/// <summary>Constantes de rôles alignées sur le référentiel <see cref="Models.Role"/> (seed).</summary>

public static class Rbac

{

    public const string AdminNational = nameof(AdminNational);

    public const string AdminLocal = nameof(AdminLocal);

    /// <summary>Personnel administratif SAA — accueil, admissions, facturation (id rôle 2).</summary>

    public const string Administratif = "Administratif";

    /// <summary>Alias historique — même rôle que <see cref="Administratif"/>.</summary>

    public const string AgentDeSaisie = Administratif;

    /// <summary>Régisseur SAA (guichet régie, encaissements).</summary>

    public const string Regisseur = nameof(Regisseur);

    public const string Medecin = nameof(Medecin);

    public const string InfirmierChef = nameof(InfirmierChef);

    public const string Infirmier = nameof(Infirmier);

    public const string Pharmacien = nameof(Pharmacien);



    /// <summary>Personnel SAA (saisie + guichet régie).</summary>

    public const string SaaStaff = $"{AgentDeSaisie},{Regisseur}";



    /// <summary>Tous les rôles métiers seedés (accès portail général).</summary>

    public const string AllStaff =

        $"{AdminNational},{AdminLocal},{AgentDeSaisie},{Regisseur},{Medecin},{InfirmierChef},{Infirmier},{Pharmacien}";



    public const string NationalAdminOnly = AdminNational;

    public const string Admins = $"{AdminNational},{AdminLocal}";

    public const string PatientCareStaff = $"{AdminNational},{AdminLocal},{AgentDeSaisie},{Medecin}";



    /// <summary>Modules portail hors agent de saisie.</summary>

    public const string PortalExcludingAgentDeSaisie =

        $"{AdminNational},{AdminLocal},{Regisseur},{Medecin},{InfirmierChef},{Infirmier},{Pharmacien}";



    /// <summary>Régie — guichet (régisseur + admins).</summary>

    public const string RegiePortalRoles = $"{AdminNational},{AdminLocal},{Regisseur}";



    /// <summary>Recouvrement — hors parcours agent de saisie restreint.</summary>

    public const string RecouvrementPortalRoles = $"{AdminNational},{AdminLocal},{Regisseur},{Pharmacien}";



    /// <summary>DMC / consultation : accès navigation + écran consultation.</summary>

    public const string DossierConsultationModule = $"{AdminNational},{AdminLocal},{Medecin}";



    public const string AdmissionsModule = $"{AdminNational},{AdminLocal},{AgentDeSaisie}";



    public const string HospitalizationModule =

        $"{AdminNational},{AdminLocal},{Medecin},{InfirmierChef},{Infirmier}";



    /// <summary>Hospitaliser une admission ouverte — infirmier·ère uniquement (pas administratif SAA).</summary>

    public const string HospitalizeFromAdmissionRoles = $"{Infirmier},{InfirmierChef}";



    public const string PharmacieModule =

        $"{AdminNational},{AdminLocal},{Pharmacien},{InfirmierChef},{Medecin}";



    public const string RegieModule = $"{AdminNational},{AdminLocal},{Regisseur}";

    /// <summary>Encaissement guichet (factures, avances) — réservé au régisseur SAA.</summary>
    public const string RegieEncaissementRoles = Regisseur;



    public const string RecouvrementModule = $"{AdminNational},{AdminLocal},{AgentDeSaisie},{Regisseur},{Pharmacien}";



    /// <summary>Gestion RDV (module officiel).</summary>

    public const string RdvPortalRoles =

        $"{AdminNational},{AdminLocal},{AgentDeSaisie},{Medecin},{InfirmierChef},{Infirmier},{Pharmacien}";



    /// <summary>Génération / annulation facture, PEC, gratuités — agent SAA et admins (pas le régisseur).</summary>

    public const string FacturationGestionBillingRoles = $"{Admins},{AgentDeSaisie}";



    /// <summary>Hub facturation / patients / admissions (SAA + pharmacie + admins).</summary>

    public const string FacturationPortalRoles = $"{Admins},{AgentDeSaisie},{Regisseur},{Pharmacien}";



    public const string MedecinOnly = Medecin;



    public const string DashboardAdminRoles = Admins;

    public const string DashboardAgentRoles = AgentDeSaisie;

    public const string DashboardRegisseurRoles = Regisseur;

    public const string DashboardDoctorRoles = Medecin;



    public const string UrgenceModule =

        $"{AdminNational},{AdminLocal},{Medecin},{InfirmierChef},{Infirmier}";



    public const string BlocOperatoireModule =

        $"{AdminNational},{AdminLocal},{Medecin},{InfirmierChef},{Infirmier}";



    public const string ParkAutoModule =

        $"{AdminNational},{AdminLocal},{AgentDeSaisie},{Administratif}";



    /// <summary>Création et gestion des missions ambulance (Parc Automobile).</summary>

    public const string ParkAutoManageRoles = $"{AdminNational},{AdminLocal},{Administratif}";



    /// <summary>Transferts entrants — réception administrative à l'arrivée (SAA destination).</summary>

    public const string InterEtabTransferModule =

        $"{AdminNational},{AdminLocal},{AgentDeSaisie},{Administratif}";

    /// <summary>Réception d'un patient transféré à l'arrivée — agent d'admission SAA (pas l'infirmier).</summary>
    public const string InterEtabTransferReceiveRoles =

        $"{AdminNational},{AdminLocal},{AgentDeSaisie},{Administratif}";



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



            if (string.Equals(part, Administratif, StringComparison.OrdinalIgnoreCase)

                && HospitalOrgLabels.IsAdministratifRoleName(role))

            {

                return true;

            }

        }



        return false;

    }



    public static bool CanShowPatients(string? role) =>

        IsIn(role, $"{AdminNational},{AdminLocal},{AgentDeSaisie},{Regisseur},{Medecin}");



    public static bool CanShowDossierConsultation(string? role) => IsIn(role, DossierConsultationModule);



    public static bool CanShowFacturationHub(string? role) => IsIn(role, FacturationPortalRoles);



    public static bool CanShowFacturationHubSidebar(string? role) => CanShowFacturationHub(role);



    public static bool CanShowPatientsSidebar(string? role) => false;



    public static bool CanShowAdmissionsSidebar(string? role) => false;



    public static bool CanShowBilans(string? role) => false;



    public static bool CanShowOrdonnances(string? role) => false;



    public static bool CanShowAvisSpecialises(string? role) => false;



    public static bool CanShowHospitalisation(string? role) => IsIn(role, HospitalizationModule);



    public static bool CanHospitalizeFromAdmission(string? role) =>

        IsIn(role, HospitalizeFromAdmissionRoles);



    public static bool CanShowPharmacie(string? role) => IsIn(role, PharmacieModule);



    public static bool CanShowLaboratoire(string? role) => false;



    public static bool CanShowDossierMedical(string? role) => false;



    public static bool CanShowAdmissions(string? role) => false;



    public static bool CanShowRdv(string? role) => IsIn(role, RdvPortalRoles);



    public static bool CanShowRapports(string? role) => false;



    public static bool CanShowRegie(string? role) => IsIn(role, RegieModule);

    /// <summary>Encaissement guichet : régisseur uniquement (pas l'administratif SAA).</summary>
    public static bool CanPerformRegieEncaissement(string? role) => IsRegisseur(role);



    public static bool CanShowRecouvrement(string? role) => IsIn(role, RecouvrementModule);



    public static bool CanShowFacturationGestion(string? role) =>

        CanGenerateFacture(role);

    /// <summary>Générer, annuler facture, gérer exonérations / PEC / gratuités.</summary>
    public static bool CanGenerateFacture(string? role) =>

        IsIn(role, FacturationGestionBillingRoles);

    /// <summary>Édition dossier facturation admission (prestations, PEC) — pas le régisseur.</summary>
    public static bool CanManageAdmissionFacturation(string? role) =>

        CanGenerateFacture(role);

    /// <summary>Réception administrative d'un transfert entrant à l'arrivée.</summary>
    public static bool CanReceiveInterEtabTransfer(string? role) =>

        IsIn(role, InterEtabTransferReceiveRoles);



    public static bool CanShowUrgence(string? role) => IsIn(role, UrgenceModule);



    public static bool CanShowBlocOperatoire(string? role) => IsIn(role, BlocOperatoireModule);



    public static bool CanShowParkAuto(string? role) => IsIn(role, ParkAutoModule);



    public static bool CanManageParkAuto(string? role) => IsIn(role, ParkAutoManageRoles);



    public static bool IsNationalAdmin(string? role) =>

        string.Equals(role, AdminNational, StringComparison.OrdinalIgnoreCase);



    public static bool IsLocalAdmin(string? role) =>

        string.Equals(role, AdminLocal, StringComparison.OrdinalIgnoreCase);



    public static bool IsRegisseur(string? role) =>

        HospitalOrgLabels.IsRegisseurRole(role);



    public static bool IsAgentDeSaisieNavProfile(string? role) => HospitalOrgLabels.IsAgentDeSaisieRole(role);



    /// <summary>Menu compact agent de saisie (pas régisseur).</summary>

    public static bool IsAgentDeSaisieNavProfile(ClaimsPrincipal user) =>

        IsAgentDeSaisieNavProfile(user.FindFirstValue(ClaimTypes.Role));



    /// <summary>Medical staff: Medecin and clinical personnel who handle patient care workflow.</summary>

    public static bool IsMedicalStaff(string? role) =>

        IsIn(role, $"{Medecin},{InfirmierChef},{Infirmier}");



    /// <summary>Admission/administrative staff: agent de saisie SAA.</summary>

    public static bool IsAdmissionStaff(string? role) =>

        HospitalOrgLabels.IsAgentDeSaisieRole(role);

}


