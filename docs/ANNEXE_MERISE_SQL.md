# ANNEXE MERISE & BASE DE DONNÉES
## eSanté Maroc — SIH_ENOVA_PFE

Source : `Data/ApplicationDbContext.cs`, `Models/*.cs`, migrations EF Core 8.

---

## 1. DICTIONNAIRE DE DONNÉES (extrait structurant)

### 1.1 Entité ETABLISSEMENT (`Etablissements`)

| Attribut | Type logique | Contrainte | Description |
|----------|--------------|------------|-------------|
| Id | Entier | PK, IDENTITY | Identifiant technique |
| Name | Chaîne(200) | NOT NULL | Nom affiché |
| Code | Chaîne(50) | NOT NULL, UNIQUE (si non supprimé) | Code établissement (ex. HP_OUJDA) |
| City | Chaîne(120) | NULL | Ville |
| Type | Chaîne(80) | NULL | HP, CHU, Hôpital |
| IsActive | Booléen | défaut true | Actif |
| IsDeleted | Booléen | | Suppression logique |
| DeletedAt | DateTime | NULL | Horodatage suppression |

### 1.2 Entité PATIENT (`Patients`)

| Attribut | Type | Contrainte | Description |
|----------|------|------------|-------------|
| Id | Entier | PK | |
| Ipp | Chaîne(40) | NULL, UNIQUE par étab si renseigné | Identifiant permanent local |
| Cin | Chaîne(20) | NOT NULL | Carte identité nationale |
| FirstName, LastName | Chaîne(80) | NOT NULL | Identité civile |
| BirthDate | Date | NOT NULL | |
| Gender | Chaîne(20) | NOT NULL | |
| EtablissementId | Entier | FK → Etablissements, NOT NULL | Établissement **propriétaire** |
| DefaultDebtorType | Chaîne(80) | NULL | Débiteur par défaut |
| Allergies, ChronicDiseases, … | Texte | NULL | Données médicales |
| CreatedAt | DateTime | NOT NULL | |

**Contrainte composite** : UNIQUE `(EtablissementId, Cin)`.

### 1.3 Association PARTAGE_PATIENT (`PatientEstablishmentShares`)

| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | PK | |
| PatientId | FK Patients | |
| EtablissementId | FK Etablissements | Cible visibilité |
| LinkedAt | DateTime UTC | |
| LinkedByUserId | FK Users, NULL | Opérateur import |

**UNIQUE** `(PatientId, EtablissementId)`.

### 1.4 Entité ADMISSION (`PatientAdmissions`)

| Attribut | Type | Description |
|----------|------|-------------|
| Id | PK | |
| AdmissionNumber | Chaîne(32) | UNIQUE par établissement |
| PatientId | FK | |
| EtablissementId | FK | Périmètre saisie |
| ServiceHospitalId, HospitalUnitId | FK | Affectation |
| TypeAdmission | Chaîne | Pré-admission, complète, incomplète |
| AdmissionStatus | Chaîne | Ouverte, En cours, Clôturée, Annulée |
| PaymentStatus | Chaîne | Non facturé, … |
| ConsultationStatus | Chaîne | En attente, … |
| DebtorType, Convention, Organisme | | Couverture |
| TotalGlobal, TotalPatient, TotalOrganisme | decimal(18,2) | |
| ForfaitApplied | bool | Forfait hospitalisation |
| CreatedByUserId | FK Users | Opérateur |

### 1.5 Entité SEJOUR (`HospitalStays`)

| Attribut | Type | Description |
|----------|------|-------------|
| RoomCode, BedCode | Chaîne(40) | Localisation lit |
| Status | Chaîne(40) | Active, Discharged, Cancelled |
| EntryDateUtc, ActualDischargeDateUtc | DateTime | |
| PatientAdmissionId | FK | Lien admission pivot |

**Index filtré** : UNIQUE `(EtablissementId, RoomCode, BedCode)` WHERE `Status = 'Active'`.

### 1.6 Entité FACTURE (`Factures`)

