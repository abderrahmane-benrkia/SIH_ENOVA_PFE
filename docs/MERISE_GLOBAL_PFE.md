# MCD GLOBAL — eSanté Maroc

## Entités

### ETABLISSEMENT
- **#NumEtab** (identifiant)
- Code
- Nom
- Ville
- Type
- Adresse
- Telephone
- Statut
- DateCreation

### SERVICE_HOSPITALIER
- **#NumService** (identifiant)
- Code
- Nom
- Type
- Statut

### PATIENT *(entité centrale)*
- **#NumPatient** (identifiant)
- IPP
- Nom
- Prenom
- CIN
- DateNaissance
- Sexe
- Telephone
- Adresse
- Ville
- Email
- GroupeSanguin
- Allergies
- MaladiesChroniques
- TypeDebiteur
- Statut
- DateCreation

### ORGANISME_PAYEUR
- **#NumOrganisme** (identifiant)
- Code
- Libelle
- TauxPriseEnCharge
- Statut

### ADMISSION *(entité centrale)*
- **#NumAdmission** (identifiant)
- NumeroAdmission
- MotifAdmission
- TypeAdmission
- DateAdmission
- DateCloture
- StatutAdmission
- MontantTotal
- PartOrganisme
- PartPatient

### DOSSIER_MEDICAL
- **#NumDossier** (identifiant)
- DateCreation
- Statut
- ResumeClinique
- DateDerniereMiseAJour

### CONSULTATION *(entité centrale)*
- **#NumConsultation** (identifiant)
- DateConsultation
- Motif
- Symptomes
- Diagnostic
- GraviteDiagnostic
- Observation
- Decision
- StatutConsultation
- DateDebut
- DateFin

### ANTECEDENT_MEDICAL
- **#NumAntecedent** (identifiant)
- Categorie
- Libelle
- Description
- DateDebut
- DateFin
- Statut
- DateEnregistrement

### ORDONNANCE
- **#NumOrdonnance** (identifiant)
- DatePrescription
- Statut
- Observations
- DateImpression

### EXAMEN_DEMANDE
- **#NumExamen** (identifiant)
- TypeExamen
- Libelle
- Priorite
- Statut
- DateDemande
- DateResultat
- Resultat

### AVIS_SPECIALISTE
- **#NumAvis** (identifiant)
- Motif
- Reponse
- Statut
- DateDemande
- DateReponse

### SEJOUR
- **#NumSejour** (identifiant)
- DateEntree
- DateSortiePrevue
- DateSortieReelle
- TypeHospitalisation
- Motif
- Statut

### CHAMBRE
- **#NumChambre** (identifiant)
- Code
- Type
- Capacite
- Statut

### LIT
- **#NumLit** (identifiant)
- Code
- Statut

### MOUVEMENT_SEJOUR
- **#NumMouvement** (identifiant)
- TypeMouvement
- DateMouvement
- Motif
- Observation

### FACTURE
- **#NumFacture** (identifiant)
- NumeroFacture
- DateCreation
- MontantTotal
- PartPatient
- PartOrganisme
- Statut
- EstImprimee

### LIGNE_FACTURE
- **#NumLigne** (identifiant)
- Libelle
- CodePrestation
- Quantite
- PrixUnitaire
- Montant
- PartPatient
- PartOrganisme

### ENCAISSEMENT
- **#NumEncaissement** (identifiant)
- Montant
- ModePaiement
- TypeEncaissement
- DateEncaissement
- NumeroQuittance
- Reference
- Statut

### VERSEMENT
- **#NumVersement** (identifiant)
- MontantEspeces
- MontantCheque
- MontantCarte
- MontantVirement
- DateVersement
- NumeroRecu
- Statut
- DateCreation

### AMBULANCE
- **#NumAmbulance** (identifiant)
- Immatriculation
- Marque
- Modele
- Annee
- Kilometrage
- TypeCarburant
- Statut
- DateExpirationAssurance
- DateExpirationVisiteTechnique

### CHAUFFEUR
- **#NumChauffeur** (identifiant)
- Nom
- Prenom
- Matricule
- CIN
- Telephone
- Statut

### MISSION_AMBULANCE
- **#NumMission** (identifiant)
- Destination
- LieuPriseEnCharge
- DateDepart
- DateRetour
- Priorite
- Statut
- KmDepart
- KmRetour
- ObservationsTransport

### TRANSFERT_INTER_HOSPITALIER *(entité centrale)*
- **#NumTransfert** (identifiant)
- Motif
- Urgence
- Statut
- SyntheseClinique
- DateInitiation
- DateDemandeValidation
- DateDecision
- DateDepart
- DateReception
- MotifRefus
- NotesDecision

---

## Associations

| N° | Association | Entités participantes | Verbe métier |
|----|-------------|---------------------|--------------|
| A01 | APPARTENIR | ETABLISSEMENT, SERVICE_HOSPITALIER | Un établissement regroupe des services |
| A02 | DETENIR | ETABLISSEMENT, PATIENT | Établissement propriétaire du dossier |
| A03 | HEBERGER | ETABLISSEMENT, ADMISSION | Admission ouverte dans un établissement |
| A04 | ORIENTER | SERVICE_HOSPITALIER, ADMISSION | Admission orientée vers un service |
| A05 | COUVRIR | ORGANISME_PAYEUR, ADMISSION | Couverture sociale de l'admission |
| A06 | SUBIR | PATIENT, ADMISSION | Parcours administratif du patient |
| A07 | POSSEDER | PATIENT, DOSSIER_MEDICAL | Dossier médical unique par patient |
| A08 | GENERER | ADMISSION, CONSULTATION | Consultation liée à une admission |
| A09 | ARCHIVER | DOSSIER_MEDICAL, CONSULTATION | Historisation clinique |
| A10 | HISTORISER | PATIENT, ANTECEDENT_MEDICAL | Antécédents permanents |
| A11 | PRESCRIRE | CONSULTATION, ORDONNANCE | Prescription médicamenteuse |
| A12 | DEMANDER_EXAMEN | CONSULTATION, EXAMEN_DEMANDE | Demande de bilan |
| A13 | SOLliciter_AVIS | CONSULTATION, AVIS_SPECIALISTE | Demande d'avis spécialisé |
| A14 | CONSULTER_POUR | SERVICE_HOSPITALIER, AVIS_SPECIALISTE | Service sollicité |
| A15 | DECLENCHER | ADMISSION, SEJOUR | Hospitalisation consécutive |
| A16 | SEJOURNER | PATIENT, SEJOUR | Séjour du patient |
| A17 | ACCUEILLIR | SERVICE_HOSPITALIER, SEJOUR | Service d'hospitalisation |
| A18 | LOCALISER | ETABLISSEMENT, CHAMBRE | Chambres par établissement |
| A19 | RATTACHER | SERVICE_HOSPITALIER, CHAMBRE | Chambres par service |
| A20 | CONTENIR | CHAMBRE, LIT | Lits d'une chambre |
| A21 | OCCUPER | SEJOUR, LIT | Lit occupé par un séjour |
| A22 | EVOLUER | SEJOUR, MOUVEMENT_SEJOUR | Transferts intra-hospitaliers |
| A23 | FACTURER | ADMISSION, FACTURE | Facturation de l'admission |
| A24 | CONCERNER | PATIENT, FACTURE | Facture nominative |
| A25 | PARTICIPER | ORGANISME_PAYEUR, FACTURE | Part organisme sur facture |
| A26 | DETAILLER | FACTURE, LIGNE_FACTURE | Lignes de facturation |
| A27 | REGLER | FACTURE, ENCAISSEMENT | Encaissement d'une facture |
| A28 | PAYER | ADMISSION, ENCAISSEMENT | Paiement rattaché à l'admission |
| A29 | CENTRALISER | ETABLISSEMENT, VERSEMENT | Versement régie par établissement |
| A30 | EQUIPER | ETABLISSEMENT, AMBULANCE | Flotte par établissement |
| A31 | EMPLOYER | ETABLISSEMENT, CHAUFFEUR | Chauffeurs par établissement |
| A32 | AFFECTER | AMBULANCE, MISSION_AMBULANCE | Ambulance affectée |
| A33 | PILOTER | CHAUFFEUR, MISSION_AMBULANCE | Chauffeur de mission |
| A34 | TRANSFERER | PATIENT, TRANSFERT_INTER_HOSPITALIER | Patient transféré |
| A35 | EMETTRE | ETABLISSEMENT (origine), TRANSFERT | HP émetteur |
| A36 | RECEVOIR | ETABLISSEMENT (destination), TRANSFERT | HP receveur |
| A37 | ORIGINER | ADMISSION, TRANSFERT | Admission d'origine |
| A38 | CIBLER | SERVICE_HOSPITALIER, TRANSFERT | Service demandé à destination |
| A39 | INITIER | CONSULTATION, TRANSFERT | Prescription médicale du transfert |
| A40 | REQUERIR | TRANSFERT, MISSION_AMBULANCE | Mission ambulance du transfert |

