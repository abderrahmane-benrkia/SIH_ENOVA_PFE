# Diagramme de Classes UML — Rapport d'extraction (SIH eSanté Maroc)

**Source unique :** `SIH_ENOVA_PFE/Models/` + `Data/ApplicationDbContext.cs` + `OnModelCreating`  
**Date :** Juin 2026  
**Entités métier :** **50 classes** (toutes présentes en `DbSet<>`)  
**Diagramme PlantUML :** [`DC_Classes_SIH_ENOVA_PFE.puml`](DC_Classes_SIH_ENOVA_PFE.puml)

---

## 1. Méthodologie

| Analysé | Ignoré |
|---------|--------|
| `Models/*.cs` entités EF | DTO (`Services/*Dtos.cs`) |
| `ApplicationDbContext.cs` | ViewModels, FormModels |
| `OnModelCreating` (relations, index) | Pages `.razor`, composants UI |
| Migrations (schéma SQL aligné) | `ApplicationDbContext` lui-même |
| | Services (`*Service.cs`) |
| | Classes statiques `*Statuses`, `*Types`, `*Labels` |

**Héritage :** **aucun** — toutes les entités sont des classes POCO indépendantes (pas de TPH/TPT).

---

## 2. Liste des 50 classes par domaine

### Administration (11)

| Classe | PK | Attributs principaux | FK |
|--------|-----|---------------------|-----|
| `Etablissement` | Id | Name, Code, City, Type, IsActive, IsDeleted | — |
| `Role` | Id | Name | — |
| `Module` | Id | Name, Route | — |
| `RoleModule` | Id | RoleId, ModuleId | Role, Module |
| `UserModule` | Id | UserId, ModuleId, IsActive, AssignedAt | User, Module |
| `ServiceHospital` | Id | Name | — |
| `HospitalUnit` | Id | Name, ServiceHospitalId | ServiceHospital |
| `User` | Id | Username, RoleId, EtablissementId, ServiceHospitalId, HospitalUnitId | Role, Etablissement, ServiceHospital, HospitalUnit |
| `Doctor` | Id | UserId, Specialty, ServiceHospitalId | User (1:1), ServiceHospital |
| `LoginHistory` | Id | UserId, LoginDate, IPAddress | User |
| `AuditLog` | Id | UserId, Action, ActionDate | User |

### Patients (2)

| Classe | PK | Attributs principaux | FK |
|--------|-----|---------------------|-----|
| `Patient` | Id | Ipp, Cin, FirstName, LastName, BirthDate, EtablissementId, Insurance, BloodGroup | Etablissement |
| `PatientEstablishmentShare` | Id | PatientId, EtablissementId, LinkedAt | Patient, Etablissement |

### Admissions (11)

| Classe | PK | Attributs principaux | FK |
|--------|-----|---------------------|-----|
| `PatientAdmission` | Id | AdmissionNumber, PatientId, TypeAdmission, TotalGlobal, AdmissionStatus, TreatingDoctorId | Patient, Etablissement, ServiceHospital, HospitalUnit, Doctor×2, User |
| `PrestationCatalog` | Id | Code, Label, UnitPrice, EtablissementId | Etablissement, ServiceHospital |
| `AdmissionPrestation` | Id | PatientAdmissionId, PrestationCatalogId, Quantity, UnitPrice | PatientAdmission, PrestationCatalog |
| `AdmissionMovement` | Id | PatientAdmissionId, Label, EntryDate, ExitDate | PatientAdmission |
| `AdmissionStayLine` | Id | PatientAdmissionId, Duration, Total, PecPercent | PatientAdmission, AdmissionMovement? |
| `AdmissionPharmacyLine` | Id | PatientAdmissionId, Code, Label, Quantity, Total | PatientAdmission |
| `AdmissionAdvance` | Id | AdvanceNumber, Amount, Status, FactureId?, EncaissementId? | PatientAdmission, Patient, Facture?, Encaissement?, User |
| `AdmissionCompanion` | Id | PatientAdmissionId, FullName, Relationship | PatientAdmission |
| `AdmissionDiagnostic` | Id | PatientAdmissionId, Kind, Label | PatientAdmission |
| `AdmissionDocument` | Id | PatientAdmissionId, Title, FileName | PatientAdmission |
| `AdmissionRefund` | Id | RefundNumber, Amount, Status, TypeRefund | PatientAdmission, User |

### Dossier Médical (5)

| Classe | PK | Attributs principaux | FK |
|--------|-----|---------------------|-----|
| `Consultation` | Id | PatientAdmissionId, DoctorId, Motif, Diagnostic, DecisionCode | PatientAdmission, Doctor |
| `Prescription` | Id | ConsultationId | Consultation (1:1) |
| `PrescriptionItem` | Id | PrescriptionId, MedicineName, Dosage, Duration | Prescription |
| `RequestedExam` | Id | ConsultationId, Category, Description, Status, Result | Consultation |
| `SpecialistOpinionRequest` | Id | ConsultationId, Reason, Status, Response | Consultation, ServiceHospital?, Doctor? |