| Attribut | Type | Description |
|----------|------|-------------|
| FactureNumber | Chaîne | UNIQUE `(EtablissementId, FactureNumber)` |
| Status | Chaîne | FactureStatuses |
| TotalGlobal, TotalPatient, TotalOrganisme | decimal(18,2) | |
| PatientAdmissionId, PatientId, EtablissementId | FK | |

### 1.7 Entité ENCAISSEMENT (`Encaissements`)

| Attribut | Type | Description |
|----------|------|-------------|
| Amount | decimal(18,2) | |
| PaymentMethod | | Espèces, Carte, Chèque, Virement |
| CollectionType | | Règlement, Avance, Remboursement |
| Status | | En attente, Valide, Annulé |
| FactureId | FK nullable | |
| TransferId, VersementId | FK nullable | Lien régie |

### 1.8 RBAC

| Table | Clés | Description |
|-------|------|-------------|
| Roles | PK Id, UNIQUE Name | 7 rôles seed |
| Modules | PK Id, UNIQUE Name | 11 modules |
| RoleModules | PK (RoleId, ModuleId) | Droits par rôle |
| UserModules | PK (UserId, ModuleId) | Surcharge utilisateur |
| Users | PK Id, UNIQUE Username | Compte |

### 1.9 ParkAuto

| Table | Clés | Description |
|-------|------|-------------|
| Vehicles | UNIQUE (EtablissementId, Matricule) | Flotte |
| VehicleMissions | FK VehicleId, FK HospitalStayId? | Missions |
| VehicleMaintenances | FK VehicleId | |
| FuelLogs | FK VehicleId | |

---

## 2. MCD (Modèle Conceptuel de Données)

### 2.1 Représentation textuelle

```
                    ┌─────────────────┐
                    │  ETABLISSEMENT  │
                    └────────┬────────┘
                             │ 1
         ┌───────────────────┼───────────────────┐
         │ héberge           │ emploie           │ possède
         │ N                 │ N                 │ N
    ┌────▼────┐         ┌────▼────┐         ┌────▼────┐
    │ PATIENT │◄───────│ UTILIS. │         │ VEHICULE │
    └────┬────┘        └────┬────┘         └────┬────┘
         │                  │                    │ effectue
         │ 1                │ appartient         │ N
         │ concerne         ▼                    ▼
         │ N           ┌────────┐         ┌──────────┐
    ┌────▼────────┐    │ ROLE   │──N:N──│  MODULE  │
    │  ADMISSION  │    └────────┘       └──────────┘
    └────┬────────┘
         │ 1
    ┌────┼────────────┬──────────────┐
    │    │            │              │
    ▼    ▼            ▼              ▼
CONSULT. SEJOUR   FACTURE      PRESTATION
```

### 2.2 MCD PlantUML

```plantuml
@startuml MCD_MERISE_Complet
hide circle
skinparam linetype ortho

entity "ETABLISSEMENT" as E
entity "PATIENT" as P
entity "PARTAGE" as PS
entity "ADMISSION" as A
entity "CONSULTATION" as C
entity "SEJOUR" as S
entity "FACTURE" as F
entity "UTILISATEUR" as U
entity "ROLE" as R
entity "MODULE" as M
entity "VEHICULE" as V
entity "MISSION" as VM

E ||--o{ P : heberge
P ||--o{ PS : partage
E ||--o{ PS : visible_dans
P ||--o{ A : concerne
E ||--o{ A : saisie_dans
A ||--o{ C : genere
A ||--o{ S : hospitalise
A ||--o{ F : facture
E ||--o{ U : emploie
U }o--|| R : possede
R }o--o{ M : autorise
E ||--o{ V : possede
V ||--o{ VM : effectue
S ||--o{ VM : transporte
@enduml
```

---

## 3. MLD (Modèle Logique de Données)

### 3.1 Tables et clés primaires / étrangères

