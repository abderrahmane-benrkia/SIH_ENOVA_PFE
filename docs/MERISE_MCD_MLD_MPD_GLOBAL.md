# Modèle Merise Global — eSanté Maroc (PFE)

> Diagramme visuel : `MERISE_MCD_MLD_MPD_GLOBAL.puml`  
> Source métier : `CLASSES_GLOBAL_PFE.puml` · Modèles EF Core `SIH_ENOVA_PFE/Models/`

---

# 1. MCD GLOBAL

## 1.1 Entités et attributs

### ETABLISSEMENT
| Attribut | Type logique |
|----------|--------------|
| **#NumEtab** | INT |
| Code | NVARCHAR(50) |
| Nom | NVARCHAR(200) |
| Ville | NVARCHAR(120) |
| Type | NVARCHAR(80) |
| Adresse | NVARCHAR(300) |
| Telephone | NVARCHAR(40) |
| EstActif | BIT |
| DateSuppression | DATETIME |
| DateCreation | DATETIME |

### SERVICE_HOSPITALIER
| Attribut | Type logique |
|----------|--------------|
| **#NumService** | INT |
| Code | NVARCHAR(50) |
| Nom | NVARCHAR(200) |
| Type | NVARCHAR(80) |
| EstActif | BIT |

### ORGANISME_PAYEUR
| Attribut | Type logique |
|----------|--------------|
| **#NumOrganisme** | INT |
| Code | NVARCHAR(50) |
| Libelle | NVARCHAR(200) |
| Convention | NVARCHAR(120) |
| NumeroImmatriculation | NVARCHAR(80) |
| NomAssure | NVARCHAR(200) |
| TauxPriseEnCharge | DECIMAL(18,2) |
| MontantPecDemande | DECIMAL(18,2) |
| MontantPecAccorde | DECIMAL(18,2) |
| DatePriseEnCharge | DATE |
| ReferencePecExterne | NVARCHAR(80) |
| Statut | NVARCHAR(40) |

### PATIENT
| Attribut | Type logique |
|----------|--------------|
| **#NumPatient** | INT |
| IPP | NVARCHAR(40) |
| CIN | NVARCHAR(20) |
| Nom | NVARCHAR(80) |
| Prenom | NVARCHAR(80) |
| Sexe | NVARCHAR(20) |
| DateNaissance | DATE |
| Nationalite | NVARCHAR(80) |
| Adresse | NVARCHAR(300) |
| Ville | NVARCHAR(120) |
| Region | NVARCHAR(100) |
| Telephone | NVARCHAR(30) |
| Email | NVARCHAR(200) |
| GroupeSanguin | NVARCHAR(10) |
| Allergies | NVARCHAR(500) |
| MaladiesChroniques | NVARCHAR(500) |
| AntecedentsChirurgicaux | NVARCHAR(1000) |
| TraitementsEnCours | NVARCHAR(1000) |
| PoidsKg | DECIMAL(9,2) |
| TailleCm | DECIMAL(9,2) |
| TypeDebiteur | NVARCHAR(80) |
| Organisme | NVARCHAR(120) |
| Convention | NVARCHAR(120) |
| NumeroImmatriculation | NVARCHAR(80) |
| NomAssure | NVARCHAR(200) |
| Notes | NVARCHAR(2000) |
| Commentaire | NVARCHAR(1000) |
| CheminPhoto | NVARCHAR(500) |
| DateCreation | DATETIME |
| Statut | NVARCHAR(40) |

### ADMISSION
| Attribut | Type logique |
|----------|--------------|
| **#NumAdmission** | INT |
| NumeroAdmission | NVARCHAR(32) |
| DateAdmission | DATE |
| MotifAdmission | NVARCHAR(200) |
| TypeAdmission | NVARCHAR(120) |
| TypeDebiteur | NVARCHAR(80) |
| Convention | NVARCHAR(120) |
| Organisme | NVARCHAR(200) |
| NumeroImmatriculation | NVARCHAR(80) |
| NomAssure | NVARCHAR(200) |
| MontantPecDemande | DECIMAL(18,2) |
| MontantPecAccorde | DECIMAL(18,2) |
| TauxPecComplementaire | DECIMAL(18,2) |
| DatePriseEnCharge | DATE |
| ReferencePecExterne | NVARCHAR(80) |
| MontantTotal | DECIMAL(18,2) |
| PartPatient | DECIMAL(18,2) |
| PartOrganisme | DECIMAL(18,2) |
| StatutAdmission | NVARCHAR(40) |
| StatutPaiement | NVARCHAR(40) |
| StatutConsultation | NVARCHAR(40) |
| DateDebutConsultation | DATETIME |
| DateCloture | DATETIME |
| ForfaitApplique | BIT |
| Commentaire | NVARCHAR(2000) |
| DateCreation | DATETIME |

