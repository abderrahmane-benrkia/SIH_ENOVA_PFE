# Project analysis and documentation request

## User

@codebase

Tu es un expert en ingénierie logicielle et documentation technique.

Analyse TOUT le projet et génère une vision globale complète et précise du projet tel qu'il est ACTUELLEMENT dans le code.

Je veux les informations suivantes :

---

## 1. NOM ET IDENTITÉ DU PROJET
- Nom exact du projet (AppBranding, About.razor, etc.)
- Slogan / description courte
- Namespace / nom de la solution

---

## 2. STACK TECHNIQUE ACTUELLE
- Framework principal + version exacte
- Langage(s)
- Base de données + ORM + version exacte
- Toutes les dépendances NuGet (package + version exacte depuis le .csproj)
- Librairies JS/CSS dans wwwroot
- Ports de développement (launchSettings.json)

---

## 3. ARCHITECTURE GLOBALE
- Type d'architecture (monolithe, microservices, etc.)
- Structure des dossiers (arborescence complète)
- Pattern utilisé (MVC, MVVM, couches, etc.)
- Comment les couches communiquent entre elles

---

## 4. BASE DE DONNÉES
- Nom du DbContext
- Liste COMPLÈTE de tous les DbSets (toutes les tables)
- Relations principales entre les entités
- Données de seed (établissements, rôles, utilisateurs, etc.)

---

## 5. AUTHENTIFICATION ET SÉCURITÉ
- Type d'authentification (Cookie, JWT, etc.)
- Durée de session
- Mécanisme de hachage des mots de passe
- Liste COMPLÈTE des rôles (depuis Rbac.cs ou seed)
- Comment fonctionne le RBAC (double niveau ?)

---

## 6. MODULES FONCTIONNELS
Pour chaque module existant dans le code :
- Nom exact du module
- Route @page
- Statut réel : Complet / Partiel / Placeholder
- Service(s) associé(s)
- Acteurs autorisés (rôles)
- Fonctionnalités principales

---

## 7. CATALOGUE OFFICIEL DES MODULES
- Contenu exact de OfficialModuleCatalog.cs
- Modules actifs vs retirés (RetiredProductRoutes)

---

## 8. ENTITÉS PRINCIPALES
Pour chaque entité importante :
- Nom de la classe
- Champs principaux
- Relations (FK, navigation properties)

---

## 9. SERVICES MÉTIER
Liste de tous les services avec :
- Nom du service
- Responsabilité principale
- Méthodes clés

---

## 10. PAGES ET ROUTES
- Liste COMPLÈTE de toutes les routes @page
- Layout utilisé par chaque groupe de pages

---

## 11. INTEROPÉRABILITÉ MULTI-ÉTABLISSEMENTS
- Comment fonctionne le partage de patients entre établissements
- Mécanisme de tenancy (EtablissementId, etc.)
- Rôle de CurrentEstablishmentService

---

## 12. APIS DISPONIBLES
- Liste de tous les endpoints (méthode HTTP + route + rôle)

---

## 13. MODIFICATIONS RÉCENTES
- Quels sont les fichiers modifiés récemment (git log ou dates de modification)
- Nouveaux modules ou fonctionnalités ajoutés récemment

---

## FORMAT DE RÉPONSE
- Sois exhaustif et précis
- Cite les fichiers sources pour chaque information
- Utilise des tableaux quand c'est pertinent
- Si une info est absente du code, dis-le explicitement
- Ne résume pas — donne les détails complets

Commence l'analyse maintenant.

## Assistant

Je lance une analyse systématique du dépôt : fichiers de configuration, structure, DbContext, sécurité et catalogue des modules.

### Tool Glob File Search

```
{"targetDirectory":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE","globPattern":"**/*.csproj"}
```

### Tool Glob File Search

```
{"targetDirectory":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE","globPattern":"**/OfficialModuleCatalog.cs"}
```

### Tool Glob File Search

```
{"targetDirectory":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE","globPattern":"**/AppBranding*"}
```

### Tool Glob File Search

```
{"targetDirectory":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE","globPattern":"**/launchSettings.json"}
```

### Tool Ripgrep Raw Search

```
{"pattern":"@page","path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE","glob":"**/*.{razor,cshtml}","caseInsensitive":false,"multiline":false,"toolCallId":"tool_2e50fc9a-9d3d-4a29-8821-76744342b61","offset":0}
```

### Tool Ripgrep Raw Search

```
{"pattern":"Map(Get|Post|Put|Delete|Patch)","path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE","caseInsensitive":false,"multiline":false,"toolCallId":"tool_4eaa03e2-89df-47c2-bc2e-5012e0049d8","offset":0}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE.csproj"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Components\\Branding\\AppBranding.cs"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\About.razor","limit":80}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Properties\\launchSettings.json"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Admin\\OfficialModuleCatalog.cs"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Security\\Rbac.cs"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Data\\ApplicationDbContext.cs"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Program.cs"}
```

### Tool Glob File Search

```
{"targetDirectory":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE","globPattern":"**/*.sln"}
```

### Tool Glob File Search

```
{"targetDirectory":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE","globPattern":"**/Services/**/*.cs"}
```

### Tool Glob File Search

```
{"targetDirectory":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE","globPattern":"**/Models/*.cs"}
```

### Tool Glob File Search

```
{"targetDirectory":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE","globPattern":"wwwroot/**/*"}
```

### Tool Ripgrep Raw Search

```
{"pattern":"@layout","path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE","glob":"**/*.razor","caseInsensitive":false,"multiline":false,"toolCallId":"tool_717d2301-07a8-4e90-bca0-f2d96e47e5f","offset":0}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Admin\\CurrentEstablishmentService.cs"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Security\\PasswordHasher.cs"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Auth\\AuthSeedDefaults.cs"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Admin\\HospitalServiceModulePolicy.cs","limit":120}
```

### Tool Run Terminal Command V2

### Tool Run Terminal Command V2

### Tool Ripgrep Raw Search

```
{"pattern":"@layout","path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE","glob":"**/Dashboard*.razor","caseInsensitive":false,"multiline":false,"toolCallId":"tool_54ffca36-423d-448f-9eec-bbe695ff243","offset":0}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Menu\\MenuService.cs","limit":100}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Transfers\\InterEstablishmentTransferService.cs","limit":80}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Models\\PatientEstablishmentShare.cs"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\appsettings.json"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\Mod\\Urgence.razor","limit":40}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\Mod\\Pharmacie.razor","limit":40}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\Mod\\BlocOperatoire.razor","limit":40}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\Mod\\Rdv.razor","limit":40}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Menu\\MenuService.cs","offset":96}
```

