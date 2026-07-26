# CONCEPTION TECHNIQUE ET FONCTIONNELLE
## Projet de Fin d'Études (PFE)
### eSanté Maroc — Système d'Information Hospitalier National

---

| Métadonnée | Valeur |
|------------|--------|
| **Intitulé** | eSanté Maroc — Plateforme SIH nationale modulaire et interopérable |
| **Stack technique** | ASP.NET Core 8, Blazor Server, Entity Framework Core 8, SQL Server |
| **Référentiel méthodologique** | UML 2.x, MERISE, architecture en couches |
| **Périmètre document** | Conception complète (fonctionnelle, technique, données, sécurité, workflows) |
| **Version** | 1.0 — Mai 2026 |
| **Référence implémentation** | SIH_ENOVA_PFE |

---

## Table des matières

1. [Introduction générale](#1-introduction-générale)
2. [Contexte et problématique](#2-contexte-et-problématique)
3. [Objectifs du projet](#3-objectifs-du-projet)
4. [Analyse des besoins](#4-analyse-des-besoins)
5. [Besoins fonctionnels](#5-besoins-fonctionnels)
6. [Besoins non fonctionnels](#6-besoins-non-fonctionnels)
7. [Identification des acteurs](#7-identification-des-acteurs)
8. [Description détaillée des modules](#8-description-détaillée-des-modules)
9. [Architecture générale du système](#9-architecture-générale-du-système)
10. [Architecture technique](#10-architecture-technique)
11. [Diagramme d'architecture globale](#11-diagramme-darchitecture-globale)
12. [UML — Diagrammes de cas d'utilisation](#12-uml--diagrammes-de-cas-dutilisation)
13. [UML — Diagrammes de classes](#13-uml--diagrammes-de-classes)
14. [UML — Diagrammes de séquence](#14-uml--diagrammes-de-séquence)
15. [MERISE — MCD, MLD, MPD](#15-merise--mcd-mld-mpd)
16. [Relations base de données et cardinalités](#16-relations-base-de-données-et-cardinalités)
17. [Workflow patient global](#17-workflow-patient-global)
18. [Workflow hospitalisation](#18-workflow-hospitalisation)
19. [Workflow facturation](#19-workflow-facturation)
20. [Workflow ParkAuto / ambulance](#20-workflow-parkauto--ambulance)
21. [Architecture de sécurité](#21-architecture-de-sécurité)
22. [Authentification et RBAC](#22-authentification-et-rbac)
23. [Interopérabilité nationale](#23-interopérabilité-nationale)
24. [Avantages du système proposé](#24-avantages-du-système-proposé)
25. [Comparaison avec les SIH traditionnels](#25-comparaison-avec-les-sih-traditionnels)
26. [Conclusion](#26-conclusion)

---

# 1. Introduction générale

## 1.1 Présentation du projet

**eSanté Maroc** est un **Système d'Information Hospitalier (SIH)** national conçu pour unifier la gestion des parcours de soins, des données administratives et financières au sein de l'écosystème hospitalier marocain. Le projet s'inscrit dans une démarche de **modernisation numérique du secteur de la santé**, en réponse à la fragmentation actuelle des solutions informatiques déployées région par région, hôpital par hôpital.

La plateforme vise à offrir une **expérience utilisateur cohérente** (interface web unique), une **gouvernance des accès par rôles et modules**, et une **interopérabilité inter-établissements** permettant la recherche et la consultation transversale des dossiers patients sans duplication systématique des identités.

L'implémentation de référence du PFE, nommée **SIH_ENOVA_PFE**, matérialise cette vision à travers une application **ASP.NET Core Blazor Server** (.NET 8), persistant les données dans **Microsoft SQL Server** via **Entity Framework Core**, avec une architecture **modulaire**, **multi-établissements (multi-tenant logique)** et **orientée services métier**.

## 1.2 Positionnement académique et industriel

Ce document constitue le **livrable de conception** du Projet de Fin d'Études. Il articule :

- une **analyse des besoins** structurée (fonctionnels et non fonctionnels) ;
- une **modélisation** conforme aux standards **UML** et **MERISE** ;
- une **architecture technique** justifiée et évolutive ;
- des **workflows métier** décrivant les enchaînements critiques (patient, hospitalisation, facturation, transport sanitaire).

Le périmètre couvre à la fois la **vision nationale** (écosystème centralisé + données locales) et le **détail d'implémentation** aligné sur le code source existant.

## 1.3 Périmètre fonctionnel couvert

Les modules principaux déployés ou en cours d'intégration dans la solution de référence sont :

| Id | Module | Route applicative |
|----|--------|-------------------|
| 1 | Tableau de bord BI | `/menu` |
| 2 | Gestion de Facturation | `/mod/facturation` |
| 3 | Recouvrement | `/mod/recouvrement` |
| 4 | Régie | `/mod/regie` |
| 5 | Pharmacie | `/mod/pharmacie` |
| 6 | Dossier de Consultation | `/mod/dossier-consultation` |
| 7 | Hospitalisation | `/mod/hospitalisations` |
| 8 | Bloc Opératoire | `/mod/bloc-operatoire` |
| 9 | Planification hospitalière (RDV) | `/mod/rdv` |
| 11 | Urgence | `/mod/urgence` |
| 12 | Parc Automobile | `/mod/park-auto` |

Les modules transverses **Gestion des patients**, **Admissions** et **Administration** sont intégrés aux parcours facturation, consultation et hospitalisation.

---

# 2. Contexte et problématique

## 2.1 Contexte national

Le Maroc dispose d'un réseau hospitalier public et privé dense, réparti entre **CHU**, **hôpitaux provinciaux**, **HP** (hôpitaux provinciaux) et structures spécialisées. La digitalisation des établissements a progressé de manière **hétérogène** : certains sites disposent de logiciels métiers partiels (facturation, laboratoire, imagerie), d'autres restent fortement dépendants de processus papier ou d'outils bureautiques isolés.

Les politiques de santé numérique encouragent :

- l'**identification unique** des patients ;
- le **partage sécurisé** des données cliniques pertinentes ;
- la **traçabilité financière** des actes et séjours ;
- la **coordination inter-établissements** (transferts, avis spécialisés, continuité des soins).

Cependant, l'absence d'un **référentiel national unifié** d'exploitation SIH freine la réalisation de ces objectifs à l'échelle du territoire.

## 2.2 État des lieux : fragmentation des SIH

### 2.2.1 Silos applicatifs

Chaque région ou établissement déploie fréquemment sa propre solution, avec :

- des **schémas de données propriétaires** ;
- des **workflows d'admission** non standardisés ;
- des **règles de facturation** locales difficilement consolidées ;
- l'**absence d'API** d'échange inter-hôpitaux.

### 2.2.2 Conséquences opérationnelles

| Problème | Impact |
|----------|--------|
| Duplication des dossiers patients | Risque d'erreurs d'identité, incohérences médicales |
| Historique médical non centralisé | Retards diagnostiques lors des transferts |
| Lenteur administrative | Files d'attente, ressaisies, litiges de paiement |
| Coordination inter-hôpitaux faible | Transferts mal tracés, perte d'information |
| Facturation / hospitalisation découplées | Écarts entre séjour réel et facturation, recouvrement difficile |
| Absence de vision nationale BI | Pilotage ministériel et régional limité |

### 2.2.3 Illustration du problème (scénario type)

Un patient traité à **HP Oujda** puis transféré au **CHU Tanger** peut se retrouver avec **deux dossiers distincts** si les SIH ne communiquent pas. Le personnel de Tanger ne dispose pas immédiatement des antécédents, allergies, traitements en cours ni des admissions précédentes. La facturation du séjour à Tanger repose sur une nouvelle saisie manuelle, augmentant les délais et les risques d'oubli de prise en charge (CNSS, mutuelle, convention).

## 2.3 Problématique centrale

> **Comment concevoir et implémenter un SIH national modulaire, sécurisé et interopérable, permettant à chaque établissement de conserver l'autonomie opérationnelle et la souveraineté de ses données locales, tout en offrant une continuité de parcours patient et une gouvernance centralisée au niveau national ?**

Cette problématique décline trois axes :

1. **Technique** : architecture scalable, multi-tenant, persistance fiable.
2. **Métier** : harmonisation des workflows (admission → soins → sortie → facturation).
3. **Organisationnel** : gestion des rôles, périmètres établissement/service, auditabilité.

## 2.4 Hypothèses de travail

- Les établissements conservent une **base opérationnelle locale** (ou un schéma logiquement isolé par `EtablissementId`).
- L'**identification patient** s'appuie sur le **CIN** (Carte d'Identité Nationale) et l'**IPP** (Identifiant Patient Permanent) par établissement propriétaire.
- Le partage inter-établissements s'effectue via une entité de **liaison contrôlée** (`PatientEstablishmentShare`), sans copie intégrale automatique du dossier.
- L'authentification repose sur un modèle **RBAC** (Role-Based Access Control) complété par des **droits module** au niveau utilisateur.

---

# 3. Objectifs du projet

## 3.1 Objectif général

Concevoir et réaliser **eSanté Maroc**, plateforme SIH nationale **unifiée**, **modulaire** et **interopérable**, permettant la gestion intégrée du parcours patient depuis l'admission jusqu'à la sortie et la facturation, avec visibilité multi-établissements.

## 3.2 Objectifs spécifiques

| Code | Objectif | Critère de réussite |
|------|----------|---------------------|
| OS-01 | Unifier l'interface et les processus métiers critiques | Parcours admission–consultation–hospitalisation–facturation cohérents |
| OS-02 | Éliminer la duplication systématique des patients | Recherche nationale par CIN ; partage via `PatientEstablishmentShare` |
| OS-03 | Sécuriser les accès par rôle, module et établissement | RBAC effectif ; filtrage des données par `EtablissementId` |
| OS-04 | Modulariser le SIH | Activation des modules par rôle/utilisateur ; navigation filtrée |
| OS-05 | Traçabilité financière | Factures, encaissements, avances, régies, recouvrement |
| OS-06 | Pilotage et indicateurs | Tableau de bord BI (KPIs, activité) |
| OS-07 | Gestion hospitalière complète | Lits, transferts, prescriptions hospitalières, compte-rendu de sortie |
| OS-08 | Logistique sanitaire | Parc automobile, missions ambulance liées aux séjours |
| OS-09 | Évolutivité nationale | Architecture prête pour fédération de bases régionales |

## 3.3 Objectifs techniques

- Application **Blazor Server** temps réel avec circuit SignalR.
- Persistance **EF Core Code First** et migrations versionnées.
- Couche **Services** isolant la logique métier des composants UI.
- Génération **PDF** des factures (QuestPDF).
- Authentification **cookie** avec hachage **PBKDF2** des mots de passe.

## 3.4 Objectifs non couverts (hors PFE actuel)

- Intégration DMP national externalisée (HL7 FHIR complet).
- Déploiement multi-région avec réplication temps réel (hors maquette logique).
- Signature électronique qualifiée des documents cliniques.
- Module imagerie PACS intégré.

---

# 4. Analyse des besoins

## 4.1 Méthodologie d'analyse

L'analyse repose sur :

1. **Entretiens métier simulés** (personae : médecin, infirmier, agent administratif, pharmacien, admin local/national).
2. **Observation des processus** hospitaliers standards (admission, séjour, sortie, facturation).
3. **Reverse engineering** de l'application SIH_ENOVA_PFE existante.
4. **Matrice de traçabilité** besoin ↔ module ↔ entité.

## 4.2 Besoins identifiés par domaine

### 4.2.1 Domaine identité et accès

- Authentification sécurisée des utilisateurs hospitaliers.
- Attribution de rôles métiers (médecin, infirmier, administratif, etc.).
- Restriction d'accès aux modules selon le profil.
- Séparation des données par établissement pour les comptes locaux.
- Capacité du **Super Administrateur National** à basculer le contexte d'établissement.

### 4.2.2 Domaine patient

- CRUD patient avec contrôle d'unicité **CIN par établissement**.
- Recherche multicritère (CIN, IPP, nom, prénom, date de naissance, téléphone, ville).
- Recherche **inter-établissements** pour les profils autorisés.
- Partage contrôlé d'un dossier vers un autre établissement.
- Historique médical structuré (allergies, antécédents, traitements).

### 4.2.3 Domaine admission et parcours

- Pré-admission, admission complète, admission incomplète (états métier).
- Rattachement patient–service–unité–médecin traitant.
- Gestion débiteur (payant, mutuelle, organisme, PEC).
- Lien admission ↔ consultations ↔ hospitalisation ↔ facturation.

### 4.2.4 Domaine hospitalisation

- Création de séjour (`HospitalStay`) avec attribution lit/chambre.
- Mouvements intra-hospitaliers (transferts de service).
- Observations infirmières, prescriptions, ordonnances biologie, transfusions.
- Compte-rendu de sortie (`HospitalDischargeSummary`).
- Sous-modules : entrées/sorties, patients entrants/sortants, lits disponibles, réservations, repas.

### 4.2.5 Domaine facturation et trésorerie

- Catalogue de prestations par établissement.
- Lignes de séjour, pharmacie, actes sur admission.
- Facturation avec ventilation patient/organisme.
- Encaissements multi-modes (espèces, chèque, TPE, virement).
- Régie : transferts entre caisses, versements bancaires, remboursements.
- Avances sur admission et recouvrement.

### 4.2.6 Domaine logistique

- Parc véhicules (ambulance, administratif, utilitaire).
- Missions avec priorité, kilométrage, lien optionnel vers séjour hospitalier.
- Maintenance et carnets carburant.

## 4.3 Contraintes

| Type | Contrainte |
|------|------------|
| Réglementaire | Confidentialité des données de santé ; traçabilité des accès |
| Technique | .NET 8, SQL Server, déploiement Windows/Linux |
| Organisationnelle | Multi-établissements : HP Oujda, CHU Tanger, Hôpital Rabat, CHU Fès (jeu de données seed) |
| Temporelle | Livraison PFE avec modules démontrables bout-en-bout |

## 4.4 Priorisation MoSCoW

| Priorité | Fonctionnalités |
|----------|-----------------|
| **Must** | Auth/RBAC, Patients, Admissions, Consultation, Hospitalisation, Facturation/Régie |
| **Should** | Recouvrement, Pharmacie, ParkAuto, Urgences |
| **Could** | Bloc opératoire avancé, RDV étendu, BI approfondi |
| **Won't (PFE)** | FHIR national, télémédecine, IoT lits connectés |

---

# 5. Besoins fonctionnels

## 5.1 Authentification et administration (BF-AUTH)

| Id | Besoin fonctionnel | Description |
|----|-------------------|-------------|
| BF-AUTH-01 | Connexion utilisateur | Saisie identifiant/mot de passe, création de session cookie |
| BF-AUTH-02 | Déconnexion | Invalidation session et cookies |
| BF-AUTH-03 | Gestion des utilisateurs | CRUD utilisateurs, activation/désactivation |
| BF-AUTH-04 | Gestion des rôles | AdminLocal, AdminNational, Medecin, Infirmier, etc. |
| BF-AUTH-05 | Affectation modules | Tables `RoleModules` et `UserModules` |
| BF-AUTH-06 | Historique connexions | Enregistrement `LoginHistory` (date, IP) |
| BF-AUTH-07 | Journal d'audit | `AuditLog` des actions sensibles |
| BF-AUTH-08 | Changement mot de passe | Endpoint `/api/profile/change-password` |

## 5.2 Patients (BF-PAT)

| Id | Besoin | Description |
|----|--------|-------------|
| BF-PAT-01 | Créer patient | Unicité CIN dans l'établissement courant |
| BF-PAT-02 | Modifier patient | Mise à jour identité et données médicales |
| BF-PAT-03 | Rechercher patient local | Filtres multicritères paginés |
| BF-PAT-04 | Rechercher patient national | Requête inter-établissements (profil autorisé) |
| BF-PAT-05 | Partager dossier | Création `PatientEstablishmentShare` |
| BF-PAT-06 | Consulter dossier partagé | Visibilité locale si partage actif |
| BF-PAT-07 | Gérer IPP | Identifiant permanent par établissement propriétaire |

## 5.3 Admissions (BF-ADM)

| Id | Besoin | Description |
|----|--------|-------------|
| BF-ADM-01 | Créer admission | Numéro unique par établissement |
| BF-ADM-02 | Types admission | Complète, incomplète, pré-admission |
| BF-ADM-03 | Affecter service/unité | `ServiceHospital`, `HospitalUnit` |
| BF-ADM-04 | Médecins | Traitant et prescripteur |
| BF-ADM-05 | Couverture / débiteur | Type, convention, organisme, PEC |
| BF-ADM-06 | Prestations admission | Lien catalogue `PrestationCatalog` |
| BF-ADM-07 | Mouvements admission | `AdmissionMovement` |
| BF-ADM-08 | Forfait hospitalisation | Flag `ForfaitApplied` |
| BF-ADM-09 | Documents / diagnostics | `AdmissionDocument`, `AdmissionDiagnostic` |
| BF-ADM-10 | Accompagnants | `AdmissionCompanion` |

## 5.4 Consultation (BF-CON)

| Id | Besoin | Description |
|----|--------|-------------|
| BF-CON-01 | Ouvrir dossier consultation | Par admission |
| BF-CON-02 | Saisir diagnostic et observations | Consultation liée médecin |
| BF-CON-03 | Prescription | `Prescription` + `PrescriptionItem` |
| BF-CON-04 | Examens demandés | `RequestedExam` |
| BF-CON-05 | Avis spécialisé | `SpecialistOpinionRequest` |
| BF-CON-06 | Impression dossier | Interop impression navigateur |

## 5.5 Hospitalisation (BF-HOS)

| Id | Besoin | Description |
|----|--------|-------------|
| BF-HOS-01 | Créer séjour | Statut Active, lit/chambre uniques si actif |
| BF-HOS-02 | Transférer patient | `HospitalStayMovement` inter-services |
| BF-HOS-03 | Observations | Saisie infirmière / médicale |
| BF-HOS-04 | Prescriptions hospitalières | `HospitalPrescription` |
| BF-HOS-05 | Biologie / transfusion | Ordres et suivi |
| BF-HOS-06 | Sortie patient | Clôture séjour + CRH |
| BF-HOS-07 | Mouvements entités/sorties | Panneaux dédiés (entrants, sortants, lits) |
| BF-HOS-08 | Pancarte / transmission | Suivi de service |

## 5.6 Facturation / Régie / Recouvrement (BF-FAC)

| Id | Besoin | Description |
|----|--------|-------------|
| BF-FAC-01 | Générer facture | `Facture` + lignes, totaux patient/organisme |
| BF-FAC-02 | Lignes séjour/pharmacie | `AdmissionStayLine`, `AdmissionPharmacyLine` |
| BF-FAC-03 | Avances | `AdmissionAdvance` liées encaissement |
| BF-FAC-04 | Encaissement | Multi-mode paiement |
| BF-FAC-05 | Transfert caisse | `EncaissementTransfer` |
| BF-FAC-06 | Versement banque | `RegieVersement` |
| BF-FAC-07 | Remboursement | `AdmissionRefund` |
| BF-FAC-08 | PDF facture | `/api/billing/factures/{id}/pdf` |
| BF-FAC-09 | Recouvrement | Suivi créances et relances |

## 5.7 ParkAuto (BF-PA)

| Id | Besoin | Description |
|----|--------|-------------|
| BF-PA-01 | Gérer véhicules | CRUD, statut, contrôles techniques |
| BF-PA-02 | Planifier mission | Priorité, conducteur, destination |
| BF-PA-03 | Lier mission à séjour | `VehicleMission.HospitalStayId` |
| BF-PA-04 | Maintenance | Planification et coûts |
| BF-PA-05 | Carburant | `FuelLog` |

## 5.8 Modules complémentaires

- **BF-RDV** : planification rendez-vous hospitaliers.
- **BF-URG** : admission urgente, priorisation.
- **BF-BLOC** : planification et comptes-rendus opératoires.
- **BF-PHAR** : gestion prescriptions et délivrance.
- **BF-BI** : indicateurs tableau de bord national/local.

---

# 6. Besoins non fonctionnels

## 6.1 Performance (BNF-PERF)

- Temps de réponse des recherches patient < 2 s pour 10 000 dossiers (index SQL sur CIN, IPP).
- Pagination systématique des listes (patients, admissions, factures).
- `AsNoTracking()` sur les lectures intensives.

## 6.2 Sécurité (BNF-SEC)

- Mots de passe hachés PBKDF2 (sel + itérations).
- Cookies d'authentification HttpOnly, expiration glissante 8 h.
- Anti-forgery sur endpoints sensibles (login, changement mot de passe).
- Filtrage HTTP pour rôle **Administratif** (agents) : chemins autorisés restreints.
- Principe du moindre privilège sur modules et établissements.

## 6.3 Disponibilité et robustesse (BNF-DISP)

- Gestion des erreurs production via `/Error` et HSTS.
- Transactions EF Core sur opérations financières critiques.
- Contraintes d'intégrité référentielle (FK Restrict/Cascade selon entité).

## 6.4 Maintenabilité (BNF-MAIN)

- Architecture en couches : `Components` → `Services` → `Data/Models`.
- Migrations EF versionnées et reproductibles.
- Constantes métier (`AdmissionWorkflowStatuses`, `VehicleMissionStatuses`, etc.).
- Catalogue officiel des modules (`OfficialModuleCatalog`).

## 6.5 Utilisabilité (BNF-UX)

- Interface responsive, branding eSanté Maroc (`AppBranding`, `AppLogo`).
- Sidebars modulaires (Facturation, Hospitalisation, Régie, ParkAuto).
- Modales et drawers pour saisie rapide (admissions, encaissements).

## 6.6 Scalabilité (BNF-SCAL)

- Multi-tenant logique par `EtablissementId`.
- `IDbContextFactory` pour contextes courts (Blazor Server).
- Évolutivité vers bases régionales + référentiel national (voir §23).

## 6.7 Conformité et traçabilité (BNF-CONF)

- Horodatage UTC des séjours et missions.
- Opérateur de saisie sur admissions (`CreatedByUserId`).
- Historique connexions et logs d'audit.

## 6.8 Portabilité (BNF-PORT)

- .NET 8 cross-platform.
- SQL Server (Express → Enterprise selon déploiement).

---

# 7. Identification des acteurs

## 7.1 Acteurs humains

| Acteur | Description | Rôle applicatif typique |
|--------|-------------|-------------------------|
| **Super Administrateur National** | Gouvernance plateforme, tous établissements | `AdminNational` — `EtablissementId` null |
| **Administrateur Local** | Paramétrage établissement, utilisateurs | `AdminLocal` |
| **Agent Administratif / Accueil** | Admissions, facturation, régies | `Administratif` |
| **Médecin** | Consultations, prescriptions, CRH | `Medecin` |
| **Infirmier Chef** | Coordination soins, validations | `InfirmierChef` |
| **Infirmier** | Observations, exécution soins | `Infirmier` |
| **Pharmacien** | Validation médicaments, stock | `Pharmacien` |
| **Responsable Régie** | Encaissements, versements | `Administratif` (unité Régie) |
| **Responsable Recouvrement** | Relances, créances | `Administratif` |
| **Conducteur / Logistique** | Missions ParkAuto | Profil dédié ou administratif |
| **Patient** | Bénéficiaire des soins | Acteur externe (non connecté) |

## 7.2 Acteurs systèmes

| Acteur | Rôle |
|--------|------|
| **SQL Server** | Persistance relationnelle |
| **Serveur Blazor** | Hébergement UI + circuits SignalR |
| **Service d'impression PDF** | QuestPDF pour factures |
| **Stockage navigateur** | `localStorage` pour contexte établissement national |
| **Futur bus national** | API d'échange inter-établissements (évolution) |

## 7.3 Matrice acteurs × modules

| Module | AdminNational | AdminLocal | Medecin | Infirmier | Administratif | Pharmacien |
|--------|:-------------:|:----------:|:-------:|:---------:|:-------------:|:----------:|
| BI | ✓ | ✓ | ○ | ○ | ○ | ○ |
| Patients / Admissions | ✓ | ✓ | ○ | ○ | ✓ | ○ |
| Consultation | ✓ | ✓ | ✓ | ○ | ○ | ○ |
| Hospitalisation | ✓ | ✓ | ✓ | ✓ | ○ | ○ |
| Facturation | ✓ | ✓ | ○ | ○ | ✓ | ○ |
| Régie | ✓ | ✓ | ○ | ○ | ✓ | ○ |
| Pharmacie | ✓ | ✓ | ○ | ○ | ○ | ✓ |
| ParkAuto | ✓ | ✓ | ○ | ○ | ✓ | ○ |

Légende : ✓ accès complet · ○ accès partiel ou lecture · vide = non autorisé par défaut (surcharge via `UserModules`).

---

# 8. Description détaillée des modules

## 8.1 Module Authentification & RBAC

**Objectif** : garantir que seuls les utilisateurs authentifiés accèdent aux fonctionnalités, selon leur rôle et leurs modules affectés.

**Fonctionnalités détaillées** :
- Page `/login` avec validation PBKDF2 via `AuthService`.
- Création de revendications (`Claims`) : `UserId`, `Role`, nom d'affichage.
- Middleware post-authentification limitant les requêtes HTTP des agents administratifs (`AgentHttpAccess`).
- Administration : création utilisateurs rattachés à `ServiceHospital`, `HospitalUnit`, `Etablissement`.
- Matrice `RoleModule` en seed : chaque rôle reçoit un sous-ensemble de modules.

**Entités** : `User`, `Role`, `Module`, `RoleModule`, `UserModule`, `LoginHistory`, `AuditLog`.

## 8.2 Module Tableau de bord / BI

**Objectif** : offrir une vue synthétique de l'activité (admissions du jour, lits occupés, encaissements, missions ambulance).

**Indicateurs envisagés** :
- Nombre d'admissions ouvertes / clôturées.
- Taux d'occupation lits par service.
- Chiffre d'affaires encaissé vs facturé.
- Missions ambulance en cours.

**Point d'entrée** : `/menu` (hub modules).

## 8.3 Module Gestion des patients

**Objectif** : constituer le référentiel patient par établissement avec extension nationale.

**Règles métier** :
- Unicité `(EtablissementId, Cin)`.
- IPP unique par établissement si renseigné.
- Partage : un établissement « propriétaire » du dossier peut autoriser la visibilité chez un autre établissement sans dupliquer l'enregistrement.

**Service** : `PatientService` — recherche locale et inter-établissements, badges « établissement étranger ».

## 8.4 Module Admissions

**Objectif** : formaliser l'entrée du patient dans le parcours de soins administratif et clinique.

**États** (`AdmissionStatus`) : Ouverte, En cours, Clôturée, etc.

**Types** (`TypeAdmission`) : pré-admission, complète, incomplète.

**Liens** :
- Vers consultations (`ConsultationStatus`).
- Vers hospitalisation (`HospitalStays`).
- Vers facturation (`Factures`, lignes séjour/pharmacie, avances).

**Service** : `AdmissionService`, `AdmissionRules`, `AdmissionFinancialTotalsSync`.

## 8.5 Module Dossier de consultation

**Objectif** : documenter l'acte consultatoire rattaché à une admission.

**Contenu** :
- Motif, examen clinique, diagnostic.
- Prescription médicamenteuse structurée.
- Demandes d'examens complémentaires.
- Demandes d'avis spécialisé inter-services.

**Service** : `DoctorConsultationService`.

## 8.6 Module Hospitalisation

**Objectif** : gérer le séjour physique du patient (lit, service, durée, soins).

**Sous-écrans** (routes dérivées automatiquement par `MenuService`) :
- Entrées / sorties, patients entrants/sortants.
- Transferts, lits disponibles, réservation.
- Vue par service : pancarte globale, patients hospitalisés/sortis.
- Prestations liées au séjour.

**Composants** : `HospitalStayListPanel`, `HospitalPancartePanel`, `HospitalMovementsPanel`, etc.

**Service** : `HospitalisationService`.

**Contrainte** : un seul séjour actif par combinaison `(EtablissementId, RoomCode, BedCode)` (index filtré SQL).

## 8.7 Module Bloc opératoire

**Objectif** : planifier interventions et produire comptes-rendus opératoires.

**Lien organisationnel** : service « Bloc Opératoire », unité « Bloc principal ».

## 8.8 Module Pharmacie

**Objectif** : gérer prescriptions ambulatoires et hospitalières, préparer délivrance.

**Entités** : `Prescription`, `PrescriptionItem`, `AdmissionPharmacyLine`, `HospitalPrescription`.

## 8.9 Module Facturation / Régie / Recouvrement

**Objectif** : traduire l'activité médicale en flux financiers traçables.

**Facturation** :
- Numéro facture unique par établissement.
- Lignes détaillées, synchronisation paiements (`FacturePaymentSync`).
- Export PDF (`FacturePdfRenderer`).

**Régie** :
- Encaissements multi-canaux.
- Transferts entre régisseurs.
- Versements bancaires (`RegieVersement`).
- Comptes caisse / banque référencés (`RegieCashRegisters`, `RegieBankAccounts`).

**Recouvrement** : suivi des impayés, relances, statuts créances.

**Services** : `FacturationService`, `AdmissionBillingService`, `RegieService`.

## 8.10 Module Planification RDV

**Objectif** : planifier consultations et actes programmés (unité Saa RDV).

## 8.11 Module Urgences

**Objectif** : traiter admissions non programmées avec priorisation clinique.

**Lien** : service « Urgences » (seed `ServiceHospital` id 7).

## 8.12 Module ParkAuto

**Objectif** : piloter flotte et missions de transport sanitaire.

**Types véhicules** : Ambulance, Administratif, Utilitaire.

**Lien hospitalier** : `VehicleMission` → `HospitalStay` pour transferts intra/inter-établissements.

**Services** : `VehicleService`, `VehicleMissionService`, `MaintenanceService`, `FuelService`.

---

# 9. Architecture générale du système

## 9.1 Principes architecturaux

1. **Modularité** : chaque domaine métier expose routes, composants Razor et services dédiés.
2. **Multi-établissement** : isolation logique des données par clé `EtablissementId`.
3. **Séparation des responsabilités** : UI ≠ logique métier ≠ accès données.
4. **Sécurité by design** : authentification avant autorisation ; filtrage systématique des requêtes.
5. **Évolutivité nationale** : modèle prêt pour fédération (voir §23).

## 9.2 Couches logiques

```
┌─────────────────────────────────────────────────────────────┐
│  COUCHE PRÉSENTATION (Blazor Server)                        │
│  Pages/, Components/, Layout/                                │
├─────────────────────────────────────────────────────────────┤
│  COUCHE SERVICES MÉTIER                                     │
│  Services/Auth, Patients, Admissions, Billing, etc.         │
├─────────────────────────────────────────────────────────────┤
│  COUCHE ACCÈS DONNÉES                                       │
│  ApplicationDbContext, EF Core, Migrations                  │
├─────────────────────────────────────────────────────────────┤
│  COUCHE PERSISTANCE                                         │
│  Microsoft SQL Server                                       │
└─────────────────────────────────────────────────────────────┘
```

## 9.3 Flux de communication inter-modules

Les modules ne s'appellent pas directement entre eux : ils **partagent le modèle de données** via les entités relationnelles :

- Une **admission** est le pivot central (`PatientAdmission`).
- La **consultation** référence l'admission.
- Le **séjour** (`HospitalStay`) référence l'admission et le patient.
- La **facture** référence l'admission et le patient.
- La **mission ambulance** peut référencer le séjour.

Ce patron **« Admission as Aggregate Hub »** garantit la cohérence transactionnelle et simplifie la traçabilité.

## 9.4 Déploiement logique (vue PFE)

```
┌──────────────┐     HTTPS      ┌─────────────────────────┐
│  Navigateur  │ ◄────────────► │  Serveur ASP.NET Core   │
│  (Blazor)    │   SignalR      │  + Blazor Server Host   │
└──────────────┘                └───────────┬─────────────┘
                                            │ EF Core
                                            ▼
                                ┌─────────────────────────┐
                                │  SQL Server             │
                                │  (base locale/nationale)│
                                └─────────────────────────┘
```

---

# 10. Architecture technique

## 10.1 Stack technologique

| Composant | Technologie | Version |
|-----------|-------------|---------|
| Runtime | .NET | 8.0 |
| UI | Blazor Server (Interactive Server) | 8.0 |
| ORM | Entity Framework Core | 8.0.15 |
| SGBD | SQL Server | 2019+ |
| PDF | QuestPDF | 2024.12.3 |
| Auth | Cookie Authentication | ASP.NET Core |

## 10.2 Structure du projet

```
SIH_ENOVA_PFE/
├── Components/          # Composants Razor réutilisables (Admin, Billing, Hospitalisation…)
├── Data/                # ApplicationDbContext
├── Migrations/          # Historique schéma EF
├── Models/              # Entités domaine
├── Pages/               # Routes Blazor (Mod/, Auth/, Menu/)
├── Services/            # Logique métier par domaine
├── Security/            # Politiques, accès agents
└── Program.cs           # Composition DI, pipeline HTTP, endpoints API
```

## 10.3 Injection de dépendances

Services enregistrés en **Scoped** (aligné sur le scope circuit Blazor) :

- `AuthService`, `PatientService`, `AdmissionService`
- `FacturationService`, `RegieService`, `HospitalisationService`
- `VehicleService`, `MenuService`, `CurrentEstablishmentService`

`IDbContextFactory<ApplicationDbContext>` pour créer des contextes courts et éviter les fuites sur opérations longues.

## 10.4 Rendu Blazor Server

- Composants interactifs serveur (`AddInteractiveServerComponents`).
- État UI conservé côté serveur (circuit).
- Endpoints REST minimaux pour login, PDF, profil (hors circuit complet).

## 10.5 Gestion des migrations

Approche **Code First** : chaque évolution du modèle génère une migration (`FacturationEnovaSchema`, `ParkAutoModule`, `VehicleMissionHospitalStayLink`, etc.).

---

# 11. Diagramme d'architecture globale

## 11.1 Vue conteneurs (PlantUML)

```plantuml
@startuml Architecture_Conteneurs_eSante_Maroc
!include https://raw.githubusercontent.com/plantuml-stdlib/C4-PlantUML/master/C4_Container.puml

title Architecture conteneurs — eSanté Maroc

Person(utilisateur, "Utilisateur hospitalier", "Médecin, infirmier, agent…")
Person(adminNat, "Admin National", "Supervision multi-établissements")

System_Boundary(sih, "eSanté Maroc — SIH National") {
    Container(blazor, "Application Blazor Server", ".NET 8", "UI + Services métier + Auth")
    ContainerDb(sql, "SQL Server", "Schéma relationnel multi-tenant")
}

Rel(utilisateur, blazor, "HTTPS + SignalR")
Rel(adminNat, blazor, "Sélection établissement contextuel")
Rel(blazor, sql, "EF Core", "TCP 1433")

@enduml
```

## 11.2 Vue composants internes (Mermaid)

```mermaid
flowchart TB
    subgraph Presentation["Couche Présentation"]
        Pages[Pages Blazor]
        Comp[Components Razor]
        Layout[Layouts / Sidebars]
    end

    subgraph Metier["Couche Métier"]
        AuthS[AuthService]
        PatS[PatientService]
        AdmS[AdmissionService]
        HosS[HospitalisationService]
        BillS[FacturationService / RegieService]
        ParkS[VehicleMissionService]
        MenuS[MenuService]
    end

    subgraph Donnees["Couche Données"]
        Ctx[ApplicationDbContext]
        EF[EF Core Migrations]
    end

    DB[(SQL Server)]

    Pages --> Comp
    Comp --> AuthS & PatS & AdmS & HosS & BillS & ParkS & MenuS
    AuthS & PatS & AdmS & HosS & BillS & ParkS & MenuS --> Ctx
    Ctx --> EF --> DB
```

## 11.3 Architecture nationale cible (hybride)

```mermaid
flowchart LR
    subgraph RegionA["Région Nord"]
        DB_TNG[(DB CHU Tanger)]
        APP_TNG[Instance SIH]
    end

    subgraph RegionE["Région Est"]
        DB_OUJ[(DB HP Oujda)]
        APP_OUJ[Instance SIH]
    end

    subgraph National["Hub National"]
        IDX[(Index Patients CIN)]
        AUTH[SSO / Annuaire établissements]
        BI[Entrepôt BI agrégé]
    end

    APP_TNG --> DB_TNG
    APP_OUJ --> DB_OUJ
    APP_TNG & APP_OUJ -.->|API synchronisation| IDX
    APP_TNG & APP_OUJ -.-> AUTH
    DB_TNG & DB_OUJ -.->|ETL nocturne| BI
```

*En PFE, la synchronisation est simulée par la coexistence multi-établissements dans une même base avec filtrage `EtablissementId` et table `PatientEstablishmentShare`.*

---

# 12. UML — Diagrammes de cas d'utilisation

## 12.1 Diagramme général (PlantUML)

```plantuml
@startuml UC_General_eSante_Maroc
left to right direction
skinparam packageStyle rectangle

actor "Admin National" as AN
actor "Admin Local" as AL
actor "Médecin" as MED
actor "Infirmier" as INF
actor "Agent Administratif" as ADM
actor "Pharmacien" as PHA

rectangle "eSanté Maroc" {
  usecase "S'authentifier" as UC1
  usecase "Gérer utilisateurs et rôles" as UC2
  usecase "Gérer patients" as UC3
  usecase "Rechercher patient national" as UC4
  usecase "Créer admission" as UC5
  usecase "Conduire consultation" as UC6
  usecase "Gérer hospitalisation" as UC7
  usecase "Facturer et encaisser" as UC8
  usecase "Gérer missions ambulance" as UC9
  usecase "Consulter tableau de bord" as UC10
}

AN --> UC1
AN --> UC2
AN --> UC4
AN --> UC10
AL --> UC1
AL --> UC2
AL --> UC3
MED --> UC1
MED --> UC6
MED --> UC7
INF --> UC1
INF --> UC7
ADM --> UC1
ADM --> UC3
ADM --> UC5
ADM --> UC8
PHA --> UC1
ADM --> UC9

UC3 ..> UC4 : <<extend>>
UC5 ..> UC3 : <<include>>
UC6 ..> UC5 : <<include>>
UC7 ..> UC5 : <<include>>
UC8 ..> UC5 : <<include>>
@enduml
```

## 12.2 Cas d'utilisation — Authentification

| UC | Nom | Acteur | Préconditions | Scénario principal | Postconditions |
|----|-----|--------|---------------|-------------------|----------------|
| UC-AUTH-01 | Se connecter | Tous | Compte actif | 1. Saisir identifiants 2. Valider anti-forgery 3. Vérifier PBKDF2 4. Émettre cookie 5. Journaliser connexion | Session ouverte |
| UC-AUTH-02 | Se déconnecter | Tous | Session active | 1. Invalider cookie 2. Purger session | Session fermée |

## 12.3 Cas d'utilisation — Patient national

| UC | Nom | Acteur | Scénario |
|----|-----|--------|----------|
| UC-PAT-01 | Rechercher par CIN | AdminNational, AdminLocal | Requête multi-établissements, affichage propriétaire vs étranger |
| UC-PAT-02 | Partager dossier | AdminLocal | Création `PatientEstablishmentShare` |

---

# 13. UML — Diagrammes de classes

## 13.1 Diagramme domaine — Cœur patient/admission (PlantUML)

```plantuml
@startuml Classes_Domaine_Patient
skinparam classAttributeIconSize 0

class Etablissement {
  +Id: int
  +Name: string
  +Code: string
  +City: string
}

class Patient {
  +Id: int
  +Ipp: string
  +Cin: string
  +FirstName: string
  +LastName: string
  +EtablissementId: int
}

class PatientEstablishmentShare {
  +Id: int
  +PatientId: int
  +EtablissementId: int
  +LinkedAt: DateTime
}

class PatientAdmission {
  +Id: int
  +AdmissionNumber: string
  +PatientId: int
  +EtablissementId: int
  +AdmissionStatus: string
  +TotalGlobal: decimal
}

class HospitalStay {
  +Id: int
  +RoomCode: string
  +BedCode: string
  +Status: string
  +PatientAdmissionId: int
}

class Consultation {
  +Id: int
  +PatientAdmissionId: int
  +DoctorId: int
}

class Facture {
  +Id: int
  +FactureNumber: string
  +TotalGlobal: decimal
}

Etablissement "1" -- "*" Patient : héberge >
Patient "1" -- "*" PatientAdmission
Patient "1" -- "*" PatientEstablishmentShare
Etablissement "1" -- "*" PatientEstablishmentShare : visible dans >
PatientAdmission "1" -- "*" HospitalStay
PatientAdmission "1" -- "*" Consultation
PatientAdmission "1" -- "*" Facture
@enduml
```

## 13.2 Diagramme sécurité — RBAC (PlantUML)

```plantuml
@startuml Classes_RBAC
class User {
  +Id: int
  +Username: string
  +RoleId: int
  +EtablissementId: int?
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
}

Role "1" -- "*" User
Role "1" -- "*" RoleModule
Module "1" -- "*" RoleModule
User "1" -- "*" UserModule
Module "1" -- "*" UserModule
@enduml
```

## 13.3 Diagramme ParkAuto (PlantUML)

```plantuml
@startuml Classes_ParkAuto
class Vehicle {
  +Matricule: string
  +Type: string
  +Status: string
}
class VehicleMission {
  +DriverName: string
  +Priority: string
  +Status: string
  +HospitalStayId: int?
}
class HospitalStay
class FuelLog
class VehicleMaintenance

Vehicle "1" -- "*" VehicleMission
HospitalStay "1" -- "*" VehicleMission
Vehicle "1" -- "*" FuelLog
Vehicle "1" -- "*" VehicleMaintenance
@enduml
```

---

# 14. UML — Diagrammes de séquence

## 14.1 Séquence — Authentification (PlantUML)

```plantuml
@startuml Seq_Authentification
actor Utilisateur
participant "Login.razor" as UI
participant "API /auth/login" as API
participant "AuthService" as Auth
database "SQL Server" as DB

Utilisateur -> UI : saisit identifiants
UI -> API : POST + anti-forgery token
API -> Auth : ValidateLoginAsync()
Auth -> DB : SELECT User + Role
DB --> Auth : User (PasswordHash)
Auth --> Auth : PasswordHasher.Verify (PBKDF2)
Auth --> API : LoginResult Success
API -> API : SignInAsync (ClaimsIdentity)
API -> DB : INSERT LoginHistory
API --> UI : { success: true, role }
UI --> Utilisateur : redirection /menu
@enduml
```

## 14.2 Séquence — Création admission (PlantUML)

```plantuml
@startuml Seq_Creation_Admission
actor Agent
participant "PatientAdmissionForm" as UI
participant "AdmissionService" as Svc
database DB

Agent -> UI : valider formulaire admission
UI -> Svc : CreateAdmissionAsync(model)
Svc -> DB : vérifier Patient + unicité numéro
Svc -> DB : INSERT PatientAdmission
Svc -> DB : INSERT AdmissionMovement (optionnel)
Svc --> UI : admission créée
UI --> Agent : confirmation + lien consultation
@enduml
```

## 14.3 Séquence — Facturation et PDF (PlantUML)

```plantuml
@startuml Seq_Facturation_PDF
actor Agent
participant "FacturationService" as Fac
participant "QuestPDF" as PDF
database DB

Agent -> Fac : GenerateFactureAsync(admissionId)
Fac -> DB : charger prestations + lignes séjour
Fac -> DB : INSERT Facture + FactureLines
Fac -> DB : UPDATE totaux admission
Agent -> Fac : TryGetFacturePdfAsync(id)
Fac -> PDF : rendu document
Fac --> Agent : fichier PDF
@enduml
```

## 14.4 Séquence — Mission ambulance liée au séjour

```plantuml
@startuml Seq_Mission_Ambulance
actor Logistique
participant "HospitalAmbulanceMissionModal" as UI
participant "VehicleMissionService" as Svc
database DB

Logistique -> UI : créer mission transfert
UI -> Svc : CreateMission(vehicleId, hospitalStayId)
Svc -> DB : INSERT VehicleMission
Svc -> DB : UPDATE Vehicle.Status = EnMission
Svc --> UI : mission enregistrée
@enduml
```

---

# 15. MERISE — MCD, MLD, MPD

## 15.1 MCD (Modèle Conceptuel de Données)

### 15.1.1 Règles d'agrégation MERISE

- **ETABLISSEMENT** : entité forte, identifiant `Code` unique (hors suppression logique).
- **PATIENT** : dépend fonctionnellement de l'établissement propriétaire ; identifié par `CIN` dans le périmètre établissement.
- **ADMISSION** : association PATIENT–ETABLISSEMENT avec attributs temporels et financiers.
- **SEJOUR** : spécialisation du séjour hospitalier liée à une admission.
- **PARTAGE_PATIENT** : association PATIENT–ETABLISSEMENT (cible) pour visibilité croisée.

### 15.1.2 Représentation textuelle du MCD

```
ETABLISSEMENT (Code, Nom, Ville, Type)
    │
    ├───< héberge >─── PATIENT (CIN, IPP, Nom, Prénom, DateNaissance, ...)
    │                      │
    │                      ├───< possède >─── ADMISSION (N°Admission, Statut, Type, Totaux...)
    │                      │                      │
    │                      │                      ├─── CONSULTATION (...)
    │                      │                      ├─── FACTURE (...)
    │                      │                      └─── SEJOUR_HOSPITALISATION (Chambre, Lit, Statut...)
    │                      │
    │                      └───< partagé vers >─── PARTAGE_ETABLISSEMENT (DateLien)
    │
    ├───< emploie >─── UTILISATEUR (Login, MotDePasseHash, Actif)
    │                      │
    │                      └─── ROLE ───< autorise >─── MODULE
    │
    └───< possède >─── VEHICULE ───< effectue >─── MISSION_VEHICULE
```

### 15.1.3 MCD PlantUML (notation entité-association)

```plantuml
@startuml MCD_MERISE_eSante
entity "ETABLISSEMENT" as ETAB {
  *code : Code
  nom : Nom
  ville : Ville
}

entity "PATIENT" as PAT {
  *cin : CIN
  ipp : IPP
  nom : Nom
  prenom : Prenom
}

entity "ADMISSION" as ADM {
  *num_admission : Numero
  statut : Statut
  type : TypeAdmission
}

entity "SEJOUR" as SEJ {
  chambre : Chambre
  lit : Lit
  statut : StatutSejour
}

entity "FACTURE" as FAC {
  num_facture : Numero
  total : Montant
}

relationship "heberge" as R1
relationship "concerne" as R2
relationship "produit" as R3

ETAB ||--|{ R1
R1 }o--|| PAT
PAT ||--|{ R2
R2 }o--|| ADM
ADM ||--o| SEJ
ADM ||--o{ FAC
@enduml
```

## 15.2 MLD (Modèle Logique de Données)

Transformation des associations en clés étrangères :

| Table | Clé primaire | Clés étrangères principales |
|-------|--------------|----------------------------|
| Etablissements | Id | — |
| Patients | Id | EtablissementId → Etablissements |
| PatientEstablishmentShares | Id | PatientId, EtablissementId |
| PatientAdmissions | Id | PatientId, EtablissementId, ServiceHospitalId, HospitalUnitId |
| HospitalStays | Id | PatientAdmissionId, PatientId, EtablissementId |
| Consultations | Id | PatientAdmissionId, DoctorId |
| Factures | Id | PatientAdmissionId, PatientId, EtablissementId |
| Encaissements | Id | FactureId?, PatientAdmissionId, PatientId |
| Users | Id | RoleId, EtablissementId?, ServiceHospitalId |
| RoleModules | (RoleId, ModuleId) | — |
| Vehicles | Id | EtablissementId |
| VehicleMissions | Id | VehicleId, HospitalStayId? |

### 15.2.1 Normalisation

- **3NF** respectée sur le cœur métier : pas de dépendances transitives sur les attributs des patients/admissions.
- Totaux financiers dénormalisés (`TotalGlobal`, `TotalPatient`) pour performance de reporting — recalculés par services de synchronisation (`AdmissionFinancialTotalsSync`).

## 15.3 MPD (Modèle Physique de Données)

### 15.3.1 SGBD et paramètres

- **SGBD** : Microsoft SQL Server.
- **Types décimaux** : `decimal(18,2)` pour montants ; `decimal(9,2)` pour poids/taille.
- **Index uniques** :
  - `Patients(EtablissementId, Cin)`
  - `PatientAdmissions(EtablissementId, AdmissionNumber)`
  - `Factures(EtablissementId, FactureNumber)`
  - `HospitalStays` : lit actif unique par établissement (index filtré).

### 15.3.2 Extrait SQL illustratif

```sql
CREATE TABLE Patients (
    Id INT IDENTITY PRIMARY KEY,
    Ipp NVARCHAR(40) NULL,
    Cin NVARCHAR(20) NOT NULL,
    FirstName NVARCHAR(80) NOT NULL,
    LastName NVARCHAR(80) NOT NULL,
    EtablissementId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    CONSTRAINT FK_Patients_Etab FOREIGN KEY (EtablissementId)
        REFERENCES Etablissements(Id)
);
CREATE UNIQUE INDEX IX_Patients_Etab_Cin
    ON Patients(EtablissementId, Cin);
```

### 15.3.3 Stratégie de suppression

- **Etablissements** : suppression logique (`IsDeleted`, `DeletedAt`).
- **Admissions / lignes détail** : cascade contrôlée sur entités enfants (diagnostics, documents).
- **Utilisateurs / rôles** : `Restrict` pour préserver l'intégrité historique.

---

# 16. Relations base de données et cardinalités

## 16.1 Tableau des cardinalités principales

| Relation | Cardinalité | Comportement suppression |
|--------|-------------|--------------------------|
| Etablissement → Patient | 1,N | Restrict |
| Patient → Admission | 1,N | Cascade |
| Patient → PatientEstablishmentShare | 1,N | Cascade |
| Admission → Consultation | 1,N | Restrict |
| Admission → HospitalStay | 1,N | Restrict |
| Admission → Facture | 1,N | Restrict |
| HospitalStay → HospitalStayMovement | 1,N | Cascade |
| HospitalStay → DischargeSummary | 1,1 | Cascade |
| Facture → FactureLine | 1,N | Cascade |
| Facture → Encaissement | 1,N | Restrict |
| Role → User | 1,N | Restrict |
| Role ↔ Module (RoleModule) | N,N | Cascade |
| User ↔ Module (UserModule) | N,N | Cascade |
| Vehicle → VehicleMission | 1,N | Cascade |
| HospitalStay → VehicleMission | 1,N | SetNull |

## 16.2 Schéma relationnel simplifié (Mermaid ER)

```mermaid
erDiagram
    ETABLISSEMENT ||--o{ PATIENT : heberge
    ETABLISSEMENT ||--o{ USER : emploie
    PATIENT ||--o{ PATIENT_ADMISSION : concerne
    PATIENT ||--o{ PATIENT_ESTABLISHMENT_SHARE : partage
    PATIENT_ADMISSION ||--o{ CONSULTATION : inclut
    PATIENT_ADMISSION ||--o{ HOSPITAL_STAY : genere
    PATIENT_ADMISSION ||--o{ FACTURE : facture
    HOSPITAL_STAY ||--o{ VEHICLE_MISSION : transporte
    FACTURE ||--o{ ENCAISSEMENT : regle
    ROLE ||--o{ USER : possede
    ROLE }o--o{ MODULE : autorise
```

---

# 17. Workflow patient global

## 17.1 Description narrative

Le **cycle de vie patient** dans eSanté Maroc débute par l'**identification** (création ou recherche), se poursuit par l'**admission** (point d'entrée administratif), puis se décline selon la voie de soins : **consultation ambulatoire**, **hospitalisation**, **urgence**, ou **acte programmé** (bloc, RDV). La clôture du parcours passe par la **sortie** (médicale et administrative) et la **facturation / recouvrement**.

## 17.2 Diagramme d'activité (Mermaid)

```mermaid
stateDiagram-v2
    [*] --> Identification
    Identification --> RechercheNationale : CIN connu ailleurs
    RechercheNationale --> PartageDossier : établissement cible
    Identification --> CreationPatient : nouveau dossier
    PartageDossier --> Admission
    CreationPatient --> Admission

    Admission --> PreAdmission : pré-admission
    Admission --> AdmissionComplete : complète
    Admission --> AdmissionIncomplete : incomplète

    AdmissionComplete --> Consultation
    AdmissionComplete --> Hospitalisation
    AdmissionComplete --> Urgence

    Consultation --> Prescription
    Prescription --> Pharmacie

    Hospitalisation --> SortieMedicale
    SortieMedicale --> CompteRenduSortie

    Admission --> Facturation
    Facturation --> Encaissement
    Encaissement --> Recouvrement : impayé
    Encaissement --> Cloture : soldé
    Cloture --> [*]
```

## 17.3 Points de contrôle qualité

1. Vérification unicité CIN avant création.
2. Vérification droits module avant accès dossier.
3. Cohérence statut admission vs présence séjour actif.
4. Synchronisation totaux financiers après chaque prestation.

---

# 18. Workflow hospitalisation

## 18.1 Étapes détaillées

| Étape | Acteur | Action système | Entités impactées |
|-------|--------|----------------|-------------------|
| 1 | Agent | Admission créée | `PatientAdmission` |
| 2 | Médecin | Indication hospitalisation | Admission mise à jour |
| 3 | Infirmier | Attribution lit/chambre | `HospitalStay` (Status=Active) |
| 4 | Médecin/Infirmier | Prescriptions, observations | `HospitalPrescription`, `HospitalObservation` |
| 5 | Médecin | Transfert service | `HospitalStayMovement` |
| 6 | Logistique | Mission ambulance (si besoin) | `VehicleMission` |
| 7 | Médecin | Sortie + CRH | `HospitalDischargeSummary`, Status=Discharged |
| 8 | Agent | Facturation séjour | `AdmissionStayLine`, `Facture` |

## 18.2 Règle d'unicité lit

Un lit donné (`RoomCode`, `BedCode`) ne peut accueillir qu'**un seul séjour actif** par établissement — garantie par index unique filtré en base.

## 18.3 Diagramme (PlantUML activité)

```plantuml
@startuml Workflow_Hospitalisation
start
:Admission validée;
:Création HospitalStay (Active);
repeat
  :Soins + observations;
  if (Transfert service ?) then (oui)
    :HospitalStayMovement;
  endif
repeat while (Patient hospitalisé ?)
:Sortie médicale;
:HospitalDischargeSummary;
:Clôture séjour (Discharged);
:Facturation lignes séjour;
stop
@enduml
```

---

# 19. Workflow facturation

## 19.1 Chaîne financière

```
Prestations (catalogue) → Lignes admission (actes, séjour, pharmacie)
        → Calcul totaux (patient / organisme / global)
                → Génération Facture (+ lignes PDF)
                        → Encaissement (multi-mode)
                                → Transfert régisseur / Versement banque
                                        → Recouvrement si solde impayé
```

## 19.2 Avances et remboursements

- **Avance** (`AdmissionAdvance`) : acompte patient avant facture définitive, lié optionnellement à un encaissement.
- **Remboursement** (`AdmissionRefund`) : trop-perçu ou annulation partielle.

## 19.3 Statuts

| Entité | Statuts typiques |
|--------|------------------|
| Admission | `PaymentStatus` : Non facturé, Partiel, Soldé |
| Facture | Brouillon, Validée, Annulée (via `FactureStatuses`) |
| Encaissement | Enregistré, Transféré, Annulé |
| Mission régie | Transfert en attente / reçu |

## 19.4 Diagramme (Mermaid)

```mermaid
flowchart TD
    A[Prestations saisies] --> B{Forfait appliqué?}
    B -->|Oui| C[Facturation séjour uniquement]
    B -->|Non| D[Actes + séjour + pharmacie]
    C --> E[Génération Facture]
    D --> E
    E --> F[Encaissement régie]
    F --> G{Solde = 0?}
    G -->|Oui| H[Clôture admission]
    G -->|Non| I[Recouvrement]
    F --> J[Versement bancaire]
```

---

# 20. Workflow ParkAuto / ambulance

## 20.1 Objectif opérationnel

Assurer la **traçabilité des transports** (ambulance SMUR, transferts inter-établissements, missions logistiques) et la **disponibilité de la flotte**.

## 20.2 Cycle de vie mission

| Statut | Description |
|--------|-------------|
| Planifiée | Mission créée, véhicule réservé |
| En cours | Départ enregistré, kilométrage départ |
| Terminée | Retour, kilométrage arrivée |
| Annulée | Mission annulée |

## 20.3 Lien avec hospitalisation

Lors d'un transfert patient, `VehicleMission.HospitalStayId` référence le séjour concerné — permettant au dossier hospitalier d'afficher l'historique transport.

## 20.4 Diagramme (Mermaid)

```mermaid
sequenceDiagram
    participant Med as Médecin
    participant Log as Logistique
    participant SIH as eSanté Maroc
    participant Veh as Flotte

    Med->>SIH: Demande transfert (séjour actif)
    Log->>SIH: Affecter ambulance disponible
    SIH->>Veh: Statut = EnMission
    Log->>SIH: Départ (km, heure)
    Log->>SIH: Arrivée (km, heure)
    SIH->>Veh: Statut = Disponible
```

## 20.5 Maintenance et carburant

- **Maintenance** : planification préventive, coûts, fournisseur.
- **FuelLog** : consommation, station, lien kilométrage pour reporting coût/km.

---

# 21. Architecture de sécurité

## 21.1 Défense en profondeur

| Couche | Mécanisme |
|--------|-----------|
| Transport | HTTPS, HSTS (production) |
| Authentification | Cookie sécurisé, expiration 8 h glissante |
| Autorisation | RBAC + modules utilisateur |
| Données | Filtrage `EtablissementId`, partages explicites |
| Application | Anti-forgery, validation entrées |
| Audit | LoginHistory, AuditLog |

## 21.2 Modèle de menaces (extrait STRIDE)

| Menace | Mitigation |
|--------|------------|
| Usurpation session | Cookie auth, logout explicite |
| Élévation privilège | Vérification rôle + modules à chaque navigation |
| Accès données autre établissement | Scope requêtes EF + partage contrôlé |
| Injection SQL | EF Core paramétré |
| CSRF | Anti-forgery tokens |

## 21.3 Diagramme sécurité (Mermaid)

```mermaid
flowchart LR
    U[Utilisateur] -->|HTTPS| GW[ASP.NET Core Pipeline]
    GW --> AuthN[Authentication Cookie]
    AuthN --> AuthZ[Authorization + AgentHttpAccess]
    AuthZ --> App[Blazor + Services]
    App --> DB[(SQL Server)]
    App --> Audit[LoginHistory / AuditLog]
```

---

# 22. Authentification et RBAC

## 22.1 Processus d'authentification

1. L'utilisateur accède à `/login`.
2. Le client obtient un jeton anti-forgery (`/auth/antiforgery`).
3. POST `/auth/login` avec identifiants.
4. `AuthService.ValidateLoginAsync` charge l'utilisateur et vérifie le hash **PBKDF2** (`PasswordHasher.Verify`).
5. En cas de succès, création d'un `ClaimsPrincipal` (UserId, Role, nom).
6. `SignInAsync` émet le cookie d'authentification.
7. Enregistrement best-effort dans `LoginHistories`.

## 22.2 Modèle RBAC

**Rôles seed** (référence implémentation) :

| Id | Rôle | Périmètre typique |
|----|------|-------------------|
| 1 | AdminLocal | Administration établissement |
| 2 | Administratif | Admissions, facturation, régies |
| 3 | Medecin | Consultations, hospitalisation médicale |
| 4 | InfirmierChef | Supervision soins |
| 5 | Infirmier | Soins, observations |
| 6 | AdminNational | Tous établissements, sélection contexte |
| 7 | Pharmacien | Module pharmacie |

## 22.3 Autorisation fine par module

- Table **RoleModules** : droits par défaut du rôle.
- Table **UserModules** : surcharges individuelles.
- `MenuService.GetModulesForUserAsync` : union des modules effectifs.
- `GetAllowedRoutesForUserAsync` : expansion des sous-routes (hospitalisation, facturation).

## 22.4 Restrictions agents administratifs

Le middleware `AgentHttpAccess` limite les requêtes HTTP des comptes « agent » aux chemins explicitement autorisés — réduction de la surface d'attaque pour des comptes de saisie.

## 22.5 Admin National et contexte établissement

`CurrentEstablishmentService` persiste l'établissement sélectionné en `localStorage` (`sih_sa_current_etab_id_v1`). Les services métier utilisent cet identifiant pour filtrer les données lorsque `User.EtablissementId` est null.

---

# 23. Interopérabilité nationale

## 23.1 Problème adressé

Permettre à un professionnel autorisé de **retrouver un patient** traité dans un autre hôpital marocain et d'**initier un parcours** sans recréer un doublon.

## 23.2 Stratégie « centralisé + local »

### 23.2.1 Niveau local (établissement)

- Chaque patient possède un **établissement propriétaire** (`Patient.EtablissementId`).
- Les données cliniques et financières détaillées restent **rattachées à l'établissement de saisie** (`PatientAdmission.EtablissementId`).

### 23.2.2 Niveau national (logique applicative PFE)

- Recherche **inter-établissements** par critères d'identité (CIN prioritaire).
- Mécanisme de **partage** : `PatientEstablishmentShare` accorde la visibilité du dossier propriétaire dans un établissement tiers **sans duplication** de l'enregistrement patient.
- Compte **AdminNational** : navigation multi-sites via sélecteur d'établissement.

### 23.2.3 Évolution cible (production nationale)

| Composant | Rôle |
|-----------|------|
| Annuaire national des établissements | Synchronisation des `Etablissement` |
| Index patient CIN | Référentiel léger (identité + établissement propriétaire) |
| API FHIR Patient/Encounter | Échange standardisé |
| Réplication régionale | Bases SQL par région, consolidation BI |

```plantuml
@startuml Interoperabilite_Nationale
cloud "Hub National eSanté" {
  [Index CIN]
  [API Interop]
}
node "HP Oujda" {
  database "DB Oujda"
}
node "CHU Tanger" {
  database "DB Tanger"
}
[API Interop] <---> DB_Oujda : sync
[API Interop] <---> DB_Tanger : sync
[Index CIN] <-- [API Interop] : identité
@enduml
```

## 23.4 Garanties de confidentialité

- Pas de lecture inter-établissement sans **profil autorisé** ou **partage explicite**.
- Badge « établissement étranger » en UI pour éviter les confusions.
- Traçabilité du partage (`LinkedAt`, `LinkedByUserId`).

---

# 24. Avantages du système proposé

## 24.1 Avantages cliniques

- Continuité des soins lors des transferts inter-régionaux.
- Accès aux antécédents, allergies et traitements en cours.
- Réduction des erreurs médicamenteuses.

## 24.2 Avantages administratifs

- Dossier patient unique par établissement propriétaire.
- Admissions numérotées et traçables.
- Facturation alignée sur les prestations réellement saisies.

## 24.3 Avantages financiers

- Visibilité encaissements / versements / recouvrement.
- PDF factures standardisés.
- Meilleur suivi des avances et remboursements.

## 24.4 Avantages techniques

- Stack Microsoft moderne et maintenable.
- Modularité : déploiement progressif par module.
- Migrations versionnées, environnement reproductible.

## 24.5 Avantages stratégiques nationaux

- Homogénéisation des processus entre CHU et HP.
- Capacité de reporting national (BI).
- Base pour conformité futures (interopérabilité FHIR, téléservices).

---

# 25. Comparaison avec les SIH traditionnels

| Critère | SIH traditionnel isolé | eSanté Maroc |
|---------|------------------------|--------------|
| Architecture | Monolithe local propriétaire | Modulaire, multi-établissement |
| Patient | Dossier local dupliqué | IPP local + partage national CIN |
| Interopérabilité | Export papier / fichier | Partage structuré + recherche nationale |
| Sécurité | Comptes locaux hétérogènes | RBAC unifié, audit centralisable |
| Facturation | Souvent découplée du séjour | Admission hub, forfait, avances |
| Transport sanitaire | Non intégré | ParkAuto lié au séjour |
| Évolutivité | Mise à jour lourde par site | Modules activables, migrations EF |
| Coût de duplication | Élevé (N systèmes) | Mutualisation logicielle |

---

# 26. Conclusion

Le projet **eSanté Maroc** répond à une problématique structurelle du système de santé marocain : la **fragmentation des SIH** et ses conséquences sur la qualité des soins, l'efficacité administrative et la gouvernance nationale. La solution proposée — matérialisée par **SIH_ENOVA_PFE** — démontre la faisabilité d'une plateforme **unifiée**, **sécurisée** et **modulaire**, fondée sur **ASP.NET Core Blazor Server**, **EF Core** et **SQL Server**.

Les choix architecturaux clés — **multi-tenant par établissement**, **admission comme pivot métier**, **partage patient contrôlé**, **RBAC par modules** — constituent un socle crédible pour une généralisation nationale. Les workflows patient, hospitalisation, facturation et transport sanitaire ont été modélisés de manière exhaustive (UML, MERISE, diagrammes d'activité) et alignés sur l'implémentation réelle.

Les perspectives d'évolution portent sur la **fédération régionale des bases**, l'**API nationale FHIR**, la **signature électronique** des documents cliniques et le renforcement du **pilotage BI** ministériel. Le présent document de conception constitue le référentiel technique et fonctionnel du PFE, habilitant la soutenance académique et la poursuite du déploiement opérationnel.

---

## Annexes

### Annexe A — Jeu de données de démonstration (seed)

| Établissement | Code | Ville |
|---------------|------|-------|
| HP Oujda | HP_OUJDA | Oujda |
| CHU Tanger | CHU_TNG | Tanger |
| Hôpital Rabat | H_RABAT | Rabat |
| CHU Fès | CHU_FES | Fès |

### Annexe B — Références bibliographiques

- MERISE — Schéma directeur des systèmes d'information.
- UML 2.5 — OMG Specification.
- Microsoft Documentation — ASP.NET Core Blazor, EF Core 8.
- HL7 FHIR R4 — Patient, Encounter (perspective interopérabilité).

### Annexe C — Glossaire

| Terme | Définition |
|-------|------------|
| **SIH** | Système d'Information Hospitalier |
| **IPP** | Identifiant Patient Permanent (par établissement) |
| **CIN** | Carte d'Identité Nationale |
| **RBAC** | Contrôle d'accès basé sur les rôles |
| **PEC** | Prise En Charge (organisme payeur) |
| **CRH** | Compte-Rendu d'Hospitalisation |
| **SAA** | Service Administratif et d'Accueil |
| **SMUR** | Service Mobile d'Urgence et de Réanimation |

---

*Document généré pour le PFE eSanté Maroc — Conception alignée sur l'implémentation SIH_ENOVA_PFE.*