### DOSSIER_MEDICAL
| Attribut | Type logique |
|----------|--------------|
| **#NumDossier** | INT |
| DateCreation | DATETIME |
| DateDerniereMiseAJour | DATETIME |
| Statut | NVARCHAR(40) |
| ResumeClinique | NVARCHAR(2000) |
| GroupeSanguin | NVARCHAR(10) |
| Allergies | NVARCHAR(500) |
| MaladiesChroniques | NVARCHAR(500) |
| TraitementsEnCours | NVARCHAR(1000) |

### CONSULTATION
| Attribut | Type logique |
|----------|--------------|
| **#NumConsultation** | INT |
| DateConsultation | DATETIME |
| Motif | NVARCHAR(500) |
| Symptomes | NVARCHAR(1000) |
| Diagnostic | NVARCHAR(2000) |
| GraviteDiagnostic | NVARCHAR(40) |
| Observation | NVARCHAR(4000) |
| CodeDecision | NVARCHAR(40) |
| NotesDecision | NVARCHAR(500) |
| IdMedecin | INT |
| NomMedecin | NVARCHAR(200) |

### ANTECEDENT_MEDICAL
| Attribut | Type logique |
|----------|--------------|
| **#NumAntecedent** | INT |
| Categorie | NVARCHAR(60) |
| Titre | NVARCHAR(200) |
| Details | NVARCHAR(2000) |
| Statut | NVARCHAR(20) |
| DateEnregistrement | DATETIME |
| DateMiseAJour | DATETIME |
| DateResolution | DATETIME |
| IdAdmissionSource | INT |

### ORDONNANCE
| Attribut | Type logique |
|----------|--------------|
| **#NumOrdonnance** | INT |
| DatePrescription | DATETIME |
| Statut | NVARCHAR(40) |
| Medicament | NVARCHAR(200) |
| Posologie | NVARCHAR(120) |
| Frequence | NVARCHAR(120) |
| Duree | NVARCHAR(120) |
| Observations | NVARCHAR(1000) |

### EXAMEN_DEMANDE
| Attribut | Type logique |
|----------|--------------|
| **#NumExamen** | INT |
| Categorie | NVARCHAR(40) |
| Description | NVARCHAR(500) |
| Statut | NVARCHAR(40) |
| Resultat | NVARCHAR(2000) |
| DateDemande | DATETIME |
| DateResultat | DATETIME |

### AVIS_SPECIALISTE
| Attribut | Type logique |
|----------|--------------|
| **#NumAvis** | INT |
| Motif | NVARCHAR(500) |
| Reponse | NVARCHAR(2000) |
| Statut | NVARCHAR(40) |
| IdServiceDemande | INT |
| IdMedecinDemande | INT |
| DateDemande | DATETIME |
| DateReponse | DATETIME |

### SEJOUR
| Attribut | Type logique |
|----------|--------------|
| **#NumSejour** | INT |
| CodeChambre | NVARCHAR(40) |
| CodeLit | NVARCHAR(40) |
| TypeHospitalisation | NVARCHAR(60) |
| Motif | NVARCHAR(500) |
| DateEntree | DATETIME |
| DateSortiePrevue | DATETIME |
| DateSortieReelle | DATETIME |
| Statut | NVARCHAR(40) |
| IdMedecinTraitant | INT |
| IdUniteHospitaliere | INT |
| DateCreation | DATETIME |
| DateMiseAJour | DATETIME |

### CHAMBRE
| Attribut | Type logique |
|----------|--------------|
| **#NumChambre** | INT |
| Code | NVARCHAR(40) |
| Type | NVARCHAR(60) |
| Capacite | INT |
| Statut | NVARCHAR(40) |

### LIT
| Attribut | Type logique |
|----------|--------------|
| **#NumLit** | INT |
| Code | NVARCHAR(40) |
| Statut | NVARCHAR(40) |

