-- =============================================================================
-- MPD — Module Parc Auto
-- SIH eSanté Maroc
-- SGBD : Microsoft SQL Server
-- Base  : SIH_ENOVA_PFE_DB
-- =============================================================================
-- Prérequis : tables Etablissements, Patients, HospitalStays, Users,
--             PatientInterEtabTransfers (pour les FK d'intégration).
-- =============================================================================

/* ---------------------------------------------------------------------------
   1. PARC AUTO — Tables principales
   --------------------------------------------------------------------------- */

CREATE TABLE Vehicles (
    Id                         INT            NOT NULL IDENTITY(1,1),
    EtablissementId            INT            NOT NULL,
    Matricule                  NVARCHAR(20)   NOT NULL,
    Type                       NVARCHAR(40)   NOT NULL,
    Brand                      NVARCHAR(60)   NOT NULL,
    Model                      NVARCHAR(60)   NOT NULL,
    Year                       INT            NOT NULL CONSTRAINT DF_Vehicles_Year DEFAULT (2020),
    Kilometrage                INT            NOT NULL CONSTRAINT DF_Vehicles_Kilometrage DEFAULT (0),
    Status                     NVARCHAR(40)   NOT NULL,
    FuelType                   NVARCHAR(30)   NOT NULL,
    LastMaintenanceDate        DATE           NULL,
    InsuranceExpiration        DATE           NULL,
    TechnicalVisitExpiration   DATE           NULL,
    Notes                      NVARCHAR(2000) NULL,
    CreatedAt                  DATETIME2      NOT NULL,
    CONSTRAINT PK_Vehicles PRIMARY KEY (Id),
    CONSTRAINT FK_Vehicles_Etablissements_EtablissementId
        FOREIGN KEY (EtablissementId) REFERENCES Etablissements (Id)
        ON DELETE NO ACTION
);

CREATE UNIQUE INDEX IX_Vehicles_EtablissementId_Matricule
    ON Vehicles (EtablissementId, Matricule);


CREATE TABLE VehicleMissions (
    Id                         INT            NOT NULL IDENTITY(1,1),
    VehicleId                  INT            NOT NULL,
    HospitalStayId             INT            NULL,
    PatientId                  INT            NULL,
    OriginEtablissementId      INT            NULL,
    DestinationEtablissementId INT            NULL,
    TransferReason             NVARCHAR(500)  NULL,
    DriverName                 NVARCHAR(120)  NOT NULL,
    PatientName                NVARCHAR(160)  NULL,
    Destination                NVARCHAR(200)  NOT NULL,
    DepartureDate              DATETIME2      NOT NULL,
    ReturnDate                 DATETIME2      NULL,
    DepartureKm                INT            NOT NULL,
    ReturnKm                   INT            NULL,
    Priority                   NVARCHAR(20)   NOT NULL,
    Status                     NVARCHAR(20)   NOT NULL,
    Notes                      NVARCHAR(2000) NULL,
    CONSTRAINT PK_VehicleMissions PRIMARY KEY (Id),
    CONSTRAINT FK_VehicleMissions_Vehicles_VehicleId
        FOREIGN KEY (VehicleId) REFERENCES Vehicles (Id)
        ON DELETE CASCADE,
    CONSTRAINT FK_VehicleMissions_HospitalStays_HospitalStayId
        FOREIGN KEY (HospitalStayId) REFERENCES HospitalStays (Id)
        ON DELETE SET NULL,
    CONSTRAINT FK_VehicleMissions_Patients_PatientId
        FOREIGN KEY (PatientId) REFERENCES Patients (Id)
        ON DELETE NO ACTION,
    CONSTRAINT FK_VehicleMissions_Etablissements_OriginEtablissementId
        FOREIGN KEY (OriginEtablissementId) REFERENCES Etablissements (Id)
        ON DELETE NO ACTION,
    CONSTRAINT FK_VehicleMissions_Etablissements_DestinationEtablissementId
        FOREIGN KEY (DestinationEtablissementId) REFERENCES Etablissements (Id)
        ON DELETE NO ACTION
);

CREATE INDEX IX_VehicleMissions_VehicleId
    ON VehicleMissions (VehicleId);

CREATE INDEX IX_VehicleMissions_HospitalStayId
    ON VehicleMissions (HospitalStayId);

CREATE INDEX IX_VehicleMissions_PatientId
    ON VehicleMissions (PatientId);

CREATE INDEX IX_VehicleMissions_OriginEtablissementId
    ON VehicleMissions (OriginEtablissementId);

CREATE INDEX IX_VehicleMissions_DestinationEtablissementId
    ON VehicleMissions (DestinationEtablissementId);


CREATE TABLE VehicleMaintenances (
    Id                     INT             NOT NULL IDENTITY(1,1),
    VehicleId              INT             NOT NULL,
    MaintenanceType        NVARCHAR(80)    NOT NULL,
    Description            NVARCHAR(500)   NOT NULL,
    Cost                   DECIMAL(18,2)   NOT NULL,
    MaintenanceDate        DATE            NOT NULL,
    NextMaintenanceDate    DATE            NULL,
    ProviderName           NVARCHAR(120)   NULL,
    Status                 NVARCHAR(20)    NOT NULL,
    CONSTRAINT PK_VehicleMaintenances PRIMARY KEY (Id),
    CONSTRAINT FK_VehicleMaintenances_Vehicles_VehicleId
        FOREIGN KEY (VehicleId) REFERENCES Vehicles (Id)
        ON DELETE CASCADE
);

CREATE INDEX IX_VehicleMaintenances_VehicleId
    ON VehicleMaintenances (VehicleId);


CREATE TABLE FuelLogs (
    Id           INT             NOT NULL IDENTITY(1,1),
    VehicleId    INT             NOT NULL,
    Quantity     DECIMAL(18,2)   NOT NULL,
    Price        DECIMAL(18,2)   NOT NULL,
    Station      NVARCHAR(120)   NOT NULL,
    DriverName   NVARCHAR(120)   NOT NULL,
    [Date]       DATETIME2       NOT NULL,
    Kilometrage  INT             NOT NULL,
    CONSTRAINT PK_FuelLogs PRIMARY KEY (Id),
    CONSTRAINT FK_FuelLogs_Vehicles_VehicleId
        FOREIGN KEY (VehicleId) REFERENCES Vehicles (Id)
        ON DELETE CASCADE
);

CREATE INDEX IX_FuelLogs_VehicleId
    ON FuelLogs (VehicleId);


/* ---------------------------------------------------------------------------
   2. INTÉGRATION — Tables liées au Parc Auto
   --------------------------------------------------------------------------- */

CREATE TABLE PatientInterEtabTransfers (
    Id                          INT            NOT NULL IDENTITY(1,1),
    PatientId                   INT            NOT NULL,
    PatientDisplayName          NVARCHAR(160)  NULL,
    PatientCinSnapshot          NVARCHAR(20)   NULL,
    OriginEtablissementId       INT            NOT NULL,
    DestinationEtablissementId  INT            NOT NULL,
    DestinationServiceHospitalId INT           NULL,
    OriginAdmissionId           INT            NULL,
    OriginHospitalStayId        INT            NULL,
    DestinationAdmissionId      INT            NULL,
    VehicleMissionId            INT            NULL,
    Reason                      NVARCHAR(500)  NOT NULL,
    ClinicalSummary             NVARCHAR(2000) NULL,
    UrgencyLevel                NVARCHAR(20)   NOT NULL,
    Status                      NVARCHAR(40)   NOT NULL,
    InitiatedAtUtc              DATETIME2      NOT NULL,
    UpdatedAtUtc                DATETIME2      NULL,
    ValidationRequestedAtUtc    DATETIME2      NULL,
    ValidationRequestedByUserId INT            NULL,
    DecisionAtUtc               DATETIME2      NULL,
    DecisionByUserId            INT            NULL,
    DecisionNotes               NVARCHAR(1000) NULL,
    RefusalReason               NVARCHAR(1000) NULL,
    MissionCreatedByUserId      INT            NULL,
    DispatchedAtUtc             DATETIME2      NULL,
    ExpectedArrivalAtUtc        DATETIME2      NULL,
    DestinationNotifiedAtUtc    DATETIME2      NULL,
    ReceivedAtUtc               DATETIME2      NULL,
    ReceivedByUserId            INT            NULL,
    SimulationMarker            NVARCHAR(80)   NULL,
    CONSTRAINT PK_PatientInterEtabTransfers PRIMARY KEY (Id),
    CONSTRAINT FK_PatientInterEtabTransfers_Patients_PatientId
        FOREIGN KEY (PatientId) REFERENCES Patients (Id)
        ON DELETE NO ACTION,
    CONSTRAINT FK_PatientInterEtabTransfers_Etablissements_OriginEtablissementId
        FOREIGN KEY (OriginEtablissementId) REFERENCES Etablissements (Id)
        ON DELETE NO ACTION,
    CONSTRAINT FK_PatientInterEtabTransfers_Etablissements_DestinationEtablissementId
        FOREIGN KEY (DestinationEtablissementId) REFERENCES Etablissements (Id)
        ON DELETE NO ACTION,
    CONSTRAINT FK_PatientInterEtabTransfers_VehicleMissions_VehicleMissionId
        FOREIGN KEY (VehicleMissionId) REFERENCES VehicleMissions (Id)
        ON DELETE NO ACTION
);

CREATE INDEX IX_PatientInterEtabTransfers_VehicleMissionId
    ON PatientInterEtabTransfers (VehicleMissionId);

CREATE UNIQUE INDEX IX_PatientInterEtabTransfers_SimulationMarker
    ON PatientInterEtabTransfers (SimulationMarker)
    WHERE SimulationMarker IS NOT NULL;


CREATE TABLE InterEtabTransferAmbulanceSheets (
    Id                      INT            NOT NULL IDENTITY(1,1),
    TransferId              INT            NOT NULL,
    VehicleId               INT            NULL,
    ParamedicName           NVARCHAR(120)  NOT NULL,
    ParamedicMatricule      NVARCHAR(40)   NULL,
    DriverName              NVARCHAR(120)  NOT NULL,
    Priority                NVARCHAR(20)   NOT NULL,
    VitalSignsAtDeparture   NVARCHAR(500)  NULL,
    EquipmentOnBoard        NVARCHAR(500)  NULL,
    TransportInstructions   NVARCHAR(1000) NULL,
    PickupLocation          NVARCHAR(200)  NOT NULL,
    DepartureTimeUtc        DATETIME2      NULL,
    EstimatedArrivalUtc     DATETIME2      NULL,
    TransportObservations   NVARCHAR(2000) NULL,
    CompletedAtUtc          DATETIME2      NULL,
    CompletedByUserId       INT            NULL,
    CONSTRAINT PK_InterEtabTransferAmbulanceSheets PRIMARY KEY (Id),
    CONSTRAINT FK_InterEtabTransferAmbulanceSheets_TransferId
        FOREIGN KEY (TransferId) REFERENCES PatientInterEtabTransfers (Id)
        ON DELETE CASCADE,
    CONSTRAINT FK_InterEtabTransferAmbulanceSheets_Vehicles_VehicleId
        FOREIGN KEY (VehicleId) REFERENCES Vehicles (Id)
        ON DELETE NO ACTION
);

CREATE UNIQUE INDEX IX_InterEtabTransferAmbulanceSheets_TransferId
    ON InterEtabTransferAmbulanceSheets (TransferId);


CREATE TABLE EtablissementNotifications (
    Id                          INT            NOT NULL IDENTITY(1,1),
    DestinationEtablissementId  INT            NOT NULL,
    OriginEtablissementId       INT            NOT NULL,
    TransferId                  INT            NULL,
    VehicleMissionId            INT            NULL,
    Type                        NVARCHAR(40)   NOT NULL,
    TargetModule                NVARCHAR(40)   NOT NULL,
    Title                       NVARCHAR(200)  NOT NULL,
    Message                     NVARCHAR(2000) NOT NULL,
    DispatchedAtUtc             DATETIME2      NULL,
    ExpectedArrivalAtUtc        DATETIME2      NULL,
    CreatedAtUtc                DATETIME2      NOT NULL,
    ReadAtUtc                   DATETIME2      NULL,
    ReadByUserId                INT            NULL,
    CONSTRAINT PK_EtablissementNotifications PRIMARY KEY (Id),
    CONSTRAINT FK_EtablissementNotifications_DestinationEtablissementId
        FOREIGN KEY (DestinationEtablissementId) REFERENCES Etablissements (Id)
        ON DELETE NO ACTION,
    CONSTRAINT FK_EtablissementNotifications_OriginEtablissementId
        FOREIGN KEY (OriginEtablissementId) REFERENCES Etablissements (Id)
        ON DELETE NO ACTION,
    CONSTRAINT FK_EtablissementNotifications_TransferId
        FOREIGN KEY (TransferId) REFERENCES PatientInterEtabTransfers (Id)
        ON DELETE SET NULL,
    CONSTRAINT FK_EtablissementNotifications_VehicleMissionId
        FOREIGN KEY (VehicleMissionId) REFERENCES VehicleMissions (Id)
        ON DELETE SET NULL
);

CREATE INDEX IX_EtablissementNotifications_VehicleMissionId
    ON EtablissementNotifications (VehicleMissionId);

CREATE INDEX IX_EtablissementNotifications_DestinationEtablissementId_ReadAtUtc_CreatedAtUtc
    ON EtablissementNotifications (DestinationEtablissementId, ReadAtUtc, CreatedAtUtc);
