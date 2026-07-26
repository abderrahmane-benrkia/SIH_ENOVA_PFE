# ANNEXE UML — Diagrammes PlantUML
## eSanté Maroc — SIH_ENOVA_PFE

---

## ⚠️ Quel fichier utiliser pour le rapport ?

| Besoin | Fichier à utiliser | Langage |
|--------|-------------------|---------|
| **Rapport PFE (recommandé)** | [`UC_Rapport_PFE.puml`](UC_Rapport_PFE.puml) — 8 figures | ✅ Français métier, lisible |
| **Vue globale 1 page** | [`UC_Global_eSante_Maroc_VALIDE.puml`](UC_Global_eSante_Maroc_VALIDE.puml) | ✅ Français métier, lisible |
| **Annexe technique développeur** | Ce fichier + [`UML_4_DIAGRAMMES_ALIGNES_CODE.md`](UML_4_DIAGRAMMES_ALIGNES_CODE.md) | ❌ Noms de code, routes, services |

**Ne mettez pas dans le rapport** les diagrammes avec `CreateAsync`, `AdminNational`, `/mod/...`, `POST /auth/login`, etc.

Guide pas à pas : [`UC_RAPPORT_GUIDE.md`](UC_RAPPORT_GUIDE.md)

---

Copier chaque bloc `@startuml` dans PlantUML (IDE, plantuml.com, ou extension VS Code).

---

## A. DIAGRAMMES DE CAS D'UTILISATION

### A.1 Cas d'utilisation global (version humanisée)

> Pour le rapport, préférer [`UC_Global_eSante_Maroc_VALIDE.puml`](UC_Global_eSante_Maroc_VALIDE.puml) ou les 8 figures de [`UC_Rapport_PFE.puml`](UC_Rapport_PFE.puml).

```plantuml
@startuml UC_Global_eSante_Maroc
left to right direction
skinparam packageStyle rectangle
skinparam actorStyle awesome

actor "Admin national" as AN
actor "Admin local" as AL
actor "Médecin" as MED
actor "Infirmier" as INF
actor "Infirmier chef" as IC
IC -up-|> INF
actor "Agent de saisie" as ADM
actor "Régisseur" as REG
actor "Gestionnaire du parc auto" as GPA

rectangle "SIH eSanté Maroc" {

  usecase "Se connecter\nau système" as UC_AUTH
  usecase "Administrer utilisateurs\net établissements" as UC_ADMIN
  usecase "Gérer les dossiers\npatients" as UC_PAT
  usecase "Rechercher un patient\nd'un autre hôpital" as UC_PAT_NAT
  usecase "Partager un dossier\nentre hôpitaux" as UC_IMP
  usecase "Gérer les admissions" as UC_ADMIS
  usecase "Consulter et soigner\n(dossier médical)" as UC_CON
  usecase "Gérer l'hospitalisation" as UC_HOS
  usecase "Facturer les prestations" as UC_FAC
  usecase "Encaisser à la régie" as UC_REG
  usecase "Suivre le recouvrement" as UC_REC
  usecase "Gérer le bloc opératoire" as UC_BLOC
  usecase "Planifier les rendez-vous" as UC_RDV
  usecase "Prendre en charge\naux urgences" as UC_URG
  usecase "Gérer le parc\nautomobile" as UC_PA
  usecase "Consulter le tableau\nde bord" as UC_BI
}

AN --> UC_AUTH
AN --> UC_ADMIN
AN --> UC_PAT_NAT
AN --> UC_IMP
AN --> UC_BI
AL --> UC_AUTH
AL --> UC_ADMIN
AL --> UC_PAT
AL --> UC_ADMIS
MED --> UC_AUTH
MED --> UC_CON
MED --> UC_HOS
MED --> UC_BLOC
INF --> UC_AUTH
INF --> UC_HOS
INF --> UC_URG
IC --> UC_AUTH
IC --> UC_HOS
IC --> UC_URG
ADM --> UC_AUTH
ADM --> UC_PAT
ADM --> UC_ADMIS
ADM --> UC_FAC
ADM --> UC_REC
ADM --> UC_RDV
REG --> UC_AUTH
REG --> UC_REG
REG --> UC_FAC
GPA --> UC_AUTH
GPA --> UC_PA

UC_PAT ..> UC_PAT_NAT : <<extend>>
UC_PAT_NAT ..> UC_IMP : <<include>>
UC_ADMIS ..> UC_PAT : <<include>>
UC_CON ..> UC_ADMIS : <<include>>
UC_HOS ..> UC_ADMIS : <<include>>
UC_FAC ..> UC_ADMIS : <<include>>
UC_REG ..> UC_FAC : <<include>>
@enduml
```

