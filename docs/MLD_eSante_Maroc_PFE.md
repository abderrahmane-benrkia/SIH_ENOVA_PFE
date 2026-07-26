# MLD — SIH eSanté Maroc (PFE)

> **Source MCD :** `docs/mcd_global/` (domaines 1 à 4, 6 et 7)  
> **Source physique :** `ApplicationDbContext.cs` + `Models/`  
> **Périmètre :** 41 tables — **sans Hospitalisation ni Régie**

---

## 1. Règles de passage MCD → MLD

| Règle Merise | Application |
|--------------|-------------|
| Association **(1,1) — (0,N)** | Clé étrangère portée par la table côté **N** |
| Association **(0,1) — (0,N)** | FK **nullable** côté N |
| Association **(1,1) — (1,1)** | FK + **contrainte UNIQUE** (ex. `Prescriptions.ConsultationId`) |
| Association **(N,N)** | Table associative avec PK propre + UK (paire FK) |
| Entités supprimées du MCD | Tables **non créées** : séjour, encaissement, régie, remboursement |

---

## 2. Tables exclues (hors périmètre PFE)

| Entité MCD | Table EF | Motif |
|------------|----------|-------|
| SEJOUR_HOSPITALISATION | HospitalStays | Module hospitalisation exclu |
| ENCAISSEMENT | Encaissements | Module régie exclu |
| TRANSFERT_CAISSE | EncaissementTransfers | Régie |
| VERSEMENT_REGIE | RegieVersements | Régie |
| REMBOURSEMENT | AdmissionRefunds | Régie |

**FK supprimées du MLD :** `SejourOrigineId`, `SejourHospitalisationId`, `EncaissementId` (sur Avances).

---

## 3. MLD relationnel complet (41 tables)

### 3.1 Administration et sécurité

#### Etablissements `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK, IDENTITY |
| Name | NVARCHAR(200) | NOT NULL |
| Code | NVARCHAR(50) | NOT NULL, UK (IsDeleted=0) |
| City, Type, Address, Phone | NVARCHAR | NULL |
| IsActive | BIT | NOT NULL |
| IsDeleted | BIT | NOT NULL |
| DeletedAt | DATETIME2 | NULL |

#### ServiceHospitals `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| Name | NVARCHAR(120) | NOT NULL, UK |

#### HospitalUnits `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| ServiceHospitalId | INT | FK → ServiceHospitals, NOT NULL |
| Name | NVARCHAR(120) | NOT NULL |
| | | UK (ServiceHospitalId, Name) |

#### Roles `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| Name | NVARCHAR(50) | NOT NULL, UK |

#### Modules `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| Name | NVARCHAR(200) | NOT NULL, UK |
| Route | NVARCHAR(300) | NOT NULL |

#### RoleModules `(Id PK)` — table associative ROLE ↔ MODULE
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| RoleId | INT | FK → Roles, CASCADE |
| ModuleId | INT | FK → Modules, CASCADE |
| | | UK (RoleId, ModuleId) |

#### Users `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| Username | NVARCHAR(50) | NOT NULL, UK |
| PasswordHash | NVARCHAR(400) | NOT NULL |
| FirstName, LastName | NVARCHAR(80) | NOT NULL |
| RoleId | INT | FK → Roles, NOT NULL |
| EtablissementId | INT | FK → Etablissements, NULL |
| ServiceHospitalId | INT | FK → ServiceHospitals, NULL |
| HospitalUnitId | INT | FK → HospitalUnits, NULL |
| IsActive | BIT | NOT NULL |
| CreatedAt | DATETIME2 | NOT NULL |

#### UserModules `(Id PK)` — table associative UTILISATEUR ↔ MODULE
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| UserId | INT | FK → Users, CASCADE |
| ModuleId | INT | FK → Modules, CASCADE |
| IsActive | BIT | NOT NULL |
| AssignedAt | DATETIME2 | NOT NULL |
| | | UK (UserId, ModuleId) |

#### Doctors `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| UserId | INT | FK → Users, NOT NULL, **UK** |
| ServiceHospitalId | INT | FK → ServiceHospitals, NOT NULL |
| Specialty | NVARCHAR(120) | NOT NULL |

#### LoginHistories `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| UserId | INT | FK → Users, CASCADE |
| LoginDate | DATETIME2 | NOT NULL |
| IPAddress | NVARCHAR(64) | NULL |

#### AuditLogs `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| UserId | INT | FK → Users, CASCADE |
| Action | NVARCHAR(500) | NOT NULL |
| ActionDate | DATETIME2 | NOT NULL |

---

### 3.2 Patients et partage