---

## Cardinalités

| Asso. | Entité A | Card. A | Entité B | Card. B |
|-------|----------|---------|----------|---------|
| A01 | ETABLISSEMENT | (1,1) | SERVICE_HOSPITALIER | (0,n) |
| A02 | ETABLISSEMENT | (1,1) | PATIENT | (0,n) |
| A03 | ETABLISSEMENT | (1,1) | ADMISSION | (0,n) |
| A04 | SERVICE_HOSPITALIER | (1,1) | ADMISSION | (0,n) |
| A05 | ORGANISME_PAYEUR | (0,1) | ADMISSION | (0,n) |
| A06 | PATIENT | (1,1) | ADMISSION | (0,n) |
| A07 | PATIENT | (1,1) | DOSSIER_MEDICAL | (1,1) |
| A08 | ADMISSION | (1,1) | CONSULTATION | (0,n) |
| A09 | DOSSIER_MEDICAL | (1,1) | CONSULTATION | (0,n) |
| A10 | PATIENT | (1,1) | ANTECEDENT_MEDICAL | (0,n) |
| A11 | CONSULTATION | (1,1) | ORDONNANCE | (0,1) |
| A12 | CONSULTATION | (1,1) | EXAMEN_DEMANDE | (0,n) |
| A13 | CONSULTATION | (1,1) | AVIS_SPECIALISTE | (0,n) |
| A14 | SERVICE_HOSPITALIER | (0,1) | AVIS_SPECIALISTE | (0,n) |
| A15 | ADMISSION | (1,1) | SEJOUR | (0,1) |
| A16 | PATIENT | (1,1) | SEJOUR | (0,n) |
| A17 | SERVICE_HOSPITALIER | (1,1) | SEJOUR | (0,n) |
| A18 | ETABLISSEMENT | (1,1) | CHAMBRE | (0,n) |
| A19 | SERVICE_HOSPITALIER | (1,1) | CHAMBRE | (0,n) |
| A20 | CHAMBRE | (1,1) | LIT | (1,n) |
| A21 | SEJOUR | (1,1) | LIT | (0,1) |
| A22 | SEJOUR | (1,1) | MOUVEMENT_SEJOUR | (0,n) |
| A23 | ADMISSION | (1,1) | FACTURE | (0,n) |
| A24 | PATIENT | (1,1) | FACTURE | (0,n) |
| A25 | ORGANISME_PAYEUR | (0,1) | FACTURE | (0,n) |
| A26 | FACTURE | (1,1) | LIGNE_FACTURE | (1,n) |
| A27 | FACTURE | (1,1) | ENCAISSEMENT | (0,n) |
| A28 | ADMISSION | (1,1) | ENCAISSEMENT | (0,n) |
| A29 | ETABLISSEMENT | (1,1) | VERSEMENT | (0,n) |
| A30 | ETABLISSEMENT | (1,1) | AMBULANCE | (0,n) |
| A31 | ETABLISSEMENT | (1,1) | CHAUFFEUR | (0,n) |
| A32 | AMBULANCE | (1,1) | MISSION_AMBULANCE | (0,n) |
| A33 | CHAUFFEUR | (1,1) | MISSION_AMBULANCE | (0,n) |
| A34 | PATIENT | (1,1) | TRANSFERT_INTER_HOSPITALIER | (0,n) |
| A35 | ETABLISSEMENT | (1,1) | TRANSFERT_INTER_HOSPITALIER | (0,n) | *rôle origine* |
| A36 | ETABLISSEMENT | (1,1) | TRANSFERT_INTER_HOSPITALIER | (0,n) | *rôle destination* |
| A37 | ADMISSION | (0,1) | TRANSFERT_INTER_HOSPITALIER | (0,n) |
| A38 | SERVICE_HOSPITALIER | (0,1) | TRANSFERT_INTER_HOSPITALIER | (0,n) |
| A39 | CONSULTATION | (0,1) | TRANSFERT_INTER_HOSPITALIER | (0,n) |
| A40 | TRANSFERT_INTER_HOSPITALIER | (0,1) | MISSION_AMBULANCE | (0,1) |