```
Etablissements (Id PK)
Roles (Id PK)
Modules (Id PK)
ServiceHospitals (Id PK)
HospitalUnits (Id PK, ServiceHospitalId FK)

Users (
  Id PK,
  Username UK,
  RoleId FK → Roles,
  ServiceHospitalId FK,
  HospitalUnitId FK,
  EtablissementId FK NULL
)

RoleModules (RoleId FK, ModuleId FK, PK composite)
UserModules (UserId FK, ModuleId FK, PK composite)

Patients (
  Id PK,
  EtablissementId FK → Etablissements,
  UK (EtablissementId, Cin)
)

PatientEstablishmentShares (
  Id PK,
  PatientId FK,
  EtablissementId FK,
  UK (PatientId, EtablissementId)
)

PatientAdmissions (
  Id PK,
  PatientId FK CASCADE,
  EtablissementId FK RESTRICT,
  ServiceHospitalId FK,
  HospitalUnitId FK,
  UK (EtablissementId, AdmissionNumber)
)

HospitalStays (
  Id PK,
  PatientAdmissionId FK RESTRICT,
  PatientId FK,
  EtablissementId FK,
  UK filtré (EtablissementId, RoomCode, BedCode) WHERE Status='Active'
)

Factures (
  Id PK,
  PatientAdmissionId FK,
  UK (EtablissementId, FactureNumber)
)

Encaissements (
  Id PK,
  FactureId FK NULL,
  PatientAdmissionId FK,
  TransferId FK SET NULL,
  VersementId FK SET NULL
)

Vehicles (Id PK, EtablissementId FK, UK (EtablissementId, Matricule))
VehicleMissions (Id PK, VehicleId FK CASCADE, HospitalStayId FK SET NULL)
```

### 3.2 Table de cardinalités MLD

| Table A | Table B | Cardinalité | FK | OnDelete |
|---------|---------|-------------|-----|----------|
| Etablissements | Patients | 1,N | Patients.EtablissementId | Restrict |
| Patients | PatientAdmissions | 1,N | PatientAdmissions.PatientId | Cascade |
| Patients | PatientEstablishmentShares | 1,N | .PatientId | Cascade |
| PatientAdmissions | HospitalStays | 1,N | .PatientAdmissionId | Restrict |
| PatientAdmissions | Factures | 1,N | .PatientAdmissionId | Restrict |
| PatientAdmissions | Consultations | 1,N | .PatientAdmissionId | Restrict |
| Consultations | Prescriptions | 1,1 | Prescriptions.ConsultationId | Cascade |
| Factures | FactureLines | 1,N | .FactureId | Cascade |
| Factures | Encaissements | 1,N | .FactureId | Restrict |
| HospitalStays | VehicleMissions | 1,N | .HospitalStayId | SetNull |
| Roles | Users | 1,N | Users.RoleId | Restrict |
| Roles | Modules | N,N | RoleModules | Cascade |

---

## 4. MPD (Modèle Physique de Données — SQL Server)

### 4.1 Paramètres physiques

| Paramètre | Valeur EF Core |
|-----------|----------------|
| Montants | `decimal(18,2)` |
| PEC % | `decimal(5,2)` |
| Poids/taille | `decimal(9,2)` |
| Chaînes | `nvarchar(n)` |
| Dates métier admission | `date` (DateOnly) |
| Horodatages UTC | `datetime2` |

### 4.2 Script SQL illustratif — cœur patient