### A.2 Module Authentification & Administration

```plantuml
@startuml UC_Module_Auth_Admin
actor "Admin National" as AN
actor "Admin Local" as AL
rectangle "Auth & Admin" {
  usecase "Se connecter\nPOST /auth/login" as UC1
  usecase "Se déconnecter" as UC2
  usecase "Changer mot de passe\n/api/profile/change-password" as UC3
  usecase "Gérer utilisateurs\n/admin/users" as UC4
  usecase "Affecter modules\nUserModule" as UC5
  usecase "Gérer établissements\n/admin/etablissements" as UC6
  usecase "Gérer admins locaux" as UC7
  usecase "Consulter LoginHistory" as UC8
}
AN --> UC1
AN --> UC4
AN --> UC5
AN --> UC6
AL --> UC1
AL --> UC4
AL --> UC7
@enduml
```

### A.3 Module Patients

```plantuml
@startuml UC_Module_Patients
actor "Agent Administratif" as ADM
actor "Admin National" as AN
rectangle "Gestion Patients — PatientService" {
  usecase "Rechercher patients\nSearchAsync" as UC1
  usecase "Mode InterEtablissement" as UC2
  usecase "Créer patient\nCreateAsync" as UC3
  usecase "Vérifier CIN\nCheckCinAsync" as UC4
  usecase "Modifier patient" as UC5
  usecase "Importer dossier\nImportToCurrentEstablishmentAsync" as UC6
  usecase "Enregistrer photo\nSavePhotoAsync" as UC7
}
ADM --> UC1
ADM --> UC3
ADM --> UC4
AN --> UC2
AN --> UC6
UC1 ..> UC2 : <<extend>>
UC3 ..> UC4 : <<include>>
@enduml
```

### A.4 Module Admissions

```plantuml
@startuml UC_Module_Admissions
actor "Agent Administratif" as ADM
rectangle "Admissions — AdmissionService" {
  usecase "Créer admission\nCreateAsync" as UC1
  usecase "Modifier admission\nUpdateAsync" as UC2
  usecase "Clôturer\nCloseAsync" as UC3
  usecase "Annuler\nCancelAsync" as UC4
  usecase "Gérer prestations\nPrestationService" as UC5
  usecase "Appliquer forfait\nForfaitApplied" as UC6
}
ADM --> UC1
ADM --> UC2
ADM --> UC3
ADM --> UC4
ADM --> UC5
@enduml
```

### A.5 Module Consultation

```plantuml
@startuml UC_Module_Consultation
actor "Médecin" as MED
rectangle "Dossier Consultation — DoctorConsultationService" {
  usecase "Lister admissions du jour" as UC1
  usecase "Ouvrir session\n/consultation/{AdmissionId}" as UC2
  usecase "Saisir consultation" as UC3
  usecase "Créer prescription\nPrescription 1:1" as UC4
  usecase "Demander examens\nRequestedExam" as UC5
  usecase "Demander avis spécialisé" as UC6
  usecase "Imprimer dossier" as UC7
}
MED --> UC1
MED --> UC2
MED --> UC3
MED --> UC4
MED --> UC5
MED --> UC6
UC2 ..> UC3 : <<include>>
@enduml
```