### Hospitalisation (8)

| Classe | PK | Attributs principaux | FK |
|--------|-----|---------------------|-----|
| `HospitalStay` | Id | RoomCode, BedCode, EntryDateUtc, Status, PatientAdmissionId | Patient, PatientAdmission, Etablissement, ServiceHospital, HospitalUnit, Doctor, User |
| `HospitalStayMovement` | Id | HospitalStayId, MovementType, From/ToRoomCode | HospitalStay, ServiceHospital×2, User |
| `HospitalObservation` | Id | HospitalStayId, Category, Text, AuthorUserId | HospitalStay, User |
| `HospitalPrescription` | Id | HospitalStayId, Section, Status, AuthorDoctorId | HospitalStay, Doctor |
| `HospitalPrescriptionLine` | Id | HospitalPrescriptionId, DrugName, Dosage | HospitalPrescription |
| `HospitalBiologyOrder` | Id | HospitalStayId, AnalysisType, Status | HospitalStay, Doctor |
| `HospitalTransfusion` | Id | HospitalStayId, ProductType, PerformedAtUtc | HospitalStay, Doctor |
| `HospitalDischargeSummary` | Id | HospitalStayId, ClinicalSummary, Status | HospitalStay (1:1), Doctor×2 |

### Régie & Facturation (5)

| Classe | PK | Attributs principaux | FK |
|--------|-----|---------------------|-----|
| `Facture` | Id | FactureNumber, TotalGlobal, Status, PatientAdmissionId | PatientAdmission, Patient, Etablissement, User |
| `FactureLine` | Id | FactureId, LineOrder, Code, Label, LineTotal | Facture |
| `Encaissement` | Id | Amount, PaymentMethod, Status, ReceiptNumber, FactureId? | Facture?, PatientAdmission, Patient, EncaissementTransfer?, RegieVersement?, User |
| `EncaissementTransfer` | Id | CashRegisterFrom/To, AmountCash/Cheque/Tpe/Virement, Status | Etablissement, User×2 |
| `RegieVersement` | Id | PaymentDateUtc, AmountCash/Cheque/Tpe/Virement, BankAccount | Etablissement, User |

### Transferts Inter-Établissements (4)

| Classe | PK | Attributs principaux | FK |
|--------|-----|---------------------|-----|
| `PatientInterEtabTransfer` | Id | Reason, UrgencyLevel, Status, Origin/DestinationEtablissementId | Patient, Etablissement×2, PatientAdmission×2?, HospitalStay?, VehicleMission?, User×2 |
| `InterEtabTransferAmbulanceSheet` | Id | TransferId, DriverName, VehicleId?, Priority | Transfer (1:1), Vehicle?, User? |
| `InterEtabTransferNurseSheet` | Id | TransferId, NurseName, AccompanyingUserId? | Transfer (1:1), User×2 |
| `EtablissementNotification` | Id | Type, TargetModule, Title, TransferId?, VehicleMissionId? | Etablissement×2, Transfer?, VehicleMission?, User? |

### Parc Automobile (4)

| Classe | PK | Attributs principaux | FK |
|--------|-----|---------------------|-----|
| `Vehicle` | Id | Matricule, Type, Brand, Status, Kilometrage, EtablissementId | Etablissement |
| `VehicleMission` | Id | VehicleId, DriverName, Destination, Priority, Status, HospitalStayId? | Vehicle, HospitalStay?, Patient?, Etablissement×2 |
| `VehicleMaintenance` | Id | VehicleId, MaintenanceType, Cost, MaintenanceDate | Vehicle |
| `FuelLog` | Id | VehicleId, Quantity, Price, Date, Kilometrage | Vehicle |

---

## 3. Relations principales (cardinalités)

### Noyau patient → admission

| Relation | Cardinalité | Delete EF |
|----------|-------------|-----------|
| Etablissement → Patient | 1 → 1..* | Restrict |
| Patient → PatientAdmission | 1 → 0..* | Cascade |
| PatientAdmission → Consultation | 1 → 0..* | Restrict |
| PatientAdmission → HospitalStay | 1 → 0..* | Restrict |
| PatientAdmission → Facture | 1 → 0..* | Restrict |

### Dossier médical

| Relation | Cardinalité | Delete EF |
|----------|-------------|-----------|
| Consultation → Prescription | 1 → 0..1 | Cascade |
| Prescription → PrescriptionItem | 1 → 1..* | Cascade |
| Consultation → RequestedExam | 1 → 0..* | Cascade |
| Doctor → Consultation | 1 → 0..* | Restrict |

### Hospitalisation

| Relation | Cardinalité | Delete EF |
|----------|-------------|-----------|
| HospitalStay → HospitalObservation | 1 → 0..* | Cascade |
| HospitalStay → HospitalPrescription | 1 → 0..* | Cascade |
| HospitalStay → HospitalDischargeSummary | 1 → 0..1 | Cascade |
| HospitalPrescription → HospitalPrescriptionLine | 1 → 1..* | Cascade |

### Régie

