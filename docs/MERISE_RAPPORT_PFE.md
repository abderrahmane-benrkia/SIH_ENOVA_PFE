# Modélisation MERISE — Noyau métier SIH eSanté Maroc

**Projet :** SIH_ENOVA_PFE  
**Périmètre :** 7 entités principales (volontairement limité pour lisibilité académique)  
**Source vérifiée :** `Models/`, `Data/ApplicationDbContext.cs`, `Migrations/ApplicationDbContextModelSnapshot.cs`

| Entité C# | Table SQL Server | Libellé MERISE |
|-----------|------------------|----------------|
| `Etablissement` | `Etablissements` | Établissement |
| `Patient` | `Patients` | Patient |
| `User` | `Users` | Utilisateur |
| `PatientAdmission` | `PatientAdmissions` | Admission |
| `Consultation` | `Consultations` | Consultation |
| `HospitalStay` | `HospitalStays` | Hospitalisation |
| `Facture` | `Factures` | Facture |

**Fichiers PlantUML associés :**
- MCD (2 figures) : [`MERISE_MCD_Noyau_PFE.puml`](MERISE_MCD_Noyau_PFE.puml)
  - **Figure 1** : parcours patient + attributs métier complets
  - **Figure 2** : liaisons de périmètre et traçabilité + catalogue des 14 associations
- MLD + MPD : [`MERISE_MLD_MPD_Noyau_PFE.puml`](MERISE_MLD_MPD_Noyau_PFE.puml)

---

## 1. Description textuelle du MCD

### 1.1 Entités et identifiants

| Entité | Identifiant | Rôle métier |
|--------|-------------|-------------|
| **ÉTABLISSEMENT** | Id | Structure hospitalière (CHU, hôpital provincial) — périmètre multi-tenant |
| **PATIENT** | Id | Personne prise en charge ; dossier rattaché à un établissement propriétaire |
| **UTILISATEUR** | Id | Compte applicatif (personnel SAA, médecin, admin…) |
| **ADMISSION** | Id | Épisode administratif d'hospitalisation ou de consultation d'un patient |
| **CONSULTATION** | Id | Acte médical de consultation lié à une admission |
| **HOSPITALISATION** | Id | Séjour clinique (chambre, lit, dates) rattaché à une admission |
| **FACTURE** | Id | Document de facturation émis pour une admission |

### 1.2 Associations et cardinalités

Les cardinalités suivent la notation MERISE **(min, max)** et sont alignées sur Entity Framework Core.

| Association métier | Entité A | Card. A | Entité B | Card. B | Justification EF |
|--------------------|----------|---------|----------|---------|------------------|
| **Héberge le dossier patient** | Établissement | (1,1) | Patient | (0,n) | `Patient.EtablissementId` obligatoire ; un patient appartient à un établissement |
| **Emploie** | Établissement | (0,1) | Utilisateur | (0,n) | `User.EtablissementId` nullable |
| **Périmètre d'admission** | Établissement | (1,1) | Admission | (0,n) | `PatientAdmission.EtablissementId` obligatoire |
| **A pour admissions** | Patient | (1,1) | Admission | (0,n) | `PatientAdmission.PatientId` obligatoire ; cascade à la suppression patient |
| **Enregistre** | Utilisateur | (0,1) | Admission | (0,n) | `CreatedByUserId` nullable sur admission |
| **Comporte** | Admission | (1,1) | Consultation | (0,n) | `Consultation.PatientAdmissionId` obligatoire |
| **Donne lieu à** | Admission | (1,1) | Hospitalisation | (0,n) | `HospitalStay.PatientAdmissionId` obligatoire |
| **Est facturée par** | Admission | (1,1) | Facture | (0,n) | `Facture.PatientAdmissionId` obligatoire |
| **Concerne (facture)** | Patient | (1,1) | Facture | (0,n) | `Facture.PatientId` obligatoire (redondance contrôlée pour requêtes) |
| **Émet** | Établissement | (1,1) | Facture | (0,n) | `Facture.EtablissementId` obligatoire |
| **Génère** | Utilisateur | (1,1) | Facture | (0,n) | `GeneratedByUserId` obligatoire |
| **Accueille** | Établissement | (1,1) | Hospitalisation | (0,n) | `HospitalStay.EtablissementId` obligatoire |
| **Concerne (séjour)** | Patient | (1,1) | Hospitalisation | (0,n) | `HospitalStay.PatientId` obligatoire |
| **Ouvre** | Utilisateur | (1,1) | Hospitalisation | (0,n) | `CreatedByUserId` obligatoire sur séjour |

