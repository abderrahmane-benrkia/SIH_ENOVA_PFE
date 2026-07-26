# CONCEPTION TECHNIQUE ET FONCTIONNELLE — PFE
## eSanté Maroc — Système d'Information Hospitalier National

**Référence d'implémentation :** `SIH_ENOVA_PFE`  
**Stack :** ASP.NET Core 8 · Blazor Server · Entity Framework Core 8 · SQL Server  
**Version document :** 2.0 — Mai 2026  
**Source de vérité :** code source analysé (`ApplicationDbContext`, `Program.cs`, `Services/*`, `Pages/*`, `Components/*`)

---

## Table des matières

### PARTIE 1 — INTRODUCTION
1. Introduction générale  
2. Contexte du projet  
3. Problématique  
4. Objectifs généraux  
5. Objectifs spécifiques  
6. Méthodologie de travail  

### PARTIE 2 — ANALYSE DES BESOINS
7. Étude de l'existant  
8. Limites des SIH traditionnels au Maroc  
9. Besoins fonctionnels  
10. Besoins non fonctionnels  
11. Contraintes techniques  
12. Identification des acteurs  
13. Description des rôles utilisateurs  

### PARTIE 3 — ARCHITECTURE GÉNÉRALE
14. Architecture globale du système  
15. Architecture technique  
16. Architecture logicielle  
17. Architecture modulaire  
18. Architecture sécurité  
19. Architecture multi-établissements  
20. Architecture base de données  

### PARTIE 4 — DESCRIPTION DES MODULES
21. Modules métier (détail par module)  

### PARTIE 5 — UML
22. Diagrammes UML (référence annexe PlantUML)  

### PARTIE 6 — MERISE
23. Dictionnaire de données · MCD · MLD · MPD  

### PARTIE 7 — ANALYSE BASE DE DONNÉES
24. Entités et tables  

### PARTIE 8 — WORKFLOWS
25. Cycles de vie métier  

### PARTIE 9 — SÉCURITÉ
26. Authentification et RBAC  

### PARTIE 10 — INTEROPÉRABILITÉ
27. Écosystème patient national  

### PARTIE 11 — ANALYSE TECHNIQUE
28. Choix technologiques  

### PARTIE 12 — ANALYSE COMPARATIVE
29. SIH traditionnels vs eSanté Maroc  

### PARTIE 13 — CONCLUSION
30. Conclusion et perspectives  

**Annexes :**
- [ANNEXE_UML_PLANTUML.md](./ANNEXE_UML_PLANTUML.md) — tous les diagrammes PlantUML  
- [ANNEXE_MERISE_SQL.md](./ANNEXE_MERISE_SQL.md) — MPD SQL et ERD Mermaid détaillés  

---

# PARTIE 1 — INTRODUCTION

## 1. Introduction générale

### 1.1 Objet du document

Le présent document constitue le **livrable de conception** du Projet de Fin d'Études portant sur **eSanté Maroc**, un **Système d'Information Hospitalier (SIH)** national. Il décrit l'analyse des besoins, l'architecture, la modélisation des données (MERISE), la modélisation objet (UML), les workflows métier et les mécanismes de sécurité, **en cohérence stricte avec l'implémentation réelle** du projet `SIH_ENOVA_PFE`.

Contrairement à une conception théorique déconnectée du code, chaque module, entité, service et route cités dans ce document est **vérifiable dans le dépôt source**.

### 1.2 Présentation du système

**eSanté Maroc** vise à fournir une plateforme hospitalière **unifiée**, **modulaire** et **multi-établissements**, permettant :

- la gestion locale autonome des données par hôpital (HP, CHU, etc.) ;
- la **recherche et le partage contrôlé** des dossiers patients entre établissements ;
- l'**intégration des workflows** admission → consultation → hospitalisation → facturation/régie ;
- la **gouvernance centralisée** des accès (rôles, modules, audit).

L'application est une **application web Blazor Server** : le rendu UI et une partie de la logique d'interaction s'exécutent sur le serveur, avec communication temps réel via **SignalR** (circuits Blazor).

### 1.3 Périmètre de l'implémentation PFE

| Élément | Détail technique constaté |
|---------|---------------------------|
| Framework | .NET 8 (`TargetFramework: net8.0`) |
| UI | Blazor Server — `AddInteractiveServerComponents()` |
| ORM | EF Core 8.0.15 — `UseSqlServer` |
| Auth | Cookie Authentication — `AddCookie` |
| PDF | QuestPDF (`FacturePdfRenderer`) |
| Projet | `SIH_ENOVA_PFE/SIH_ENOVA_PFE.csproj` |

### 1.4 Modules officiels du produit

Le référentiel canonique est **`OfficialModuleCatalog`** (`Services/Admin/OfficialModuleCatalog.cs`). Il définit **11 modules** actifs (IDs base de données) :

| DB Id | Nom affiché | Route |
|-------|-------------|-------|
| 1 | Tableau de bord BI | `/menu` |
| 6 | Dossier de Consultation | `/mod/dossier-consultation` |
| 9 | Planification Hospitalière (Gestion RDV) | `/mod/rdv` |
| 5 | Pharmacie | `/mod/pharmacie` |
| 7 | Hospitalisation | `/mod/hospitalisations` |
| 11 | Urgence | `/mod/urgence` |
| 8 | Bloc Opératoire | `/mod/bloc-operatoire` |
| 4 | Régie | `/mod/regie` |
| 3 | Recouvrement | `/mod/recouvrement` |
| 2 | Gestion de Facturation | `/mod/facturation` |
| 12 | Parc Automobile | `/mod/park-auto` |

Les routes **retirées du produit** mais encore présentes en code legacy sont listées dans `RetiredProductRoutes` (ex. `/mod/dossier-medical`, `/mod/laboratoire`, `/mod/planification`, `/mod/admissions` en navigation officielle).

---

## 2. Contexte du projet

### 2.1 Contexte sanitaire marocain

Le réseau hospitalier marocain comprend des structures de types variés (**CHU**, **HP**, hôpitaux provinciaux, cliniques conventionnées). La digitalisation est **inégale** : certains sites disposent de logiciels partiels (facturation, laboratoire), d'autres utilisent encore des processus manuels.

Les enjeux nationaux incluent :

- l'amélioration de la **continuité des soins** ;
- la réduction des **erreurs d'identitovigilance** ;
- la **traçabilité financière** des séjours et actes ;
- le **pilotage** par indicateurs à l'échelle régionale et nationale.

### 2.2 Contexte technique du PFE

Le projet PFE démontre la faisabilité d'un SIH moderne sur stack **Microsoft .NET**, aligné avec les compétences acquises en ingénierie logicielle : POO, patterns en couches, ORM, sécurité web, modélisation UML/MERISE.

Le jeu de données de démonstration (`ApplicationDbContext.Seed`) matérialise **quatre établissements** : HP Oujda, CHU Tanger, Hôpital Rabat, CHU Fès, avec utilisateurs et véhicules seed à Oujda.

---

## 3. Problématique

### 3.1 Constat

Au Maroc, les SIH déployés sont majoritairement **cloisonnés par établissement ou région**. Cette fragmentation entraîne :

1. **Duplication des dossiers patients** lors des passages inter-hôpitaux.  
2. **Absence d'historique médical partagé** au moment des transferts.  
3. **Coordination faible** entre services et établissements.  
4. **Inefficacité administrative** (ressaisies, délais, litiges).  
5. **Découplage** entre hospitalisation réelle et facturation/recouvrement.

### 3.2 Question de recherche

> Comment concevoir et implémenter un SIH national **modulaire** et **sécurisé**, permettant l'autonomie des données locales tout en assurant l'**interopérabilité** des dossiers patients et la **standardisation** des workflows de soins et de facturation ?