### Tool Ripgrep Raw Search

```
{"pattern":"public (async )?Task|public (async )?ValueTask|public [A-Z]","path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE","glob":"**/Services/**/*Service.cs","caseInsensitive":false,"headLimit":200,"multiline":false,"toolCallId":"tool_782a55d8-8924-4fa1-80f7-5a6ee527f18","offset":0}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Components\\Pages\\DashboardAdmin.razor","limit":15}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Patients\\PatientService.cs","limit":120}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Security\\AgentHttpAccess.cs"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\Mod\\Recouvrement.razor","limit":30}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\Mod\\FacturationHub.razor","limit":30}
```

### Tool Run Terminal Command V2

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Components\\App.razor"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Auth\\AuthDataBootstrap.cs","limit":150}
```

### Tool Ripgrep Raw Search

```
{"pattern":"^\\s+public async Task|^\\s+public Task|^\\s+public static async Task","path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE","glob":"**/Services/**/*.cs","caseInsensitive":false,"multiline":false,"toolCallId":"tool_02b50dbc-31bb-4d46-bcb1-e454a9c0bc8","offset":0}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Models\\Patient.cs","limit":60}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Models\\PatientInterEtabTransfer.cs","limit":80}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\Menu\\Index.razor","limit":35}
```

### Tool Ripgrep Raw Search

```
{"pattern":"public async Task","path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Billing\\FacturationService.cs","caseInsensitive":false,"multiline":false,"toolCallId":"tool_16befd90-4417-424a-a9e4-aa8b5bebcde","offset":0}
```

### Tool Ripgrep Raw Search

```
{"pattern":"public async Task","path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\ParkAuto","caseInsensitive":false,"multiline":false,"toolCallId":"tool_15a8d380-6856-4d73-a6c4-ec330b2bc89","offset":0}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE.sln"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\Mod\\Regie.razor","limit":25}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Services\\Auth\\AuthDataBootstrap.cs","offset":250,"limit":120}
```

### Tool Glob File Search

```
{"targetDirectory":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE","globPattern":"**/Routes.razor"}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\Mod\\DossierConsultation.razor","limit":25}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\Mod\\ParkAuto\\Index.razor","limit":25}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages\\Mod\\Hospitalisations\\Index.razor","limit":25}
```

### Tool Read File V2

```
{"path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Components\\Routes.razor"}
```

### Tool Ripgrep Raw Search

```
{"pattern":"mod-placeholder","path":"c:\\Users\\hp\\Desktop\\SIH\\SIH_ENOVA_PFE\\SIH_ENOVA_PFE\\Pages","glob":"**/*.razor","caseInsensitive":false,"multiline":false,"toolCallId":"tool_e03f61f6-b846-4c64-9b7e-201d7d64210","offset":0}
```

## Assistant

Voici la **vision globale du projet tel qu’il existe dans le code** aujourd’hui, structurée selon vos 13 sections. Les références pointent vers les fichiers sources.

---

## 1. NOM ET IDENTITÉ DU PROJET

| Élément | Valeur (source) |
|--------|------------------|
| **Nom applicatif** | `eSanté Maroc` — `AppBranding.AppName` (`Components/Branding/AppBranding.cs`) |
| **Nom primaire / secondaire** | `eSanté` / `Maroc` |
| **Slogan FR** | « Système d'information hospitalier national » — `TaglineFr` |
| **Slogan EN** | « Plateforme hospitalière unifiée et sécurisée » — `TaglineEn` |
| **Footer / copyright** | « eSanté Maroc — interopérabilité nationale » / « © eSanté Maroc » |
| **Page À propos** | `@AppBranding.AppName — @AppBranding.TaglineFr` (`Pages/About.razor`) |
| **Namespace projet** | `SIH_ENOVA_PFE` (assembly, dossiers, `Program.cs`) |
| **Solution Visual Studio** | `SIH_ENOVA_PFE.sln` — projet unique `SIH_ENOVA_PFE\SIH_ENOVA_PFE.csproj` |
| **Base de données (config)** | `SIH_ENOVA_PFE_DB` sur SQL Server local (`appsettings.json`) |

Le dépôt / dossier s’appelle **SIH_ENOVA_PFE** ; l’identité produit affichée est **eSanté Maroc** (rebranding national, plus « Enova » en UI sauf commentaires internes type « VitaCore » dans `OfficialModuleCatalog.cs`).

---

## 2. STACK TECHNIQUE ACTUELLE

| Couche | Détail |
|--------|--------|
| **Framework** | ASP.NET Core **.NET 8.0** (`TargetFramework`: `net8.0`) |
| **UI** | **Blazor Web App** — `AddRazorComponents()` + **`InteractiveServer`** (`Program.cs`, `@rendermode InteractiveServer` sur les pages métier) |
| **Langage** | **C#** (nullable activé) |
| **Base de données** | **Microsoft SQL Server** |
| **ORM** | **Entity Framework Core 8.0.15** (`Microsoft.EntityFrameworkCore.SqlServer`) |
| **PDF** | **QuestPDF 2024.12.3** (licence Community dans `Program.cs`) |

### Dépendances NuGet explicites (`SIH_ENOVA_PFE.csproj`)

| Package | Version |
|---------|---------|
| `QuestPDF` | **2024.12.3** |
| `Microsoft.EntityFrameworkCore.SqlServer` | **8.0.15** |
| `Microsoft.EntityFrameworkCore.Design` | **8.0.15** |
| `Microsoft.EntityFrameworkCore.Tools` | **8.0.15** |

*(Le SDK `Microsoft.NET.Sdk.Web` apporte implicitement ASP.NET Core, authentification, etc. — non listés dans le `.csproj`.)*

### Assets `wwwroot` (principaux)

**CSS :** `app.css`, `bootstrap/bootstrap.min.css`, `css/theme.css`, `animations.css`, `components.css`, `branding.css`, `erp-shell.css`, `menu-page.css`, `mod-hub.css`, `patients.css`, `hospitalisation.css`, `facturation-module.css`, `regie-module.css`, `park-auto-module.css`, `app-modal-system.css`, `settings-profile.css`, `consultation-rx-print.css`, `consultation-transfer-print.css`

**JS :** `js/auth.js`, `js/erp.js` (stockage `enovaStorage`), `js/app-modal-drag.js`, `js/consultation-print.js`

**Images :** marque `images/brand/esante-maroc-*.svg`, logos historiques PNG/SVG

**Polices externes (CDN dans `App.razor`) :** Google Fonts **Inter**

### Ports de développement (`Properties/launchSettings.json`)

| Profil | URL(s) |
|--------|--------|
| **http** | `http://localhost:5300` — `launchUrl`: `login` |
| **https** | `https://localhost:7300` + `http://localhost:5300` |
| **IIS Express** | `http://localhost:41997`, SSL `44364` |