#### Patients `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| EtablissementId | INT | FK → Etablissements, NOT NULL |
| Ipp | NVARCHAR(40) | NULL |
| FirstName, LastName | NVARCHAR(80) | NOT NULL |
| Cin | NVARCHAR(20) | NOT NULL |
| BirthDate | DATE | NOT NULL |
| Gender | NVARCHAR(20) | NOT NULL |
| **DebtorType** (Debiteur) | NVARCHAR(80) | NULL |
| DefaultDebtorType | NVARCHAR(80) | NULL |
| DefaultConvention, DefaultOrganisme | NVARCHAR | NULL |
| Allergies, BloodGroup, Notes… | NVARCHAR | NULL |
| CreatedAt | DATETIME2 | NOT NULL |
| | | UK (EtablissementId, Cin) |

#### PatientEstablishmentShares `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PatientId | INT | FK → Patients, CASCADE |
| EtablissementId | INT | FK → Etablissements |
| LinkedAt | DATETIME2 | NOT NULL |
| | | UK (PatientId, EtablissementId) |

---

### 3.3 Admissions

#### PatientAdmissions `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PatientId | INT | FK → Patients, CASCADE |
| EtablissementId | INT | FK → Etablissements |
| ServiceHospitalId | INT | FK → ServiceHospitals |
| HospitalUnitId | INT | FK → HospitalUnits |
| AdmissionNumber | NVARCHAR(32) | NOT NULL |
| MotifAdmission, TypeAdmission | NVARCHAR | NOT NULL |
| RealAdmissionDate | DATE | NOT NULL |
| TreatingDoctorId | INT | FK → Doctors, NULL |
| PrescriberDoctorId | INT | FK → Doctors, NULL |
| DebtorType | NVARCHAR(80) | NOT NULL |
| Convention, Organisme | NVARCHAR | NULL |
| TotalPatient, TotalOrganisme, TotalGlobal | DECIMAL(18,2) | |
| AdmissionStatus, PaymentStatus | NVARCHAR(40) | NOT NULL |
| CreatedByUserId | INT | FK → Users, NULL |
| | | UK (EtablissementId, AdmissionNumber) |

#### AdmissionMovements `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PatientAdmissionId | INT | FK → PatientAdmissions, CASCADE |
| Label | NVARCHAR(200) | NOT NULL |
| EntryDate, ExitDate | DATETIME2 | NULL |

#### AdmissionStayLines `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PatientAdmissionId | INT | FK → PatientAdmissions |
| AdmissionMovementId | INT | FK → AdmissionMovements, NULL |
| Label | NVARCHAR(200) | NOT NULL |
| Duration | INT | NOT NULL |
| Total, Tariff | DECIMAL(18,2) | |

#### AdmissionPharmacyLines `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PatientAdmissionId | INT | FK → PatientAdmissions, CASCADE |
| Code, Label | NVARCHAR | |
| Quantity | INT | NOT NULL |
| Total | DECIMAL(18,2) | |

#### AdmissionCompanions, AdmissionDiagnostics, AdmissionDocuments
| Table | FK principale | Cardinalité MCD |
|-------|---------------|-----------------|
| AdmissionCompanions | PatientAdmissionId CASCADE | ADMISSION (1,1) — (0,N) |
| AdmissionDiagnostics | PatientAdmissionId CASCADE | ADMISSION (1,1) — (0,N) |
| AdmissionDocuments | PatientAdmissionId CASCADE | ADMISSION (1,1) — (0,N) |

---

### 3.4 Facturation (sans régie)

#### PrestationCatalogs `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| EtablissementId | INT | FK → Etablissements |
| ServiceHospitalId | INT | FK → ServiceHospitals |
| Code | NVARCHAR(32) | NOT NULL |
| Label | NVARCHAR(200) | NOT NULL |
| UnitPrice | DECIMAL(18,2) | NOT NULL |
| | | UK (EtablissementId, Code) |

#### AdmissionPrestations `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PatientAdmissionId | INT | FK → PatientAdmissions, CASCADE |
| PrestationCatalogId | INT | FK → PrestationCatalogs |
| Quantity | INT | NOT NULL |
| UnitPrice | DECIMAL(18,2) | NOT NULL |

#### Factures `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| FactureNumber | NVARCHAR(40) | NOT NULL |
| PatientAdmissionId | INT | FK → PatientAdmissions |
| PatientId | INT | FK → Patients |
| EtablissementId | INT | FK → Etablissements |
| TotalGlobal, TotalPatient, TotalOrganisme | DECIMAL(18,2) | |
| Status | NVARCHAR(40) | NOT NULL |
| GeneratedByUserId | INT | FK → Users |
| | | UK (EtablissementId, FactureNumber) |