### MOUVEMENT_SEJOUR
| Attribut | Type logique |
|----------|--------------|
| **#NumMouvement** | INT |
| TypeMouvement | NVARCHAR(60) |
| ChambreOrigine | NVARCHAR(40) |
| LitOrigine | NVARCHAR(40) |
| ChambreDestination | NVARCHAR(40) |
| LitDestination | NVARCHAR(40) |
| IdServiceOrigine | INT |
| IdServiceDestination | INT |
| DateMouvement | DATETIME |
| Notes | NVARCHAR(1000) |
| IdUtilisateur | INT |

### FACTURE
| Attribut | Type logique |
|----------|--------------|
| **#NumFacture** | INT |
| NumeroFacture | NVARCHAR(40) |
| DateCreation | DATETIME |
| MontantTotal | DECIMAL(18,2) |
| PartPatient | DECIMAL(18,2) |
| PartOrganisme | DECIMAL(18,2) |
| StatutFacture | NVARCHAR(40) |
| EstImprimee | BIT |
| IdUtilisateurGenerateur | INT |

### LIGNE_FACTURE
| Attribut | Type logique |
|----------|--------------|
| **#NumLigne** | INT |
| OrdreLigne | INT |
| CodePrestation | NVARCHAR(50) |
| Libelle | NVARCHAR(300) |
| Quantite | INT |
| PrixUnitaire | DECIMAL(18,2) |
| MontantLigne | DECIMAL(18,2) |

### ENCAISSEMENT
| Attribut | Type logique |
|----------|--------------|
| **#NumEncaissement** | INT |
| TypeEncaissement | NVARCHAR(40) |
| Montant | DECIMAL(18,2) |
| ModePaiement | NVARCHAR(40) |
| DateEncaissement | DATETIME |
| NumeroQuittance | NVARCHAR(80) |
| Reference | NVARCHAR(120) |
| Caisse | NVARCHAR(120) |
| Rubrique | NVARCHAR(40) |
| NomBanque | NVARCHAR(80) |
| Observation | NVARCHAR(500) |
| Statut | NVARCHAR(40) |
| IdUtilisateur | INT |
| EstSupprime | BIT |

### VERSEMENT
| Attribut | Type logique |
|----------|--------------|
| **#NumVersement** | INT |
| MontantEspeces | DECIMAL(18,2) |
| MontantCheque | DECIMAL(18,2) |
| MontantCarte | DECIMAL(18,2) |
| MontantVirement | DECIMAL(18,2) |
| DateVersement | DATETIME |
| NumeroRecu | NVARCHAR(80) |
| NomBanque | NVARCHAR(120) |
| CompteBanque | NVARCHAR(120) |
| PieceJointe | NVARCHAR(260) |
| Statut | NVARCHAR(40) |
| DateCreation | DATETIME |
| IdUtilisateur | INT |

### AMBULANCE
| Attribut | Type logique |
|----------|--------------|
| **#NumAmbulance** | INT |
| Immatriculation | NVARCHAR(20) |
| Type | NVARCHAR(40) |
| Marque | NVARCHAR(60) |
| Modele | NVARCHAR(60) |
| Annee | INT |
| Kilometrage | INT |
| TypeCarburant | NVARCHAR(30) |
| Statut | NVARCHAR(40) |
| DateDernierEntretien | DATE |
| DateExpirationAssurance | DATE |
| DateExpirationVisiteTechnique | DATE |
| Notes | NVARCHAR(2000) |
| DateCreation | DATETIME |

### CHAUFFEUR
| Attribut | Type logique |
|----------|--------------|
| **#NumChauffeur** | INT |
| Nom | NVARCHAR(80) |
| Prenom | NVARCHAR(80) |
| Matricule | NVARCHAR(40) |
| CIN | NVARCHAR(20) |
| Telephone | NVARCHAR(30) |
| Statut | NVARCHAR(40) |

### MISSION_AMBULANCE
| Attribut | Type logique |
|----------|--------------|
| **#NumMission** | INT |
| Destination | NVARCHAR(300) |
| LieuPriseEnCharge | NVARCHAR(300) |
| NomChauffeur | NVARCHAR(120) |
| NomPatient | NVARCHAR(160) |
| MotifTransfert | NVARCHAR(500) |
| DateDepart | DATETIME |
| DateRetour | DATETIME |
| KmDepart | INT |
| KmRetour | INT |
| DistanceKm | INT |
| Priorite | NVARCHAR(40) |
| StatutMission | NVARCHAR(40) |
| Observations | NVARCHAR(2000) |