---

## 3. ARCHITECTURE GLOBALE

| Aspect | Description |
|--------|-------------|
| **Type** | **Monolithe** — une seule application web Blazor Server + minimal APIs dans `Program.cs` |
| **Pattern** | **Couches** : UI Razor (`Pages/`, `Components/`) → **Services métier** (`Services/`) → **EF Core** (`Data/ApplicationDbContext`) → **SQL Server** ; pas de MVC classique |
| **Rendu** | Blazor **Server** interactif ; routage via `@page` + `Components/Routes.razor` |
| **Layout par défaut** | `PortalLayout` (`Routes.razor` ligne 4) ; exceptions : `EmptyLayout` (login, home) |

### Arborescence logique (hors `bin/`, `obj/`, `Migrations/`)

```
SIH_ENOVA_PFE/
├── Components/          # UI réutilisable (Layout, Patients, Hospitalisation, Billing…)
├── Pages/               # Routes @page (Mod, Patients, Admin, Auth…)
├── Data/                # ApplicationDbContext
├── Models/              # Entités EF + constantes métier
├── Services/            # Logique métier par domaine
├── Security/            # RBAC, AgentHttpAccess, policies
├── Migrations/          # Schéma EF
├── wwwroot/             # Statiques
├── Program.cs           # DI, auth, endpoints API
└── appsettings.json
```

### Communication entre couches

1. Les **pages** injectent des **services** scoped (`Program.cs`).
2. Les services utilisent **`IDbContextFactory<ApplicationDbContext>`** pour des contextes courts.
3. L’**autorisation** combine : attributs `[Authorize(Roles=…)]`, claims cookie (`UserId`, `Role`), filtre middleware **agent de saisie** (`AgentHttpAccess`), et filtrage **établissement** via `PatientService.ResolveEffectiveEstablishmentIdAsync`.
4. Le **menu** agrège `UserModules` / `RoleModules` + `OfficialModuleCatalog` + `HospitalServiceModulePolicy` (`MenuService`).

---

## 4. BASE DE DONNÉES

| Élément | Valeur |
|---------|--------|
| **DbContext** | `ApplicationDbContext` (`Data/ApplicationDbContext.cs`) |
| **Connexion** | `Server=…\SQLEXPRESS;Database=SIH_ENOVA_PFE_DB;Trusted_Connection=True` |

### Liste complète des `DbSet` (48 tables / entités)

| # | DbSet | Entité |
|---|--------|--------|
| 1 | `Etablissements` | `Etablissement` |
| 2 | `Roles` | `Role` |
| 3 | `Users` | `User` |
| 4 | `Patients` | `Patient` |
| 5 | `PatientEstablishmentShares` | `PatientEstablishmentShare` |
| 6 | `PatientInterEtabTransfers` | `PatientInterEtabTransfer` |
| 7 | `InterEtabTransferAmbulanceSheets` | `InterEtabTransferAmbulanceSheet` |
| 8 | `InterEtabTransferNurseSheets` | `InterEtabTransferNurseSheet` |
| 9 | `ServiceHospitals` | `ServiceHospital` |
| 10 | `HospitalUnits` | `HospitalUnit` |
| 11 | `Doctors` | `Doctor` |
| 12 | `Modules` | `Module` |
| 13 | `RoleModules` | `RoleModule` |
| 14 | `UserModules` | `UserModule` |
| 15 | `LoginHistories` | `LoginHistory` |
| 16 | `AuditLogs` | `AuditLog` |
| 17 | `PatientAdmissions` | `PatientAdmission` |
| 18 | `PrestationCatalogs` | `PrestationCatalog` |
| 19 | `AdmissionPrestations` | `AdmissionPrestation` |
| 20 | `Factures` | `Facture` |
| 21 | `FactureLines` | `FactureLine` |
| 22 | `Encaissements` | `Encaissement` |
| 23 | `EncaissementTransfers` | `EncaissementTransfer` |
| 24 | `RegieVersements` | `RegieVersement` |
| 25 | `AdmissionMovements` | `AdmissionMovement` |
| 26 | `AdmissionStayLines` | `AdmissionStayLine` |
| 27 | `AdmissionPharmacyLines` | `AdmissionPharmacyLine` |
| 28 | `AdmissionAdvances` | `AdmissionAdvance` |
| 29 | `AdmissionCompanions` | `AdmissionCompanion` |
| 30 | `AdmissionDiagnostics` | `AdmissionDiagnostic` |
| 31 | `AdmissionDocuments` | `AdmissionDocument` |
| 32 | `AdmissionRefunds` | `AdmissionRefund` |
| 33 | `Consultations` | `Consultation` |
| 34 | `Prescriptions` | `Prescription` |
| 35 | `PrescriptionItems` | `PrescriptionItem` |
| 36 | `RequestedExams` | `RequestedExam` |
| 37 | `SpecialistOpinionRequests` | `SpecialistOpinionRequest` |
| 38 | `HospitalStays` | `HospitalStay` |
| 39 | `HospitalStayMovements` | `HospitalStayMovement` |
| 40 | `HospitalObservations` | `HospitalObservation` |
| 41 | `HospitalPrescriptions` | `HospitalPrescription` |
| 42 | `HospitalPrescriptionLines` | `HospitalPrescriptionLine` |
| 43 | `HospitalBiologyOrders` | `HospitalBiologyOrder` |
| 44 | `HospitalTransfusions` | `HospitalTransfusion` |
| 45 | `HospitalDischargeSummaries` | `HospitalDischargeSummary` |
| 46 | `Vehicles` | `Vehicle` |
| 47 | `VehicleMissions` | `VehicleMission` |
| 48 | `VehicleMaintenances` | `VehicleMaintenance` |
| 49 | `FuelLogs` | `FuelLog` |

### Relations principales (résumé structurant)