### 3.3 Réponse architecturale du PFE

La solution retenue dans `SIH_ENOVA_PFE` combine :

- **Multi-tenant logique** par `EtablissementId` sur les entités opérationnelles ;
- **Pivot métier `PatientAdmission`** reliant consultation, séjour et facturation ;
- **Partage patient** via `PatientEstablishmentShare` (import sans duplication) ;
- **RBAC** à deux niveaux : rôle (`Role` + `RoleModule`) et surcharge utilisateur (`UserModule`) ;
- **Catalogue de modules officiel** filtrant menu et autorisations de navigation.

---

## 4. Objectifs généraux

Concevoir et réaliser **eSanté Maroc** comme plateforme SIH nationale permettant :

1. La gestion intégrée du **parcours patient** (identification → admission → soins → sortie → paiement).  
2. Le **partage sécurisé** des dossiers entre hôpitaux marocains.  
3. La **standardisation** des processus métiers et des écrans.  
4. La **traçabilité** des actions (connexions, opérations financières).  
5. L'**évolutivité** vers un déploiement national multi-sites.

---

## 5. Objectifs spécifiques

| Code | Objectif | Réalisation dans le code |
|------|----------|--------------------------|
| OS-01 | Authentification sécurisée | `AuthService`, PBKDF2, cookies, `LoginHistory` |
| OS-02 | RBAC modulaire | `Role`, `Module`, `RoleModule`, `UserModule`, `MenuService` |
| OS-03 | Gestion patients multi-sites | `PatientService.SearchAsync` + `InterEtablissement` |
| OS-04 | Import dossier sans doublon | `ImportToCurrentEstablishmentAsync` → `PatientEstablishmentShare` |
| OS-05 | Admissions traçables | `AdmissionService`, `AdmissionWorkflowStatuses` |
| OS-06 | Consultation structurée | `DoctorConsultationService`, `Consultation`, `Prescription` |
| OS-07 | Hospitalisation lit/transferts | `HospitalisationService`, `HospitalStay`, index lit actif |
| OS-08 | Facturation PDF | `FacturationService`, `FacturePdfRenderer`, API PDF |
| OS-09 | Régie complète | `RegieService`, transferts, versements, remboursements |
| OS-10 | Parc auto & ambulance | `VehicleMission`, lien `HospitalStayId` |
| OS-11 | Admin national multi-étab. | `AdminNational`, `CurrentEstablishmentService` |

---

## 6. Méthodologie de travail

### 6.1 Approche