#### FactureLines `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| FactureId | INT | FK → Factures, CASCADE |
| LineOrder | INT | NOT NULL |
| Code, Label | NVARCHAR | NOT NULL |
| LineTotal | DECIMAL(18,2) | NOT NULL |
| | | UK (FactureId, LineOrder) |

#### AdmissionAdvances `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PatientAdmissionId | INT | FK → PatientAdmissions, CASCADE |
| PatientId | INT | FK → Patients |
| EtablissementId | INT | NOT NULL |
| AdvanceNumber | NVARCHAR(32) | NOT NULL |
| Amount | DECIMAL(18,2) | NOT NULL |
| FactureId | INT | FK → Factures, NULL |
| CreatedByUserId | INT | FK → Users |
| | | UK (EtablissementId, AdvanceNumber) |

---

### 3.5 Dossier médical et consultations

#### PatientMedicalHistoryEntries `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PatientId | INT | FK → Patients |
| Category, Title | NVARCHAR | NOT NULL |
| Details | NVARCHAR(2000) | NULL |
| Status | NVARCHAR(20) | NOT NULL |
| RecordedByUserId | INT | FK → Users, SET NULL |
| SourceAdmissionId | INT | FK → PatientAdmissions, SET NULL |

#### PatientClinicalRecords `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PatientId | INT | FK → Patients |
| RecordType, Title | NVARCHAR | NOT NULL |
| Content, ResultText | NVARCHAR(4000) | NULL |
| SourceConsultationId | INT | FK → Consultations, SET NULL |
| SourceAdmissionId | INT | FK → PatientAdmissions, SET NULL |
| CreatedByUserId | INT | FK → Users, SET NULL |

#### Consultations `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PatientAdmissionId | INT | FK → PatientAdmissions |
| DoctorId | INT | FK → Doctors |
| ConsultedAtUtc | DATETIME2 | NOT NULL |
| Motif | NVARCHAR(500) | NOT NULL |
| Diagnostic | NVARCHAR(2000) | NOT NULL |
| DecisionCode | NVARCHAR(40) | NOT NULL |

#### Prescriptions `(Id PK)` — relation 1,1 avec Consultation
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| ConsultationId | INT | FK → Consultations, CASCADE, **UK** |

#### PrescriptionItems `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PrescriptionId | INT | FK → Prescriptions, CASCADE |
| MedicineName, Dosage, Duration | NVARCHAR | NOT NULL |

#### RequestedExams `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| ConsultationId | INT | FK → Consultations, CASCADE |
| Category, Description | NVARCHAR | NOT NULL |
| Status | NVARCHAR(40) | NOT NULL |
| Result | NVARCHAR(2000) | NULL |

#### SpecialistOpinionRequests `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| ConsultationId | INT | FK → Consultations, CASCADE |
| RequestedServiceHospitalId | INT | FK → ServiceHospitals, NULL |
| RequestedDoctorId | INT | FK → Doctors, NULL |
| Reason | NVARCHAR(500) | NOT NULL |
| Status | NVARCHAR(40) | NOT NULL |

---

### 3.6 Transferts inter-établissements

#### PatientInterEtabTransfers `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| PatientId | INT | FK → Patients |
| OriginEtablissementId | INT | FK → Etablissements |
| DestinationEtablissementId | INT | FK → Etablissements |
| DestinationServiceHospitalId | INT | FK → ServiceHospitals, NULL |
| OriginAdmissionId | INT | FK → PatientAdmissions, NULL |
| DestinationAdmissionId | INT | FK → PatientAdmissions, NULL |
| VehicleMissionId | INT | FK → VehicleMissions, NULL |
| Reason | NVARCHAR(500) | NOT NULL |
| UrgencyLevel, Status | NVARCHAR | NOT NULL |

#### InterEtabTransferAmbulanceSheets `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| TransferId | INT | FK → PatientInterEtabTransfers, CASCADE, **UK** |
| ParamedicName, DriverName | NVARCHAR | NOT NULL |
| VehicleId | INT | FK → Vehicles, NULL |

#### InterEtabTransferNurseSheets `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| TransferId | INT | FK → PatientInterEtabTransfers, CASCADE, **UK** |
| NurseName | NVARCHAR(120) | NOT NULL |
| AccompanyingUserId | INT | FK → Users, NULL |

#### InterEtabTransferAttachments `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| TransferId | INT | FK → PatientInterEtabTransfers, CASCADE |
| Category, Title | NVARCHAR | NOT NULL |
| FileName | NVARCHAR(260) | NULL |