```mermaid
erDiagram
    Etablissement ||--o{ User : employs
    Etablissement ||--o{ Patient : owns
    Patient ||--o{ PatientEstablishmentShare : shared_to
    Patient ||--o{ PatientAdmission : has
    PatientAdmission ||--o{ Consultation : includes
    PatientAdmission ||--o{ Facture : bills
    PatientAdmission ||--o{ HospitalStay : may_have
    HospitalStay ||--o{ HospitalObservation : tracks
    Role ||--o{ User : has
    Role ||--o{ RoleModule : grants
    Module ||--o{ RoleModule : in
    User ||--o{ UserModule : overrides
    PatientInterEtabTransfer }o--|| Patient : for
    PatientInterEtabTransfer }o--|| Etablissement : origin_dest
    PatientInterEtabTransfer ||--o| InterEtabTransferAmbulanceSheet : sheet
    PatientInterEtabTransfer ||--o| InterEtabTransferNurseSheet : sheet
    Vehicle ||--o{ VehicleMission : missions
```

- **Tenancy** : `EtablissementId` sur `Patient`, `PatientAdmission`, `HospitalStay`, `Facture`, `Vehicle`, etc.
- **Partage inter-étab** : `PatientEstablishmentShare` (unique `PatientId` + `EtablissementId`).
- **Transfert inter-étab** : `PatientInterEtabTransfer` lié patient, établissements origine/destination, admissions/séjour, mission ambulance, fiches 1-1.
- **RBAC modules** : `Role` ↔ `RoleModule` ↔ `Module` ; surcharge `UserModule`.
- **Consultation** : `Consultation` → `Prescription` (1-1), `RequestedExam`, `SpecialistOpinionRequest`.

### Données de seed (EF `HasData` + bootstrap runtime)

**Dans `ApplicationDbContext.Seed` :**

| Donnée | Contenu |
|--------|---------|
| **Rôles (7)** | AdminLocal, Administratif, Medecin, InfirmierChef, Infirmier, AdminNational, Pharmacien |
| **Établissements (4)** | HP Oujda, CHU Tanger, Hôpital Rabat, CHU Fès |
| **Services hospitaliers (10)** | Administration, Médecine, SAA, Pharmacie, Chirurgie, Urgences, Bloc Opératoire, Maternité, Laboratoire, Radiologie |
| **Unités** | ~17 unités (Centrale, Consultation, Régie SAA, Stock, blocs radio, etc.) |
| **Modules officiels (11 ids)** | BI, Facturation, Recouvrement, Régie, Pharmacie, DMC, Hospitalisation, Bloc, RDV, Urgence, Parc auto |
| **Véhicules / missions / maintenance / carburant** | 4 véhicules HP Oujda, missions exemple |
| **Utilisateurs (13)** | admin, medecin1, infirmierchef1, regie1, pharma1, infirmier1, superadmin, admin_oujda/tanger/rabat, med_oujda, inf_oujda, agent_oujda |

**Mots de passe seed** (`AuthSeedDefaults.cs`) : `Admin123!` (comptes admin), `Test123!` (comptes test) — hash **PBKDF2** déterministe pour seed.

**Au démarrage (`AuthDataBootstrap.EnsureAsync`)** : migrations auto, réparation comptes, `ParkAutoDataBootstrap`, `NationalDemoDataBootstrap`, `TransferAccompanyingStaffBootstrap`, `PrestationCatalogBootstrap`, liens **`RoleModules`** par rôle.

---

## 5. AUTHENTIFICATION ET SÉCURITÉ

| Aspect | Implémentation |
|--------|----------------|
| **Type** | **Cookie Authentication** (`CookieAuthenticationDefaults.AuthenticationScheme`) |
| **Login** | POST `/auth/login` (JSON + antiforgery) → `AuthService.ValidateLoginAsync` → `SignInAsync` |
| **Durée session** | **`ExpireTimeSpan = 8 heures`**, **`SlidingExpiration = true`** (`Program.cs`) |
| **Hachage MDP** | **PBKDF2-HMAC-SHA256**, 100 000 itérations, format `PBKDF2$iterations$base64salt$base64key` (`Services/Security/PasswordHasher.cs`) |
| **Claims** | `UserId`, `Role`, `ClaimTypes.Name`, `GivenName` |

### Rôles complets (`Rbac.cs` + seed `Role`)

| ID seed | Nom | Usage |
|---------|-----|--------|
| 1 | `AdminLocal` | Admin établissement |
| 2 | `Administratif` | Agent guichet / saisie (SAA) |
| 3 | `Medecin` | Médecin |
| 4 | `InfirmierChef` | Infirmier chef |
| 5 | `Infirmier` | Infirmier |
| 6 | `AdminNational` | Super admin (sans `EtablissementId` fixe) |
| 7 | `Pharmacien` | Pharmacie / recouvrement partiel |

### RBAC — double (triple) niveau

1. **Niveau ASP.NET** : `[Authorize(Roles = …)]` sur chaque page + constantes `Rbac.*Module`.
2. **Niveau module applicatif** :
   - Tables **`RoleModule`** / **`UserModule`** (priorité aux modules utilisateur explicites dans `MenuService`).
   - Catalogue **`OfficialModuleCatalog`** (11 modules « VitaCore »).
   - **`HospitalServiceModulePolicy`** : sous-ensemble de routes selon le **service hospitalier** de l’utilisateur (ex. SAA → facturation/régie/recouvrement/RDV/transferts entrants ; Médecine → DMC/hospitalisation/RDV/transferts).
3. **Niveau HTTP agent** : middleware dans `Program.cs` + `AgentHttpAccess` — rôle **Administratif** (agent de saisie) limité à facturation, patients, transferts entrants, auth, profil.

**`MenuService.GetModulesForUserAsync`** : admins nationaux/locaux → tous les modules officiels ; sinon uniquement **`UserModules`** actifs (sinon **liste vide** — pas de défaut automatique en base, bien que `RoleDefaultModules` existe en code mort/partiel).

**`AuthDataBootstrap.EnsureRoleModulesAsync`** assigne par défaut :

| Rôle | Module IDs |
|------|------------|
| AdminNational / AdminLocal | Tous officiels |
| Medecin | 1, 6, 7, 9, 12 (parc) |
| InfirmierChef | 1, 5, 7, 9, 12 |
| Infirmier | 1, 7, 11, 12 |
| Pharmacien | 1, 5, 3, 2 |
| Administratif | 1, 4, 2, 3, 9, 12 |