### 1.3 Absence de relation N..N

Entre les **7 entités du périmètre**, aucune association **N..N** n'existe. Toutes les liaisons sont implémentées par des clés étrangères sur le côté « plusieurs » (modèle relationnel classique **1..N**).

> **Note académique :** `Consultation` référence également `Doctor` (entité hors périmètre). `Admission` et `Hospitalisation` référencent `ServiceHospital` et `HospitalUnit` (hors périmètre).

### 1.4 Chaîne métier principale

```
Établissement → Patient → Admission → Consultation
                    ↓         ↓              ↓
              Utilisateur     Hospitalisation  Facture
```

**Lisibilité des figures :** le MCD est scindé en **deux figures** pour le rapport :
- **Figure 1** : parcours patient avec attributs métier détaillés (7 associations principales).
- **Figure 2** : liaisons de périmètre et traçabilité (7 associations complémentaires) + tableau récapitulatif des **14 associations** au total.

Le MLD adopte la même logique : schéma en **étoile** autour de `PatientAdmissions`, FK complètes listées dans chaque table.

Cette chaîne est cohérente avec le diagramme de classes « Noyau Métier Médical » (`DC_Noyau_Medical_PFE.puml`).

---

## 2. Modèle Logique de Données (MLD)

Transformation du MCD en tables relationnelles. Chaque association **1..N** devient une **clé étrangère** sur la table du côté « N ».

### Table `Etablissements`

| Attribut | Type logique | Contrainte |
|----------|--------------|------------|
| **Id** | INT | **PK** |
| Code | VARCHAR(50) | UNIQUE (si non supprimé) |
| Name | VARCHAR(200) | NOT NULL |
| City | VARCHAR(120) | |
| Type | VARCHAR(80) | |
| IsActive | BOOL | |

### Table `Users` (Utilisateur)

| Attribut | Type logique | Contrainte |
|----------|--------------|------------|
| **Id** | INT | **PK** |
| Username | VARCHAR(50) | UNIQUE, NOT NULL |
| FirstName | VARCHAR(80) | NOT NULL |
| LastName | VARCHAR(80) | NOT NULL |
| RoleId | INT | **FK** → Roles (hors périmètre) |
| EtablissementId | INT | **FK** → Etablissements, NULL |

### Table `Patients`

| Attribut | Type logique | Contrainte |
|----------|--------------|------------|
| **Id** | INT | **PK** |
| Ipp | VARCHAR(40) | |
| Cin | VARCHAR(20) | NOT NULL |
| FirstName | VARCHAR(80) | NOT NULL |
| LastName | VARCHAR(80) | NOT NULL |
| BirthDate | DATE | NOT NULL |
| Gender | VARCHAR(20) | NOT NULL |
| **EtablissementId** | INT | **FK** → Etablissements, NOT NULL |

### Table `PatientAdmissions` (Admission)

| Attribut | Type logique | Contrainte |
|----------|--------------|------------|
| **Id** | INT | **PK** |
| AdmissionNumber | VARCHAR(32) | NOT NULL |
| **PatientId** | INT | **FK** → Patients, NOT NULL |
| **EtablissementId** | INT | **FK** → Etablissements, NOT NULL |
| CreatedByUserId | INT | **FK** → Users, NULL |
| TypeAdmission | VARCHAR(120) | NOT NULL |
| RealAdmissionDate | DATE | NOT NULL |
| AdmissionStatus | VARCHAR(40) | NOT NULL |
| ConsultationStatus | VARCHAR(40) | NOT NULL |
| TotalGlobal | DECIMAL(18,2) | |
| PaymentStatus | VARCHAR(40) | NOT NULL |