### A.6 Module Hospitalisation

```plantuml
@startuml UC_Module_Hospitalisation
actor "Médecin" as MED
actor "Infirmier" as INF
rectangle "Hospitalisation — HospitalisationService" {
  usecase "Créer séjour\nCreateStayAsync" as UC1
  usecase "Consulter dossier séjour" as UC2
  usecase "Transférer service\nHospitalStayMovement" as UC3
  usecase "Saisir observation" as UC4
  usecase "Prescription hospitalière" as UC5
  usecase "Sortie patient\n+ CRH" as UC6
  usecase "Gérer lits disponibles" as UC7
  usecase "Pancarte globale service" as UC8
  usecase "Mission ambulance\nHospitalAmbulanceMissionModal" as UC9
}
MED --> UC1
MED --> UC2
MED --> UC3
MED --> UC6
INF --> UC4
INF --> UC5
INF --> UC7
INF --> UC9
@enduml
```

### A.7 Module Facturation

```plantuml
@startuml UC_Module_Facturation
actor "Agent Administratif" as ADM
rectangle "Facturation — FacturationService" {
  usecase "Ouvrir dossier admission\nFacturationAdmissionDossier" as UC1
  usecase "Gérer lignes séjour/pharmacie\nAdmissionBillingService" as UC2
  usecase "Générer facture\nTryGenerateFactureAsync" as UC3
  usecase "Télécharger PDF\n/api/billing/factures/{id}/pdf" as UC4
  usecase "Gérer avances\nAdmissionAdvance" as UC5
}
ADM --> UC1
ADM --> UC2
ADM --> UC3
ADM --> UC4
ADM --> UC5
UC3 ..> UC2 : <<include>>
@enduml
```

### A.8 Module Régie

```plantuml
@startuml UC_Module_Regie
actor "Agent Administratif" as ADM
rectangle "Régie — RegieService" {
  usecase "Enregistrer encaissement" as UC1
  usecase "Transfert caisse\nEncaissementTransfer" as UC2
  usecase "Réception transfert" as UC3
  usecase "Remboursement" as UC4
  usecase "Versement banque\nRegieVersement" as UC5
}
ADM --> UC1
ADM --> UC2
ADM --> UC3
ADM --> UC4
ADM --> UC5
@enduml
```

### A.9 Module Recouvrement

```plantuml
@startuml UC_Module_Recouvrement
actor "Agent Administratif" as ADM
actor "Pharmacien" as PHA
rectangle "Recouvrement" {
  usecase "Consulter créances" as UC1
  usecase "Relancer impayés" as UC2
}
ADM --> UC1
PHA --> UC1
@enduml
```

### A.10 Module Pharmacie

```plantuml
@startuml UC_Module_Pharmacie
actor "Pharmacien" as PHA
rectangle "Pharmacie" {
  usecase "Accéder module pharmacie" as UC1
  usecase "Traiter prescriptions consultation" as UC2
  usecase "Lignes pharmacie admission\nAdmissionPharmacyLine" as UC3
}
PHA --> UC1
PHA --> UC2
PHA --> UC3
@enduml
```

### A.11 Module ParkAuto

```plantuml
@startuml UC_Module_ParkAuto
actor "Agent Administratif" as ADM
rectangle "ParkAuto" {
  usecase "Gérer véhicules\nVehicleService" as UC1
  usecase "Planifier mission\nVehicleMissionService" as UC2
  usecase "Lier mission à séjour\nHospitalStayId" as UC3
  usecase "Maintenance" as UC4
  usecase "Carburant FuelLog" as UC5
}
ADM --> UC1
ADM --> UC2
ADM --> UC3
ADM --> UC4
ADM --> UC5
@enduml
```

### A.12 Module Urgence & RDV & Bloc