```sql
CREATE TABLE [dbo].[Etablissements] (
    [Id]            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name]          NVARCHAR(200) NOT NULL,
    [Code]          NVARCHAR(50)  NOT NULL,
    [City]          NVARCHAR(120) NULL,
    [Type]          NVARCHAR(80)  NULL,
    [IsActive]      BIT NOT NULL DEFAULT 1,
    [IsDeleted]     BIT NOT NULL DEFAULT 0,
    [DeletedAt]     DATETIME2 NULL
);
CREATE UNIQUE INDEX [IX_Etablissements_Code]
    ON [dbo].[Etablissements]([Code])
    WHERE [IsDeleted] = 0;

CREATE TABLE [dbo].[Patients] (
    [Id]               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Ipp]              NVARCHAR(40) NULL,
    [Cin]              NVARCHAR(20) NOT NULL,
    [FirstName]        NVARCHAR(80) NOT NULL,
    [LastName]         NVARCHAR(80) NOT NULL,
    [BirthDate]        DATE NOT NULL,
    [Gender]           NVARCHAR(20) NOT NULL,
    [EtablissementId]  INT NOT NULL,
    [CreatedAt]        DATETIME2 NOT NULL,
    CONSTRAINT [FK_Patients_Etablissements]
        FOREIGN KEY ([EtablissementId]) REFERENCES [dbo].[Etablissements]([Id])
);
CREATE UNIQUE INDEX [IX_Patients_EtablissementId_Cin]
    ON [dbo].[Patients]([EtablissementId], [Cin]);

CREATE TABLE [dbo].[PatientEstablishmentShares] (
    [Id]               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [PatientId]        INT NOT NULL,
    [EtablissementId]  INT NOT NULL,
    [LinkedAt]         DATETIME2 NOT NULL,
    [LinkedByUserId]   INT NULL,
    CONSTRAINT [FK_Shares_Patients] FOREIGN KEY ([PatientId])
        REFERENCES [dbo].[Patients]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Shares_Etablissements] FOREIGN KEY ([EtablissementId])
        REFERENCES [dbo].[Etablissements]([Id])
);
CREATE UNIQUE INDEX [IX_Shares_Patient_Etab]
    ON [dbo].[PatientEstablishmentShares]([PatientId], [EtablissementId]);
```

### 4.3 Script SQL — admission & séjour

```sql
CREATE TABLE [dbo].[PatientAdmissions] (
    [Id]                  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [AdmissionNumber]     NVARCHAR(32) NOT NULL,
    [PatientId]           INT NOT NULL,
    [EtablissementId]     INT NOT NULL,
    [AdmissionStatus]     NVARCHAR(40) NOT NULL DEFAULT N'Ouverte',
    [PaymentStatus]       NVARCHAR(40) NOT NULL DEFAULT N'Non facturé',
    [ForfaitApplied]      BIT NOT NULL DEFAULT 0,
    [TotalGlobal]         DECIMAL(18,2) NOT NULL DEFAULT 0,
    CONSTRAINT [FK_Admissions_Patients] FOREIGN KEY ([PatientId])
        REFERENCES [dbo].[Patients]([Id]) ON DELETE CASCADE
);
CREATE UNIQUE INDEX [IX_Admissions_Etab_Num]
    ON [dbo].[PatientAdmissions]([EtablissementId], [AdmissionNumber]);

CREATE TABLE [dbo].[HospitalStays] (
    [Id]                  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [PatientAdmissionId]  INT NOT NULL,
    [EtablissementId]     INT NOT NULL,
    [RoomCode]            NVARCHAR(40) NOT NULL,
    [BedCode]             NVARCHAR(40) NOT NULL,
    [Status]              NVARCHAR(40) NOT NULL DEFAULT N'Active',
    CONSTRAINT [FK_Stays_Admissions] FOREIGN KEY ([PatientAdmissionId])
        REFERENCES [dbo].[PatientAdmissions]([Id])
);
CREATE UNIQUE INDEX [IX_Stays_Active_Bed]
    ON [dbo].[HospitalStays]([EtablissementId], [RoomCode], [BedCode])
    WHERE [Status] = N'Active';
```

### 4.4 Script SQL — RBAC

```sql
CREATE TABLE [dbo].[RoleModules] (
    [RoleId]    INT NOT NULL,
    [ModuleId]  INT NOT NULL,
    PRIMARY KEY ([RoleId], [ModuleId]),
    FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles]([Id]) ON DELETE CASCADE,
    FOREIGN KEY ([ModuleId]) REFERENCES [dbo].[Modules]([Id]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[UserModules] (
    [UserId]     INT NOT NULL,
    [ModuleId]   INT NOT NULL,
    [IsActive]   BIT NOT NULL DEFAULT 1,
    PRIMARY KEY ([UserId], [ModuleId]),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id]) ON DELETE CASCADE,
    FOREIGN KEY ([ModuleId]) REFERENCES [dbo].[Modules]([Id]) ON DELETE CASCADE
);
```

### 4.5 Migrations EF (historique implémentation)