### Table `Consultations`

| Attribut | Type logique | Contrainte |
|----------|--------------|------------|
| **Id** | INT | **PK** |
| **PatientAdmissionId** | INT | **FK** → PatientAdmissions, NOT NULL |
| DoctorId | INT | **FK** → Doctors (hors périmètre) |
| ConsultedAtUtc | DATETIME | NOT NULL |
| Motif | VARCHAR(500) | NOT NULL |
| Diagnostic | VARCHAR(2000) | NOT NULL |
| DecisionCode | VARCHAR(40) | NOT NULL |

### Table `HospitalStays` (Hospitalisation)

| Attribut | Type logique | Contrainte |
|----------|--------------|------------|
| **Id** | INT | **PK** |
| **PatientId** | INT | **FK** → Patients, NOT NULL |
| **PatientAdmissionId** | INT | **FK** → PatientAdmissions, NOT NULL |
| **EtablissementId** | INT | **FK** → Etablissements, NOT NULL |
| **CreatedByUserId** | INT | **FK** → Users, NOT NULL |
| RoomCode | VARCHAR(40) | NOT NULL |
| BedCode | VARCHAR(40) | NOT NULL |
| EntryDateUtc | DATETIME | NOT NULL |
| Status | VARCHAR(40) | NOT NULL |
| Motif | VARCHAR(500) | NOT NULL |

### Table `Factures`

| Attribut | Type logique | Contrainte |
|----------|--------------|------------|
| **Id** | INT | **PK** |
| FactureNumber | VARCHAR(40) | NOT NULL |
| **PatientAdmissionId** | INT | **FK** → PatientAdmissions, NOT NULL |
| **PatientId** | INT | **FK** → Patients, NOT NULL |
| **EtablissementId** | INT | **FK** → Etablissements, NOT NULL |
| **GeneratedByUserId** | INT | **FK** → Users, NOT NULL |
| DateCreation | DATETIME | NOT NULL |
| TotalGlobal | DECIMAL(18,2) | |
| TotalPatient | DECIMAL(18,2) | |
| TotalOrganisme | DECIMAL(18,2) | |
| Status | VARCHAR(40) | NOT NULL |

### Schéma des clés étrangères (MLD)

```
Etablissements (1) ──< Patients.EtablissementId
Etablissements (0..1) ──< Users.EtablissementId
Etablissements (1) ──< PatientAdmissions.EtablissementId
Etablissements (1) ──< HospitalStays.EtablissementId
Etablissements (1) ──< Factures.EtablissementId

Patients (1) ──< PatientAdmissions.PatientId
Patients (1) ──< HospitalStays.PatientId
Patients (1) ──< Factures.PatientId

Users (0..1) ──< PatientAdmissions.CreatedByUserId
Users (1) ──< HospitalStays.CreatedByUserId
Users (1) ──< Factures.GeneratedByUserId

PatientAdmissions (1) ──< Consultations.PatientAdmissionId
PatientAdmissions (1) ──< HospitalStays.PatientAdmissionId
PatientAdmissions (1) ──< Factures.PatientAdmissionId
```

---

## 3. Modèle Physique de Données (MPD)

Le MPD correspond aux tables SQL Server générées par EF Core 8 (`UseSqlServer`).

### 3.1 Correspondance entité → table

| Entité EF | Table SQL | Clé primaire |
|-----------|-----------|--------------|
| Etablissement | `Etablissements` | `Id` INT IDENTITY |
| User | `Users` | `Id` INT IDENTITY |
| Patient | `Patients` | `Id` INT IDENTITY |
| PatientAdmission | `PatientAdmissions` | `Id` INT IDENTITY |
| Consultation | `Consultations` | `Id` INT IDENTITY |
| HospitalStay | `HospitalStays` | `Id` INT IDENTITY |
| Facture | `Factures` | `Id` INT IDENTITY |

### 3.2 Types de relations physiques