---

## 6. MODULES FONCTIONNELS

Légende statut : **Complet** = workflows + services branchés ; **Partiel** = fonctionnel mais incomplet ; **Placeholder** = page `mod-placeholder` ou route retirée du menu.

| Module (catalogue) | Route | Statut | Service(s) | Rôles (`Rbac`) | Fonctionnalités |
|--------------------|-------|--------|------------|----------------|-----------------|
| Tableau de bord BI | `/menu` | **Complet** | `MenuService`, `NationalShellUi` | `AllStaff` | Grille modules ; shell national pour `AdminNational` |
| Dossier consultation | `/mod/dossier-consultation` | **Complet** | `DoctorConsultationService`, `ConsultationInterEtabTransferService` | `DossierConsultationModule` | File du jour, session `/consultation/{AdmissionId}`, prescriptions/examens/avis, **transfert inter-étab** |
| Planification RDV | `/mod/rdv` | **Placeholder** | — | `RdvPortalRoles` | Message « activé prochainement » |
| Pharmacie | `/mod/pharmacie` | **Placeholder** | — | `PharmacieModule` | Stocks/délivrance non implémentés |
| Hospitalisation | `/mod/hospitalisations` (+ sous-routes) | **Complet** | `HospitalisationService` | `HospitalizationModule` | Séjours, lits, mouvements, pancarte, CRH, prescriptions hospi, transferts provisoires, missions ambulance |
| Urgence | `/mod/urgence` | **Placeholder** | — | `UrgenceModule` | Texte futur tri/admissions |
| Bloc opératoire | `/mod/bloc-operatoire` | **Placeholder** | — | `BlocOperatoireModule` | Planning bloc non implémenté |
| Régie | `/mod/regie` (+ receptions, transferts, remboursements, versements) | **Complet** | `RegieService` | `RegieModule` | Encaissements, virements guichet, remboursements, versements |
| Recouvrement | `/mod/recouvrement` | **Placeholder** | — | `RecouvrementModule` | Relances/créances non implémentées |
| Facturation | `/mod/facturation` (+ patients, admissions, dossier admission) | **Complet** | `FacturationService`, `AdmissionBillingService`, `PrestationService`, `AdmissionService`, `PatientService` | Admins + Administratif + Pharmacien | Hub, liste admissions, dossier facturation (séjour, pharma, avances, PEC, factures PDF) |
| Parc automobile | `/mod/park-auto` (+ vehicles, missions, maintenance, fuel, **transferts**) | **Complet** | `VehicleService`, `VehicleMissionService`, `MaintenanceService`, `FuelService`, `ConsultationInterEtabTransferService` | `ParkAutoModule` | Flotte, missions, entretien, carburant, **affectation ambulances transferts prescrits** |
| Transferts entrants | `/mod/transferts-entrants` | **Complet** (récent) | `ConsultationInterEtabTransferService` | `InterEtabTransferModule` | Réception transferts inter-étab à destination |
| Patients (hors catalogue) | `/patients` | **Complet** (accès via facturation) | `PatientService` | Retiré menu officiel ; accès workflow | CRUD, recherche, partage inter-étab, photo |
| Admissions (workflow) | `/patients/.../admissions`, `/mod/admissions` | **Partiel/Complet** | `AdmissionService` | `AdmissionsModule` (page `/mod/admissions` retirée menu) | Création/édition admissions |
| Admin établissements | `/admin/etablissements` | **Complet** | `EtablissementService` | Admins | CRUD établissements |
| Admin users | `/admin/users` | **Complet** | `UserManagementService` | Retiré produit mais page existe | Gestion utilisateurs locaux |
| Admin local admins | `/admin/local-admins` | **Complet** | `LocalAdminService` | National | Comptes admin locaux |
| Paramètres | `/settings` | **Partiel** | `ProfileService` | Retiré menu | Profil / mot de passe (API) |

**Routes retirées du produit** mais encore présentes en code : voir section 7 — la plupart sont **Placeholder** ou legacy (`DossierMedical`, `Laboratoire`, `Bilans`, etc.).

---

## 7. CATALOGUE OFFICIEL DES MODULES

Source : `Services/Admin/OfficialModuleCatalog.cs`

### `Definitions` (11 entrées — commentaire dit « 10 » mais le tableau en contient 11)

| DatabaseId | Route | DisplayName | MenuCardId | IconKey |
|------------|-------|-------------|------------|---------|
| 1 | `/menu` | Tableau de bord BI | `menu-dashboard` | grid |
| 6 | `/mod/dossier-consultation` | Dossier de Consultation | `dossier-consultation` | folder |
| 9 | `/mod/rdv` | Planification Hospitalière (Gestion RDV) | `planification-rdv` | calendar |
| 5 | `/mod/pharmacie` | Pharmacie | `pharmacie` | pill |
| 7 | `/mod/hospitalisations` | Hospitalisation | `hospitalisation` | bed |
| 11 | `/mod/urgence` | Urgence | `urgence` | ambulance |
| 8 | `/mod/bloc-operatoire` | Bloc Opératoire | `bloc-operatoire` | scalpel |
| 4 | `/mod/regie` | Régie | `regie` | cash |
| 3 | `/mod/recouvrement` | Recouvrement | `recouvrement` | receipt |
| 2 | `/mod/facturation` | Gestion de Facturation | `facturation` | invoice |
| 12 | `/mod/park-auto` | Parc Automobile | `park-auto` | car |

`OfficialDatabaseIds` = `[1, 6, 9, 5, 7, 11, 8, 4, 3, 2, 12]`

### `RetiredProductRoutes` (routes historiques — pas de cartes menu / autorisations produit)

```
/mod/planification
/mod/dossier-medical
/mod/laboratoire
/mod/rapports
/mod/facturation/gestion
/patients
/mod/admissions
/mod/bilans
/mod/ordonnances
/mod/avis-specialises
/mod/dossier-anesthesie
/mod/comptes-rendus-operatoires
/mod/hospitalisation
/settings
/admin/users
```

**Actifs vs retirés** : seules les routes du tableau `Definitions` sont « officielles » ; les routes `RetiredProductRoutes` restent accessibles si l’utilisateur a l’URL et les rôles, mais sont exclues du menu canonique (`FilterAndOrder`, sidebars).

---

## 8. ENTITÉS PRINCIPALES

*(Champs principaux + relations — voir fichiers `Models/`)*