| Migration | Apport |
|-----------|--------|
| `FacturationEnovaSchema` | Schéma facturation Enova |
| `AdmissionForfaitHospitalisation` | Forfait |
| `AdmissionCreatedByOperator` | CreatedByUserId |
| `ParkAutoModule` | Véhicules, missions |
| `RegieEncaissementTransfers` | Transferts caisses |
| `RegieRemboursementsVersements` | Versements / remboursements |
| `VehicleMissionHospitalStayLink` | FK HospitalStayId |

---

## 5. ERD MERMAID (vue globale)

```mermaid
erDiagram
    ETABLISSEMENTS ||--o{ PATIENTS : heberge
    ETABLISSEMENTS ||--o{ USERS : emploie
    ETABLISSEMENTS ||--o{ VEHICLES : possede
    PATIENTS ||--o{ PATIENT_ESTABLISHMENT_SHARES : partage
    ETABLISSEMENTS ||--o{ PATIENT_ESTABLISHMENT_SHARES : cible
    PATIENTS ||--o{ PATIENT_ADMISSIONS : concerne
    PATIENT_ADMISSIONS ||--o{ CONSULTATIONS : inclut
    PATIENT_ADMISSIONS ||--o{ HOSPITAL_STAYS : genere
    PATIENT_ADMISSIONS ||--o{ FACTURES : facture
    PATIENT_ADMISSIONS ||--o{ ADMISSION_STAY_LINES : lignes_sejour
    PATIENT_ADMISSIONS ||--o{ ADMISSION_PHARMACY_LINES : lignes_pharma
    PATIENT_ADMISSIONS ||--o{ ADMISSION_ADVANCES : avances
    FACTURES ||--o{ FACTURE_LINES : detaille
    FACTURES ||--o{ ENCAISSEMENTS : regle
    HOSPITAL_STAYS ||--o{ HOSPITAL_STAY_MOVEMENTS : transfert
    HOSPITAL_STAYS ||--o| HOSPITAL_DISCHARGE_SUMMARIES : crh
    HOSPITAL_STAYS ||--o{ VEHICLE_MISSIONS : transport
    VEHICLES ||--o{ VEHICLE_MISSIONS : effectue
    ROLES ||--o{ USERS : possede
    ROLES }o--o{ MODULES : role_modules
    USERS }o--o{ MODULES : user_modules
    CONSULTATIONS ||--o| PRESCRIPTIONS : ordonnance
```

---

## 6. CONTRAINTES D'INTÉGRITÉ (synthèse)

| Code | Contrainte | Implémentation |
|------|------------|----------------|
| CK-01 | CIN unique par établissement | Index unique Patients |
| CK-02 | Numéro admission unique | Index PatientAdmissions |
| CK-03 | Un lit actif = un séjour | Index filtré HospitalStays |
| CK-04 | Une prescription par consultation | Index unique Prescriptions.ConsultationId |
| CK-05 | Un CRH par séjour | Index unique DischargeSummary.HospitalStayId |
| CK-06 | Rôle-module unique | Index RoleModules (RoleId, ModuleId) |
| CK-07 | Partage patient unique | Index PatientEstablishmentShares |

---

## 7. TABLES PAR DOMAINE FONCTIONNEL

### 7.1 Workflow hospitalier complet

```
Patients → PatientAdmissions → {
  Consultations, HospitalStays, AdmissionPrestations,
  AdmissionMovements, AdmissionStayLines, AdmissionPharmacyLines,
  AdmissionAdvances, Factures
}
HospitalStays → {
  HospitalStayMovements, HospitalObservations,
  HospitalPrescriptions, HospitalDischargeSummaries,
  VehicleMissions
}
```

### 7.2 Workflow financier

```
PrestationCatalogs → AdmissionPrestations
PatientAdmissions → AdmissionStayLines / AdmissionPharmacyLines
                 → Factures → FactureLines
                 → Encaissements ← EncaissementTransfers / RegieVersements
                 → AdmissionAdvances
                 → AdmissionRefunds
```

---

*Fin annexe MERISE/SQL — eSanté Maroc*