1. **Analyse de l'existant** — SIH traditionnels, processus hospitaliers standards.  
2. **Spécification des besoins** — fonctionnels / non fonctionnels, acteurs.  
3. **Conception** — UML (cas d'utilisation, classes, séquences), MERISE (MCD/MLD/MPD).  
4. **Implémentation incrémentale** — migrations EF, services métier, composants Blazor.  
5. **Validation** — tests manuels par parcours, cohérence schéma/base.

### 6.2 Traçabilité conception ↔ code

| Artefact conception | Fichier(s) source |
|--------------------|-------------------|
| Modèle de données | `Data/ApplicationDbContext.cs`, `Models/*.cs` |
| Sécurité | `Program.cs`, `Security/*`, `Services/Security/PasswordHasher.cs` |
| Patients | `Services/Patients/PatientService.cs` |
| Admissions | `Services/Admissions/AdmissionService.cs` |
| Facturation | `Services/Billing/FacturationService.cs`, `AdmissionBillingService.cs` |
| Hospitalisation | `Services/Hospitalisation/HospitalisationService.cs` |
| Menu / modules | `Services/Menu/MenuService.cs`, `OfficialModuleCatalog.cs` |

### 6.3 Outils

- Visual Studio / Cursor — développement C#  
- SQL Server — persistance  
- EF Core Tools — migrations  
- PlantUML / Mermaid — diagrammes de ce document  

---

# PARTIE 2 — ANALYSE DES BESOINS

## 7. Étude de l'existant

### 7.1 SIH traditionnels observés

Les solutions legacy présentent typiquement :

- une base **monolithique locale** sans API d'échange ;
- des **écrans desktop** ou web anciens, peu modulaires ;
- une gestion patient **strictement locale** ;
- des modules facturation et hospitalisation **faiblement intégrés** ;
- une sécurité **par application** sans gouvernance nationale des rôles.

### 7.2 Implémentation de référence eSanté Maroc

Le PFE apporte :

- **11 modules officiels** catalogués (`OfficialModuleCatalog`) ;
- **7 rôles** seed (`AdminLocal`, `Administratif`, `Medecin`, `InfirmierChef`, `Infirmier`, `AdminNational`, `Pharmacien`) ;
- **Services métier** dédiés injectés dans `Program.cs` ;
- **Composants UI** réutilisables par domaine (`Components/Hospitalisation`, `Facturation`, `Regie`, `ParkAuto`) ;
- **Bootstrap auth** au démarrage (`AuthDataBootstrap.EnsureAsync`).

---

## 8. Limites des SIH traditionnels au Maroc

| Limite | Impact | Réponse eSanté Maroc |
|--------|--------|----------------------|
| Pas d'identifiant national exploitable | Doublons | Recherche CIN inter-établissements + partage |
| Données silotées | Perte d'info aux transferts | `PatientEstablishmentShare` |
| UI hétérogène | Coût formation | Shell unique `PortalLayout` + branding |
| RBAC rigide | Sur-privilèges | `UserModule` en surcharge |
| Pas de lien transport–soins | Traçabilité faible | `VehicleMission.HospitalStayId` |
| Reporting absent | Pilotage faible | Module BI `/menu` (évolutif) |

---

## 9. Besoins fonctionnels

### 9.1 Synthèse par domaine (identifiants traçables)

#### BF-AUTH — Authentification et administration

| Id | Besoin | Implémentation |
|----|--------|----------------|
| BF-AUTH-01 | Connexion / déconnexion | `POST /auth/login`, `SignOutAsync`, `Login.razor` |
| BF-AUTH-02 | Anti-forgery | `IAntiforgery`, header `RequestVerificationToken` |
| BF-AUTH-03 | Gestion utilisateurs | `UserManagementService`, `/admin/users` |
| BF-AUTH-04 | Admin établissements | `EtablissementService`, `/admin/etablissements` |
| BF-AUTH-05 | Admin locaux | `LocalAdminService`, `/admin/local-admins` |
| BF-AUTH-06 | Affectation modules | `UserForm.razor`, `UserModule` |
| BF-AUTH-07 | Historique connexion | `LoginHistory` |

#### BF-PAT — Patients

| Id | Besoin | Implémentation |
|----|--------|----------------|
| BF-PAT-01 | CRUD patient | `CreateAsync`, `UpdateAsync`, pages `/patients/*` |
| BF-PAT-02 | Unicité CIN / établissement | Index `(EtablissementId, Cin)` |
| BF-PAT-03 | Recherche paginée | `SearchAsync` + `PatientSearchFilters` |
| BF-PAT-04 | Mode inter-établissement | `filters.InterEtablissement` |
| BF-PAT-05 | Import dossier | `ImportToCurrentEstablishmentAsync` |
| BF-PAT-06 | Photo patient | `SavePhotoAsync` → `wwwroot/uploads/patients` |
| BF-PAT-07 | Filtrage médecin | `IsDoctor(user)` restreint aux patients avec admission traitant |

#### BF-ADM — Admissions

| Id | Besoin | Implémentation |
|----|--------|----------------|
| BF-ADM-01 | Créer / modifier admission | `AdmissionService.CreateAsync`, `UpdateAsync` |
| BF-ADM-02 | Statuts cycle de vie | `AdmissionWorkflowStatuses` |
| BF-ADM-03 | Clôturer / annuler | `CloseAsync`, `CancelAsync` |
| BF-ADM-04 | Prestations | `PrestationService` + `AdmissionPrestation` |
| BF-ADM-05 | Forfait hospitalisation | `ForfaitApplied` sur `PatientAdmission` |

#### BF-CON — Consultation

| Id | Besoin | Implémentation |
|----|--------|----------------|
| BF-CON-01 | Liste admissions du jour | `DoctorConsultationService` |
| BF-CON-02 | Session consultation | `DossierConsultationSession.razor` |
| BF-CON-03 | Prescription 1:1 | `Consultation` ↔ `Prescription` unique index |
| BF-CON-04 | Examens / avis | `RequestedExam`, `SpecialistOpinionRequest` |
| BF-CON-05 | Sous-pages bilans / ordonnances / avis | `/mod/bilans`, `/mod/ordonnances`, `/mod/avis-specialises` |

#### BF-HOS — Hospitalisation

| Id | Besoin | Implémentation |
|----|--------|----------------|
| BF-HOS-01 | Créer séjour | `CreateStayAsync` |
| BF-HOS-02 | Dossier séjour | `GetDossierAsync`, `Dossier.razor` |
| BF-HOS-03 | Transferts | `HospitalStayMovement`, modale transfert provisoire |
| BF-HOS-04 | Sortie & CRH | `HospitalDischargeSummary`, statut Draft |
| BF-HOS-05 | Mouvements entités/sorties | 8+ pages sous `Mouvements/` |
| BF-HOS-06 | Vue service | `PancarteGlobale`, `PatientsHospitalises` |

#### BF-FAC — Facturation

| Id | Besoin | Implémentation |
|----|--------|----------------|
| BF-FAC-01 | Dossier facturation admission | `FacturationAdmissionDossier.razor` + onglets |
| BF-FAC-02 | Génération facture | `TryGenerateFactureAsync`, `FactureStatuses` |
| BF-FAC-03 | Lignes séjour / pharmacie | `AdmissionBillingService` |
| BF-FAC-04 | Avances | `AdmissionAdvance`, `AdmissionAdvanceStatuses` |
| BF-FAC-05 | PDF | `GET /api/billing/factures/{id}/pdf` |

#### BF-REG — Régie

| Id | Besoin | Implémentation |
|----|--------|----------------|
| BF-REG-01 | Encaissement | `RegieService`, `RegieEncaissementModal` |
| BF-REG-02 | Transferts caisses | `/mod/regie/transferts`, `EncaissementTransfer` |
| BF-REG-03 | Réceptions | `/mod/regie/receptions` |
| BF-REG-04 | Remboursements | `/mod/regie/remboursements`, `RegieRefundStatuses` |
| BF-REG-05 | Versements banque | `/mod/regie/versements`, `RegieVersement` |

#### BF-PA — ParkAuto

| Id | Besoin | Implémentation |
|----|--------|----------------|
| BF-PA-01 | Flotte véhicules | `VehicleService`, `/mod/park-auto/vehicles` |
| BF-PA-02 | Missions | `VehicleMissionService`, `/mod/park-auto/missions` |
| BF-PA-03 | Maintenance / carburant | `MaintenanceService`, `FuelService` |
| BF-PA-04 | Lien séjour | FK `HospitalStayId` nullable |

---

## 10. Besoins non fonctionnels

### 10.1 Performance

- Pagination obligatoire (`pageSize` clampé 5–100 dans `PatientService`).
- Requêtes lecture `AsNoTracking()` sur listes.
- Index SQL sur clés métier (CIN, numéros admission/facture/avance).

### 10.2 Sécurité

- Hachage **PBKDF2-HMAC-SHA256** — 100 000 itérations (`PasswordHasher`).
- Enveloppe `PBKDF2$iterations$salt$hash`.
- Cookies d'authentification — expiration glissante **8 h**.
- Middleware **`AgentHttpAccess`** pour rôles agents de saisie.

### 10.3 Disponibilité et intégrité

- FK avec `DeleteBehavior` explicite (Restrict sur entités référentielles, Cascade sur détails).
- Transactions implicites EF sur `SaveChangesAsync`.
- Bootstrap migrations au démarrage (`AuthDataBootstrap`).

### 10.4 Maintenabilité

- Constantes statiques par domaine (`FactureStatuses`, `VehicleMissionStatuses`, …).
- Catalogue unique modules (`OfficialModuleCatalog`).
- Composants Razor découpés par sous-système.

### 10.5 Utilisabilité

- `PortalLayout` + sidebars modulaires (`HospitalisationSidebar`, `FacturationSidebar`, `RegieSidebar`, `ParkAutoSidebar`).
- Branding unifié (`Components/Branding/AppLogo.razor`).
- Modales métier (`RegieEncaissementModal`, `HospitalPatientExitModal`, …).

---

## 11. Contraintes techniques

| Contrainte | Détail |
|------------|--------|
| Runtime | .NET 8 |
| Hébergement | ASP.NET Core Kestrel |
| SGBD | SQL Server (chaîne `DefaultConnection`) |
| UI | Blazor Server — état circuit côté serveur |
| ORM | EF Core — pas de requêtes SQL brutes métier |
| Auth | Cookie — pas de JWT dans l'implémentation actuelle |
| Fichiers | Photos patients sous `WebRootPath/uploads/patients` |
| PDF | QuestPDF licence Community |

---

## 12. Identification des acteurs

### 12.1 Acteurs humains

| Acteur | Description |
|--------|-------------|
| Super Admin National | Gouvernance tous établissements, sélection contexte |
| Admin Local | Paramétrage d'un établissement |
| Médecin | Consultation, décisions, CRH |
| Infirmier chef | Supervision soins hospitaliers |
| Infirmier | Observations, exécution soins |
| Agent administratif | Admissions (selon routes), facturation, saisie |
| Pharmacien | Module pharmacie, facturation liée |
| Patient | Bénéficiaire — non authentifié |

### 12.2 Acteurs système

| Acteur | Rôle |
|--------|------|
| SQL Server | Persistance |
| Serveur Blazor | UI + services |
| Navigateur | Client léger SignalR |
| QuestPDF | Rendu factures |

---

## 13. Description des rôles utilisateurs

### 13.1 Matrice rôles (seed `ApplicationDbContext`)

| Id | Rôle | `EtablissementId` typique | Modules (via `AuthDataBootstrap`) |
|----|------|---------------------------|-----------------------------------|
| 6 | AdminNational | `null` (tous) | Tous IDs officiels |
| 1 | AdminLocal | Établissement assigné | Tous IDs officiels |
| 3 | Medecin | Local | 1, 6, 7, 9, 12 (ParkAuto) |
| 4 | InfirmierChef | Local | 1, 5, 7, 9, 12 |
| 5 | Infirmier | Local | 1, 7, 11, 12 |
| 7 | Pharmacien | Local | 1, 5, 3, 2 |
| 2 | Administratif | Local | 1, 4, 2, 3, 9, 12 |

### 13.2 Comptes de démonstration

| Username | Rôle | Mot de passe seed |
|----------|------|-------------------|
| `superadmin` | AdminNational | `Admin123!` |
| `admin`, `admin_oujda`, … | AdminLocal | `Admin123!` |
| `medecin1`, `med_oujda` | Medecin | `Test123!` |
| `regie1`, `agent_oujda` | Administratif | `Test123!` |

### 13.3 Politique service → modules

`HospitalServiceModulePolicy` restreint les modules assignables lors de la création utilisateur selon le **service hospitalier** (ex. service SAA — facturation/régie/recouvrement).

### 13.4 Agents de saisie

`HospitalOrgLabels.IsAgentDeSaisieRole` identifie les rôles « agent ». Le middleware `AgentHttpAccess` n'autorise en HTTP GET que : `/menu`, `/mod/facturation`, `/mod/admissions`, `/patients`, assets statiques — **bloque** hospitalisation, régie, recouvrement.

---

# PARTIE 3 — ARCHITECTURE GÉNÉRALE

## 14. Architecture globale du système

### 14.1 Vue d'ensemble

Le système suit une architecture **3-tiers logique** :

1. **Présentation** — Blazor (`Pages/`, `Components/`).  
2. **Métier** — Services (`Services/*`).  
3. **Données** — EF Core + SQL Server.

```mermaid
flowchart TB
    subgraph Client["Tier 1 — Client"]
        Browser[Navigateur Web]
    end
    subgraph Server["Tier 2 — Serveur ASP.NET Core"]
        Blazor[Blazor Server Host]
        SignalR[Circuit SignalR]
        API[Endpoints REST minimaux]
        Svc[Couche Services]
    end
    subgraph Data["Tier 3 — Données"]
        EF[EF Core DbContext]
        SQL[(SQL Server)]
    end
    Browser <-->|HTTPS + WSS| Blazor
    Blazor --> SignalR
    Blazor --> API
    Blazor --> Svc
    API --> Svc
    Svc --> EF --> SQL
```

### 14.2 Patron « Admission Hub »

`PatientAdmission` est le **point d'ancrage** relationnel entre :

- `Consultation`, `AdmissionPrestation`, `Facture`
- `HospitalStay`, `AdmissionMovement`, `AdmissionStayLine`
- `AdmissionPharmacyLine`, `AdmissionAdvance`, etc.

Ce patron évite les synchronisations ad hoc entre modules.

---

## 15. Architecture technique

### 15.1 Stack détaillée

| Couche | Technologie | Fichier pivot |
|--------|-------------|---------------|
| Runtime | .NET 8 | `SIH_ENOVA_PFE.csproj` |
| Web | ASP.NET Core | `Program.cs` |
| UI | Blazor Server | `Components/App.razor` |
| ORM | EF Core 8.0.15 | `ApplicationDbContext.cs` |
| Auth | Cookie Authentication | `Program.cs` L67–75 |
| PDF | QuestPDF | `FacturePdfRenderer.cs` |

### 15.2 Pipeline HTTP (`Program.cs`)

Ordre pertinent :

1. `UseStaticFiles`  
2. `UseAntiforgery`  
3. `UseAuthentication` / `UseAuthorization`  
4. Middleware **AgentHttpAccess** (L110–139)  
5. Endpoints `/auth/*`, `/api/billing/*`, `/api/profile/*`  
6. `MapRazorComponents<App>()` + mode interactif serveur

### 15.3 Blazor Server — fonctionnement

- Chaque utilisateur connecté détient un **circuit** SignalR.
- Les composants interactifs (`@rendermode InteractiveServer`) déclenchent des allers-retours serveur.
- Les services **Scoped** sont liés au scope du circuit (une instance par utilisateur/session circuit).
- `IDbContextFactory<ApplicationDbContext>` permet des contextes **courts** pour éviter la rétention de contexte EF sur opérations longues.

**Avantage PFE :** développement rapide, logique métier 100 % C#, pas de API SPA séparée.  
**Contrainte :** montée en charge = connexions serveur actives (scalabilité verticale + éventuel Azure SignalR Service en production nationale).

---

## 16. Architecture logicielle

### 16.1 Découpage des dossiers

```
SIH_ENOVA_PFE/
├── Components/       # UI réutilisable + Layouts + Branding
├── Data/             # ApplicationDbContext
├── Migrations/       # Évolutions schéma
├── Models/           # Entités + constantes métier
├── Pages/            # Routes Razor (Mod/, Patients/, Admin/, Auth/)
├── Security/         # AuthPolicies, AgentHttpAccess
├── Services/         # Logique métier par domaine
└── Program.cs        # Composition root
```

### 16.2 Principes SOLID appliqués

| Principe | Application |
|----------|-------------|
| SRP | Un service par domaine (`PatientService`, `RegieService`, …) |
| OCP | Extension par nouveaux modules sans modifier le cœur auth |
| DIP | Composants dépendent des services injectés, pas de `new DbContext()` |

### 16.3 DTOs et modèles de formulaire

Les services exposent des DTOs (`PatientDtos`, `AdmissionDtos`, `FacturationDtos`, `HospitalisationDtos`, `ParkAutoDtos`) pour découpler les entités EF des vues.

---

## 17. Architecture modulaire

### 17.1 Référentiel `OfficialModuleCatalog`

- **Source unique de vérité** pour menu, cartes module, filtrage RBAC admin.
- `FilterAndOrder` — ordre d'affichage canonique Enova Santé.
- `RetiredProductRoutes` — masque les anciennes routes dans la navigation produit.

### 17.2 Résolution des modules utilisateur (`MenuService`)

Algorithme (`GetModulesForUserAsync`) :

1. Charger modules liés au **rôle** (`RoleModules`).  
2. Fusionner / surcharger avec **`UserModules`** actifs.  
3. Filtrer par `OfficialModuleCatalog.FilterAndOrder`.  
4. Dériver routes autorisées + **sous-routes** (hospitalisation, facturation, park-auto).

### 17.3 Navigation contrôlée (`PortalLayout`)

- `GetAllowedRoutesForUserAsync(userId)` au chargement.
- `NavRouteAllowed(path)` — booléen pour afficher liens sidebar.
- Redirection vers `/access-denied` si route non autorisée.

### 17.4 Composants chrome par module

| Module | Chrome / Sidebar |
|--------|------------------|
| Hospitalisation | `HospitalisationPageChrome`, `HospitalisationSidebar` |
| Facturation | `PatientFacturationChrome`, `FacturationSidebar` |
| Régie | `RegiePageChrome`, `RegieSidebar` |
| ParkAuto | `ParkAutoNav`, `ParkAutoSidebar` |

---

## 18. Architecture sécurité

Voir **PARTIE 9** pour le détail. Synthèse :

- **Authentification** : cookies + claims.  
- **Autorisation navigation** : `MenuService` (pas d'attribut `[Authorize(Roles=…)]` par page module — contrôle par routes).  
- **Autorisation HTTP agents** : middleware dédié.  
- **Politique legacy** : `AuthPolicies.LegacyModulesRetired` → deny all (pages `/mod/dossier-medical`, etc.).

---

## 19. Architecture multi-établissements

### 19.1 Entité `Etablissement`

- Code unique (`HasIndex` filtré `IsDeleted = 0`).
- Soft delete (`IsDeleted`, `DeletedAt`).
- Collections : `Users`, `Patients`.

### 19.2 Isolation des données

Filtrage systématique par `EtablissementId` :

- Patients propriétaires : `Patient.EtablissementId`.
- Admissions : `PatientAdmission.EtablissementId`.
- Séjours, factures, véhicules : idem.

### 19.3 Admin National — contexte dynamique

```csharp
// PatientService.ResolveEffectiveEstablishmentIdAsync
if (IsNationalAdmin(user)) {
    await _currentEtab.HydrateAsync();
    return _currentEtab.SelectedId; // localStorage: sih_sa_current_etab_id_v1
}
```

Sans sélection d'établissement, les listes patients affichent un **message contextuel** invitant à choisir un périmètre.

### 19.4 Partage inter-établissements

```
Patient (propriétaire: Etab A)
    └── PatientEstablishmentShare → visible chez Etab B
```

Import (`ImportToCurrentEstablishmentAsync`) : **aucune copie** de `Patient`, seulement une ligne de partage.

---

## 20. Architecture base de données

### 20.1 EF Core Code First

- **DbContext** : `ApplicationDbContext` — 40+ `DbSet`.
- **Configuration** : `OnModelCreating` — index, précisions décimales, seeds.
- **Migrations** : historique depuis avril 2026 (admissions, hospitalisation, facturation Enova, ParkAuto, lien mission–séjour).

### 20.2 `IDbContextFactory`

Enregistrement dans `Program.cs` :

```csharp
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

Permet aux services Scoped de créer `await using var db = await _dbFactory.CreateDbContextAsync()` — pattern adapté Blazor Server.

### 20.3 Index métier critiques

| Index | Table | Objectif |
|-------|-------|----------|
| Unique `(EtablissementId, Cin)` | Patients | Unicité identité locale |
| Unique `(EtablissementId, AdmissionNumber)` | PatientAdmissions | Numérotation |
| Unique `(EtablissementId, FactureNumber)` | Factures | Conformité comptable |
| Unique filtré lit actif | HospitalStays | Un lit = un patient actif |
| Unique `(RoleId, ModuleId)` | RoleModules | RBAC |

---

# PARTIE 4 — DESCRIPTION DES MODULES

## 21. Modules métier — description détaillée

Chaque module ci-dessous est décrit selon : **objectifs**, **fonctionnalités**, **workflows**, **acteurs**, **interactions**, **artefacts code**.

---

### 21.1 Authentification, RBAC et administration

**Objectifs** : garantir l'identification des utilisateurs, restreindre l'accès aux modules et administrer établissements/comptes.

**Fonctionnalités réelles** :
- Page `Pages/Auth/Login.razor` — connexion AJAX vers `POST /auth/login`.
- `AuthService.ValidateLoginAsync` — vérification PBKDF2.
- `AuthDataBootstrap.EnsureAsync` au démarrage — migrations, réparation mots de passe, `RoleModules`.
- Administration : `Pages/Admin/Users/Index.razor`, `Pages/Admin/Etablissements/Index.razor`, `Pages/Admin/LocalAdmins/Index.razor`.
- Profil : `Pages/Settings.razor`, `ProfileService.ChangePasswordAsync`.

**Workflow authentification** : voir §25.8.

**Acteurs** : tous les utilisateurs internes.

**Interactions** : alimente `MenuService` (modules), `CurrentEstablishmentService` (national), filtre `PatientService.ResolveEffectiveEstablishmentIdAsync`.

**Entités** : `User`, `Role`, `Module`, `RoleModule`, `UserModule`, `LoginHistory`, `AuditLog`.

---

### 21.2 Tableau de bord / BI (`/menu`)

**Objectifs** : hub central de navigation vers les modules autorisés.

**Fonctionnalités** :
- `Pages/Menu/Index.razor` — cartes modules via `MenuCatalog` / `OfficialModuleCatalog.ToMenuDefinitions()`.
- Affichage conditionnel selon modules utilisateur.

**Acteurs** : tous rôles connectés.

**Interactions** : point d'entrée vers chaque module ; pas de persistance métier propre.

---

### 21.3 Gestion des patients (`/patients`)

**Objectifs** : référentiel patient par établissement avec extension inter-réseau.

**Fonctionnalités** (`PatientService`) :
- `SearchAsync` — filtres : IPP, CIN, nom, prénom, sexe, date naissance, téléphone, ville ; flag `InterEtablissement`.
- `CreateAsync` / `UpdateAsync` — contrôle CIN `CheckCinAsync`.
- `GetDetailForUserAsync` — droits lecture selon propriétaire/partage.
- `ImportToCurrentEstablishmentAsync` — création `PatientEstablishmentShare`.
- `SavePhotoAsync` — stockage fichier.

**Pages** : `Index.razor`, `Create.razor`, `Edit.razor`, `Details.razor`.

**Workflow** :
1. Recherche locale ou inter-établissement.
2. Si patient externe → import (partage).
3. Création admission depuis fiche patient (`/patients/{id}/admissions/create`).

**Acteurs** : Administratif, AdminLocal, AdminNational ; Médecin (lecture filtrée).

**Interactions** : → `AdmissionService` ; ← `Etablissement`.

**Note produit** : route `/patients` dans `RetiredProductRoutes` pour cartes menu officielles, mais **fonctionnelle** via liens facturation et agents.

---

### 21.4 Admissions (`/mod/admissions`, `/patients/.../admissions/create`)

**Objectifs** : ouvrir et suivre le séjour administratif du patient.

**Fonctionnalités** (`AdmissionService`) :
- `CreateAsync`, `UpdateAsync`, `CloseAsync`, `CancelAsync`.
- Statuts : `AdmissionWorkflowStatuses` (Ouverte, En cours, Clôturée, Annulée).
- Champs débiteur : `DebtorType`, convention, organisme, PEC (`MontantPecDemande`, `MontantPecAccorde`).
- `CreatedByUserId` — traçabilité opérateur.
- `ConsultationStatus` — lien workflow consultation.

**Composants UI** : `PatientAdmissionFormDrawer`, `PatientAdmissionFormPanel`, `PatientAdmissionsTab`, `AdmissionPrestationsPanel`.

**Workflow** : voir §25.2.

**Acteurs** : Administratif, AdminLocal.

**Interactions** : → Consultation, Hospitalisation, Facturation, Prestations.

---

### 21.5 Dossier de consultation (`/mod/dossier-consultation`)

**Objectifs** : documenter l'acte consultatoire lié à une admission.

**Fonctionnalités** (`DoctorConsultationService`) :
- Liste admissions consultables « du jour ».
- Session : `DossierConsultationSession.razor` route `/mod/dossier-consultation/consultation/{AdmissionId}`.
- Persistance consultation, prescription (1:1), examens, avis spécialisés.

**Pages satellites** (liées au parcours) :
- `/mod/bilans`, `/mod/ordonnances`, `/mod/avis-specialises`.

**Acteurs** : Médecin (principal), AdminNational en supervision.

**Interactions** : ← `PatientAdmission` ; → Pharmacie (ordonnances) ; → Hospitalisation (décision d'admission).

---

### 21.6 Hospitalisation (`/mod/hospitalisations`)

**Objectifs** : gérer le séjour physique (lit, service, soins, sortie).

**Fonctionnalités** (`HospitalisationService`) :
- `ListStaysAsync`, `CreateStayAsync`, `GetDossierAsync`.
- Transferts : `HospitalStayMovement`, modale `HospitalProvisionalTransferModal`.
- Sortie : `HospitalPatientExitModal`, `HospitalDischargeSummary`.
- Soins : `HospitalPrescription`, `HospitalObservation`, `HospitalBiologyOrder`, `HospitalTransfusion`.

**Sous-routes** (expansion `MenuService`) :

| Route | Page |
|-------|------|
| `/mod/hospitalisations` | `Index.razor` |
| `/mod/hospitalisations/create` | `Create.razor` |
| `/mod/hospitalisations/{StayId}` | `Dossier.razor` |
| `/mod/hospitalisations/entrees-sorties` | `EntreesSorties.razor` |
| `/mod/hospitalisations/patients-entrants` | `PatientsEntrants.razor` |
| `/mod/hospitalisations/transferts` | `Transferts.razor` |
| `/mod/hospitalisations/lits-disponibles` | `LitsDisponibles.razor` |
| `/mod/hospitalisations/service/pancarte-globale` | `PancarteGlobale.razor` |

**Composants** (25 fichiers `Components/Hospitalisation/`) : panels pancarte, prescriptions, missions ambulance (`HospitalAmbulanceMissionModal`).

**Workflow** : voir §25.4.

**Acteurs** : Médecin, Infirmier, InfirmierChef.

**Interactions** : ← Admission ; → ParkAuto ; → Facturation (lignes séjour).

---

### 21.7 Pharmacie (`/mod/pharmacie`)

**Objectifs** : interface module pharmacie (délivrance, stock — évolutif).

**Fonctionnalités actuelles** :
- Page hub `Pharmacie.razor`.
- Données hospitalières : `AdmissionPharmacyLine`, `HospitalPrescription` / lignes.
- Rôle `Pharmacien` — modules 1, 5, 3, 2.

**Acteurs** : Pharmacien.

**Interactions** : ← Consultation (`Prescription`) ; ← Hospitalisation ; → Facturation (lignes pharmacie admission).

---

### 21.8 Bloc opératoire (`/mod/bloc-operatoire`)

**Objectifs** : planification et suivi interventions chirurgicales.

**Pages** :
- `BlocOperatoire.razor`
- `ComptesRendusOperatoires.razor`
- `DossierAnesthesie.razor`

**Organisation seed** : service `Bloc Opératoire` (id 8), unité `Bloc principal`.

**Acteurs** : Médecin, Infirmier (accès selon modules).

**Interactions** : ← Admission ; lien prestations catalogue possible.

---

### 21.9 Facturation (`/mod/facturation`)

**Objectifs** : transformer prestations et séjour en factures, synchroniser paiements.

**Fonctionnalités** (`FacturationService`, `AdmissionBillingService`) :
- Hub : `FacturationHub.razor`.
- Liste admissions facturables : `FacturationAdmissionsList.razor`.
- Dossier admission : `FacturationAdmissionDossier.razor` — onglets :
  - `FacturationAdmissionSejourTab`
  - `FacturationAdmissionMouvementsTab`
  - `FacturationAdmissionPharmacieTab`
  - `FacturationAdmissionAvancesTab`
- `TryGenerateFactureAsync` — respecte `FactureStatuses.BlockingGeneration`.
- `ForfaitApplied` — facturation séjour seule si forfait.
- PDF : endpoint autorisé `RequireAuthorization`.

**Statuts facture** (`FactureStatuses`) : Brouillon, Générée, PayéePartiellement, Payée, Annulée.

**Acteurs** : Administratif, Pharmacien (lecture/facturation selon modules).

**Interactions** : ← Admission, Prestations ; → Régie (`Encaissement`).

---

### 21.10 Régie (`/mod/regie`)

**Objectifs** : encaissements, transferts inter-caisses, versements bancaires, remboursements.

**Fonctionnalités** (`RegieService`) :
- Encaissements liés facture ou admission (`EncaissementCollectionTypes` : Règlement, Avance, Remboursement).
- `EncaissementTransfer` — statuts : En attente, Envoyé, Reçu, Reçu avec réserve, Refusé.
- `RegieVersement` — ventilation espèces/chèque/TPE/virement.
- Modales : `RegieEncaissementModal`, `RegieRefundModal`, `RegieVersementModal`.

**Sous-pages** :
- `/mod/regie/transferts`, `/receptions`, `/remboursements`, `/versements`.

**Référentiels** : `RegieCashRegisters`, `RegieBankAccounts`.

**Acteurs** : Administratif (unité SAA Régie).

**Interactions** : ← Facturation ; impact `PatientAdmission.PaymentStatus`.

---

### 21.11 Recouvrement (`/mod/recouvrement`)

**Objectifs** : suivi des créances et impayés post-facturation.

**Fonctionnalités** :
- Page `Recouvrement.razor`.
- S'appuie sur factures non soldées et encaissements en attente.

**Acteurs** : Administratif (module id 3 — aussi Pharmacien).

**Interactions** : ← Facturation, Régie.

---

### 21.12 Planification RDV (`/mod/rdv`)

**Objectifs** : gestion des rendez-vous hospitaliers.

**Fonctionnalités** : page `Rdv.razor` — planification (évolutif vers entités RDV dédiées).

**Acteurs** : Administratif, Médecin (module 9).

**Interactions** : ← Patients, Admissions futures.

---

### 21.13 Urgences (`/mod/urgence`)

**Objectifs** : traiter les admissions non programmées.

**Fonctionnalités** : `Urgence.razor` — service seed « Urgences » (id 7).

**Acteurs** : Infirmier (module 11), Médecin.

**Interactions** : → Admission rapide ; → Hospitalisation.

---

### 21.14 ParkAuto (`/mod/park-auto`)

**Objectifs** : gestion flotte et missions de transport.

**Fonctionnalités** :
- `VehicleService` — CRUD véhicules, statuts (`Disponible`, `EnMission`, `Maintenance`).
- `VehicleMissionService` — départ/retour, priorités (`Normale`, `Urgente`).
- `MaintenanceService`, `FuelService`.
- `ParkAutoDataBootstrap` — module id 12, données seed Oujda.

**Pages** : `Index`, `Vehicles`, `Missions`, `Maintenance`, `Fuel`.

**Lien hospitalier** : `VehicleMission.HospitalStayId` (nullable FK, `SetNull` on delete stay).

**Workflow** : voir §25.7.

**Acteurs** : Administratif, personnel logistique.

**Interactions** : ← `HospitalStay` ; composant `HospitalAmbulanceTransfersPanel`.

---

# PARTIE 5 — UML

## 22. Diagrammes UML

Tous les diagrammes **PlantUML** complets (cas d'utilisation global, par module, classes, séquences, activités, états) sont dans :

**[ANNEXE_UML_PLANTUML.md](./ANNEXE_UML_PLANTUML.md)**

### 22.1 Liste des diagrammes fournis

| § Annexe | Type | Sujet |
|----------|------|-------|
| A.1 | Use Case | Global système |
| A.2–A.12 | Use Case | Par module officiel |
| B.1 | Class | Domaine cœur (Patient/Admission) |
| B.2 | Class | RBAC |
| B.3 | Class | Facturation/Régie |
| B.4 | Class | Hospitalisation |
| B.5 | Class | ParkAuto |
| C.1–C.8 | Sequence | Auth, Patient import, Admission, Consultation, Facture PDF, Encaissement, Séjour, Mission |
| D.1–D.6 | Activity | Patient, Admission, Hospitalisation, Facturation, Urgence, Ambulance |
| E.1–E.4 | State | Admission, HospitalStay, Facture, VehicleMission |

---

# PARTIE 6 — MERISE

## 23. Modélisation MERISE

Le détail **dictionnaire de données**, **MCD textuel**, **MLD relationnel**, **MPD SQL** et **ERD Mermaid** sont dans :

**[ANNEXE_MERISE_SQL.md](./ANNEXE_MERISE_SQL.md)**

### 23.1 Synthèse MCD (entités associatives)

**Entités fortes** : ETABLISSEMENT, PATIENT, UTILISATEUR, ROLE, MODULE, SERVICE_HOSPITALIER, UNITE_HOSPITALIERE, MEDECIN, VEHICULE.

**Associations** :
- ETABLISSEMENT **héberge** PATIENT (1,N)
- PATIENT **concerne** ADMISSION (1,N) — attributs : N°Admission, statuts, montants
- ADMISSION **génère** SEJOUR_HOSPITALISATION (0,N)
- ADMISSION **produit** FACTURE (0,N)
- PATIENT **partagé vers** ETABLISSEMENT via PARTAGE (N,N)
- ROLE **autorise** MODULE (N,N) — table ROLE_MODULE
- UTILISATEUR **surcharge** MODULE (N,N) — table USER_MODULE

### 23.2 Règles de gestion MERISE

| RG | Règle |
|----|-------|
| RG-01 | Un CIN est unique par établissement propriétaire du dossier |
| RG-02 | Un numéro d'admission est unique par établissement |
| RG-03 | Un lit actif ne peut accueillir qu'un seul séjour Active par établissement |
| RG-04 | Une consultation est liée à au plus une prescription |
| RG-05 | Un CRH (`HospitalDischargeSummary`) est unique par séjour |

---

# PARTIE 7 — ANALYSE BASE DE DONNÉES

## 24. Entités et tables

### 24.1 Tables RBAC et organisation

| Table | Rôle |
|-------|------|
| `Etablissements` | Périmètre multi-tenant |
| `Roles` | Profils métiers |
| `Users` | Comptes — FK Role, Service, Unité, Etablissement? |
| `Modules` | Modules fonctionnels (Name, Route) |
| `RoleModules` | Junction RBAC par rôle |
| `UserModules` | Surcharge par utilisateur |
| `ServiceHospitals` | Services médicaux/administratifs |
| `HospitalUnits` | Unités par service |
| `Doctors` | Extension 1:1 User pour médecins |
| `LoginHistories` | Traçabilité connexions |
| `AuditLogs` | Journal actions |

### 24.2 Tables patient et parcours

| Table | Rôle |
|-------|------|
| `Patients` | Identité + données médicales + défauts débiteur |
| `PatientEstablishmentShares` | Visibilité inter-établissements |
| `PatientAdmissions` | **Pivot** parcours |
| `Consultations` | Acte consultatoire |
| `Prescriptions` / `PrescriptionItems` | Ordonnance |
| `RequestedExams` | Examens demandés |
| `SpecialistOpinionRequests` | Avis spécialisés |

### 24.3 Tables hospitalisation

| Table | Rôle |
|-------|------|
| `HospitalStays` | Séjour lit/chambre |
| `HospitalStayMovements` | Transferts |
| `HospitalObservations` | Notes de soins |
| `HospitalPrescriptions` / `HospitalPrescriptionLines` | Prescriptions hospitalières |
| `HospitalBiologyOrders` | Demandes biologie |
| `HospitalTransfusions` | Transfusions |
| `HospitalDischargeSummaries` | CRH 1:1 séjour |

### 24.4 Tables facturation

| Table | Rôle |
|-------|------|
| `PrestationCatalogs` | Catalogue tarifaire établissement |
| `AdmissionPrestations` | Lignes actes sur admission |
| `AdmissionStayLines` | Lignes séjour facturables |
| `AdmissionPharmacyLines` | Lignes pharmacie |
| `AdmissionAdvances` | Acomptes |
| `AdmissionMovements` | Mouvements facturation séjour |
| `Factures` / `FactureLines` | Documents facturation |
| `Encaissements` | Paiements |
| `EncaissementTransfers` | Transferts caisses |
| `RegieVersements` | Versements banque |
| `AdmissionRefunds` | Remboursements |

### 24.5 Tables ParkAuto

| Table | Rôle |
|-------|------|
| `Vehicles` | Flotte par établissement |
| `VehicleMissions` | Missions transport |
| `VehicleMaintenances` | Entretien |
| `FuelLogs` | Consommation carburant |

### 24.6 Navigation properties (EF Core)

Les relations sont configurées dans `OnModelCreating` — exemple :

```csharp
entity.HasOne(x => x.PatientAdmission)
    .WithMany(x => x.HospitalStays)
    .HasForeignKey(x => x.PatientAdmissionId)
    .OnDelete(DeleteBehavior.Restrict);
```

`PatientAdmission` expose les collections navigables utilisées par les services pour chargement eager/lazy via `Include`.

---

# PARTIE 8 — WORKFLOWS

## 25. Cycles de vie métier

### 25.1 Cycle de vie patient

| Étape | Action code | Entité |
|-------|-------------|--------|
| 1 | Création dossier | `PatientService.CreateAsync` |
| 2 | Recherche locale/inter | `SearchAsync(InterEtablissement)` |
| 3 | Import établissement cible | `PatientEstablishmentShare` |
| 4 | Admission | `AdmissionService.CreateAsync` |
| 5 | Parcours soins | Consultation / HospitalStay |
| 6 | Facturation / clôture | `FacturationService`, `CloseAsync` |

### 25.2 Cycle de vie admission

**Statuts** (`AdmissionWorkflowStatuses`) :

```
Ouverte → En cours → Clôturée
              ↘ Annulée (action dédiée CancelAsync)
```

**Champs connexes** :
- `PaymentStatus` — Non facturé → soldé (via encaissements)
- `ConsultationStatus` — En attente → réalisée
- `ForfaitApplied` — impact règles facturation

### 25.3 Cycle de vie consultation

1. Médecin ouvre `/mod/dossier-consultation`.
2. Sélection admission « du jour ».
3. Session `/consultation/{AdmissionId}` — sauvegarde `Consultation`.
4. Génération `Prescription` + items si nécessaire.
5. Examens / avis — tables satellites.

### 25.4 Cycle de vie hospitalisation

**Statuts séjour** (`HospitalStay.Status`) : `Active`, `Discharged`, `Cancelled`.

```
Admission existante → CreateStayAsync (Active, lit unique)
    → Observations / prescriptions / transferts (HospitalStayMovement)
    → Sortie → DischargeSummary (Draft → validé)
    → Status = Discharged
```

**Contrainte** : index unique `(EtablissementId, RoomCode, BedCode)` WHERE Status = 'Active'.

### 25.5 Workflow facturation

1. Saisie prestations (`PrestationService`) et lignes séjour/pharmacie (`AdmissionBillingService`).
2. `AdmissionFinancialTotalsSync` — recalcul totaux admission.
3. `TryGenerateFactureAsync` — si statut facture existante ∉ `BlockingGeneration`.
4. Encaissement via `RegieService` — mise à jour `FactureStatuses` via `FacturePaymentSync`.
5. Export PDF si autorisé.

### 25.6 Workflow urgence

1. Accès `/mod/urgence`.
2. Création admission accélérée (type urgence).
3. Branchement hospitalisation ou consultation selon gravité.

### 25.7 Workflow ambulance

1. Séjour actif identifié (`HospitalStay`).
2. `HospitalAmbulanceMissionModal` ou page Missions.
3. Création `VehicleMission` avec `HospitalStayId`, `Priority`, conducteur.
4. `Vehicle.Status` → `EnMission`.
5. Retour mission — km retour, `Terminee`, véhicule `Disponible`.

### 25.8 Workflow authentification

1. GET `/auth/antiforgery` — jeton.
2. POST `/auth/login` — validation + cookie.
3. Navigation `/menu` — chargement modules `MenuService`.
4. POST `/auth/logout` ou GET logout — purge cookies/session.

Diagrammes séquence/activité : **Annexe UML §C et §D**.

---

# PARTIE 9 — SÉCURITÉ

## 26. Authentification et RBAC

### 26.1 Authentification

| Élément | Implémentation |
|---------|----------------|
| Schéma | Cookie (`CookieAuthenticationDefaults`) |
| Login | `POST /auth/login` |
| Claims | `UserId`, `Role`, `ClaimTypes.Name`, `GivenName` |
| Durée | `ExpireTimeSpan = 8h`, sliding |
| Mots de passe | PBKDF2 — `PasswordHasher.Hash/Verify` |
| Anti-CSRF | `ValidateRequestAsync` sur login et change-password |

### 26.2 Autorisation — deux niveaux

**Niveau 1 — Authentification ASP.NET** : `[Authorize]` implicite via `AuthorizeRouteView` (`Components/Routes.razor`).

**Niveau 2 — Autorisation modules (métier)** :
- `MenuService.GetAllowedRoutesForUserAsync`
- Filtrage UI dans `PortalLayout`
- Pas d'accès sidebar = pas de navigation (soft deny)

**Niveau 3 — Agents de saisie (HTTP)** :
- Middleware `AgentHttpAccess` — liste blanche chemins.

### 26.3 RBAC dynamique

```
Modules effectifs = f(RoleModules, UserModules actifs)
Routes autorisées = Modules effectifs + sous-routes (MenuService)
```

`AuthDataBootstrap.EnsureRoleModulesAsync` garantit la cohérence seed après migration.

### 26.4 Isolation multi-établissement

- Utilisateur local : `User.EtablissementId` fixe.
- National : `CurrentEstablishmentService.SelectedId` (localStorage).
- Services : `ResolveEffectiveEstablishmentIdAsync`, `FacturationService.EnsureEtablissementAccessAsync`.

### 26.5 Accès patient sécurisé

- Propriétaire OU partage actif pour lecture locale.
- `CanModifyPatientAsync` — modification réservée établissement propriétaire.
- Médecin : filtre admissions où il est traitant (`IsDoctor`).

---

# PARTIE 10 — INTEROPÉRABILITÉ

## 27. Écosystème patient national

### 27.1 Mécanisme implémenté

| Mécanisme | Description |
|-----------|-------------|
| Recherche inter-étab. | `PatientSearchFilters.InterEtablissement = true` désactive le filtre établissement seul |
| Badge étranger | `ShowForeignBadge` si patient d'un autre établissement sans partage local |
| Import | `ImportToCurrentEstablishmentAsync` — message : « une seule identité conservée » |
| Admin national | Bascule établissement — `sih_sa_current_etab_id_v1` |

### 27.2 Ce qui n'est pas encore une fédération physique

Le PFE utilise **une base SQL** avec colonne `EtablissementId` (multi-tenant logique). L'architecture cible nationale prévoit :

- bases régionales répliquées ;
- index national CIN ;
- API FHIR Patient/Encounter ;
- bus d'événements pour synchronisation.

### 27.3 Scalabilité et cloud

- **Vertical** : serveur Blazor + SQL Server scale-up.
- **Horizontal Blazor** : Azure SignalR Service + plusieurs instances.
- **Data** : sharding par `EtablissementId` ou par région.
- **Cloud** : déploiement Azure App Service + Azure SQL — compatible stack actuelle.

---

# PARTIE 11 — ANALYSE TECHNIQUE

## 28. Choix technologiques

### 28.1 Blazor Server

**Choisi car** : productivité C# full-stack, état riche serveur, pas de duplication DTO API pour PFE, composants réutilisables (`Components/Hospitalisation/*`).

**Trade-off** : latence réseau sur chaque interaction ; dépendance connexion SignalR.

### 28.2 SQL Server

**Choisi car** : intégration native EF Core, index filtrés (lits actifs), types `decimal` précis pour finance, écosystème hospitalier Microsoft courant.

### 28.3 Architecture modulaire

**Choisi car** : déploiement progressif par hôpital, matrice `RoleModule` configurable, catalogue `OfficialModuleCatalog` évite dérive des routes.

### 28.4 EF Core

**Avantages constatés** :
- Migrations versionnées (`20260522040445_VehicleMissionHospitalStayLink`, etc.)
- Configuration fluent centralisée
- `IDbContextFactory` adapté Blazor
- Seeds reproductibles (établissements, rôles, véhicules)

### 28.5 Maintenabilité

- Services par domaine — tests unitaires possibles sur `AdmissionRules`, `AdmissionTotalsCalculator`.
- Constantes statiques — pas de « magic strings » dispersées.
- Bootstrap auth — réparation environnement dev après reset DB.

---

# PARTIE 12 — ANALYSE COMPARATIVE

## 29. SIH traditionnels vs eSanté Maroc

| Critère | SIH isolé traditionnel | eSanté Maroc (SIH_ENOVA_PFE) |
|---------|------------------------|------------------------------|
| **Architecture** | Monolithe local propriétaire | Couches .NET modulaires |
| **UI** | Hétérogène | Shell Blazor unifié + branding |
| **Patient** | Dossier local dupliqué | CIN + partage `PatientEstablishmentShare` |
| **Interopérabilité** | Export papier / fichier | Recherche nationale + import |
| **Workflow** | Variables selon site | Admission hub standardisé |
| **Facturation** | Souvent découplée | `Facture` ↔ `Admission` ↔ `Encaissement` |
| **Hospitalisation** | Module séparé | `HospitalStay` lié admission + lit unique actif |
| **Transport** | Non géré | ParkAuto + lien séjour |
| **Sécurité** | Comptes locaux | RBAC rôle + module + middleware agents |
| **Évolutivité** | Mise à jour lourde | Migrations EF, catalogue modules |
| **Centralisation** | Aucune | AdminNational + BI hub |
| **Traçabilité** | Limitée | `LoginHistory`, `CreatedByUserId`, soft delete établissements |

---

# PARTIE 13 — CONCLUSION

## 30. Conclusion et perspectives

### 30.1 Conclusion technique

Le projet **eSanté Maroc** démontre qu'un SIH national peut être structuré sur une stack **.NET 8 moderne**, avec une séparation claire **UI / Services / Données**, un modèle **EF Core** riche (40+ tables) et des mécanismes de sécurité **PBKDF2 + RBAC modulaire**. L'utilisation de **Blazor Server** a permis d'itérer rapidement sur des parcours complexes (hospitalisation, facturation multi-onglets, régies) tout en conservant la logique métier en C#.

Les choix d'indexation (CIN, lits actifs, numéros facture) et le patron **Admission Hub** constituent une base solide pour la montée en charge et la fédération future.

### 30.2 Conclusion fonctionnelle

Les modules officiels (**11**) couvrent le cycle hospitalier complet : du patient à la sortie, de la consultation à l'encaissement. Le partage inter-établissements via **`PatientEstablishmentShare`** répond directement à la problématique de fragmentation marocaine, sans imposer une duplication d'identité.

### 30.3 Améliorations futures

| Priorité | Évolution |
|----------|-----------|
| Haute | API REST/GraphQL nationale + FHIR Patient |
| Haute | Entités RDV et Urgences enrichies (tables dédiées) |
| Moyenne | Signature électronique CRH et factures |
| Moyenne | BI avec entrepôt de données régional |
| Basse | Application mobile Blazor Hybrid / MAUI pour infirmiers |

### 30.4 Perspectives de déploiement

1. **Pilote mono-établissement** — HP Oujda (données seed existantes).  
2. **Régional** — déploiement instance par région avec réplication index CIN.  
3. **National** — hub d'identité + SSO santé + monitoring centralisé.

### 30.5 Vision nationale

**eSanté Maroc** se positionne comme **référentiel SIH unifié** pour le Royaume : chaque établissement conserve la maîtrise de ses opérations quotidiennes, tandis que l'État et les réseaux de soins disposent d'une **continuité d'information patient** et d'indicateurs consolidés pour piloter la performance du système de santé.

---

## Références documentaires internes

| Document | Chemin |
|----------|--------|
| Conception v1 | `docs/CONCEPTION_PFE_eSante_Maroc.md` |
| Conception v2 (ce document) | `docs/CONCEPTION_PFE_eSante_Maroc_COMPLET.md` |
| Annexe UML PlantUML | `docs/ANNEXE_UML_PLANTUML.md` |
| Annexe MERISE / SQL | `docs/ANNEXE_MERISE_SQL.md` |
| Code source | `SIH_ENOVA_PFE/` |

---

*Fin du document de conception — eSanté Maroc PFE v2.0*