| Classe | Champs clés | Relations |
|--------|-------------|-----------|
| **Etablissement** | Name, Code, City, Type, IsActive, IsDeleted | → Users, Patients |
| **User** | Username, PasswordHash, RoleId, EtablissementId, ServiceHospitalId, HospitalUnitId | → Role, ServiceHospital, HospitalUnit, Etablissement ; → Doctor (1-1) |
| **Role** | Name | → Users, RoleModules |
| **Module** | Name, Route | → RoleModules |
| **RoleModule** / **UserModule** | RoleId/UserId, ModuleId, IsActive | FK Role/User, Module |
| **Patient** | Ipp, Cin, nom, EtablissementId, couverture/débiteur, photo | → Etablissement ; → Admissions ; → EstablishmentShares |
| **PatientEstablishmentShare** | PatientId, EtablissementId, LinkedAt | Partage lecture dossier |
| **PatientAdmission** | AdmissionNumber, statuts, totaux PEC, service, médecins | → Patient, Etablissement ; → Consultations, Factures, HospitalStays, prestations |
| **Consultation** | motifs, examen, diagnostic, statut | → PatientAdmission, Doctor ; → Prescription, exams, avis |
| **Facture** / **FactureLine** | numéro, totaux, statut | → Admission, Patient, Etablissement |
| **Encaissement** | montant, mode, statut | → Facture?, Admission ; → Transfer, Versement |
| **HospitalStay** | chambre/lit, statut Active | → Patient, Admission, service ; → observations, prescriptions hospi, CRH |
| **PatientInterEtabTransfer** | Reason, UrgencyLevel, Status, dates | → Patient, établissements, admissions, VehicleMission, fiches |
| **InterEtabTransferAmbulanceSheet** | véhicule, chauffeur, constantes transport | 1-1 Transfer |
| **InterEtabTransferNurseSheet** | accompagnant, surveillance | 1-1 Transfer |
| **Vehicle** / **VehicleMission** | matricule, km, priorité, statut | → Etablissement ; missions liées séjour/patient/transfert |
| **PrestationCatalog** / **AdmissionPrestation** | code NGAP, prix | Catalogue par établissement |

---

## 9. SERVICES MÉTIER

| Service | Responsabilité | Méthodes clés |
|---------|----------------|---------------|
| **AuthService** | Login, validation MDP | `ValidateLoginAsync`, `GetAssignmentByUsernameAsync` |
| **ClientLogoutService** | Déconnexion JS | `LogoutAsync` |
| **MenuService** | Modules menu / routes autorisées | `GetModulesForUserAsync`, `GetAllowedRoutesForUserAsync` |
| **EtablissementService** | CRUD établissements | `GetAllAsync`, `CreateAsync`, `SoftDeleteAsync`, … |
| **LocalAdminService** | Admins locaux | `SearchAsync`, `CreateAsync`, `ResetPasswordAsync` |
| **UserManagementService** | Utilisateurs (scope étab.) | `SearchAsync`, `CreateAsync`, `UpdateAsync`, modules |
| **CurrentEstablishmentService** | Établissement courant SuperAdmin (localStorage) | `HydrateAsync`, `SetSelectedIdAsync`, `GetSelectedEtablissementAsync` |
| **PatientService** | Patients + tenancy + partage | `ResolveEffectiveEstablishmentIdAsync`, `SearchAsync`, `CreateAsync`, `ImportToCurrentEstablishmentAsync`, `CanAccessPatientIdAsync` |
| **AdmissionService** | Admissions | `CreateAsync`, `UpdateAsync`, `ListForPatientAsync`, `GetDetailAsync` |
| **PrestationService** | Lignes prestations admission | `AddLineAsync`, `ListLinesAsync`, catalogue NGAP |
| **FacturationService** | Factures | `TryGenerateFactureAsync`, `TryGetFacturePdfAsync`, `ListBillableAdmissionsAsync` |
| **AdmissionBillingService** | Dossier facturation admission | mouvements, séjour, pharma, avances, PEC, remboursements |
| **RegieService** | Guichet | encaissements, transferts caisse, remboursements, versements |
| **DoctorConsultationService** | DMC | `ListTodayAdmissionsForMyServiceAsync`, `GetConsultationSessionAsync`, `SaveConsultationAsync` |
| **HospitalisationService** | Séjours hospi | `CreateStayAsync`, `GetDossierAsync`, `TransferStayAsync`, `DischargeStayAsync`, CRH, prescriptions |
| **VehicleService** | Parc | `GetDashboardAsync`, `ListAsync`, `SaveAsync` |
| **VehicleMissionService** | Missions | `SaveAsync`, `StartMissionAsync`, `EndMissionAsync` |
| **MaintenanceService** / **FuelService** | Entretien / carburant | CRUD listes |
| **InterEstablishmentTransferService** | Transfert urgent depuis hospi | `InitiateUrgentTransferAsync`, `ReceiveAtDestinationAsync` |
| **ConsultationInterEtabTransferService** | Transfert depuis consultation + parc + entrants | `InitiateFromConsultationAsync`, `AssignAmbulanceAndDispatchAsync`, `ListIncomingForDestinationAsync`, `GetPrintDataAsync` |
| **ProfileService** | Profil API | `GetProfileAsync`, `ChangePasswordAsync` |
| **ModalDragInterop** / **ConsultationPrintInterop** / **NationalShellUi** | UI JS / impression / shell national | interop |
| **AuthDataBootstrap** (+ seed helpers) | Données référence au démarrage | `EnsureAsync` |
| **MoroccanHospitalWorkflowSimulation** | Jeu de données démo | `EnsureAsync` |

Classes utilitaires : `PasswordHasher`, `AdmissionTotalsCalculator`, `FacturePdfRenderer`, `OfficialModuleCatalog`, `HospitalServiceModulePolicy`, `NgapActCatalog`, etc.

---

## 10. PAGES ET ROUTES

**Layout par défaut** : `PortalLayout` (`Components/Routes.razor`). **Exceptions** : `EmptyLayout` → `/`, `/login` ; dashboards sans `@layout` explicite → héritent **`PortalLayout`** par défaut.

### Liste complète des routes `@page`