### Règles Merise appliquées
- Identifiant propre (#) par entité, sans redondance fonctionnelle dans le MCD.
- Association **POSSEDER** (1,1)-(1,1) : un patient possède un et un seul dossier médical.
- Association **PRESCRIRE** (1,1)-(0,1) : une consultation génère au plus une ordonnance.
- Association **REQUERIR** (0,1)-(0,1) : un transfert peut déclencher une mission ambulance unique.
- Modèle **multi-établissements** : ETABLISSEMENT intervient sur patient, admission, séjour, flotte, versements et transferts (origine/destination).
- **Entités centrales du parcours** : PATIENT → ADMISSION → CONSULTATION → TRANSFERT_INTER_HOSPITALIER.

---

# MLD GLOBAL

```
TABLE ETABLISSEMENT (
    NumEtab             INT         PK,
    Code                NVARCHAR(50)    NOT NULL UNIQUE,
    Nom                 NVARCHAR(200)   NOT NULL,
    Ville               NVARCHAR(120),
    Type                NVARCHAR(80),
    Adresse             NVARCHAR(300),
    Telephone           NVARCHAR(40),
    Statut              NVARCHAR(40)    NOT NULL,
    DateCreation        DATETIME        NOT NULL
)

TABLE SERVICE_HOSPITALIER (
    NumService          INT         PK,
    Code                NVARCHAR(50)    NOT NULL,
    Nom                 NVARCHAR(200)   NOT NULL,
    Type                NVARCHAR(80),
    Statut              NVARCHAR(40)    NOT NULL,
    NumEtab             INT         FK → ETABLISSEMENT(NumEtab) NOT NULL
)

TABLE ORGANISME_PAYEUR (
    NumOrganisme        INT         PK,
    Code                NVARCHAR(50)    NOT NULL UNIQUE,
    Libelle             NVARCHAR(200)   NOT NULL,
    TauxPriseEnCharge   DECIMAL(18,2),
    Statut              NVARCHAR(40)    NOT NULL
)

TABLE PATIENT (
    NumPatient          INT         PK,
    IPP                 NVARCHAR(40),
    Nom                 NVARCHAR(80)    NOT NULL,
    Prenom              NVARCHAR(80)    NOT NULL,
    CIN                 NVARCHAR(20)    NOT NULL,
    DateNaissance       DATE            NOT NULL,
    Sexe                NVARCHAR(20)    NOT NULL,
    Telephone           NVARCHAR(30),
    Adresse             NVARCHAR(300),
    Ville               NVARCHAR(120),
    Email               NVARCHAR(200),
    GroupeSanguin       NVARCHAR(10),
    Allergies           NVARCHAR(500),
    MaladiesChroniques  NVARCHAR(500),
    TypeDebiteur        NVARCHAR(40),
    Statut              NVARCHAR(40)    NOT NULL,
    DateCreation        DATETIME        NOT NULL,
    NumEtab             INT         FK → ETABLISSEMENT(NumEtab) NOT NULL
)

TABLE ADMISSION (
    NumAdmission        INT         PK,
    NumeroAdmission     NVARCHAR(32)    NOT NULL,
    MotifAdmission      NVARCHAR(200)   NOT NULL,
    TypeAdmission       NVARCHAR(120)   NOT NULL,
    DateAdmission       DATE            NOT NULL,
    DateCloture         DATE,
    StatutAdmission     NVARCHAR(40)    NOT NULL,
    MontantTotal        DECIMAL(18,2)   NOT NULL DEFAULT 0,
    PartOrganisme       DECIMAL(18,2)   NOT NULL DEFAULT 0,
    PartPatient         DECIMAL(18,2)   NOT NULL DEFAULT 0,
    NumPatient          INT         FK → PATIENT(NumPatient) NOT NULL,
    NumEtab             INT         FK → ETABLISSEMENT(NumEtab) NOT NULL,
    NumService          INT         FK → SERVICE_HOSPITALIER(NumService) NOT NULL,
    NumOrganisme        INT         FK → ORGANISME_PAYEUR(NumOrganisme) NULL
)

TABLE DOSSIER_MEDICAL (
    NumDossier          INT         PK,
    DateCreation        DATETIME        NOT NULL,
    Statut              NVARCHAR(40)    NOT NULL,
    ResumeClinique      NVARCHAR(2000),
    DateDerniereMiseAJour DATETIME,
    NumPatient          INT         FK → PATIENT(NumPatient) NOT NULL UNIQUE
)

TABLE CONSULTATION (
    NumConsultation     INT         PK,
    DateConsultation    DATETIME        NOT NULL,
    Motif               NVARCHAR(500)   NOT NULL,
    Symptomes           NVARCHAR(1000),
    Diagnostic          NVARCHAR(2000)  NOT NULL,
    GraviteDiagnostic   NVARCHAR(40),
    Observation         NVARCHAR(4000),
    Decision            NVARCHAR(40)    NOT NULL,
    StatutConsultation  NVARCHAR(40)    NOT NULL,
    DateDebut           DATETIME,
    DateFin             DATETIME,
    NumDossier          INT         FK → DOSSIER_MEDICAL(NumDossier) NOT NULL,
    NumAdmission        INT         FK → ADMISSION(NumAdmission) NOT NULL
)

TABLE ANTECEDENT_MEDICAL (
    NumAntecedent       INT         PK,
    Categorie           NVARCHAR(60)    NOT NULL,
    Libelle             NVARCHAR(500)   NOT NULL,
    Description         NVARCHAR(2000),
    DateDebut           DATE,
    DateFin             DATE,
    Statut              NVARCHAR(40)    NOT NULL,
    DateEnregistrement  DATETIME        NOT NULL,
    NumPatient          INT         FK → PATIENT(NumPatient) NOT NULL
)

TABLE ORDONNANCE (
    NumOrdonnance       INT         PK,
    DatePrescription    DATETIME        NOT NULL,
    Statut              NVARCHAR(40)    NOT NULL,
    Observations        NVARCHAR(1000),
    DateImpression      DATETIME,
    NumConsultation     INT         FK → CONSULTATION(NumConsultation) NOT NULL UNIQUE
)

TABLE EXAMEN_DEMANDE (
    NumExamen           INT         PK,
    TypeExamen          NVARCHAR(120)   NOT NULL,
    Libelle             NVARCHAR(300),
    Priorite            NVARCHAR(40)    NOT NULL,
    Statut              NVARCHAR(40)    NOT NULL,
    DateDemande         DATETIME        NOT NULL,
    DateResultat        DATETIME,
    Resultat            NVARCHAR(2000),
    NumConsultation     INT         FK → CONSULTATION(NumConsultation) NOT NULL
)

TABLE AVIS_SPECIALISTE (
    NumAvis             INT         PK,
    Motif               NVARCHAR(500)   NOT NULL,
    Reponse             NVARCHAR(2000),
    Statut              NVARCHAR(40)    NOT NULL,
    DateDemande         DATETIME        NOT NULL,
    DateReponse         DATETIME,
    NumConsultation     INT         FK → CONSULTATION(NumConsultation) NOT NULL,
    NumService          INT         FK → SERVICE_HOSPITALIER(NumService) NULL
)

TABLE CHAMBRE (
    NumChambre          INT         PK,
    Code                NVARCHAR(40)    NOT NULL,
    Type                NVARCHAR(60)    NOT NULL,
    Capacite            INT             NOT NULL,
    Statut              NVARCHAR(40)    NOT NULL,
    NumEtab             INT         FK → ETABLISSEMENT(NumEtab) NOT NULL,
    NumService          INT         FK → SERVICE_HOSPITALIER(NumService) NOT NULL
)

TABLE LIT (
    NumLit              INT         PK,
    Code                NVARCHAR(40)    NOT NULL,
    Statut              NVARCHAR(40)    NOT NULL,
    NumChambre          INT         FK → CHAMBRE(NumChambre) NOT NULL
)

TABLE SEJOUR (
    NumSejour           INT         PK,
    DateEntree          DATETIME        NOT NULL,
    DateSortiePrevue    DATETIME,
    DateSortieReelle    DATETIME,
    TypeHospitalisation NVARCHAR(60)    NOT NULL,
    Motif               NVARCHAR(500)   NOT NULL,
    Statut              NVARCHAR(40)    NOT NULL,
    NumAdmission        INT         FK → ADMISSION(NumAdmission) NOT NULL,
    NumPatient          INT         FK → PATIENT(NumPatient) NOT NULL,
    NumEtab             INT         FK → ETABLISSEMENT(NumEtab) NOT NULL,
    NumService          INT         FK → SERVICE_HOSPITALIER(NumService) NOT NULL,
    NumLit              INT         FK → LIT(NumLit) NULL
)

TABLE MOUVEMENT_SEJOUR (
    NumMouvement        INT         PK,
    TypeMouvement       NVARCHAR(60)    NOT NULL,
    DateMouvement       DATETIME        NOT NULL,
    Motif               NVARCHAR(500),
    Observation         NVARCHAR(1000),
    NumSejour           INT         FK → SEJOUR(NumSejour) NOT NULL,
    NumLitOrigine       INT         FK → LIT(NumLit) NULL,
    NumLitDestination   INT         FK → LIT(NumLit) NULL
)

TABLE FACTURE (
    NumFacture          INT         PK,
    NumeroFacture       NVARCHAR(40)    NOT NULL,
    DateCreation        DATETIME        NOT NULL,
    MontantTotal        DECIMAL(18,2)   NOT NULL,
    PartPatient         DECIMAL(18,2)   NOT NULL,
    PartOrganisme       DECIMAL(18,2)   NOT NULL,
    Statut              NVARCHAR(40)    NOT NULL,
    EstImprimee         BIT             NOT NULL DEFAULT 0,
    NumAdmission        INT         FK → ADMISSION(NumAdmission) NOT NULL,
    NumPatient          INT         FK → PATIENT(NumPatient) NOT NULL,
    NumEtab             INT         FK → ETABLISSEMENT(NumEtab) NOT NULL,
    NumOrganisme        INT         FK → ORGANISME_PAYEUR(NumOrganisme) NULL
)

TABLE LIGNE_FACTURE (
    NumLigne            INT         PK,
    Libelle             NVARCHAR(300)   NOT NULL,
    CodePrestation      NVARCHAR(50),
    Quantite            INT             NOT NULL,
    PrixUnitaire        DECIMAL(18,2)   NOT NULL,
    Montant             DECIMAL(18,2)   NOT NULL,
    PartPatient         DECIMAL(18,2)   NOT NULL DEFAULT 0,
    PartOrganisme       DECIMAL(18,2)   NOT NULL DEFAULT 0,
    NumFacture          INT         FK → FACTURE(NumFacture) NOT NULL
)

TABLE ENCAISSEMENT (
    NumEncaissement     INT         PK,
    Montant             DECIMAL(18,2)   NOT NULL,
    ModePaiement        NVARCHAR(40)    NOT NULL,
    TypeEncaissement    NVARCHAR(40)    NOT NULL,
    DateEncaissement    DATETIME        NOT NULL,
    NumeroQuittance     NVARCHAR(80),
    Reference           NVARCHAR(120),
    Statut              NVARCHAR(40)    NOT NULL,
    NumFacture          INT         FK → FACTURE(NumFacture) NULL,
    NumAdmission        INT         FK → ADMISSION(NumAdmission) NOT NULL,
    NumPatient          INT         FK → PATIENT(NumPatient) NOT NULL,
    NumEtab             INT         FK → ETABLISSEMENT(NumEtab) NOT NULL
)

TABLE VERSEMENT (
    NumVersement        INT         PK,
    MontantEspeces      DECIMAL(18,2)   NOT NULL DEFAULT 0,
    MontantCheque       DECIMAL(18,2)   NOT NULL DEFAULT 0,
    MontantCarte        DECIMAL(18,2)   NOT NULL DEFAULT 0,
    MontantVirement     DECIMAL(18,2)   NOT NULL DEFAULT 0,
    DateVersement       DATETIME        NOT NULL,
    NumeroRecu          NVARCHAR(80),
    Statut              NVARCHAR(40)    NOT NULL,
    DateCreation        DATETIME        NOT NULL,
    NumEtab             INT         FK → ETABLISSEMENT(NumEtab) NOT NULL
)

TABLE AMBULANCE (
    NumAmbulance        INT         PK,
    Immatriculation     NVARCHAR(20)    NOT NULL,
    Marque              NVARCHAR(60)    NOT NULL,
    Modele              NVARCHAR(60)    NOT NULL,
    Annee               INT,
    Kilometrage         INT             NOT NULL DEFAULT 0,
    TypeCarburant       NVARCHAR(30),
    Statut              NVARCHAR(40)    NOT NULL,
    DateExpirationAssurance DATE,
    DateExpirationVisiteTechnique DATE,
    NumEtab             INT         FK → ETABLISSEMENT(NumEtab) NOT NULL
)

TABLE CHAUFFEUR (
    NumChauffeur        INT         PK,
    Nom                 NVARCHAR(80)    NOT NULL,
    Prenom              NVARCHAR(80)    NOT NULL,
    Matricule           NVARCHAR(40)    NOT NULL,
    CIN                 NVARCHAR(20),
    Telephone           NVARCHAR(30),
    Statut              NVARCHAR(40)    NOT NULL,
    NumEtab             INT         FK → ETABLISSEMENT(NumEtab) NOT NULL
)

TABLE MISSION_AMBULANCE (
    NumMission          INT         PK,
    Destination         NVARCHAR(300)   NOT NULL,
    LieuPriseEnCharge   NVARCHAR(300),
    DateDepart          DATETIME        NOT NULL,
    DateRetour          DATETIME,
    Priorite            NVARCHAR(40)    NOT NULL,
    Statut              NVARCHAR(40)    NOT NULL,
    KmDepart            INT             NOT NULL DEFAULT 0,
    KmRetour            INT,
    ObservationsTransport NVARCHAR(1000),
    NumAmbulance        INT         FK → AMBULANCE(NumAmbulance) NOT NULL,
    NumChauffeur        INT         FK → CHAUFFEUR(NumChauffeur) NOT NULL
)

TABLE TRANSFERT_INTER_HOSPITALIER (
    NumTransfert        INT         PK,
    Motif               NVARCHAR(500)   NOT NULL,
    Urgence             NVARCHAR(20)    NOT NULL,
    Statut              NVARCHAR(40)    NOT NULL,
    SyntheseClinique    NVARCHAR(2000),
    DateInitiation      DATETIME        NOT NULL,
    DateDemandeValidation DATETIME,
    DateDecision        DATETIME,
    DateDepart          DATETIME,
    DateReception       DATETIME,
    MotifRefus          NVARCHAR(1000),
    NotesDecision       NVARCHAR(1000),
    NumPatient          INT         FK → PATIENT(NumPatient) NOT NULL,
    NumEtabOrigine      INT         FK → ETABLISSEMENT(NumEtab) NOT NULL,
    NumEtabDestination  INT         FK → ETABLISSEMENT(NumEtab) NOT NULL,
    NumServiceDestination INT       FK → SERVICE_HOSPITALIER(NumService) NULL,
    NumAdmissionOrigine INT         FK → ADMISSION(NumAdmission) NULL,
    NumConsultation     INT         FK → CONSULTATION(NumConsultation) NULL,
    NumMission          INT         FK → MISSION_AMBULANCE(NumMission) NULL UNIQUE
)
```

### Schéma relationnel — synthèse des dépendances

```
ETABLISSEMENT
 ├── SERVICE_HOSPITALIER
 ├── PATIENT
 ├── ADMISSION
 ├── CHAMBRE
 ├── SEJOUR
 ├── FACTURE
 ├── ENCAISSEMENT
 ├── VERSEMENT
 ├── AMBULANCE
 ├── CHAUFFEUR
 └── TRANSFERT (origine / destination)

PATIENT
 ├── DOSSIER_MEDICAL (1,1)
 ├── ADMISSION
 ├── ANTECEDENT_MEDICAL
 ├── SEJOUR
 ├── FACTURE
 └── TRANSFERT

ADMISSION
 ├── CONSULTATION
 ├── SEJOUR (0,1)
 ├── FACTURE
 ├── ENCAISSEMENT
 └── TRANSFERT (origine)

CONSULTATION
 ├── ORDONNANCE (0,1)
 ├── EXAMEN_DEMANDE
 ├── AVIS_SPECIALISTE
 └── TRANSFERT (initiation)

FACTURE → LIGNE_FACTURE → ENCAISSEMENT

TRANSFERT → MISSION_AMBULANCE ← AMBULANCE + CHAUFFEUR
```

---

# MPD GLOBAL SQL SERVER

```sql
/* ============================================================
   eSanté Maroc — MPD Global SQL Server
   Base : SIH_ENOVA_PFE_DB
   ============================================================ */

CREATE TABLE Etablissements (
    NumEtab                 INT                 NOT NULL IDENTITY(1,1),
    Code                    NVARCHAR(50)        NOT NULL,
    Nom                     NVARCHAR(200)       NOT NULL,
    Ville                   NVARCHAR(120)       NULL,
    Type                    NVARCHAR(80)        NULL,
    Adresse                 NVARCHAR(300)       NULL,
    Telephone               NVARCHAR(40)        NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    DateCreation            DATETIME            NOT NULL CONSTRAINT DF_Etab_DateCreation DEFAULT GETUTCDATE(),
    CONSTRAINT PK_Etablissements PRIMARY KEY (NumEtab),
    CONSTRAINT UK_Etablissements_Code UNIQUE (Code)
);

CREATE TABLE ServiceHospitaliers (
    NumService              INT                 NOT NULL IDENTITY(1,1),
    Code                    NVARCHAR(50)        NOT NULL,
    Nom                     NVARCHAR(200)       NOT NULL,
    Type                    NVARCHAR(80)        NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    NumEtab                 INT                 NOT NULL,
    CONSTRAINT PK_ServiceHospitaliers PRIMARY KEY (NumService),
    CONSTRAINT FK_ServiceHospitaliers_Etablissements
        FOREIGN KEY (NumEtab) REFERENCES Etablissements(NumEtab)
);

CREATE TABLE OrganismesPayeurs (
    NumOrganisme            INT                 NOT NULL IDENTITY(1,1),
    Code                    NVARCHAR(50)        NOT NULL,
    Libelle                 NVARCHAR(200)       NOT NULL,
    TauxPriseEnCharge       DECIMAL(18,2)       NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    CONSTRAINT PK_OrganismesPayeurs PRIMARY KEY (NumOrganisme),
    CONSTRAINT UK_OrganismesPayeurs_Code UNIQUE (Code)
);

CREATE TABLE Patients (
    NumPatient              INT                 NOT NULL IDENTITY(1,1),
    IPP                     NVARCHAR(40)        NULL,
    Nom                     NVARCHAR(80)        NOT NULL,
    Prenom                  NVARCHAR(80)        NOT NULL,
    CIN                     NVARCHAR(20)        NOT NULL,
    DateNaissance           DATE                NOT NULL,
    Sexe                    NVARCHAR(20)        NOT NULL,
    Telephone               NVARCHAR(30)        NULL,
    Adresse                 NVARCHAR(300)       NULL,
    Ville                   NVARCHAR(120)       NULL,
    Email                   NVARCHAR(200)       NULL,
    GroupeSanguin           NVARCHAR(10)        NULL,
    Allergies               NVARCHAR(500)       NULL,
    MaladiesChroniques      NVARCHAR(500)       NULL,
    TypeDebiteur            NVARCHAR(40)        NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    DateCreation            DATETIME            NOT NULL CONSTRAINT DF_Patients_DateCreation DEFAULT GETUTCDATE(),
    NumEtab                 INT                 NOT NULL,
    CONSTRAINT PK_Patients PRIMARY KEY (NumPatient),
    CONSTRAINT FK_Patients_Etablissements
        FOREIGN KEY (NumEtab) REFERENCES Etablissements(NumEtab)
);

CREATE TABLE Admissions (
    NumAdmission            INT                 NOT NULL IDENTITY(1,1),
    NumeroAdmission         NVARCHAR(32)        NOT NULL,
    MotifAdmission          NVARCHAR(200)       NOT NULL,
    TypeAdmission           NVARCHAR(120)       NOT NULL,
    DateAdmission           DATE                NOT NULL,
    DateCloture             DATE                NULL,
    StatutAdmission         NVARCHAR(40)        NOT NULL,
    MontantTotal            DECIMAL(18,2)       NOT NULL CONSTRAINT DF_Admissions_MontantTotal DEFAULT 0,
    PartOrganisme           DECIMAL(18,2)       NOT NULL CONSTRAINT DF_Admissions_PartOrganisme DEFAULT 0,
    PartPatient             DECIMAL(18,2)       NOT NULL CONSTRAINT DF_Admissions_PartPatient DEFAULT 0,
    NumPatient              INT                 NOT NULL,
    NumEtab                 INT                 NOT NULL,
    NumService              INT                 NOT NULL,
    NumOrganisme            INT                 NULL,
    CONSTRAINT PK_Admissions PRIMARY KEY (NumAdmission),
    CONSTRAINT UK_Admissions_Numero UNIQUE (NumeroAdmission, NumEtab),
    CONSTRAINT FK_Admissions_Patients
        FOREIGN KEY (NumPatient) REFERENCES Patients(NumPatient),
    CONSTRAINT FK_Admissions_Etablissements
        FOREIGN KEY (NumEtab) REFERENCES Etablissements(NumEtab),
    CONSTRAINT FK_Admissions_Services
        FOREIGN KEY (NumService) REFERENCES ServiceHospitaliers(NumService),
    CONSTRAINT FK_Admissions_Organismes
        FOREIGN KEY (NumOrganisme) REFERENCES OrganismesPayeurs(NumOrganisme)
);

CREATE TABLE DossiersMedicaux (
    NumDossier              INT                 NOT NULL IDENTITY(1,1),
    DateCreation            DATETIME            NOT NULL CONSTRAINT DF_Dossiers_DateCreation DEFAULT GETUTCDATE(),
    Statut                  NVARCHAR(40)        NOT NULL,
    ResumeClinique          NVARCHAR(2000)      NULL,
    DateDerniereMiseAJour   DATETIME            NULL,
    NumPatient              INT                 NOT NULL,
    CONSTRAINT PK_DossiersMedicaux PRIMARY KEY (NumDossier),
    CONSTRAINT UK_DossiersMedicaux_Patient UNIQUE (NumPatient),
    CONSTRAINT FK_DossiersMedicaux_Patients
        FOREIGN KEY (NumPatient) REFERENCES Patients(NumPatient)
);

CREATE TABLE Consultations (
    NumConsultation         INT                 NOT NULL IDENTITY(1,1),
    DateConsultation        DATETIME            NOT NULL,
    Motif                   NVARCHAR(500)       NOT NULL,
    Symptomes               NVARCHAR(1000)      NULL,
    Diagnostic              NVARCHAR(2000)      NOT NULL,
    GraviteDiagnostic       NVARCHAR(40)        NULL,
    Observation             NVARCHAR(4000)      NULL,
    Decision                NVARCHAR(40)        NOT NULL,
    StatutConsultation      NVARCHAR(40)        NOT NULL,
    DateDebut               DATETIME            NULL,
    DateFin                 DATETIME            NULL,
    NumDossier              INT                 NOT NULL,
    NumAdmission            INT                 NOT NULL,
    CONSTRAINT PK_Consultations PRIMARY KEY (NumConsultation),
    CONSTRAINT FK_Consultations_Dossiers
        FOREIGN KEY (NumDossier) REFERENCES DossiersMedicaux(NumDossier),
    CONSTRAINT FK_Consultations_Admissions
        FOREIGN KEY (NumAdmission) REFERENCES Admissions(NumAdmission)
);

CREATE TABLE AntecedentsMedicaux (
    NumAntecedent           INT                 NOT NULL IDENTITY(1,1),
    Categorie               NVARCHAR(60)        NOT NULL,
    Libelle                 NVARCHAR(500)       NOT NULL,
    Description             NVARCHAR(2000)      NULL,
    DateDebut               DATE                NULL,
    DateFin                 DATE                NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    DateEnregistrement      DATETIME            NOT NULL CONSTRAINT DF_Antecedents_Date DEFAULT GETUTCDATE(),
    NumPatient              INT                 NOT NULL,
    CONSTRAINT PK_AntecedentsMedicaux PRIMARY KEY (NumAntecedent),
    CONSTRAINT FK_Antecedents_Patients
        FOREIGN KEY (NumPatient) REFERENCES Patients(NumPatient)
);

CREATE TABLE Ordonnances (
    NumOrdonnance           INT                 NOT NULL IDENTITY(1,1),
    DatePrescription        DATETIME            NOT NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    Observations            NVARCHAR(1000)      NULL,
    DateImpression          DATETIME            NULL,
    NumConsultation         INT                 NOT NULL,
    CONSTRAINT PK_Ordonnances PRIMARY KEY (NumOrdonnance),
    CONSTRAINT UK_Ordonnances_Consultation UNIQUE (NumConsultation),
    CONSTRAINT FK_Ordonnances_Consultations
        FOREIGN KEY (NumConsultation) REFERENCES Consultations(NumConsultation)
);

CREATE TABLE ExamensDemandes (
    NumExamen               INT                 NOT NULL IDENTITY(1,1),
    TypeExamen              NVARCHAR(120)       NOT NULL,
    Libelle                 NVARCHAR(300)       NULL,
    Priorite                NVARCHAR(40)        NOT NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    DateDemande             DATETIME            NOT NULL,
    DateResultat            DATETIME            NULL,
    Resultat                NVARCHAR(2000)      NULL,
    NumConsultation         INT                 NOT NULL,
    CONSTRAINT PK_ExamensDemandes PRIMARY KEY (NumExamen),
    CONSTRAINT FK_Examens_Consultations
        FOREIGN KEY (NumConsultation) REFERENCES Consultations(NumConsultation)
);

CREATE TABLE AvisSpecialistes (
    NumAvis                 INT                 NOT NULL IDENTITY(1,1),
    Motif                   NVARCHAR(500)       NOT NULL,
    Reponse                 NVARCHAR(2000)      NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    DateDemande             DATETIME            NOT NULL,
    DateReponse             DATETIME            NULL,
    NumConsultation         INT                 NOT NULL,
    NumService              INT                 NULL,
    CONSTRAINT PK_AvisSpecialistes PRIMARY KEY (NumAvis),
    CONSTRAINT FK_Avis_Consultations
        FOREIGN KEY (NumConsultation) REFERENCES Consultations(NumConsultation),
    CONSTRAINT FK_Avis_Services
        FOREIGN KEY (NumService) REFERENCES ServiceHospitaliers(NumService)
);

CREATE TABLE Chambres (
    NumChambre              INT                 NOT NULL IDENTITY(1,1),
    Code                    NVARCHAR(40)        NOT NULL,
    Type                    NVARCHAR(60)        NOT NULL,
    Capacite                INT                 NOT NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    NumEtab                 INT                 NOT NULL,
    NumService              INT                 NOT NULL,
    CONSTRAINT PK_Chambres PRIMARY KEY (NumChambre),
    CONSTRAINT UK_Chambres_Code UNIQUE (Code, NumEtab),
    CONSTRAINT FK_Chambres_Etablissements
        FOREIGN KEY (NumEtab) REFERENCES Etablissements(NumEtab),
    CONSTRAINT FK_Chambres_Services
        FOREIGN KEY (NumService) REFERENCES ServiceHospitaliers(NumService)
);

CREATE TABLE Lits (
    NumLit                  INT                 NOT NULL IDENTITY(1,1),
    Code                    NVARCHAR(40)        NOT NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    NumChambre              INT                 NOT NULL,
    CONSTRAINT PK_Lits PRIMARY KEY (NumLit),
    CONSTRAINT UK_Lits_Code UNIQUE (Code, NumChambre),
    CONSTRAINT FK_Lits_Chambres
        FOREIGN KEY (NumChambre) REFERENCES Chambres(NumChambre)
);

CREATE TABLE Sejours (
    NumSejour               INT                 NOT NULL IDENTITY(1,1),
    DateEntree              DATETIME            NOT NULL,
    DateSortiePrevue        DATETIME            NULL,
    DateSortieReelle        DATETIME            NULL,
    TypeHospitalisation     NVARCHAR(60)        NOT NULL,
    Motif                   NVARCHAR(500)       NOT NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    NumAdmission            INT                 NOT NULL,
    NumPatient              INT                 NOT NULL,
    NumEtab                 INT                 NOT NULL,
    NumService              INT                 NOT NULL,
    NumLit                  INT                 NULL,
    CONSTRAINT PK_Sejours PRIMARY KEY (NumSejour),
    CONSTRAINT FK_Sejours_Admissions
        FOREIGN KEY (NumAdmission) REFERENCES Admissions(NumAdmission),
    CONSTRAINT FK_Sejours_Patients
        FOREIGN KEY (NumPatient) REFERENCES Patients(NumPatient),
    CONSTRAINT FK_Sejours_Etablissements
        FOREIGN KEY (NumEtab) REFERENCES Etablissements(NumEtab),
    CONSTRAINT FK_Sejours_Services
        FOREIGN KEY (NumService) REFERENCES ServiceHospitaliers(NumService),
    CONSTRAINT FK_Sejours_Lits
        FOREIGN KEY (NumLit) REFERENCES Lits(NumLit)
);

CREATE TABLE MouvementsSejour (
    NumMouvement            INT                 NOT NULL IDENTITY(1,1),
    TypeMouvement           NVARCHAR(60)        NOT NULL,
    DateMouvement           DATETIME            NOT NULL,
    Motif                   NVARCHAR(500)       NULL,
    Observation             NVARCHAR(1000)      NULL,
    NumSejour               INT                 NOT NULL,
    NumLitOrigine           INT                 NULL,
    NumLitDestination       INT                 NULL,
    CONSTRAINT PK_MouvementsSejour PRIMARY KEY (NumMouvement),
    CONSTRAINT FK_Mouvements_Sejours
        FOREIGN KEY (NumSejour) REFERENCES Sejours(NumSejour),
    CONSTRAINT FK_Mouvements_LitOrigine
        FOREIGN KEY (NumLitOrigine) REFERENCES Lits(NumLit),
    CONSTRAINT FK_Mouvements_LitDestination
        FOREIGN KEY (NumLitDestination) REFERENCES Lits(NumLit)
);

CREATE TABLE Factures (
    NumFacture              INT                 NOT NULL IDENTITY(1,1),
    NumeroFacture           NVARCHAR(40)        NOT NULL,
    DateCreation            DATETIME            NOT NULL CONSTRAINT DF_Factures_DateCreation DEFAULT GETUTCDATE(),
    MontantTotal            DECIMAL(18,2)       NOT NULL,
    PartPatient             DECIMAL(18,2)       NOT NULL,
    PartOrganisme           DECIMAL(18,2)       NOT NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    EstImprimee             BIT                 NOT NULL CONSTRAINT DF_Factures_EstImprimee DEFAULT 0,
    NumAdmission            INT                 NOT NULL,
    NumPatient              INT                 NOT NULL,
    NumEtab                 INT                 NOT NULL,
    NumOrganisme            INT                 NULL,
    CONSTRAINT PK_Factures PRIMARY KEY (NumFacture),
    CONSTRAINT UK_Factures_Numero UNIQUE (NumeroFacture, NumEtab),
    CONSTRAINT FK_Factures_Admissions
        FOREIGN KEY (NumAdmission) REFERENCES Admissions(NumAdmission),
    CONSTRAINT FK_Factures_Patients
        FOREIGN KEY (NumPatient) REFERENCES Patients(NumPatient),
    CONSTRAINT FK_Factures_Etablissements
        FOREIGN KEY (NumEtab) REFERENCES Etablissements(NumEtab),
    CONSTRAINT FK_Factures_Organismes
        FOREIGN KEY (NumOrganisme) REFERENCES OrganismesPayeurs(NumOrganisme)
);

CREATE TABLE LignesFacture (
    NumLigne                INT                 NOT NULL IDENTITY(1,1),
    Libelle                 NVARCHAR(300)       NOT NULL,
    CodePrestation          NVARCHAR(50)        NULL,
    Quantite                INT                 NOT NULL,
    PrixUnitaire            DECIMAL(18,2)       NOT NULL,
    Montant                 DECIMAL(18,2)       NOT NULL,
    PartPatient             DECIMAL(18,2)       NOT NULL CONSTRAINT DF_Lignes_PartPatient DEFAULT 0,
    PartOrganisme           DECIMAL(18,2)       NOT NULL CONSTRAINT DF_Lignes_PartOrganisme DEFAULT 0,
    NumFacture              INT                 NOT NULL,
    CONSTRAINT PK_LignesFacture PRIMARY KEY (NumLigne),
    CONSTRAINT FK_LignesFacture_Factures
        FOREIGN KEY (NumFacture) REFERENCES Factures(NumFacture)
);

CREATE TABLE Encaissements (
    NumEncaissement         INT                 NOT NULL IDENTITY(1,1),
    Montant                 DECIMAL(18,2)       NOT NULL,
    ModePaiement            NVARCHAR(40)        NOT NULL,
    TypeEncaissement        NVARCHAR(40)        NOT NULL,
    DateEncaissement        DATETIME            NOT NULL,
    NumeroQuittance         NVARCHAR(80)        NULL,
    Reference               NVARCHAR(120)       NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    NumFacture              INT                 NULL,
    NumAdmission            INT                 NOT NULL,
    NumPatient              INT                 NOT NULL,
    NumEtab                 INT                 NOT NULL,
    CONSTRAINT PK_Encaissements PRIMARY KEY (NumEncaissement),
    CONSTRAINT FK_Encaissements_Factures
        FOREIGN KEY (NumFacture) REFERENCES Factures(NumFacture),
    CONSTRAINT FK_Encaissements_Admissions
        FOREIGN KEY (NumAdmission) REFERENCES Admissions(NumAdmission),
    CONSTRAINT FK_Encaissements_Patients
        FOREIGN KEY (NumPatient) REFERENCES Patients(NumPatient),
    CONSTRAINT FK_Encaissements_Etablissements
        FOREIGN KEY (NumEtab) REFERENCES Etablissements(NumEtab)
);

CREATE TABLE Versements (
    NumVersement            INT                 NOT NULL IDENTITY(1,1),
    MontantEspeces          DECIMAL(18,2)       NOT NULL CONSTRAINT DF_Versements_Especes DEFAULT 0,
    MontantCheque           DECIMAL(18,2)       NOT NULL CONSTRAINT DF_Versements_Cheque DEFAULT 0,
    MontantCarte            DECIMAL(18,2)       NOT NULL CONSTRAINT DF_Versements_Carte DEFAULT 0,
    MontantVirement         DECIMAL(18,2)       NOT NULL CONSTRAINT DF_Versements_Virement DEFAULT 0,
    DateVersement           DATETIME            NOT NULL,
    NumeroRecu              NVARCHAR(80)        NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    DateCreation            DATETIME            NOT NULL CONSTRAINT DF_Versements_DateCreation DEFAULT GETUTCDATE(),
    NumEtab                 INT                 NOT NULL,
    CONSTRAINT PK_Versements PRIMARY KEY (NumVersement),
    CONSTRAINT FK_Versements_Etablissements
        FOREIGN KEY (NumEtab) REFERENCES Etablissements(NumEtab)
);

CREATE TABLE Ambulances (
    NumAmbulance            INT                 NOT NULL IDENTITY(1,1),
    Immatriculation         NVARCHAR(20)        NOT NULL,
    Marque                  NVARCHAR(60)        NOT NULL,
    Modele                  NVARCHAR(60)        NOT NULL,
    Annee                   INT                 NULL,
    Kilometrage             INT                 NOT NULL CONSTRAINT DF_Ambulances_Km DEFAULT 0,
    TypeCarburant           NVARCHAR(30)        NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    DateExpirationAssurance DATE                NULL,
    DateExpirationVisiteTechnique DATE          NULL,
    NumEtab                 INT                 NOT NULL,
    CONSTRAINT PK_Ambulances PRIMARY KEY (NumAmbulance),
    CONSTRAINT UK_Ambulances_Immatriculation UNIQUE (Immatriculation, NumEtab),
    CONSTRAINT FK_Ambulances_Etablissements
        FOREIGN KEY (NumEtab) REFERENCES Etablissements(NumEtab)
);

CREATE TABLE Chauffeurs (
    NumChauffeur            INT                 NOT NULL IDENTITY(1,1),
    Nom                     NVARCHAR(80)        NOT NULL,
    Prenom                  NVARCHAR(80)        NOT NULL,
    Matricule               NVARCHAR(40)        NOT NULL,
    CIN                     NVARCHAR(20)        NULL,
    Telephone               NVARCHAR(30)        NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    NumEtab                 INT                 NOT NULL,
    CONSTRAINT PK_Chauffeurs PRIMARY KEY (NumChauffeur),
    CONSTRAINT UK_Chauffeurs_Matricule UNIQUE (Matricule, NumEtab),
    CONSTRAINT FK_Chauffeurs_Etablissements
        FOREIGN KEY (NumEtab) REFERENCES Etablissements(NumEtab)
);

CREATE TABLE MissionsAmbulance (
    NumMission              INT                 NOT NULL IDENTITY(1,1),
    Destination             NVARCHAR(300)       NOT NULL,
    LieuPriseEnCharge       NVARCHAR(300)       NULL,
    DateDepart              DATETIME            NOT NULL,
    DateRetour              DATETIME            NULL,
    Priorite                NVARCHAR(40)        NOT NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    KmDepart                INT                 NOT NULL CONSTRAINT DF_Missions_KmDepart DEFAULT 0,
    KmRetour                INT                 NULL,
    ObservationsTransport   NVARCHAR(1000)      NULL,
    NumAmbulance            INT                 NOT NULL,
    NumChauffeur            INT                 NOT NULL,
    CONSTRAINT PK_MissionsAmbulance PRIMARY KEY (NumMission),
    CONSTRAINT FK_Missions_Ambulances
        FOREIGN KEY (NumAmbulance) REFERENCES Ambulances(NumAmbulance),
    CONSTRAINT FK_Missions_Chauffeurs
        FOREIGN KEY (NumChauffeur) REFERENCES Chauffeurs(NumChauffeur)
);

CREATE TABLE TransfertsInterHospitaliers (
    NumTransfert            INT                 NOT NULL IDENTITY(1,1),
    Motif                   NVARCHAR(500)       NOT NULL,
    Urgence                 NVARCHAR(20)        NOT NULL,
    Statut                  NVARCHAR(40)        NOT NULL,
    SyntheseClinique        NVARCHAR(2000)      NULL,
    DateInitiation          DATETIME            NOT NULL,
    DateDemandeValidation   DATETIME            NULL,
    DateDecision            DATETIME            NULL,
    DateDepart              DATETIME            NULL,
    DateReception           DATETIME            NULL,
    MotifRefus              NVARCHAR(1000)      NULL,
    NotesDecision           NVARCHAR(1000)      NULL,
    NumPatient              INT                 NOT NULL,
    NumEtabOrigine          INT                 NOT NULL,
    NumEtabDestination      INT                 NOT NULL,
    NumServiceDestination   INT                 NULL,
    NumAdmissionOrigine     INT                 NULL,
    NumConsultation         INT                 NULL,
    NumMission              INT                 NULL,
    CONSTRAINT PK_TransfertsInterHospitaliers PRIMARY KEY (NumTransfert),
    CONSTRAINT UK_Transferts_Mission UNIQUE (NumMission),
    CONSTRAINT FK_Transferts_Patients
        FOREIGN KEY (NumPatient) REFERENCES Patients(NumPatient),
    CONSTRAINT FK_Transferts_EtabOrigine
        FOREIGN KEY (NumEtabOrigine) REFERENCES Etablissements(NumEtab),
    CONSTRAINT FK_Transferts_EtabDestination
        FOREIGN KEY (NumEtabDestination) REFERENCES Etablissements(NumEtab),
    CONSTRAINT FK_Transferts_ServiceDestination
        FOREIGN KEY (NumServiceDestination) REFERENCES ServiceHospitaliers(NumService),
    CONSTRAINT FK_Transferts_AdmissionOrigine
        FOREIGN KEY (NumAdmissionOrigine) REFERENCES Admissions(NumAdmission),
    CONSTRAINT FK_Transferts_Consultations
        FOREIGN KEY (NumConsultation) REFERENCES Consultations(NumConsultation),
    CONSTRAINT FK_Transferts_Missions
        FOREIGN KEY (NumMission) REFERENCES MissionsAmbulance(NumMission),
    CONSTRAINT CK_Transferts_Etab_Different
        CHECK (NumEtabOrigine <> NumEtabDestination)
);

/* Index de performance — parcours patient et multi-établissements */
CREATE INDEX IX_Admissions_Patient          ON Admissions(NumPatient);
CREATE INDEX IX_Admissions_Etab             ON Admissions(NumEtab);
CREATE INDEX IX_Consultations_Admission     ON Consultations(NumAdmission);
CREATE INDEX IX_Consultations_Dossier       ON Consultations(NumDossier);
CREATE INDEX IX_Factures_Admission          ON Factures(NumAdmission);
CREATE INDEX IX_Encaissements_Facture         ON Encaissements(NumFacture);
CREATE INDEX IX_Transferts_Patient          ON TransfertsInterHospitaliers(NumPatient);
CREATE INDEX IX_Transferts_Origine          ON TransfertsInterHospitaliers(NumEtabOrigine);
CREATE INDEX IX_Transferts_Destination      ON TransfertsInterHospitaliers(NumEtabDestination);
CREATE INDEX IX_Sejours_Admission           ON Sejours(NumAdmission);
```

### Correspondance implémentation eSanté Maroc (EF Core)

| Table MPD | Modèle C# existant |
|-----------|-------------------|
| Etablissements | `Etablissement` |
| ServiceHospitaliers | `ServiceHospital` |
| Patients | `Patient` |
| Admissions | `PatientAdmission` |
| DossiersMedicaux | Conceptuel (agrégation dossier patient) |
| Consultations | `Consultation` |
| AntecedentsMedicaux | `PatientMedicalHistoryEntry` |
| Ordonnances | `Prescription` |
| ExamensDemandes | `RequestedExam` |
| AvisSpecialistes | `SpecialistOpinionRequest` |
| Sejours | `HospitalStay` |
| MouvementsSejour | `HospitalStayMovement` |
| Factures | `Facture` |
| LignesFacture | `FactureLine` |
| Encaissements | `Encaissement` |
| Versements | `RegieVersement` |
| Ambulances | `Vehicle` |
| MissionsAmbulance | `VehicleMission` |
| TransfertsInterHospitaliers | `PatientInterEtabTransfer` |
| Chambres / Lits | Modélisation normalisée (codes chambre/lit dans `HospitalStay`) |
