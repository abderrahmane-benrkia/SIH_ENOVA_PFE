# UML alignés sur le code — eSanté Maroc (SIH_ENOVA_PFE)

Diagrammes corrigés par rapport aux versions initiales (noms de services, flux facturation, entités FK).

Copier chaque bloc `@startuml` … `@enduml` dans [PlantUML](https://www.plantuml.com/plantuml) ou une extension IDE.

---

## 1. Diagramme de cas d'utilisation global

**Aligné sur :** `Rbac.cs`, `HospitalOrgLabels.ResolvePortalProfile`, `AppClaims`, `AgentHttpAccess`, services réels.

**Périmètre rapport PFE :** 7 rôles — AdminNational, AdminLocal, Agent de saisie, Régisseur, Médecin, **Infirmier**, **Infirmier chef**. Pharmacie / Pharmacien **hors périmètre**.

```plantuml
@startuml UC_Global_Metier_eSante_Maroc
left to right direction
skinparam packageStyle rectangle
skinparam actorStyle awesome

' --- Acteurs métiers (feuilles) ---
actor "Médecin\n(Medecin)" as MED
actor "Infirmier\n(Infirmier)" as INF
actor "Infirmier chef\n(InfirmierChef)" as IC
actor "Agent de saisie\n(Administratif, SAA)\nPortalProfile=AgentSaisie" as AGT
actor "Régisseur\n(Administratif, Régie)\nPortalProfile=Regie" as REG
actor "Responsable Parc auto" as PA

' --- Hiérarchie privilèges (généralisation UML) ---
actor "Admin local\n(AdminLocal)" as ADM_LOC
actor "Admin national\n(AdminNational)" as ADM_NAT

ADM_NAT -up-|> ADM_LOC
ADM_LOC -up-|> MED
ADM_LOC -up-|> INF
ADM_LOC -up-|> IC
ADM_LOC -up-|> AGT
ADM_LOC -up-|> REG
ADM_LOC -up-|> PA
IC -up-|> INF

rectangle "Plateforme eSanté Maroc — SIH_Esante_MAroc" as SYS {

  usecase "S'authentifier\nCookie + claims" as UC_AUTH

  usecase "Gérer établissements\n/admin/etablissements" as UC_ETAB
  usecase "Gérer admins locaux\n/admin/local-admins" as UC_ADM_LOC_MGT
  usecase "Choisir établissement actif\nCurrentEstablishmentService" as UC_PICK_ETAB
  usecase "Gérer utilisateurs établissement\n/admin/users" as UC_USERS

  usecase "Facturation hub\n/mod/facturation" as UC_FACT_HUB
  usecase "Saisir patients & admissions" as UC_SAISIE
  usecase "Saisir prestations NGAP" as UC_NGAP
  usecase "Dossier facturation admission" as UC_FACT_DOS
  usecase "Générer facture" as UC_FACT

  usecase "Module Régie\n/mod/regie" as UC_REGIE
  usecase "Encaisser factures & avances" as UC_ENC
  usecase "Transferts caisse,\nversements" as UC_REG_FIN

  usecase "Gérer la consultation (DMC)" as UC_DMC
  usecase "Prescrire ordonnances,\nexamens, avis" as UC_RX
  usecase "Transfert inter-étab." as UC_TRF
  usecase "Réception transferts entrants" as UC_TRF_IN

  usecase "Gérer hospitalisations & lits" as UC_HOS
  usecase "Saisir observations clinique" as UC_OBS
  usecase "Émettre le CRH" as UC_CRH
  usecase "Gérer flotte & missions" as UC_FLOTTE
}

' Cas d'utilisation réservés (non hérités des rôles métiers)
ADM_NAT --> UC_AUTH
ADM_NAT --> UC_ETAB
ADM_NAT --> UC_ADM_LOC_MGT
ADM_NAT --> UC_PICK_ETAB

ADM_LOC --> UC_USERS

' Associations des rôles feuilles (héritées par Admin local puis Admin national)
MED --> UC_AUTH
MED --> UC_DMC
MED --> UC_HOS
MED --> UC_CRH
MED --> UC_TRF
MED --> UC_NGAP

INF --> UC_AUTH
INF --> UC_HOS
INF --> UC_OBS
INF --> UC_TRF
INF --> UC_TRF_IN
INF --> UC_CRH

IC --> UC_AUTH
IC --> UC_HOS
IC --> UC_OBS
IC --> UC_CRH
IC --> UC_TRF_IN

AGT --> UC_AUTH
AGT --> UC_FACT_HUB
AGT --> UC_SAISIE
AGT --> UC_NGAP
AGT --> UC_FACT_DOS
AGT --> UC_TRF_IN

REG --> UC_AUTH
REG --> UC_REGIE
REG --> UC_ENC
REG --> UC_REG_FIN

PA --> UC_AUTH
PA --> UC_FLOTTE
PA --> UC_TRF

UC_DMC ..> UC_RX : <<include>>
UC_FACT_HUB ..> UC_SAISIE : <<include>>
UC_FACT_HUB ..> UC_FACT_DOS : <<include>>
UC_NGAP ..> UC_FACT : <<extend>>
UC_REGIE ..> UC_ENC : <<include>>
UC_REGIE ..> UC_REG_FIN : <<include>>
UC_HOS ..> UC_OBS : <<include>>
UC_TRF ..> UC_FLOTTE : <<extend>>

note as N_HERIT
  **Généralisation (= superset de droits RBAC)**
  AdminLocal : tous RoleModules officiels
  + pages /admin/users (son HP).
  AdminNational : hérite AdminLocal
  + /admin/etablissements
  + /admin/local-admins
  + choix établissement national.
  Pas d'héritage OOP en C# — même tables
  Role / RoleModule / [Authorize].
end note

note bottom of AGT
  PortalProfile=AgentSaisie :
  AgentHttpAccess actif.
  Admin local **n'a pas** ce filtre
  (accès régie, DMC, etc.).
end note

@enduml
```

---

## 2. Diagramme de séquence — Consultation, prestations NGAP & encaissement régie

**Aligné sur :** `DoctorConsultationService`, `PrestationService`, `FacturationService`, `RegieService`, `FactureStatuses`.

```plantuml
@startuml SEQ_Consultation_Prestations_Regie
title Flux réel — Validation consultation, prestations NGAP (optionnel) et encaissement régie
autonumber

actor "Médecin" as MED
actor "Agent Administratif" as ADM

box "UI Blazor" #E0F2FE
  participant "DossierConsultationSession.razor" as UI_CON
  participant "AdmissionPrestationsPanel\nou dossier facturation" as UI_PRESTA
  participant "Regie.razor\nRegieEncaissementModal" as UI_REG
end box

box "Services métier" #DCFCE7
  participant "DoctorConsultationService" as S_CON
  participant "PrestationService" as S_PRESTA
  participant "FacturationService" as S_FACT
  participant "RegieService" as S_REG
end box

database "ApplicationDbContext\n(SQL Server)" as DB

== Phase 1 — Consultation médicale (sans facture automatique) ==

MED -> UI_CON : Saisir motif, diagnostic, décision,\nordonnance, examens, avis
MED -> UI_CON : Valider la consultation
UI_CON -> S_CON : SaveConsultationAsync(ConsultationSaveRequest)
S_CON -> DB : INSERT Consultation
S_CON -> DB : INSERT Prescription / PrescriptionItem (si lignes)
S_CON -> DB : INSERT RequestedExam, SpecialistOpinionRequest
S_CON -> DB : UPDATE PatientAdmission.ConsultationStatus = Terminé
DB --> S_CON : OK
S_CON --> UI_CON : (true, null)
UI_CON --> MED : Consultation enregistrée

note over S_CON, S_FACT
  SaveConsultationAsync n'appelle PAS FacturationService.
end note

== Phase 2 — Prestations NGAP & facture (parcours facturation) ==

opt Actes NGAP / prestations catalogue
  MED -> UI_PRESTA : Ajouter acte NGAP (catalogue PrestationCatalog)
  UI_PRESTA -> S_PRESTA : AddLineAsync(admissionId, catalogId, qty, …)
  S_PRESTA -> DB : INSERT AdmissionPrestation
  S_PRESTA -> S_PRESTA : RecalculateAdmissionTotalGlobalAsync
  S_PRESTA -> S_FACT : TryAutoGenerateFactureForPayantDirectAsync
  note right
    Uniquement si DebtorType = PayantDirect
    et totaux patient > 0.
    Sinon génération manuelle :
    TryGenerateFactureAsync.
  end note
  S_FACT -> DB : INSERT Facture + FactureLines
  S_FACT -> DB : Status = Générée (FactureStatuses.Generee)
end

== Phase 3 — Encaissement en régie ==

ADM -> UI_REG : Rechercher facture / encaissement
UI_REG -> S_REG : SearchEncaissementsAsync / ListEncaissementsCandidatesAsync
S_REG -> S_REG : ResolveEffectiveEstablishmentIdAsync(user)
S_REG -> DB : SELECT Factures / Encaissements\n(EtablissementId, statuts)
DB --> S_REG : liste
S_REG --> UI_REG : RegieEncaissementRowDto[]

ADM -> UI_REG : Valider paiement (mode, montant)
UI_REG -> S_REG : SaveEncaissementAsync(cmd, user)
S_REG -> DB : INSERT Encaissement (CollectionType Reglement)
S_REG -> DB : UPDATE Facture.Status\n(Payée / PayéePartiellement)
S_REG -> DB : sync Admission.PaymentStatus
DB --> S_REG : OK
S_REG --> UI_REG : succès

opt Impression facture PDF (pas reçu encaissement systématique)
  ADM -> UI_REG : Ouvrir PDF facture
  UI_REG -> S_FACT : GET /api/billing/factures/{id}/pdf
  S_FACT -> S_FACT : TryGetFacturePdfAsync (QuestPDF)
  S_FACT --> UI_REG : application/pdf
end

@enduml
```

---

## 3. Diagramme de classes global (MPD) — aligné Models/

**Aligné sur :** `ApplicationDbContext`, classes `Models/*.cs` (noms et FK réels).

```plantuml
@startuml MPD_Global_eSante_Maroc
title Diagramme de classes global (MPD) — aligné code SIH_ENOVA_PFE
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Sécurité & multi-tenancy" #E2E8F0 {
  class Etablissement {
    +Id: int [PK]
    +Name: string
    +Code: string
    +City: string?
    +Type: string?
    +IsActive: bool
    +IsDeleted: bool
  }
  class User {
    +Id: int [PK]
    +EtablissementId: int? [FK]
    +Username: string
    +PasswordHash: string
    +FullName: string
    +RoleId: int [FK]
    +ServiceHospitalId: int? [FK]
    +HospitalUnitId: int? [FK]
  }
  class Role {
    +Id: int [PK]
    +Name: string
  }
  class Module {
    +Id: int [PK]
    +Name: string
    +Route: string
  }
  class RoleModule {
    +RoleId: int [FK]
    +ModuleId: int [FK]
  }
  class UserModule {
    +UserId: int [FK]
    +ModuleId: int [FK]
    +IsActive: bool
  }
  Etablissement "1" -- "0..*" User
  Role "1" -- "0..*" User
  Role "1" -- "*" RoleModule
  Module "1" -- "*" RoleModule
  User "1" -- "0..*" UserModule
  Module "1" -- "0..*" UserModule
}

package "Structure médicale & hospitalisation" #FEF9C3 {
  class ServiceHospital {
    +Id: int [PK]
    +Name: string
  }
  class HospitalUnit {
    +Id: int [PK]
    +ServiceHospitalId: int [FK]
    +Name: string
  }
  class Doctor {
    +Id: int [PK]
    +UserId: int [FK] unique
    +ServiceHospitalId: int [FK]
    +Specialty: string
  }
  class HospitalStay {
    +Id: int [PK]
    +EtablissementId: int [FK]
    +PatientAdmissionId: int [FK]
    +RoomCode: string
    +BedCode: string
    +Status: string
  }
  class HospitalStayMovement
  class HospitalObservation
  class HospitalDischargeSummary {
    +HospitalStayId: int [FK] unique
    +Status: string
  }
  User "1" -- "0..1" Doctor
  ServiceHospital "1" -- "0..*" HospitalUnit
  ServiceHospital "1" -- "0..*" Doctor
  HospitalStay "1" -- "0..*" HospitalStayMovement
  HospitalStay "1" -- "0..*" HospitalObservation
  HospitalStay "1" -- "0..1" HospitalDischargeSummary
}

package "Circuit patient & clinique" #E0F2FE {
  class Patient {
    +Id: int [PK]
    +EtablissementId: int [FK]
    +Ipp: string?
    +Cin: string
    +FirstName: string
    +LastName: string
    +BirthDate: DateOnly
  }
  class PatientEstablishmentShare {
    +Id: int [PK]
    +PatientId: int [FK]
    +EtablissementId: int [FK]
    +LinkedAt: DateTime
    +LinkedByUserId: int?
  }
  class PatientAdmission {
    +Id: int [PK]
    +EtablissementId: int [FK]
    +PatientId: int [FK]
    +AdmissionNumber: string
    +AdmissionStatus: string
    +ConsultationStatus: string
    +DebtorType: string?
    +TotalGlobal: decimal
  }
  class Consultation {
    +Id: int [PK]
    +PatientAdmissionId: int [FK]
    +DoctorId: int [FK]
    +Motif: string
    +Diagnostic: string
    +ConsultedAtUtc: DateTime
  }
  class Prescription {
    +Id: int [PK]
    +ConsultationId: int [FK] unique
  }
  class PrescriptionItem
  class RequestedExam
  class SpecialistOpinionRequest
  Etablissement "1" -- "0..*" Patient
  Patient "1" -- "0..*" PatientAdmission
  Patient "1" -- "0..*" PatientEstablishmentShare
  Etablissement "1" -- "0..*" PatientEstablishmentShare
  PatientAdmission "1" -- "0..*" Consultation
  Consultation "1" -- "0..1" Prescription
  Prescription "1" -- "0..*" PrescriptionItem
  Consultation "1" -- "0..*" RequestedExam
  Consultation "1" -- "0..*" SpecialistOpinionRequest
  Doctor "1" -- "0..*" Consultation
  PatientAdmission "1" -- "0..*" HospitalStay
}

package "Facturation & régie" #DCFCE7 {
  class PrestationCatalog {
    +Id: int [PK]
    +EtablissementId: int [FK]
    +Code: string
    +UnitPrice: decimal
  }
  class AdmissionPrestation {
    +PatientAdmissionId: int [FK]
    +PrestationCatalogId: int [FK]
    +Quantity: int
    +UnitPrice: decimal
  }
  class Facture {
    +Id: int [PK]
    +EtablissementId: int [FK]
    +PatientAdmissionId: int [FK]
    +FactureNumber: string
    +Status: string
    +TotalPatient: decimal
  }
  class FactureLine
  class Encaissement {
    +FactureId: int? [FK]
    +Amount: decimal
    +PaymentMethod: string
    +Status: string
  }
  class EncaissementTransfer
  class RegieVersement
  class AdmissionAdvance
  PatientAdmission "1" -- "0..*" AdmissionPrestation
  PrestationCatalog "1" -- "0..*" AdmissionPrestation
  PatientAdmission "1" -- "0..*" Facture
  Facture "1" -- "0..*" FactureLine
  Facture "1" -- "0..*" Encaissement
  Etablissement "1" -- "0..*" Facture
  RegieVersement "1" -- "0..*" Encaissement
}

package "Logistique & transferts inter-étab." #EDE9FE {
  class Vehicle {
    +Id: int [PK]
    +EtablissementId: int [FK]
    +Matricule: string
    +Status: string
  }
  class VehicleMission {
    +Id: int [PK]
    +VehicleId: int [FK]
    +PatientId: int? [FK]
    +OriginEtablissementId: int? [FK]
    +DestinationEtablissementId: int? [FK]
    +Status: string
  }
  class PatientInterEtabTransfer {
    +Id: int [PK]
    +PatientId: int [FK]
    +OriginEtablissementId: int [FK]
    +DestinationEtablissementId: int [FK]
    +OriginAdmissionId: int? [FK]
    +VehicleMissionId: int? [FK]
    +Status: string
    +UrgencyLevel: string
  }
  class InterEtabTransferAmbulanceSheet {
    +TransferId: int [FK] unique
    +VehicleId: int? [FK]
  }
  class InterEtabTransferNurseSheet {
    +TransferId: int [FK] unique
    +AccompanyingUserId: int? [FK]
  }
  Etablissement "1" -- "0..*" Vehicle
  Vehicle "1" -- "0..*" VehicleMission
  Patient "1" -- "0..*" PatientInterEtabTransfer
  PatientInterEtabTransfer "1" -- "0..1" InterEtabTransferAmbulanceSheet
  PatientInterEtabTransfer "1" -- "0..1" InterEtabTransferNurseSheet
  PatientInterEtabTransfer "0..1" -- "0..1" VehicleMission
}

PatientAdmission "1" -- "0..*" PatientInterEtabTransfer : originAdmission

note as N1
  Doctor n'a PAS EtablissementId :
  tenancy via User.EtablissementId.
  PatientEstablishmentShare : un seul
  EtablissementId (établissement invité).
  Propriétaire = Patient.EtablissementId.
end note

@enduml
```

---

## 4. Schéma entité-relation exhaustif

**Aligné sur :** les 48 `DbSet` de `ApplicationDbContext.cs`.

```plantuml
@startuml ER_Exhaustif_eSante_Maroc
title Schéma entité-relation — Base SIH_ENOVA_PFE_DB (vue logique)
hide methods
skinparam linetype ortho

entity "Etablissement" as ETAB {
  *Id : int <<PK>>
  --
  Name : string
  Code : string
  City : string
  IsActive : bool
  IsDeleted : bool
}

entity "User" as USR {
  *Id : int <<PK>>
  --
  EtablissementId : int <<FK>>
  RoleId : int <<FK>>
  ServiceHospitalId : int <<FK>>
  HospitalUnitId : int <<FK>>
  Username : string
  PasswordHash : string
}

entity "Role" as ROL { *Id <<PK>> ; Name }
entity "Module" as MOD { *Id <<PK>> ; Name ; Route }
entity "RoleModule" as RM { RoleId <<FK>> ; ModuleId <<FK>> }
entity "UserModule" as UM { UserId <<FK>> ; ModuleId <<FK>> ; IsActive }

entity "Patient" as PAT {
  *Id : int <<PK>>
  --
  EtablissementId : int <<FK>>
  Ipp : string
  Cin : string
  FirstName : string
  LastName : string
}

entity "PatientEstablishmentShare" as PES {
  *Id : int <<PK>>
  --
  PatientId : int <<FK>>
  EtablissementId : int <<FK>>
  LinkedAt : datetime
}

entity "PatientAdmission" as ADM {
  *Id : int <<PK>>
  --
  EtablissementId : int <<FK>>
  PatientId : int <<FK>>
  AdmissionNumber : string
  AdmissionStatus : string
  ConsultationStatus : string
  TotalGlobal : decimal
}

entity "Consultation" as CON {
  *Id : int <<PK>>
  --
  PatientAdmissionId : int <<FK>>
  DoctorId : int <<FK>>
}

entity "Prescription" as RX { *Id <<PK>> ; ConsultationId <<FK>> }
entity "PrescriptionItem" as RXI { *Id <<PK>> ; PrescriptionId <<FK>> }
entity "RequestedExam" as EXAM { *Id <<PK>> ; ConsultationId <<FK>> }
entity "SpecialistOpinionRequest" as AVIS { *Id <<PK>> ; ConsultationId <<FK>> }

entity "Doctor" as DOC {
  *Id : int <<PK>>
  --
  UserId : int <<FK>>
  ServiceHospitalId : int <<FK>>
}

entity "ServiceHospital" as SVC { *Id <<PK>> ; Name }
entity "HospitalUnit" as UNI { *Id <<PK>> ; ServiceHospitalId <<FK>> }

entity "HospitalStay" as STY {
  *Id : int <<PK>>
  --
  EtablissementId : int <<FK>>
  PatientAdmissionId : int <<FK>>
  Status : string
  RoomCode : string
  BedCode : string
}

entity "HospitalStayMovement" as STM { *Id <<PK>> ; HospitalStayId <<FK>> }
entity "HospitalObservation" as OBS { *Id <<PK>> ; HospitalStayId <<FK>> }
entity "HospitalPrescription" as HPX { *Id <<PK>> ; HospitalStayId <<FK>> }
entity "HospitalPrescriptionLine" as HPL { *Id <<PK>> }
entity "HospitalBiologyOrder" as HBO { *Id <<PK>> }
entity "HospitalTransfusion" as HTR { *Id <<PK>> }
entity "HospitalDischargeSummary" as CRH { *Id <<PK>> ; HospitalStayId <<FK>> }

entity "PrestationCatalog" as PCAT {
  *Id : int <<PK>>
  --
  EtablissementId : int <<FK>>
  Code : string
  UnitPrice : decimal
}

entity "AdmissionPrestation" as APRE {
  *Id : int <<PK>>
  --
  PatientAdmissionId : int <<FK>>
  PrestationCatalogId : int <<FK>>
}

entity "Facture" as FAC {
  *Id : int <<PK>>
  --
  EtablissementId : int <<FK>>
  PatientAdmissionId : int <<FK>>
  FactureNumber : string
  Status : string
}

entity "FactureLine" as FL { *Id <<PK>> ; FactureId <<FK>> }
entity "Encaissement" as ENC { *Id <<PK>> ; FactureId <<FK>> ; Amount : decimal }
entity "EncaissementTransfer" as ETR
entity "RegieVersement" as VER
entity "AdmissionAdvance" as ADV
entity "AdmissionMovement" as AMV
entity "AdmissionStayLine" as ASL
entity "AdmissionPharmacyLine" as APL
entity "AdmissionCompanion" as ACO
entity "AdmissionDiagnostic" as ADG
entity "AdmissionDocument" as ADO
entity "AdmissionRefund" as ARF

entity "Vehicle" as VEH {
  *Id : int <<PK>>
  --
  EtablissementId : int <<FK>>
  Matricule : string
}

entity "VehicleMission" as VMIS {
  *Id : int <<PK>>
  --
  VehicleId : int <<FK>>
  OriginEtablissementId : int <<FK>>
  DestinationEtablissementId : int <<FK>>
}

entity "VehicleMaintenance" as VMT { *Id <<PK>> ; VehicleId <<FK>> }
entity "FuelLog" as FUEL { *Id <<PK>> ; VehicleId <<FK>> }

entity "PatientInterEtabTransfer" as TRF {
  *Id : int <<PK>>
  --
  PatientId : int <<FK>>
  OriginEtablissementId : int <<FK>>
  DestinationEtablissementId : int <<FK>>
  VehicleMissionId : int <<FK>>
  Status : string
}

entity "InterEtabTransferAmbulanceSheet" as TAS { TransferId <<FK>> }
entity "InterEtabTransferNurseSheet" as TNS { TransferId <<FK>> }

entity "LoginHistory" as LH { UserId <<FK>> }
entity "AuditLog" as AUD { UserId <<FK>> }

ETAB ||--o{ USR
ETAB ||--o{ PAT
ETAB ||--o{ ADM
ETAB ||--o{ FAC
ETAB ||--o{ VEH
ETAB ||--o{ PCAT

ROL ||--o{ USR
ROL ||--o{ RM
MOD ||--o{ RM
USR ||--o{ UM
MOD ||--o{ UM

PAT ||--o{ ADM
PAT ||--o{ PES
ETAB ||--o{ PES
ADM ||--o{ CON
ADM ||--o{ STY
ADM ||--o{ FAC
ADM ||--o{ APRE
ADM ||--o{ AMV
ADM ||--o{ ASL
ADM ||--o{ APL
ADM ||--o{ ADV

CON ||--o| RX
RX ||--o{ RXI
CON ||--o{ EXAM
CON ||--o{ AVIS
DOC ||--o{ CON
USR ||--o| DOC

STY ||--o{ STM
STY ||--o{ OBS
STY ||--o{ HPX
STY ||--o| CRH
HPX ||--o{ HPL

PCAT ||--o{ APRE
FAC ||--o{ FL
FAC ||--o{ ENC
VER ||--o{ ENC

VEH ||--o{ VMIS
VEH ||--o{ VMT
VEH ||--o{ FUEL

PAT ||--o{ TRF
TRF ||--o| TAS
TRF ||--o| TNS
TRF }o--o| VMIS

USR ||--o{ LH
USR ||--o{ AUD

@enduml
```

---

## Récapitulatif des corrections par rapport aux anciens diagrammes

| Sujet | Avant (incorrect) | Après (code) |
|--------|-------------------|--------------|
| Service consultation | `PatientService.SaveConsultationAsync` | `DoctorConsultationService.SaveConsultationAsync` |
| Facture après consultation | Automatique systématique | **Non** ; auto via `TryAutoGenerateFactureForPayantDirectAsync` après prestations |
| Statut facture | « En Attente » | `Générée`, `Payée`, `PayéePartiellement`, etc. |
| Encaissement | `EncaisserFactureAsync` | `RegieService.SaveEncaissementAsync` |
| PDF | Reçu à l'encaissement | PDF **facture** via `/api/billing/factures/{id}/pdf` |
| Partage patient | Source + Target | `PatientId` + `EtablissementId` (invité) |
| Doctor | `EtablissementId` | Via `User.EtablissementId` |
| Agent vs régisseur | Même rôle, même blocage HTTP | **Claim `PortalProfile`** + middleware ciblé (`AgentSaisie` seulement) |
| Acteur régie | Bloqué sur `/mod/regie` | **Régisseur** (`PortalProfile=Regie`) accède à la régie |
| Nom système | `SIH_ENOVA_PFE` | **`SIH_Esante_MAroc`** (libellé diagramme) |

---

*Généré pour alignement documentation PFE / code — mai 2026*