| Route | Fichier | Layout |
|-------|---------|--------|
| `/` | `Components/Pages/Home.razor` | EmptyLayout |
| `/login` | `Pages/Auth/Login.razor` | EmptyLayout |
| `/access-denied` | `Pages/Auth/AccessDenied.razor` | PortalLayout |
| `/Error` | `Components/Pages/Error.razor` | (défaut) |
| `/about` | `Pages/About.razor` | PortalLayout |
| `/settings` | `Pages/Settings.razor` | PortalLayout |
| `/menu` | `Pages/Menu/Index.razor` | PortalLayout |
| `/dashboard-admin` | `Components/Pages/DashboardAdmin.razor` | défaut Portal |
| `/dashboard-agent` | `Components/Pages/DashboardAgent.razor` | défaut |
| `/dashboard-doctor` | `Components/Pages/DashboardDoctor.razor` | défaut |
| `/patients` | `Pages/Patients/Index.razor` | PortalLayout |
| `/patients/create` | `Pages/Patients/Create.razor` | PortalLayout |
| `/patients/edit/{Id}` | `Pages/Patients/Edit.razor` | PortalLayout |
| `/patients/details/{Id}` | `Pages/Patients/Details.razor` | PortalLayout |
| `/patients/{PatientId}/admissions/create` | `Pages/Patients/Admissions/Create.razor` | PortalLayout |
| `/admin/etablissements` | `Pages/Admin/Etablissements/Index.razor` | PortalLayout |
| `/admin/local-admins` | `Pages/Admin/LocalAdmins/Index.razor` | PortalLayout |
| `/admin/users` | `Pages/Admin/Users/Index.razor` | PortalLayout |
| `/mod/facturation` | `Pages/Mod/FacturationHub.razor` | PortalLayout |
| `/mod/facturation/patients` | `FacturationPatientsMenu.razor` | PortalLayout |
| `/mod/facturation/admissions` | `FacturationAdmissionsMenu.razor` | PortalLayout |
| `/mod/facturation/admissions/list` | `Facturation/FacturationAdmissionsList.razor` | PortalLayout |
| `/mod/facturation/admission/{AdmissionId}` | `Facturation/FacturationAdmissionDossier.razor` | PortalLayout |
| `/mod/facturation/gestion` | `FacturationGestion.razor` | PortalLayout (retiré produit) |
| `/mod/regie` | `Regie.razor` | PortalLayout |
| `/mod/regie/receptions` | `RegieReceptions.razor` | PortalLayout |
| `/mod/regie/transferts` | `RegieTransferts.razor` | PortalLayout |
| `/mod/regie/remboursements` | `RegieRemboursements.razor` | PortalLayout |
| `/mod/regie/versements` | `RegieVersements.razor` | PortalLayout |
| `/mod/recouvrement` | `Recouvrement.razor` | PortalLayout |
| `/mod/dossier-consultation` | `DossierConsultation.razor` | PortalLayout |
| `/mod/dossier-consultation/consultation/{AdmissionId}` | `DossierConsultationSession.razor` | PortalLayout |
| `/mod/hospitalisations` | `Hospitalisations/Index.razor` | PortalLayout |
| `/mod/hospitalisations/create` | `Hospitalisations/Create.razor` | PortalLayout |
| `/mod/hospitalisations/{StayId}` | `Hospitalisations/Dossier.razor` | PortalLayout |
| `/mod/hospitalisations/{StayId}/prestations` | `Hospitalisations/PrestationDossier.razor` | PortalLayout |
| `/mod/hospitalisations/prestations` | `Hospitalisations/Prestations.razor` | PortalLayout |
| `/mod/hospitalisations/entrees-sorties` | `Mouvements/EntreesSorties.razor` | PortalLayout |
| `/mod/hospitalisations/patients-entrants` | `Mouvements/PatientsEntrants.razor` | PortalLayout |
| `/mod/hospitalisations/patients-entrants/ajouter` | `Mouvements/PatientsEntrantsAjouter.razor` | PortalLayout |
| `/mod/hospitalisations/patients-sortants` | `Mouvements/PatientsSortants.razor` | PortalLayout |
| `/mod/hospitalisations/transferts` | `Mouvements/Transferts.razor` | PortalLayout |
| `/mod/hospitalisations/lits-disponibles` | `Mouvements/LitsDisponibles.razor` | PortalLayout |
| `/mod/hospitalisations/reservation-lit` | `Mouvements/ReservationLit.razor` | PortalLayout |
| `/mod/hospitalisations/repas` | `Mouvements/Repas.razor` | PortalLayout |
| `/mod/hospitalisations/service` | `Service/PatientsHospitalises.razor` | PortalLayout |
| `/mod/hospitalisations/service/patients-hospitalises` | (idem, 2e @page) | PortalLayout |
| `/mod/hospitalisations/service/patients-sortis` | `Service/PatientsSortis.razor` | PortalLayout |
| `/mod/hospitalisations/service/pancarte-globale` | `Service/PancarteGlobale.razor` | PortalLayout |
| `/mod/hospitalisations/service/activites-globales` | `Service/ActivitesGlobales.razor` | PortalLayout |
| `/mod/park-auto` | `ParkAuto/Index.razor` | PortalLayout |
| `/mod/park-auto/vehicles` | `ParkAuto/Vehicles.razor` | PortalLayout |
| `/mod/park-auto/missions` | `ParkAuto/Missions.razor` | PortalLayout |
| `/mod/park-auto/maintenance` | `ParkAuto/Maintenance.razor` | PortalLayout |
| `/mod/park-auto/fuel` | `ParkAuto/Fuel.razor` | PortalLayout |
| `/mod/park-auto/transferts` | `ParkAuto/Transferts.razor` | PortalLayout |
| `/mod/transferts-entrants` | `TransfertsEntrants.razor` | PortalLayout |
| `/mod/urgence` | `Urgence.razor` | PortalLayout |
| `/mod/pharmacie` | `Pharmacie.razor` | PortalLayout |
| `/mod/rdv` | `Rdv.razor` | PortalLayout |
| `/mod/bloc-operatoire` | `BlocOperatoire.razor` | PortalLayout |
| `/mod/planification` | `Planification.razor` | PortalLayout (retiré) |
| `/mod/dossier-medical` | `DossierMedical.razor` | retiré |
| `/mod/laboratoire` | `Laboratoire.razor` | retiré |
| `/mod/rapports` | `Rapports.razor` | retiré |
| `/mod/admissions` | `Admissions.razor` | retiré |
| `/mod/bilans` | `Bilans.razor` | retiré |
| `/mod/ordonnances` | `Ordonnances.razor` | retiré |
| `/mod/avis-specialises` | `AvisSpecialises.razor` | retiré |
| `/mod/dossier-anesthesie` | `DossierAnesthesie.razor` | retiré |
| `/mod/comptes-rendus-operatoires` | `ComptesRendusOperatoires.razor` | retiré |
| `/mod/hospitalisation` | `Hospitalisation.razor` | retiré (alias legacy) |