```plantuml
@startuml UC_Module_Urgence_RDV_Bloc
actor "Médecin" as MED
actor "Infirmier" as INF
actor "Agent" as ADM
rectangle "Urgence / RDV / Bloc" {
  usecase "Admission urgence\n/mod/urgence" as UC1
  usecase "Planifier RDV\n/mod/rdv" as UC2
  usecase "Bloc opératoire\n/mod/bloc-operatoire" as UC3
  usecase "Compte-rendu opératoire" as UC4
}
INF --> UC1
MED --> UC3
MED --> UC4
ADM --> UC2
@enduml
```

---

## B. DIAGRAMMES DE CLASSES

### B.1 Domaine cœur — Patient & Admission (aligné Models/)

```plantuml
@startuml Class_Domaine_Patient_Admission
skinparam classAttributeIconSize 0

class Etablissement {
  +Id: int
  +Name: string
  +Code: string
  +City: string
  +IsActive: bool
  +IsDeleted: bool
}

class Patient {
  +Id: int
  +Ipp: string?
  +Cin: string
  +FirstName: string
  +LastName: string
  +EtablissementId: int
  +DefaultDebtorType: string?
}

class PatientEstablishmentShare {
  +Id: int
  +PatientId: int
  +EtablissementId: int
  +LinkedAt: DateTime
  +LinkedByUserId: int?
}

class PatientAdmission {
  +Id: int
  +AdmissionNumber: string
  +PatientId: int
  +EtablissementId: int
  +AdmissionStatus: string
  +PaymentStatus: string
  +ConsultationStatus: string
  +ForfaitApplied: bool
  +TotalGlobal: decimal
}

class Consultation {
  +Id: int
  +PatientAdmissionId: int
  +DoctorId: int
}

class HospitalStay {
  +Id: int
  +RoomCode: string
  +BedCode: string
  +Status: string
  +PatientAdmissionId: int
}

class Facture {
  +Id: int
  +FactureNumber: string
  +Status: string
  +TotalGlobal: decimal
}

Etablissement "1" -- "0..*" Patient
Patient "1" -- "0..*" PatientAdmission
Patient "1" -- "0..*" PatientEstablishmentShare
Etablissement "1" -- "0..*" PatientEstablishmentShare
PatientAdmission "1" -- "0..*" Consultation
PatientAdmission "1" -- "0..*" HospitalStay
PatientAdmission "1" -- "0..*" Facture
@enduml
```

### B.2 RBAC

```plantuml
@startuml Class_RBAC
class User {
  +Id: int
  +Username: string
  +PasswordHash: string
  +RoleId: int
  +EtablissementId: int?
  +ServiceHospitalId: int?
  +HospitalUnitId: int?
}
class Role {
  +Id: int
  +Name: string
}
class Module {
  +Id: int
  +Name: string
  +Route: string
}
class RoleModule {
  +RoleId: int
  +ModuleId: int
}
class UserModule {
  +UserId: int
  +ModuleId: int
  +IsActive: bool
}
Role "1" -- "*" User
Role "*" -- "*" Module : RoleModule >
Module "*" -- "*" User : UserModule >
@enduml
```

### B.3 Facturation & Régie

```plantuml
@startuml Class_Facturation_Regie
class PatientAdmission
class Facture {
  +FactureNumber: string
  +Status: string
}
class FactureLine {
  +LineOrder: int
  +UnitPrice: decimal
}
class Encaissement {
  +Amount: decimal
  +PaymentMethod: string
  +CollectionType: string
  +Status: string
}
class EncaissementTransfer
class RegieVersement
class AdmissionAdvance
class AdmissionStayLine
class AdmissionPharmacyLine

PatientAdmission "1" -- "*" Facture
Facture "1" -- "*" FactureLine
Facture "1" -- "*" Encaissement
PatientAdmission "1" -- "*" AdmissionAdvance
PatientAdmission "1" -- "*" AdmissionStayLine
PatientAdmission "1" -- "*" AdmissionPharmacyLine
EncaissementTransfer "1" -- "*" Encaissement
RegieVersement "1" -- "*" Encaissement
@enduml
```