| Relation | Cardinalité | Delete EF |
|----------|-------------|-----------|
| Facture → FactureLine | 1 → 1..* | Cascade |
| Facture → Encaissement | 0..1 → 0..* | Restrict |
| EncaissementTransfer → Encaissement | 0..1 → 0..* | SetNull |
| RegieVersement → Encaissement | 0..1 → 0..* | SetNull |

### Transferts inter-étab

| Relation | Cardinalité | Delete EF |
|----------|-------------|-----------|
| PatientInterEtabTransfer → AmbulanceSheet | 1 → 0..1 | Cascade |
| PatientInterEtabTransfer → NurseSheet | 1 → 0..1 | Cascade |
| PatientInterEtabTransfer → VehicleMission | 0..1 → 0..* | NoAction |
| PatientInterEtabTransfer → EtablissementNotification | 0..1 → 0..* | SetNull |

### Parc auto

| Relation | Cardinalité | Delete EF |
|----------|-------------|-----------|
| Vehicle → VehicleMission | 1 → 0..* | Cascade |
| Vehicle → VehicleMaintenance | 1 → 0..* | Cascade |
| Vehicle → FuelLog | 1 → 0..* | Cascade |
| HospitalStay → VehicleMission | 0..1 → 0..* | SetNull |

### Administration RBAC

| Relation | Cardinalité | Delete EF |
|----------|-------------|-----------|
| Role → RoleModule → Module | 1 → * → 1 | Cascade |
| User → UserModule → Module | 1 → * → 1 | Cascade |
| User → Doctor | 1 → 0..1 | Restrict |
| User → LoginHistory / AuditLog | 1 → 0..* | Cascade |

---

## 4. Héritages

**Aucun héritage UML** dans le modèle EF Core du projet. Les constantes métier (`FactureStatuses`, `VehicleTypes`, etc.) sont des classes `static` séparées, non mappées en tables.

---

## 5. Classes exclues du rapport PFE (21 fichiers Models/)

| Fichier | Raison d'exclusion |
|---------|-------------------|
| `AdmissionAdvanceStatuses.cs` | Constantes statiques |
| `AdmissionDiagnosticKinds.cs` | Constantes statiques |
| `EncaissementCollectionTypes.cs` | Constantes statiques |
| `EncaissementStatuses.cs` | Constantes statiques |
| `EncaissementTransferStatuses.cs` | Constantes statiques |
| `EtablissementNotificationTypes.cs` | Constantes statiques |
| `FactureStatuses.cs` | Constantes statiques |
| `HospitalOrgLabels.cs` | Libellés UI/seed |
| `InterEtabTransferClinical.cs` | Pas d'entité — `UrgencyLevels`, `AccompanyingRoles` |
| `PatientInterEtabTransferStatuses.cs` | Constantes statiques |
| `PaymentMethods.cs` | Constantes statiques |
| `RegieBankAccounts.cs` | Constantes statiques |
| `RegieCashRegisters.cs` | Constantes statiques |
| `RegieRefundStatuses.cs` | Constantes statiques |
| `RegieVersementStatuses.cs` | Constantes statiques |
| `VehicleFuelTypes.cs` | Constantes statiques |
| `VehicleMaintenanceStatuses.cs` | Constantes statiques |
| `VehicleMissionPriorities.cs` | Constantes statiques |
| `VehicleMissionStatuses.cs` | Constantes statiques |
| `VehicleStatuses.cs` | Constantes statiques |
| `VehicleTypes.cs` | Constantes statiques |

### Exclusions hors dossier Models/

- `ApplicationDbContext` — infrastructure EF
- Tous les `*Dtos.cs`, `*FormModel.cs` dans `Services/`
- Composants Blazor, pages Razor
- Classes `Security/Rbac.cs` (autorisation, pas entité)

---

## 6. Diagramme PlantUML

Le diagramme complet (50 classes, 9 packages, légende composition/agrégation) est dans :

**[`docs/DC_Classes_SIH_ENOVA_PFE.puml`](DC_Classes_SIH_ENOVA_PFE.puml)**

### Rendu

```bash
# Extension VS Code PlantUML, ou :
java -jar plantuml.jar docs/DC_Classes_SIH_ENOVA_PFE.puml
```

Recommandation rapport : exporter en **SVG haute résolution** ou découper par package si une seule page est illisible.

### Légende UML du diagramme

| Symbole | Signification (déduite de `OnDelete`) |
|---------|--------------------------------------|
| `*--` | Composition — `DeleteBehavior.Cascade` |
| `o--` | Association — `Restrict`, `NoAction`, `SetNull` |

---

## 7. Vérification finale

| Critère | Résultat |
|---------|----------|
| Entités `DbSet<>` inventoriées | **50/50** |
| Classe hors DbSet ajoutée | **Non** |
| Entité DbSet omise | **Non** |
| Relations sans FK EF | **Non** |
| Héritage entre entités | **Aucun** |
| Fidélité migrations | **Oui** — schéma aligné `ApplicationDbContextModelSnapshot` |