**Sidebars dédiées** (dans `PortalLayout` selon module) : `FacturationSidebar`, `HospitalisationSidebar`, `RegieSidebar`, `ParkAutoSidebar`.

---

## 11. INTEROPÉRABILITÉ MULTI-ÉTABLISSEMENTS

### Tenancy

- Chaque **patient « propriétaire »** a un `EtablissementId` (index unique `(EtablissementId, Cin)` et `(EtablissementId, Ipp)`).
- Utilisateurs locaux : `User.EtablissementId` fixe.
- **`AdminNational`** : `EtablissementId = null` ; périmètre via **`CurrentEstablishmentService`** (clé localStorage `sih_sa_current_etab_id_v1`, API `enovaStorage` dans `erp.js`).

### Partage de patients

- Table **`PatientEstablishmentShare`** : rend le dossier visible dans un autre établissement **sans duplication**.
- **`PatientService.ImportToCurrentEstablishmentAsync`** : crée le lien de partage pour l’établissement courant.
- Recherche : filtre `EtablissementId == courant OR share exists` ; mode **`InterEtablissement`** pour recherche élargie.

### Transferts inter-établissements (deux flux)

| Flux | Service | Déclencheur |
|------|---------|-------------|
| **Urgent depuis hospitalisation** | `InterEstablishmentTransferService` | Séjour actif → mission ambulance → partage + statuts |
| **Prescription consultation** | `ConsultationInterEtabTransferService` | DMC → fiches ambulance/infirmier, urgence, accompagnant, dispatch parc auto, réception **`/mod/transferts-entrants`** |

Entités : `PatientInterEtabTransfer`, `InterEtabTransferAmbulanceSheet`, `InterEtabTransferNurseSheet` ; lien `VehicleMission` ; admissions origine/destination.

### Rôle de `CurrentEstablishmentService`

Fichier : `Services/Admin/CurrentEstablishmentService.cs`

- **Hydrate** l’ID établissement depuis le navigateur.
- **Valide** que l’établissement existe encore.
- **Notifie** l’UI (`SelectionChanged`) quand le SuperAdmin change d’établissement.
- Consommé par **`PatientService.ResolveEffectiveEstablishmentIdAsync`** et l’UI nationale (`Menu/Index`, `NationalShellUi`).

---

## 12. APIS DISPONIBLES

Toutes dans `Program.cs` :

| Méthode | Route | Auth / rôle |
|---------|-------|-------------|
| GET | `/auth/antiforgery` | **Anonyme** — token CSRF |
| POST | `/auth/login` | **Anonyme** — body `{username, password}` |
| POST | `/auth/logout` | **Anonyme** — JSON success |
| GET | `/auth/logout` | **Anonyme** — redirect `/login` |
| GET | `/api/billing/factures/{id}/pdf` | **Authentifié** (cookie) — contrôle métier dans `FacturationService` |
| GET | `/api/profile/me` | **Authentifié** |
| POST | `/api/profile/change-password` | **Authentifié** + antiforgery |

**Pas d’API REST publique générale** pour patients/admissions : logique en **Blazor Server** via services injectés.

**Restriction agent** : seules `/api/profile/*` sont autorisées en plus des routes pages listées dans `AgentHttpAccess`.

---

## 13. MODIFICATIONS RÉCENTES

### Historique Git (commits)

| Hash | Date | Message |
|------|------|---------|
| `2efd5bd` | 2026-05-23 | Final eSanté Maroc update |
| `2656769` | — | Add official VitaCore modules, facturation hub, user-scoped navigation |
| `079fd46` | — | Ajout SuperAdmin |
| `b007ba1` | — | Premier commit PFE |

Le commit **`2efd5bd`** touche massivement : branding eSanté, hospitalisation, facturation, régies, parc auto, transferts inter-étab, migrations mai 2026.

### Travail en cours (non commité — snapshot git conversation)

Fonctionnalités / fichiers récents visibles dans l’état de travail :

| Domaine | Fichiers / changements |
|---------|------------------------|
| **Transferts inter-étab consultation** | `ConsultationInterEtabTransferService.cs`, `ConsultationTransferDtos.cs`, `ConsultationInterEtabTransferPanel.razor`, modèles `InterEtabTransfer*`, migrations `ConsultationInterEtabTransferSheets`, `TransferWorkflowUrgencyAndAccompanying` |
| **Réception entrants** | `Pages/Mod/TransfertsEntrants.razor`, route dans `HospitalServiceModulePolicy` |
| **Parc auto transferts** | `Pages/Mod/ParkAuto/Transferts.razor`, `ParkAutoNav.cs`, sidebar |
| **Prestations NGAP** | `NgapActCatalog.cs`, `PrestationCatalogBootstrap.cs`, `PrestationService` |
| **RBAC transferts** | `Rbac.InterEtabTransferModule`, `AgentHttpAccess` |
| **Impression** | `consultation-transfer-print.css`, `consultation-print.js` |
| **Docs PFE** | `docs/CONCEPTION_PFE_eSante_Maroc*.md`, annexes MERISE/UML |

Migrations datées **2026-05-24** (journée courante dans l’environnement utilisateur) : schéma fiches transfert, urgence, accompagnant.

---

## Synthèse exécutive

**eSanté Maroc** est un **SIH monolithique Blazor Server .NET 8** sur **SQL Server + EF Core 8**, avec **11 modules officiels VitaCore**, dont **~6 sont réellement opérationnels** (menu, DMC, hospitalisation, facturation/régie, parc auto, transferts inter-étab) et **~5 sont des placeholders** (RDV, pharmacie, urgence, bloc, recouvrement). La sécurité repose sur **cookies 8 h**, **PBKDF2**, un **RBAC à plusieurs niveaux** (rôle ASP.NET, modules Role/User, politique par service hospitalier, filtre agent), et une **interopérabilité multi-étab** via partage de dossiers, sélecteur national d’établissement, et workflows de **transfert inter-établissements** récemment enrichis.

Si vous souhaitez une exportation (PDF/Markdown fichier dans `docs/`), indiquez le format souhaité.