### B.4 Hospitalisation

```plantuml
@startuml Class_Hospitalisation
class HospitalStay {
  +Status: string
  +RoomCode: string
  +BedCode: string
}
class HospitalStayMovement
class HospitalObservation
class HospitalPrescription
class HospitalPrescriptionLine
class HospitalBiologyOrder
class HospitalTransfusion
class HospitalDischargeSummary {
  +Status: string
}

HospitalStay "1" -- "*" HospitalStayMovement
HospitalStay "1" -- "*" HospitalObservation
HospitalStay "1" -- "*" HospitalPrescription
HospitalPrescription "1" -- "*" HospitalPrescriptionLine
HospitalStay "1" -- "0..1" HospitalDischargeSummary
HospitalStay "1" -- "*" HospitalBiologyOrder
HospitalStay "1" -- "*" HospitalTransfusion
@enduml
```

### B..5 ParkAuto

```plantuml
@startuml Class_ParkAuto
class Vehicle {
  +Matricule: string
  +Type: string
  +Status: string
}
class VehicleMission {
  +Status: string
  +Priority: string
  +HospitalStayId: int?
}
class VehicleMaintenance
class FuelLog
class HospitalStay

Etablissement "1" -- "*" Vehicle
Vehicle "1" -- "*" VehicleMission
HospitalStay "0..1" -- "*" VehicleMission
Vehicle "1" -- "*" VehicleMaintenance
Vehicle "1" -- "*" FuelLog
@enduml
```

### B.6 Services (couche métier)

```plantuml
@startuml Class_Services_Layer
package "Services" {
  class AuthService
  class MenuService
  class PatientService
  class AdmissionService
  class DoctorConsultationService
  class HospitalisationService
  class FacturationService
  class AdmissionBillingService
  class RegieService
  class VehicleMissionService
}
class ApplicationDbContext
AuthService --> ApplicationDbContext
PatientService --> ApplicationDbContext
AdmissionService --> ApplicationDbContext
HospitalisationService --> ApplicationDbContext
FacturationService --> ApplicationDbContext
MenuService --> ApplicationDbContext
@enduml
```

---

## C. DIAGRAMMES DE SÉQUENCE

### C.1 Authentification

```plantuml
@startuml Seq_Authentification
actor Utilisateur
participant "Login.razor" as UI
participant "POST /auth/login" as API
participant "AuthService" as Auth
participant "PasswordHasher" as PH
database "SQL Server" as DB

Utilisateur -> UI : identifiants
UI -> API : POST + antiforgery token
API -> Auth : ValidateLoginAsync(username, password)
Auth -> DB : SELECT User INCLUDE Role
DB --> Auth : User + PasswordHash
Auth -> PH : Verify(password, hash)
PH --> Auth : true/false
alt succès
  API -> API : SignInAsync(Claims)
  API -> DB : INSERT LoginHistory
  API --> UI : { success: true, role }
  UI --> Utilisateur : redirect /menu
else échec
  API --> UI : { success: false }
end
@enduml
```

### C.2 Recherche patient inter-établissement

```plantuml
@startuml Seq_Recherche_Patient_Inter
actor Utilisateur
participant "Patients/Index.razor" as UI
participant "PatientService" as Svc
database DB

Utilisateur -> UI : recherche CIN + InterEtablissement
UI -> Svc : SearchAsync(filters, InterEtab=true)
Svc -> Svc : ResolveEffectiveEstablishmentIdAsync
Svc -> DB : SELECT Patients (sans filtre étab seul)
DB --> Svc : liste patients
Svc -> Svc : calcul IsVisibleLocally, ShowForeignBadge
Svc --> UI : PatientSearchPageResult
UI --> Utilisateur : grille + badges étranger
@enduml
```