### TRANSFERT_INTER_HOSPITALIER
| Attribut | Type logique |
|----------|--------------|
| **#NumTransfert** | INT |
| Motif | NVARCHAR(500) |
| SyntheseClinique | NVARCHAR(2000) |
| NiveauUrgence | NVARCHAR(20) |
| Statut | NVARCHAR(40) |
| NomPatientSnapshot | NVARCHAR(160) |
| CinPatientSnapshot | NVARCHAR(20) |
| DateInitiation | DATETIME |
| DateDemandeValidation | DATETIME |
| DateDecision | DATETIME |
| DateDepart | DATETIME |
| DateReception | DATETIME |
| MotifRefus | NVARCHAR(1000) |
| NotesDecision | NVARCHAR(1000) |

---

## 1.2 Associations Merise (format canonique)

### Référentiel

| Association | Entité A | Card. A | Entité B | Card. B |
|-------------|----------|---------|----------|---------|
| **APPARTENIR** | ETABLISSEMENT | (1,1) | SERVICE_HOSPITALIER | (0,N) |
| **DETENIR** | ETABLISSEMENT | (1,1) | PATIENT | (0,N) |
| **HEBERGER** | ETABLISSEMENT | (1,1) | ADMISSION | (0,N) |
| **ORIENTER** | SERVICE_HOSPITALIER | (1,1) | ADMISSION | (0,N) |
| **COUVRIR** | ORGANISME_PAYEUR | (0,1) | ADMISSION | (0,N) |
| **SUBIR** | PATIENT | (1,1) | ADMISSION | (0,N) |

### Dossier médical

| Association | Entité A | Card. A | Entité B | Card. B |
|-------------|----------|---------|----------|---------|
| **POSSEDER** | PATIENT | (1,1) | DOSSIER_MEDICAL | (1,1) |
| **ARCHIVER** | DOSSIER_MEDICAL | (1,1) | CONSULTATION | (0,N) |
| **GENERER** | ADMISSION | (1,1) | CONSULTATION | (0,N) |
| **HISTORISER** | PATIENT | (1,1) | ANTECEDENT_MEDICAL | (0,N) |
| **PRESCRIRE** | CONSULTATION | (1,1) | ORDONNANCE | (0,1) |
| **DEMANDER** | CONSULTATION | (1,1) | EXAMEN_DEMANDE | (0,N) |
| **SOLliciter** | CONSULTATION | (1,1) | AVIS_SPECIALISTE | (0,N) |
| **INTERVENIR** | SERVICE_HOSPITALIER | (0,1) | AVIS_SPECIALISTE | (0,N) |

### Hospitalisation

| Association | Entité A | Card. A | Entité B | Card. B |
|-------------|----------|---------|----------|---------|
| **DECLENCHER** | ADMISSION | (1,1) | SEJOUR | (0,1) |
| **SEJOURNER** | PATIENT | (1,1) | SEJOUR | (0,N) |
| **ACCUEILLIR** | SERVICE_HOSPITALIER | (1,1) | SEJOUR | (0,N) |
| **LOCALISER_SEJOUR** | ETABLISSEMENT | (1,1) | SEJOUR | (0,N) |
| **LOCALISER_CHAMBRE** | ETABLISSEMENT | (1,1) | CHAMBRE | (0,N) |
| **RATTACHER** | SERVICE_HOSPITALIER | (1,1) | CHAMBRE | (0,N) |
| **CONTENIR** | CHAMBRE | (1,1) | LIT | (1,N) |
| **OCCUPER** | SEJOUR | (1,1) | LIT | (0,1) |
| **EVOLUER** | SEJOUR | (1,1) | MOUVEMENT_SEJOUR | (0,N) |

### Facturation / Régie

| Association | Entité A | Card. A | Entité B | Card. B |
|-------------|----------|---------|----------|---------|
| **FACTURER** | ADMISSION | (1,1) | FACTURE | (0,N) |
| **CONCERNER** | PATIENT | (1,1) | FACTURE | (0,N) |
| **PARTICIPER** | ORGANISME_PAYEUR | (0,1) | FACTURE | (0,N) |
| **EMETTRE** | ETABLISSEMENT | (1,1) | FACTURE | (0,N) |
| **DETAILLER** | FACTURE | (1,1) | LIGNE_FACTURE | (1,N) |
| **REGLER** | FACTURE | (1,1) | ENCAISSEMENT | (0,N) |
| **PAYER** | ADMISSION | (1,1) | ENCAISSEMENT | (0,N) |
| **ENCAISSER_POUR** | PATIENT | (1,1) | ENCAISSEMENT | (0,N) |
| **CENTRALISER** | ETABLISSEMENT | (1,1) | VERSEMENT | (0,N) |
| **REGROUPER** | VERSEMENT | (1,1) | ENCAISSEMENT | (0,N) |

