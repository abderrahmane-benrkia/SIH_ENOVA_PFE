# Analyse pré-génération UML — eSanté Maroc (SIH_ENOVA_PFE)

**Date :** juin 2026  
**Méthode :** analyse exclusive du code source — aucune fonctionnalité inventée.

---

## 1. Rôles détectés dans le code (8 — table `Roles`)

| Id | Nom technique | Libellé métier | Fichier preuve |
|----|---------------|----------------|----------------|
| 1 | `AdminLocal` | Administrateur local | `Data/ApplicationDbContext.cs` L921–938 |
| 2 | `Administratif` | Agent de saisie | idem ; alias `AgentDeSaisie` dans `Security/Rbac.cs` L27 |
| 3 | `Medecin` | Médecin | idem |
| 4 | `InfirmierChef` | Infirmier chef | idem |
| 5 | `Infirmier` | Infirmier | idem |
| 6 | `AdminNational` | Administrateur national | idem |
| 7 | `Pharmacien` | Pharmacien | idem |
| 8 | `Regisseur` | Régisseur | idem ; `Services/Auth/AuthDataBootstrap.cs` L338–341 |

### Acteurs NON présents (ne pas diagrammer)

| Acteur supposé | Preuve absence |
|----------------|----------------|
| **Patient** | `Patient` = entité domaine (`Models/Patient.cs`), pas de `Role` ni login |
| **Gestionnaire Parc Auto** | Aucune constante `GestionnaireParcAuto` dans `Rbac.cs` ni table `Roles` |
| **SuperAdmin** | Utilisateur seed `superadmin` → rôle `AdminNational` (`AuthDataBootstrap.cs`) |

### Profils portail (complément au rôle, pas des rôles UML)

| Profil | Rôles concernés | Fichier |
|--------|-----------------|---------|
| `AgentSaisie` | `Administratif` (unité SAA) | `HospitalOrgLabels.ResolvePortalProfile` |
| `Regie` | `Regisseur` | idem |
| `AdministratifStandard` | `Administratif` (recouvrement/RDV) | idem |

---

## 2. Fichiers analysés

| Zone | Fichiers clés |
|------|---------------|
| Sécurité / RBAC | `Security/Rbac.cs`, `Security/AgentHttpAccess.cs`, `Security/AppClaims.cs`, `Security/HospitalOrgLabels.cs` |
| Auth | `Services/Auth/AuthService.cs`, `Services/Auth/AuthDataBootstrap.cs`, `Program.cs` |
| Menu / modules | `Services/Menu/MenuService.cs`, `Services/Admin/OfficialModuleCatalog.cs` |
| Pages (74 routes) | `Pages/**/*.razor`, `Components/Pages/*.razor` |
| Patients | `Services/Patients/PatientService.cs`, `Pages/Patients/**` |
| Admissions | `Services/Admissions/AdmissionService.cs` |
| Facturation | `Services/Billing/FacturationService.cs`, `AdmissionBillingService.cs`, `PrestationService.cs` |
| Régie | `Services/Billing/RegieService.cs`, `Pages/Mod/Regie*.razor` |
| Consultation | `Services/Consultations/DoctorConsultationService.cs`, `Pages/Mod/DossierConsultation*.razor` |
| Transferts | `Services/Transfers/ConsultationInterEtabTransferService.cs`, `InterEstablishmentTransferService.cs` |
| Hospitalisation | `Services/Hospitalisation/HospitalisationService.cs`, `Pages/Mod/Hospitalisations/**` |
| Parc auto | `Services/ParkAuto/*.cs`, `Pages/Mod/ParkAuto/**` |
| Admin | `Services/Admin/UserManagementService.cs`, `Pages/Admin/**` |
| Modèles | `Models/*.cs`, `Data/ApplicationDbContext.cs` |

---

## 3. Fonctionnalités IMPLÉMENTÉES (incluses dans les diagrammes)

### Transversal
- Se connecter (`POST /auth/login`, `AuthService.ValidateLoginAsync`)
- Se déconnecter (`/auth/logout`)
- Changer le mot de passe (`ProfileService`, `/settings`)
- Accéder au menu modules (`/menu`, `MenuService`)

### Administration
- Gérer établissements (`/admin/etablissements`) — **AdminNational**
- Gérer admins locaux (`/admin/local-admins`) — **AdminNational**
- Gérer utilisateurs et modules (`/admin/users`) — **Admins**
- Choisir établissement actif (`CurrentEstablishmentService`) — **AdminNational**

### Patients & admissions
- Rechercher / créer / modifier patient (`PatientService`, `/patients/*`)
- Partager / importer dossier inter-établissement (`PatientEstablishmentShare`)
- Créer / modifier / annuler admission (`AdmissionService`)
- Clôturer / rouvrir admission (`CloseAsync`, `ReopenAsync`)

### Facturation
- Hub facturation, liste admissions, dossier facturation admission
- Saisir prestations NGAP (`PrestationService`)
- Gérer mouvements, séjour, pharmacie facturation, avances (`AdmissionBillingService`)
- Générer facture PDF (`TryGenerateFactureAsync`) — **AdminNational, AdminLocal, Pharmacien**

### Régie
- Rechercher et encaisser (`RegieService`) — encaissement **Regisseur** uniquement
- Transferts caisse, réceptions, remboursements, versements

### Dossier médical de consultation
- File patients du jour, session consultation, enregistrer consultation
- Ordonnances, bilans, avis spécialisés (pages `/mod/ordonnances`, `bilans`, `avis-specialises`)