### C.3 Import dossier (partage)

```plantuml
@startuml Seq_Import_Patient
actor Utilisateur
participant "PatientService" as Svc
database DB

Utilisateur -> Svc : ImportToCurrentEstablishmentAsync(patientId)
Svc -> Svc : ResolveEffectiveEstablishmentIdAsync
Svc -> DB : SELECT Patient
alt déjà propriétaire ou partage existant
  Svc --> Utilisateur : message OK existant
else nouveau partage
  Svc -> DB : INSERT PatientEstablishmentShare
  Svc --> Utilisateur : "une seule identité conservée"
end
@enduml
```

### C.4 Création admission

```plantuml
@startuml Seq_Creation_Admission
actor Agent
participant "AdmissionForm" as UI
participant "AdmissionService" as Svc
database DB

Agent -> UI : valider formulaire
UI -> Svc : CreateAsync(AdmissionFormModel)
Svc -> DB : vérif Patient + unicité AdmissionNumber
Svc -> DB : INSERT PatientAdmission
Svc -> DB : SaveChanges
Svc --> UI : admission Id
UI --> Agent : redirection consultation/facturation
@enduml
```

### C.5 Génération facture PDF

```plantuml
@startuml Seq_Facture_PDF
actor Agent
participant "FacturationService" as Fac
participant "FacturePdfRenderer" as PDF
participant "GET /api/billing/factures/{id}/pdf" as API
database DB

Agent -> Fac : TryGenerateFactureAsync
Fac -> DB : INSERT Facture + FactureLines
Agent -> API : GET PDF (cookie auth)
API -> Fac : TryGetFacturePdfAsync(id, User)
Fac -> DB : LOAD Facture
Fac -> PDF : Render
API --> Agent : application/pdf
@enduml
```

### C.6 Encaissement régie

```plantuml
@startuml Seq_Encaissement
actor Agent
participant "RegieEncaissementModal" as UI
participant "RegieService" as Svc
participant "FacturePaymentSync" as Sync
database DB

Agent -> UI : saisir paiement
UI -> Svc : CreateEncaissementAsync(...)
Svc -> DB : INSERT Encaissement
Svc -> Sync : mettre à jour statut Facture
Svc -> DB : UPDATE Facture.Status, Admission.PaymentStatus
Svc --> UI : OK
@enduml
```

### C.7 Création séjour hospitalisation

```plantuml
@startuml Seq_Create_HospitalStay
actor Infirmier
participant "Hospitalisations/Create" as UI
participant "HospitalisationService" as Svc
database DB

Infirmier -> UI : sélection admission, chambre, lit
UI -> Svc : CreateStayAsync
Svc -> DB : vérif index lit actif unique
Svc -> DB : INSERT HospitalStay Status=Active
Svc --> UI : StayId
UI --> Infirmier : redirect /mod/hospitalisations/{StayId}
@enduml
```

### C.8 Mission ambulance

```plantuml
@startuml Seq_Mission_Ambulance
actor Logistique
participant "HospitalAmbulanceMissionModal" as UI
participant "VehicleMissionService" as Svc
database DB

Logistique -> UI : créer mission transfert
UI -> Svc : CreateMission(vehicleId, hospitalStayId, ...)
Svc -> DB : INSERT VehicleMission
Svc -> DB : UPDATE Vehicle.Status = EnMission
Svc --> UI : mission créée
@enduml
```

---

## D. DIAGRAMMES D'ACTIVITÉ

### D.1 Cycle de vie patient

```plantuml
@startuml Activity_Patient_Lifecycle
start
:Identification patient;
if (existe autre établissement?) then (oui)
  :Recherche InterEtablissement;
  if (import?) then (oui)
    :PatientEstablishmentShare;
  endif
else (non)
  :CreateAsync Patient;
endif
:Création Admission;
fork
  :Consultation;
fork again
  :Hospitalisation;
fork again
  :Facturation directe;
end fork
:Sortie / Clôture;
stop
@enduml
```

