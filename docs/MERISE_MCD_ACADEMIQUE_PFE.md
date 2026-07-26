# MCD Merise Global — aligné sur le diagramme de cas d'utilisation

> **Diagramme** : [`MERISE_MCD_MLD_MPD_GLOBAL.puml`](MERISE_MCD_MLD_MPD_GLOBAL.puml)  
> **Source UC** : [`USE_CASES_GLOBAL_PFE.puml`](USE_CASES_GLOBAL_PFE.puml)

---

## Correspondance UC → entités MCD

| Zone UC | Cas d'utilisation | Entités MCD | Associations clés |
|---------|-------------------|-------------|-------------------|
| **1. Administration** | UC01 Connexion | UTILISATEUR, ROLE | RATTACHER, POSSEDER, CONFERRER |
| | UC02 Établissements | ETABLISSEMENT | RATTACHER |
| | UC03 Utilisateurs et rôles | UTILISATEUR, ROLE, ATTRIBUTION_ROLE | POSSEDER, CONFERRER |
| | UC04 Paramétrer modules | MODULE, HABILITATION, PERMISSION | PARAMETRER, OCTROYER, COUVRIR |
| **2. Référentiel** | UC10 Fiche patient | PATIENT | DETENIR |
| | UC11 Admission | ADMISSION | SUBIR, HEBERGER, ORIENTER |
| | UC12 Consulter admissions | ADMISSION | — |
| | UC13 Clôture | ADMISSION | — |
| **3. Dossier médical** | UC20 Liste du jour | CONSULTATION | GENERER, ARCHIVER |
| | UC21 Consultation | CONSULTATION, MEDECIN | REALISER |
| | UC22 Antécédents | ANTECEDENT_MEDICAL, DOSSIER_MEDICAL | HISTORISER, POSSEDER |
| | UC23 Transfert inter-HP | TRANSFERT_INTER_HOSPITALIER | INITIER (depuis CONSULTATION) |
| **4. Hospitalisation** | UC30 Séjours | SEJOUR | SEJOURNER, ACCUEILLIR |
| | UC31 Hospitaliser | SEJOUR, LIT | DECLENCHER, OCCUPER |
| | UC32 Mouvements | MOUVEMENT_SEJOUR | EVOLUER |
| **5. Facturation / Régie** | UC40 Dossier facturation | FACTURE | FACTURER (depuis ADMISSION) |
| | UC41 Émettre facture | FACTURE, LIGNE_FACTURE | DETAILLER, PARTICIPER |
| | UC42 Encaissement | ENCAISSEMENT | REGLER |
| | UC43 Versements | VERSEMENT | REGROUPER, CENTRALISER |
| **6. Parc auto** | UC50 Flotte | AMBULANCE, CHAUFFEUR | EQUIPER, EMPLOYER |
| | UC51 Mission | MISSION_AMBULANCE | AFFECTER, PILOTER |
| | UC52 Valider transfert | TRANSFERT_INTER_HOSPITALIER | REQUERIR → MISSION |
| | UC53 Réception | TRANSFERT_INTER_HOSPITALIER | RECEVOIR, dateReception |

---

## 28 entités (6 zones)

### Zone 1 — Administration et sécurité
ETABLISSEMENT · UTILISATEUR · ROLE · PERMISSION · MODULE · ATTRIBUTION_ROLE · HABILITATION

### Zone 2 — Référentiel
SERVICE_HOSPITALIER · ORGANISME_PAYEUR · PATIENT · ADMISSION

### Zone 3 — Dossier médical
MEDECIN · DOSSIER_MEDICAL · CONSULTATION · ANTECEDENT_MEDICAL · ORDONNANCE · EXAMEN_DEMANDE · AVIS_SPECIALISTE

### Zone 4 — Hospitalisation
SEJOUR · CHAMBRE · LIT · MOUVEMENT_SEJOUR

### Zone 5 — Facturation et Régie
FACTURE · LIGNE_FACTURE · ENCAISSEMENT · VERSEMENT

### Zone 6 — Parc automobile
TRANSFERT_INTER_HOSPITALIER · AMBULANCE · CHAUFFEUR · MISSION_AMBULANCE

---

## Parcours patient (UC → MCD)

```
PATIENT ── SUBIR ──► ADMISSION ── FACTURER ──► FACTURE ── REGLER ──► ENCAISSEMENT
                         │
                         └── GENERER ──► CONSULTATION ── INITIER ──► TRANSFERT_INTER_HOSPITALIER
                                                    └── REQUERIR ──► MISSION_AMBULANCE
ADMISSION ── DECLENCHER ──► SEJOUR (optionnel)
```

---

## Règles métier (cohérence UC)

| Règle | MCD |
|-------|-----|
| Agent de saisie hors Parc auto | Aucune entité du zone 6 liée au rôle ; parcours via MEDECIN + GESTIONNAIRE |
| Admission simplifiée (5 attributs) | Pas de données financières sur ADMISSION |
| Transfert sans redondance patient | PATIENT ── TRANSFERER ── TRANSFERT ; pas de snapshot |
| Mission sans nom patient/chauffeur | Liens PATIENT, CHAUFFEUR, TRANSFERT par associations |

---

## Cardinalités principales

| Association | Card. | Justification |
|-------------|-------|---------------|
| POSSEDER (PATIENT–DOSSIER) | (1,1)–(1,1) | Un patient = un dossier |
| GENERER (ADMISSION–CONSULTATION) | (1,1)–(0,N) | Actes du jour rattachés à l'admission |
| INITIER (CONSULTATION–TRANSFERT) | (0,1)–(0,N) | Transfert optionnel depuis consultation |
| REQUERIR (TRANSFERT–MISSION) | (0,1)–(0,1) | Une mission max par transfert |
| FACTURER (ADMISSION–FACTURE) | (1,1)–(0,N) | Facturation post-admission |
| DECLENCHER (ADMISSION–SEJOUR) | (1,1)–(0,1) | Hospitalisation optionnelle |

---

**Validation** : MCD cohérent avec le UC global (6 zones, 23 UC, 8 acteurs), notation Merise, prêt pour MLD/MPD.