#### EtablissementNotifications `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| DestinationEtablissementId | INT | FK → Etablissements |
| OriginEtablissementId | INT | FK → Etablissements |
| TransferId | INT | FK → PatientInterEtabTransfers, SET NULL |
| VehicleMissionId | INT | FK → VehicleMissions, SET NULL |
| Title, Message | NVARCHAR | NOT NULL |

---

### 3.7 Parc automobile

#### Vehicles `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| EtablissementId | INT | FK → Etablissements |
| Matricule | NVARCHAR(20) | NOT NULL |
| Type, Brand, Model | NVARCHAR | NOT NULL |
| Status | NVARCHAR(40) | NOT NULL |
| Kilometrage | INT | NOT NULL |
| | | UK (EtablissementId, Matricule) |

#### VehicleMissions `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| VehicleId | INT | FK → Vehicles, CASCADE |
| PatientId | INT | FK → Patients, NULL |
| OriginEtablissementId | INT | FK → Etablissements, NULL |
| DestinationEtablissementId | INT | FK → Etablissements, NULL |
| DriverName, Destination | NVARCHAR | NOT NULL |
| Priority, Status | NVARCHAR(20) | NOT NULL |

#### VehicleMaintenances `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| VehicleId | INT | FK → Vehicles, CASCADE |
| MaintenanceType | NVARCHAR(80) | NOT NULL |
| Cost | DECIMAL(18,2) | NOT NULL |
| MaintenanceDate | DATE | NOT NULL |

#### FuelLogs `(Id PK)`
| Attribut | Type | Contrainte |
|----------|------|------------|
| Id | INT | PK |
| VehicleId | INT | FK → Vehicles, CASCADE |
| Quantity, Price | DECIMAL(18,2) | NOT NULL |
| Date | DATETIME2 | NOT NULL |
| Kilometrage | INT | NOT NULL |

---

## 4. Table des cardinalités MLD (principales)

| Table A | Table B | Card. MCD | FK | OnDelete |
|---------|---------|-----------|-----|----------|
| Etablissements | Patients | (1,1)—(0,N) | Patients.EtablissementId | Restrict |
| Patients | PatientAdmissions | (1,1)—(0,N) | PatientAdmissions.PatientId | Cascade |
| PatientAdmissions | Consultations | (1,1)—(0,N) | Consultations.PatientAdmissionId | Restrict |
| Consultations | Prescriptions | (1,1)—(0,1) | Prescriptions.ConsultationId UK | Cascade |
| Consultations | RequestedExams | (1,1)—(0,N) | RequestedExams.ConsultationId | Cascade |
| PatientAdmissions | Factures | (1,1)—(0,N) | Factures.PatientAdmissionId | Restrict |
| Factures | FactureLines | (1,1)—(0,N) | FactureLines.FactureId | Cascade |
| Roles | Users | (1,1)—(0,N) | Users.RoleId | Restrict |
| Roles | Modules | (N,N) | RoleModules | Cascade |
| Users | Doctors | (1,1)—(0,1) | Doctors.UserId UK | Restrict |
| Patients | PatientInterEtabTransfers | (1,1)—(0,N) | .PatientId | Restrict |
| PatientInterEtabTransfers | InterEtabTransferAmbulanceSheets | (1,1)—(0,1) | .TransferId UK | Cascade |
| Vehicles | VehicleMissions | (1,1)—(0,N) | VehicleMissions.VehicleId | Cascade |
| VehicleMissions | PatientInterEtabTransfers | (0,1)—(0,N) | .VehicleMissionId | NoAction |

---

## 5. Correspondance MCD → MLD (extrait)

| Entité MCD | Table MLD (EF Core) |
|------------|---------------------|
| ETABLISSEMENT | Etablissements |
| UTILISATEUR | Users |
| ROLE | Roles |
| ASSIGNATION_ROLE_MODULE | RoleModules |
| PATIENT | Patients |
| TypeDebiteur | Patients.DebtorType |
| ADMISSION | PatientAdmissions |
| CONSULTATION | Consultations |
| ORDONNANCE | Prescriptions |
| LIGNE_ORDONNANCE | PrescriptionItems |
| EXAMEN_DEMANDE | RequestedExams |
| FACTURE | Factures |
| TRANSFERT_INTER_ETABL | PatientInterEtabTransfers |
| VEHICULE | Vehicles |
| MISSION_VEHICULE | VehicleMissions |

---

*MLD aligné sur le MCD `mcd_global` et l'implémentation EF Core — eSanté Maroc PFE.*