### Transfert inter-établissement
- Prescrire transfert depuis consultation (`InitiateFromConsultationAsync`)
- Imprimer fiche transfert (`GetPrintDataAsync`)
- Affecter ambulance (`AssignAmbulanceAndDispatchAsync`)
- Notifications entrantes (`EstablishmentNotificationService`)
- Réceptionner patient (`ReceiveAtDestinationAsync`) — service limite à **Infirmier** + admins

### Hospitalisation
- Créer séjour / affecter lit (`CreateStayAsync`) — **Infirmier, InfirmierChef** + admins
- Dossier hospitalisé, observations, prescriptions, CRH
- Entrées/sorties, transfert/sortie séjour — **InfirmierChef** + admins
- Pancarte globale service

### Parc automobile
- Tableau de bord, véhicules, missions, maintenance, carburant, transferts prescrits

---

## 4. Fonctionnalités EXCLUES des diagrammes (non implémentées ou bloquées)

| Route / module | Raison | Preuve |
|----------------|--------|--------|
| `/mod/recouvrement` | Placeholder « non disponible » | `Pages/Mod/Recouvrement.razor` |
| `/mod/rdv` | Placeholder | `Pages/Mod/Rdv.razor` |
| `/mod/pharmacie` | Placeholder | `Pages/Mod/Pharmacie.razor` |
| `/mod/urgence` | Placeholder | `Pages/Mod/Urgence.razor` |
| `/mod/bloc-operatoire` | Placeholder | `Pages/Mod/BlocOperatoire.razor` |
| `/mod/planification` | Bloqué `LegacyModulesRetired` | `Program.cs` |
| `/mod/dossier-medical`, `laboratoire`, `rapports` | Bloqués | `AuthPolicies.LegacyModulesRetired` |
| Hospitalisation : lits-disponibles, reservation-lit, repas, activites-globales, transferts (mouvements) | Placeholder « à venir » | Pages `Mouvements/*.razor` |
| Dossier anesthésie, CR opératoires | Placeholder | Pages Mod |

---

## 5. Matrice rôle → fonctionnalités (résumé)

| Fonctionnalité | AN | AL | Adm | Reg | Med | IC | Inf | Pha |
|----------------|:--:|:--:|:---:|:---:|:---:|:--:|:---:|:---:|
| Auth / menu / profil | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Admin établissements | ✓ | | | | | | | |
| Admin users HP | ✓ | ✓ | | | | | | |
| Patients CRUD | ✓ | ✓ | ✓* | | ✓ | | | |
| Admissions | ✓ | ✓ | ✓* | | | | | |
| Facturation dossier | ✓ | ✓ | ✓* | ✓ | | | | ✓ |
| Générer facture | ✓ | ✓ | | | | | | ✓ |
| Régie encaissement | ✓ | ✓ | | ✓** | | | | |
| DMC consultation | ✓ | ✓ | | | ✓ | | | |
| Prescrire transfert | ✓ | ✓ | | | ✓ | | | |
| Réception transfert | ✓ | ✓ | | | | | ✓*** | |
| Hospitalisation | ✓ | ✓ | | | ✓ | ✓ | ✓ | |
| Créer séjour | ✓ | ✓ | | | | ✓ | ✓ | |
| Sortie / transfert lit | ✓ | ✓ | | | | ✓ | | |
| Parc auto | ✓ | ✓ | ✓* | | ✓ | ✓ | ✓ | |

\* `Administratif` profil `AgentSaisie` : **HTTP limité** à `/patients`, `/mod/facturation`, `/mod/admissions` (`AgentHttpAccess.cs`)  
\** Encaissement effectif : **Regisseur** seul (`RegieEncaissementRoles`)  
\*** Réception clinique : service force **Infirmier** + admins (`InterEtabTransferReceiveRoles`)

**Légende :** AN=AdminNational, AL=AdminLocal, Adm=Administratif, Reg=Regisseur, Med=Medecin, IC=InfirmierChef, Inf=Infirmier, Pha=Pharmacien

---

## 6. Relations include / extend (prouvées dans le code)

| Relation | Preuve |
|----------|--------|
| Créer admission `<<include>>` accès patient | `AdmissionService.CreateAsync` → `CanAccessPatientIdAsync` |
| Session consultation `<<include>>` admission | `GetConsultationSessionAsync` sur `PatientAdmission` |
| Prescrire transfert `<<extend>>` affecter ambulance | `ConsultationInterEtabTransferService.AssignAmbulanceAndDispatchAsync` |
| Dossier facturation `<<extend>>` générer facture | `TryGenerateFactureAsync` depuis dossier / gestion |
| Créer séjour `<<include>>` admission ouverte | `CreateStayAsync` → `PatientAdmissionId` |

---

## 7. Fichiers PlantUML générés

| Fichier | Contenu |
|---------|---------|
| `UC_Global_eSante_Maroc.puml` | Diagramme global (code réel) |
| `UC_AdminNational.puml` | Par rôle |
| `UC_AdminLocal.puml` | Par rôle |
| `UC_Administratif.puml` | Agent de saisie |
| `UC_Regisseur.puml` | Par rôle |
| `UC_Medecin.puml` | Par rôle |
| `UC_Infirmier.puml` | Par rôle |
| `UC_InfirmierChef.puml` | Par rôle |
| `UC_Pharmacien.puml` | Par rôle (facturation uniquement — module pharmacie = placeholder) |