### Parc automobile

| Association | Entité A | Card. A | Entité B | Card. B |
|-------------|----------|---------|----------|---------|
| **TRANSFERER** | PATIENT | (1,1) | TRANSFERT_INTER_HOSPITALIER | (0,N) |
| **EMETTRE** | ETABLISSEMENT | (1,1) | TRANSFERT_INTER_HOSPITALIER | (0,N) | *origine* |
| **RECEVOIR** | ETABLISSEMENT | (1,1) | TRANSFERT_INTER_HOSPITALIER | (0,N) | *destination* |
| **ORIGINER** | ADMISSION | (0,1) | TRANSFERT_INTER_HOSPITALIER | (0,N) |
| **CIBLER** | SERVICE_HOSPITALIER | (0,1) | TRANSFERT_INTER_HOSPITALIER | (0,N) |
| **INITIER** | CONSULTATION | (0,1) | TRANSFERT_INTER_HOSPITALIER | (0,N) |
| **REQUERIR** | TRANSFERT_INTER_HOSPITALIER | (0,1) | MISSION_AMBULANCE | (0,1) |
| **EQUIPER** | ETABLISSEMENT | (1,1) | AMBULANCE | (0,N) |
| **EMPLOYER** | ETABLISSEMENT | (1,1) | CHAUFFEUR | (0,N) |
| **AFFECTER** | AMBULANCE | (1,1) | MISSION_AMBULANCE | (0,N) |
| **PILOTER** | CHAUFFEUR | (1,1) | MISSION_AMBULANCE | (0,N) |
| **MOBILISER** | SEJOUR | (0,1) | MISSION_AMBULANCE | (0,N) |

---

# 2. Vérification des cardinalités

| Règle Merise | Vérification |
|--------------|--------------|
| Chaque entité possède un identifiant propre **#** | 23/23 entités |
| Aucune redondance fonctionnelle dans le MCD | Attributs portés par l'entité propriétaire |
| Association 1,1 — 1,1 | PATIENT — DOSSIER_MEDICAL : un patient = un dossier |
| Association 1,1 — 0,1 | CONSULTATION — ORDONNANCE : au plus une ordonnance par consultation |
| Association 1,1 — 0,1 | ADMISSION — SEJOUR : hospitalisation optionnelle |
| Association 1,1 — 1,N | FACTURE — LIGNE_FACTURE : facture toujours détaillée |
| Association 0,1 — 0,1 | TRANSFERT — MISSION : mission unique optionnelle |
| Multi-établissements | ETABLISSEMENT sur PATIENT, ADMISSION, SEJOUR, FACTURE, TRANSFERT (2 rôles) |
| Cohérence parcours | PATIENT → ADMISSION → CONSULTATION → TRANSFERT → MISSION |

---

# 3. Justification des associations principales

| Association | Justification métier |
|-------------|---------------------|
| **DETENIR** | Chaque patient appartient à un établissement propriétaire du dossier (multi-tenant). |
| **SUBIR / HEBERGER / ORIENTER** | L'admission lie un patient à un établissement et un service d'accueil. |
| **POSSEDER** | Le dossier médical est l'agrégat clinique permanent du patient. |
| **GENERER** | Chaque acte de consultation est rattaché à une admission du jour. |
| **PRESCRIRE / DEMANDER / SOLliciter** | Actes médicaux dérivés de la consultation. |
| **DECLENCHER** | Une hospitalisation découle d'une admission (décision médicale). |
| **CONTENIR / OCCUPER** | Gestion litière : chambre → lits ; séjour occupe un lit. |
| **FACTURER / DETAILLER** | La facturation porte sur l'admission et ses lignes de prestations. |
| **REGLER / PAYER / REGROUPER** | Encaissements liés à facture/admission, centralisés en versement régie. |
| **INITIER / TRANSFERER / REQUERIR** | Le médecin prescrit un transfert ; le parc auto exécute la mission. |
| **EMETTRE / RECEVOIR** | Transfert inter-établissements avec HP origine et destination distincts. |

---

# 4. MLD GLOBAL

Schéma relationnel (23 tables, 3FN). Convention : **PK** = clé primaire, **FK** = clé étrangère.