### D.2 Cycle admission

```plantuml
@startuml Activity_Admission
start
:CreateAsync Ouverte;
repeat
  :Prestations / consultation / séjour;
repeat while (statut == En cours?) is (oui)
->non;
if (annulation?) then (oui)
  :CancelAsync Annulée;
  stop
else (non)
  :CloseAsync Clôturée;
endif
:Facturation finale;
stop
@enduml
```

### D.3 Hospitalisation

```plantuml
@startuml Activity_Hospitalisation
start
:CreateStayAsync Active;
repeat
  :Observations / prescriptions;
  if (transfert?) then (oui)
    :HospitalStayMovement;
  endif
repeat while (hospitalisé?) is (oui)
->non;
:CRH HospitalDischargeSummary;
:Status = Discharged;
:Facturation AdmissionStayLine;
stop
@enduml
```

### D.4 Facturation

```plantuml
@startuml Activity_Facturation
start
:Saisie lignes séjour/pharmacie/prestations;
if (ForfaitApplied?) then (oui)
  :Facturation séjour seul;
else (non)
  :Toutes lignes;
endif
:TryGenerateFactureAsync;
if (FactureStatuses.BlockingGeneration?) then (bloqué)
  stop
endif
:Encaissement RegieService;
if (solde = 0?) then (oui)
  :PaymentStatus Soldé;
else (non)
  :Recouvrement;
endif
stop
@enduml
```

### D.5 Authentification & navigation

```plantuml
@startuml Activity_Auth_Nav
start
:Login;
:AuthDataBootstrap au démarrage app;
:MenuService.GetModulesForUserAsync;
:PortalLayout filtre routes;
if (route autorisée?) then (oui)
  :afficher module;
else (non)
  :/access-denied;
endif
stop
@enduml
```

### D.6 Mission ambulance

```plantuml
@startuml Activity_Ambulance
start
:Séjour Active sélectionné;
:Véhicule Disponible;
:Créer VehicleMission;
:Vehicle EnMission;
:Départ (km, heure);
:Arrivée destination;
:Retour (km);
:Mission Terminee;
:Vehicle Disponible;
stop
@enduml
```

---

## E. DIAGRAMMES D'ÉTATS

### E.1 Admission (`AdmissionWorkflowStatuses`)

```plantuml
@startuml State_Admission
[*] --> Ouverte
Ouverte --> EnCours : mise à jour
EnCours --> Cloturee : CloseAsync
Ouverte --> Annulee : CancelAsync
EnCours --> Annulee : CancelAsync
Cloturee --> [*]
Annulee --> [*]
@enduml
```

### E.2 Séjour hospitalier

```plantuml
@startuml State_HospitalStay
[*] --> Active : CreateStayAsync
Active --> Active : transfert chambre/service
Active --> Discharged : sortie + CRH
Active --> Cancelled : annulation
Discharged --> [*]
Cancelled --> [*]
@enduml
```

### E.3 Facture (`FactureStatuses`)

```plantuml
@startuml State_Facture
[*] --> Brouillon
Brouillon --> Generee : validation
Generee --> PayeePartiellement : encaissement partiel
PayeePartiellement --> Payee : solde
Generee --> Payee : paiement total
Generee --> Annulee : annulation
Payee --> [*]
Annulee --> [*]
@enduml
```

### E.4 Mission véhicule

```plantuml
@startuml State_VehicleMission
[*] --> Planifiee
Planifiee --> EnCours : départ
EnCours --> Terminee : retour
Planifiee --> Annulee
EnCours --> Annulee
Terminee --> [*]
Annulee --> [*]
@enduml
```

---

*Fin annexe UML — eSanté Maroc*