| Relation | Type | Implémentation |
|----------|------|----------------|
| Établissement ↔ Patient | **1..N** | `Patients.EtablissementId` NOT NULL |
| Établissement ↔ Utilisateur | **0..1..N** | `Users.EtablissementId` NULL autorisé |
| Patient ↔ Admission | **1..N** | `PatientAdmissions.PatientId` ; ON DELETE **Cascade** |
| Établissement ↔ Admission | **1..N** | `PatientAdmissions.EtablissementId` ; ON DELETE Restrict |
| Admission ↔ Consultation | **1..N** | `Consultations.PatientAdmissionId` ; ON DELETE Restrict |
| Admission ↔ Hospitalisation | **1..N** | `HospitalStays.PatientAdmissionId` ; ON DELETE Restrict |
| Admission ↔ Facture | **1..N** | `Factures.PatientAdmissionId` ; ON DELETE Restrict |
| Patient ↔ Facture | **1..N** | `Factures.PatientId` (dénormalisation) |
| Établissement ↔ Facture | **1..N** | `Factures.EtablissementId` |
| Utilisateur ↔ Facture | **1..N** | `Factures.GeneratedByUserId` |
| Utilisateur ↔ Hospitalisation | **1..N** | `HospitalStays.CreatedByUserId` |
| Patient ↔ Hospitalisation | **1..N** | `HospitalStays.PatientId` |
| Établissement ↔ Hospitalisation | **1..N** | `HospitalStays.EtablissementId` |
| Utilisateur ↔ Admission (création) | **0..1..N** | `PatientAdmissions.CreatedByUserId` NULL |
| **N..N entre les 7 entités** | — | **Aucune** |

### 3.3 Index physiques notables

| Table | Index | Type |
|-------|-------|------|
| Etablissements | Code | UNIQUE (filtre `IsDeleted = 0`) |
| Patients | (EtablissementId, Cin) | UNIQUE |
| Patients | (EtablissementId, Ipp) | UNIQUE (si Ipp renseigné) |
| PatientAdmissions | (EtablissementId, AdmissionNumber) | UNIQUE |
| Factures | (EtablissementId, FactureNumber) | UNIQUE |
| HospitalStays | (EtablissementId, RoomCode, BedCode) | UNIQUE (si Status = Active) |
| Users | Username | UNIQUE |

### 3.4 Comportements de suppression (ON DELETE)

| FK | Comportement |
|----|--------------|
| PatientAdmissions.PatientId → Patients | **Cascade** |
| Toutes les autres FK du périmètre | **Restrict** (ou NoAction équivalent) |

---

## 4. Vérification de conformité

| Contrôle | Résultat |
|----------|----------|
| Entités inventées | **Aucune** — 7 entités présentes dans `Models/` et `DbSet<>` |
| Relations inventées | **Aucune** — toutes définies dans `ApplicationDbContext.OnModelCreating` |
| Tables SQL | Confirmées dans `ApplicationDbContextModelSnapshot.cs` |
| Cardinalités | Alignées sur `IsRequired()` / nullabilité des FK |
| Cohérence UML | Compatible avec `DC_Noyau_Medical_PFE.puml` (sous-ensemble + User + Etablissement) |

**Références code :**
- `ApplicationDbContext.cs` lignes 117–157 (User, Patient, Etablissement)
- `ApplicationDbContext.cs` lignes 296–402 (PatientAdmission, Facture)
- `ApplicationDbContext.cs` lignes 610–636 (Consultation)
- `ApplicationDbContext.cs` lignes 707–749 (HospitalStay)

---

## 5. Utilisation dans le rapport PFE

1. Insérer le **MCD** (`MERISE_MCD_Noyau_PFE.puml`) en figure « Modèle conceptuel de données ».
2. Insérer le **MLD** (premier bloc de `MERISE_MLD_MPD_Noyau_PFE.puml`) en figure « Modèle logique ».
3. Reprendre les **tableaux MLD/MPD** de ce document en annexe textuelle.
4. Mentionner le périmètre volontairement restreint (7 entités sur 50) pour la lisibilité académique.