```
Etablissements (**NumEtab** PK, Code UK, Nom, Ville, Type, Adresse, Telephone, EstActif, DateSuppression, DateCreation)

ServiceHospitaliers (**NumService** PK, Code, Nom, Type, EstActif, NumEtab FK→Etablissements)

OrganismesPayeurs (**NumOrganisme** PK, Code UK, Libelle, Convention, NumeroImmatriculation, NomAssure,
                   TauxPriseEnCharge, MontantPecDemande, MontantPecAccorde, DatePriseEnCharge,
                   ReferencePecExterne, Statut)

Patients (**NumPatient** PK, IPP, CIN, Nom, Prenom, Sexe, DateNaissance, Nationalite, Adresse, Ville, Region,
          Telephone, Email, GroupeSanguin, Allergies, MaladiesChroniques, AntecedentsChirurgicaux,
          TraitementsEnCours, PoidsKg, TailleCm, TypeDebiteur, Organisme, Convention,
          NumeroImmatriculation, NomAssure, Notes, Commentaire, CheminPhoto, DateCreation, Statut,
          NumEtab FK→Etablissements)

Admissions (**NumAdmission** PK, NumeroAdmission, DateAdmission, MotifAdmission, TypeAdmission, ...,
            NumPatient FK, NumEtab FK, NumService FK, NumOrganisme FK NULL)

DossiersMedicaux (**NumDossier** PK, ..., NumPatient FK UK)

Consultations (**NumConsultation** PK, ..., NumDossier FK, NumAdmission FK)

AntecedentsMedicaux (**NumAntecedent** PK, ..., NumPatient FK)

Ordonnances (**NumOrdonnance** PK, ..., NumConsultation FK UK)

ExamensDemandes (**NumExamen** PK, ..., NumConsultation FK)

AvisSpecialistes (**NumAvis** PK, ..., NumConsultation FK, NumService FK NULL)

Chambres (**NumChambre** PK, ..., NumEtab FK, NumService FK)

Lits (**NumLit** PK, ..., NumChambre FK)

Sejours (**NumSejour** PK, ..., NumAdmission FK, NumPatient FK, NumEtab FK, NumService FK, NumLit FK NULL)

MouvementsSejour (**NumMouvement** PK, ..., NumSejour FK, NumLitOrigine FK NULL, NumLitDestination FK NULL)

Factures (**NumFacture** PK, ..., NumAdmission FK, NumPatient FK, NumEtab FK, NumOrganisme FK NULL)

LignesFacture (**NumLigne** PK, ..., NumFacture FK)

Encaissements (**NumEncaissement** PK, ..., NumFacture FK NULL, NumAdmission FK, NumPatient FK,
                NumVersement FK NULL)

Versements (**NumVersement** PK, ..., NumEtab FK)

Ambulances (**NumAmbulance** PK, ..., NumEtab FK)

Chauffeurs (**NumChauffeur** PK, ..., NumEtab FK)

MissionsAmbulance (**NumMission** PK, ..., NumAmbulance FK, NumChauffeur FK, NumSejour FK NULL)

TransfertsInterHospitaliers (**NumTransfert** PK, ..., NumPatient FK,
                            NumEtabOrigine FK, NumEtabDestination FK, NumServiceDestination FK NULL,
                            NumAdmissionOrigine FK NULL, NumConsultation FK NULL, NumMission FK UK NULL)
```

---

# 5. MPD SQL SERVER

Voir script complet dans `MERISE_GLOBAL_PFE.md` (section MPD) et implémentation EF Core :
- `Patients` · `PatientAdmissions` · `Consultations` · `Factures` · `Encaissements`
- `HospitalStays` · `PatientInterEtabTransfers` · `VehicleMissions` · `Vehicles`

Contraintes clés :
- `UK_Patients_Etab_Cin` sur `(EtablissementId, Cin)`
- `UK_DossiersMedicaux_Patient` sur `PatientId`
- `UK_Ordonnances_Consultation` sur `ConsultationId`
- `CK_Transferts_Etab_Different` : origine ≠ destination

---

**Fichiers livrables**

| Fichier | Contenu |
|---------|---------|
| `MERISE_MCD_MLD_MPD_GLOBAL.puml` | MCD visuel PlantUML (A3) |
| `MERISE_MCD_MLD_MPD_GLOBAL.md` | Ce document |
| `CLASSES_GLOBAL_PFE.puml` | Source diagramme de classes |
