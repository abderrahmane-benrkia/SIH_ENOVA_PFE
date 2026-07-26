# Diagrammes d'architecture — Mermaid

Coller le bloc souhaité dans [mermaid.live](https://mermaid.live) pour générer le diagramme.

---

## Architecture générale (recommandé pour le rapport)

```mermaid
flowchart TB
    U["👤 Utilisateurs<br/>8 rôles métier"]

    subgraph NAV["Navigateur"]
        UI["Interface Web<br/>HTML · CSS · JS"]
    end

    NET["HTTPS + SignalR<br/>Blazor Server"]

    subgraph APP["SIH_ENOVA_PFE · ASP.NET Core 8"]
        PROG["Program.cs<br/>DI · Middleware · API"]

        subgraph PRES["Présentation Blazor"]
            SHELL["App.razor · Routes.razor"]
            PAGES["Pages/ · 68 .razor"]
            COMP["Components/ · composants"]
            WWW["wwwroot/ · assets"]
        end

        subgraph SEC["Sécurité"]
            AUTH["Cookie Authentication"]
            RBAC["Rbac · AppClaims · Policies"]
            MID["Middleware HTTP"]
        end

        subgraph SVC["Services métier · Scoped"]
            S1["Admin · Auth · Menu"]
            S2["Patients · Admissions"]
            S3["Billing · Consultations"]
            S4["Hospitalisation · Transfers"]
            S5["ParkAuto · Profile"]
        end

        subgraph DATA["Données"]
            FACTORY["IDbContextFactory"]
            CTX["ApplicationDbContext<br/>50 DbSets"]
        end

        API["API minimales<br/>PDF · profil"]
    end

    DB[("SQL Server<br/>SIH_ENOVA_PFE_DB")]

    U --> UI
    UI <--> NET
    NET <--> PROG

    PROG --> SHELL
    SHELL --> PAGES
    PAGES --> COMP
    PAGES -.-> WWW

    PAGES --> AUTH
    AUTH --> RBAC
    PROG --> MID

    PAGES --> S1 & S2 & S3 & S4 & S5
    PROG --> API
    API --> S3

    S1 & S2 & S3 & S4 & S5 --> FACTORY
    FACTORY --> CTX
    CTX --> DB
```

---

## Architecture logique (dossiers)

```mermaid
flowchart LR
    PROG["Program.cs"]

    subgraph L1["Présentation"]
        PAGES["Pages/"]
        COMP["Components/"]
        WWW["wwwroot/"]
    end

    subgraph L2["Métier"]
        SVC["Services/"]
        SEC["Security/"]
    end

    subgraph L3["Données"]
        MOD["Models/"]
        DAT["Data/"]
        MIG["Migrations/"]
    end

    PROG --> PAGES & SVC & SEC & DAT
    PAGES --> COMP & SVC
    COMP --> SVC
    PAGES -.-> WWW
    SVC --> SEC & DAT & MOD
    DAT --> MOD & MIG
```

---

## Architecture fonctionnelle (7 modules)

```mermaid
flowchart TB
    USER((Utilisateur))

    subgraph CORE["Socle"]
        MENU["MenuService"]
        RBAC["Rbac"]
        DB[("DbContext")]
    end

    M1["Administration"]
    M2["Admissions & Facturation"]
    M3["Dossier médical"]
    M4["Hospitalisation"]
    M5["Régie"]
    M6["Transferts inter-étab"]
    M7["Parc automobile"]

    USER --> MENU --> RBAC
    RBAC --> M1 & M2 & M3 & M4 & M5 & M6 & M7
    M1 & M2 & M3 & M4 & M5 & M6 & M7 --> DB

    M2 -.-> M5
    M3 -.-> M6
    M6 -.-> M7
    M6 -.-> M2
```

---

## Diagramme de déploiement (3 couches — recommandé rapport)

Fichier à copier seul : [`mermaid/DEPLOY_Simple.mmd`](mermaid/DEPLOY_Simple.mmd) — voir aussi [`DEPLOY_Mermaid_PFE.md`](DEPLOY_Mermaid_PFE.md).

```mermaid
flowchart TB
    subgraph CLIENT["Couche Client — Postes hospitaliers"]
        U1["👤 Utilisateur métier<br/>Médecin · Infirmier · Régisseur · Admin"]
        U2["👤 Administratif SAA"]
        BR["Navigateur Web<br/>Chrome · Edge · Firefox"]
        U1 & U2 --> BR
    end

    NET["Réseau local / VPN<br/>HTTPS · SignalR WebSocket"]

    subgraph SERVEUR["Couche Applicative — Serveur Web"]
        direction TB
        HOST["Hôte ASP.NET Core 8<br/>Kestrel ou IIS"]

        subgraph APP["SIH_ENOVA_PFE · Blazor Server"]
            UI["Présentation<br/>Pages/ · Components/ · wwwroot/"]
            SEC["Sécurité<br/>Cookie Auth · RBAC · Middleware"]
            SVC["Services métier<br/>Patients · Admissions · Régie · Hospitalisation · Parc Auto · Transferts"]
            DATA["Accès données<br/>IDbContextFactory · ApplicationDbContext"]
            PDF["Rendu PDF<br/>QuestPDF · API minimales"]
        end

        HOST --> APP
        UI --> SEC
        UI --> SVC
        SVC --> DATA
        SVC --> PDF
    end

    subgraph BDD["Couche Données — Serveur SQL"]
        SQL[("SQL Server 2019+<br/>Base : SIH_ENOVA_PFE_DB<br/>50 tables · multi-établissements")]
    end

    BR <-->|"requêtes HTTP + circuit Blazor"| NET
    NET <--> HOST
    DATA -->|"EF Core · TCP 1433"| SQL
```
