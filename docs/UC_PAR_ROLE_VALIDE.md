# Cas d'utilisation par rôle — eSanté Maroc (SIH_ENOVA_PFE)

**Version :** Mai 2026 — aligné sur `Rbac.cs`, `AgentHttpAccess.cs`, `HospitalOrgLabels`, `[Authorize]` des pages, `ConsultationInterEtabTransferService`, `AuthDataBootstrap.EnsureRoleModulesAsync`.

**Légende :**
- Chaque diagramme = **un acteur métier** ; le **gestionnaire Parc Auto** est un profil isolé (module dédié).
- Les UC listés respectent **`[Authorize]`** + restrictions **HTTP** (`AgentHttpAccess`) + règles **service** quand elles restreignent plus que les pages.
- **Menu** : les non-admins voient les tuiles selon `UserModules` actifs (sous-ensemble des modules `RoleModules` seed).
- **AideSoignant** : rôle seed pour accompagnant transfert — **pas de portail** (hors périmètre UC par rôle connecté).

---

## 0. Diagrammes UC pour le rapport PFE (recommandé)

> **Fichier rapport :** [`UC_Rapport_PFE.puml`](UC_Rapport_PFE.puml) + guide [`UC_RAPPORT_GUIDE.md`](UC_RAPPORT_GUIDE.md)  
> **8 figures** numérotées, une par chapitre — **lisibles**, sans spaghetti.

| Figure | Diagramme PlantUML | Chapitre rapport |
|--------|-------------------|------------------|
| 1 | `UC_Rapport_Fig01_Vue_Ensemble` | Vue d’ensemble du SIH |
| 2 | `UC_Rapport_Fig02_Hierarchie_Roles` | Acteurs et rôles |
| 3 | `UC_Rapport_Fig03_Accueil_Facturation` | Module accueil (SAA) |
| 4 | `UC_Rapport_Fig04_DMC_Transfert` | DMC + transfert |
| 5 | `UC_Rapport_Fig05_Hospitalisation` | Hospitalisation |
| 6 | `UC_Rapport_Fig06_Regie_ParcAuto` | Régie + Parc Auto |
| 7 | `UC_Rapport_Fig07_Administration` | Administration |
| 8 | `UC_Rapport_Fig08_Circuit_Transfert` | Circuit transfert |

### Soutenance / annexe rapide

> **Fichier :** [`UC_Global_eSante_Maroc.puml`](UC_Global_eSante_Maroc.puml)  
> | `UC_Global_Vue_Jury` | 1 slide synthèse |
> | `UC_Global_Lisible` | Vue couloirs (tous rôles) |
> | `UC_Global_Complet` | Inventaire texte — **pas en PNG** |
>
> **Hors périmètre jury** : pharmacie / pharmacien (voir §9 technique).

### Hiérarchie des rôles (héritage)

| Rôle spécialisé | Hérite de | Ajoute (fonctions propres) |
|-----------------|-----------|----------------------------|
| **Infirmier chef** | Infirmier | Entrées/sorties, chambres/lits, mouvements, sortie administrative |
| **Admin local** | Tous les rôles métier (supervision) | Gestion utilisateurs, rôles et modules du HP |
| **Admin national** | Admin local | Référentiel établissements, admins locaux, sélection HP |

### Circuit transfert inter-établissement

```mermaid
flowchart LR
  M[Médecin prescrit] --> PA1[Parc Auto : ambulance + mission]
  PA1 --> PA2[Parc Auto : notification marquer lu]
  PA2 --> ADM[Agent saisie : admin transfert à la sortie]
  ADM -.->|optionnel si accompagnant| ADM2[Admin à l'arrivée]
```

### Inventaire UC global (`UC_Global_Complet`)

| Module | UC | Libellé |
|--------|-----|---------|
| Connexion | UC01–UC02 | Connexion, menu modules |
| Accueil SAA | UC10–UC18 | Patient, admission, prestations, facturation, admin transfert sortie/optionnel |
| DMC | UC20–UC29 | Consultation, ordonnance, transfert prescrit, CRH |
| Soins infirmiers | UC30–UC32 | Dossier hospitalisé, pancarte, soins |
| Org. hospitalisation | UC40–UC43 | Entrées/sorties, lits, mouvements, sortie admin |
| Régie | UC50–UC54 | Encaissement, caisses, remboursements, versements |
| Parc Auto | UC60–UC67 | Flotte, missions, transferts, notifications |
| Transfert | UC70–UC72 | Prescription → transport → marquer lu |
| Administration | UC80–UC84 | Users HP, supervision, établissements nationaux |

### Diagramme global (extrait — copier le fichier complet pour PlantUML)

```plantuml
@startuml UC_Global_eSante_Maroc
left to right direction
skinparam packageStyle rectangle
skinparam actorStyle awesome

actor "Infirmier" as INF
actor "Infirmier chef" as IC
IC -up-|> INF

actor "Médecin" as MED
actor "Agent de saisie" as SAA
actor "Régisseur" as REG
actor "Gestionnaire\nParc Auto" as GPA

actor "Admin local" as AL
actor "Admin national" as AN
AN -up-|> AL

rectangle "SIH eSanté Maroc" {
  package "Transfert inter-établissement" {
    usecase "① Prescrire\n(médecin)" as C1
    usecase "② Organiser transport\n(Parc Auto)" as C2
    usecase "③ Réceptionner\n(accueil)" as C3
  }
  ' … voir UC_Global_eSante_Maroc.puml pour les 9 packages complets
}

MED --> C1
GPA --> C2
SAA --> C3
C1 ..> C2 : <<include>>
C2 ..> C3 : <<include>>
@enduml
```

> **Rapport Word :** exporter les 8 figures depuis **`UC_Rapport_PFE.puml`** (voir `UC_RAPPORT_GUIDE.md`).  
> **Soutenance :** `UC_Global_Vue_Jury` ou `UC_Global_Lisible` dans `UC_Global_eSante_Maroc.puml`.

---

## 1. Admin national (`AdminNational`)

> **Gouvernance SIH national** + accès à **tous les modules** sur tout établissement sélectionné.  
> Seul rôle habilité à gérer le référentiel des établissements et les admins locaux.

```plantuml
@startuml UC_Role_AdminNational
left to right direction
skinparam packageStyle rectangle
actor "Admin national" as ACT

rectangle "SIH eSanté Maroc" {

  usecase "Se connecter\nau SIH" as UC01

  package "Gouvernance nationale" {
    usecase "Gérer le référentiel\ndes établissements" as UC10
    usecase "Gérer les administrateurs\nlocaux" as UC11
    usecase "Sélectionner un établissement\net gérer les utilisateurs" as UC12
  }

  package "Accès opérationnel — tous modules" {
    usecase "Patients, admissions\n& facturation" as UC20
    usecase "Consultation\n& hospitalisation" as UC21
    usecase "Régie & recouvrement" as UC22
    usecase "Parc Auto\n& transferts inter-étab." as UC23
  }
}

ACT --> UC01
ACT --> UC10
ACT --> UC11
ACT --> UC12
ACT --> UC20
ACT --> UC21
ACT --> UC22
ACT --> UC23

UC12 ..> UC20 : <<extend>>
UC10 ..> UC11 : <<extend>>

note bottom
  L'admin national **pilote le SIH à l'échelle du pays** :
  référentiel des hôpitaux, création des admins locaux,
  puis intervention sur n'importe quel établissement sélectionné.

  Accès **complet** à tous les parcours métier (supervision,
  paramétrage, dépannage) une fois l'établissement choisi.

  **Exclusif** : gouvernance nationale (établissements + admins locaux).
  L'admin local ne dispose pas de ce périmètre.
end note
@enduml
```

---

## 2. Admin local (`AdminLocal`)

> **Gouvernance de son établissement** + accès à **tous les modules** du HP.  
> **Hors périmètre** : référentiel national des établissements et comptes AdminLocal nationaux.

```plantuml
@startuml UC_Role_AdminLocal
left to right direction
skinparam packageStyle rectangle
actor "Admin local" as ACT

rectangle "SIH eSanté Maroc" {

  usecase "Se connecter\nau SIH" as UC01

  package "Administration de l'établissement" {
    usecase "Gérer les utilisateurs,\nrôles et modules" as UC10
  }

  package "Accès opérationnel — tous modules HP" {
    usecase "Patients, admissions\n& facturation" as UC20
    usecase "Consultation\n& hospitalisation" as UC21
    usecase "Régie & recouvrement" as UC22
    usecase "Parc Auto\n& transferts inter-étab." as UC23
  }
}

ACT --> UC01
ACT --> UC10
ACT --> UC20
ACT --> UC21
ACT --> UC22
ACT --> UC23

UC10 ..> UC20 : <<extend>>

note bottom
  L'admin local **pilote son hôpital** : création des comptes
  (médecins, infirmiers, SAA, régisseur…) et accès
  à l'ensemble des parcours métier pour supervision ou dépannage.

  **Hors de son rôle** : gérer le référentiel national des
  établissements et créer d'autres admins locaux (Admin national).

  Périmètre strictement limité à **son établissement**.
end note
@enduml
```

---

## 3. Agent de saisie (`Administratif` — unité SAA)

> Profil portail **AgentSaisie** : accueil, identité patient, admissions, facturation.  
> **Transfert entrant** : règlement administratif **obligatoire à la sortie** du patient ; **optionnel à l'arrivée** si un accompagnant règle avec l'agent de saisie.  
> **Hors périmètre** : régie (encaissement), notification Parc Auto, prescription médicale.

```plantuml
@startuml UC_Role_AgentDeSaisie
left to right direction
skinparam packageStyle rectangle
actor "Agent de saisie\n(SAA — accueil)" as ACT

rectangle "SIH eSanté Maroc" {

  usecase "Se connecter\nau SIH" as UC01

  package "Accueil & dossier patient" {
    usecase "Enregistrer\nun nouveau patient" as UC10
    usecase "Rechercher et consulter\nune fiche patient" as UC11
    usecase "Retrouver un patient\nd'un autre établissement" as UC12
  }

  package "Admissions & facturation" {
    usecase "Ouvrir ou créer\nune admission" as UC20
    usecase "Saisir prestations\net actes facturables" as UC21
    usecase "Suivre le dossier\nde facturation" as UC22
  }

}

ACT --> UC01
ACT --> UC10
ACT --> UC11
ACT --> UC20
ACT --> UC21
ACT --> UC22

UC11 ..> UC12 : <<extend>>
UC11 ..> UC20 : <<extend>>
UC20 ..> UC21 : <<include>>
UC20 ..> UC22 : <<include>>

note bottom
  L'agent de saisie assure le **parcours administratif** à l'accueil :
  identité, admission, actes à facturer.

  **Transfert entrant** : l'administratif n'est pas obligatoire à l'arrivée ;
  **obligatoire à la sortie** (ou optionnel à l'arrivée via **accompagnant**).

  **Ensuite** : encaissement → **régisseur** ; consultation → **médecin**.

  **Hors de son rôle** : caisse, notification Parc Auto, accueil clinique urgences,
  affectation ambulance.
end note
@enduml
```

---

## 4. Gestionnaire Parc Auto (`Parc Automobile` — rôle isolé)

> Profil dédié au **module Parc Automobile** : flotte, missions, logistique ambulance et affectation des transferts prescrits.  
> **Hors périmètre** : accueil patient, consultation, facturation, caisse.

```plantuml
@startuml UC_Role_GestionnaireParcAuto
left to right direction
skinparam packageStyle rectangle
actor "Gestionnaire\nParc Auto" as ACT

rectangle "SIH eSanté Maroc" {

  usecase "Se connecter\nau SIH" as UC01

  package "Parc automobile" {
    usecase "Piloter la flotte\n(tableau de bord)" as UC10
    usecase "Gérer les véhicules\nambulance" as UC11
    usecase "Organiser les missions\nambulance" as UC12
    usecase "Suivre maintenance\net carburant" as UC13
  }

  package "Transferts — logistique" {
    usecase "Consulter notifications\nde transfert" as UC20
    usecase "Marquer la notification\ncomme lue" as UC23
    usecase "Affecter véhicule\net chauffeur" as UC21
    usecase "Suivre et clôturer\nla mission de transport" as UC22
  }
}

ACT --> UC01
ACT --> UC10
ACT --> UC11
ACT --> UC12
ACT --> UC13
ACT --> UC20
ACT --> UC23
ACT --> UC21
ACT --> UC22

UC10 ..> UC20 : <<extend>>
UC20 ..> UC23 : <<extend>>
UC11 ..> UC12 : <<extend>>
UC12 ..> UC13 : <<extend>>
UC20 ..> UC21 : <<include>>
UC21 ..> UC22 : <<include>>

note bottom
  **Rôle isolé — logistique uniquement** : véhicules, missions,
  affectation ambulance. **Pas d'accueil patient** à l'arrivée.

  **Chaîne transfert** : médecin prescrit → gestionnaire Parc Auto
  affecte et suit le transport → **gestionnaire Parc Auto** traite la
  notification (« marquer lu ») et alerte **oralement** le service concerné.

  **Hors de son rôle** : prescription médicale, accueil clinique du patient,
  admissions courantes, facturation, caisse.
end note
@enduml
```

---

## 5. Régisseur (`Regisseur` — guichet SAA)

> Profil portail **Régie** : encaissements au guichet, mouvements de caisse, remboursements et versements.  
> **Hors périmètre** : admissions, dossier patient, consultation, hospitalisation, Parc Auto.

```plantuml
@startuml UC_Role_Regisseur
left to right direction
skinparam packageStyle rectangle
actor "Régisseur\n(guichet SAA)" as ACT

rectangle "SIH eSanté Maroc" {

  usecase "Se connecter\nau SIH" as UC01

  package "Régie — guichet" {
    usecase "Encaisser une facture\nou une avance patient" as UC10
    usecase "Transférer des fonds\nentre caisses" as UC11
    usecase "Réceptionner un transfert\nde caisse" as UC12
    usecase "Traiter un remboursement\npatient" as UC13
    usecase "Enregistrer un versement\nen banque" as UC14
  }

  package "Facturation (consultation)" {
    usecase "Consulter le dossier\nde facturation d'une admission" as UC20
  }
}

ACT --> UC01
ACT --> UC10
ACT --> UC11
ACT --> UC12
ACT --> UC13
ACT --> UC14
ACT --> UC20

UC10 ..> UC20 : <<extend>>
UC11 ..> UC12 : <<extend>>

note bottom
  Le régisseur tient la **caisse** : encaissement, transferts internes,
  remboursements et versements bancaires.

  **En amont** : l'agent de saisie prépare le dossier et les actes ;
  la génération de la facture relève de l'**administration** du HP.

  **Hors de son rôle** : créer patient ou admission, saisir prestations,
  consultation médicale, hospitalisation, Parc Auto, recouvrement (module placeholder).
end note
@enduml
```

---

## 6. Médecin (`Medecin`)

```plantuml
@startuml UC_Role_Medecin
left to right direction
skinparam packageStyle rectangle
actor "Médecin" as ACT

rectangle "SIH eSanté Maroc" {

  usecase "Se connecter\nau SIH" as UC01

  package "Dossier médical de consultation" {
    usecase "Consulter les patients\ndu jour" as UC10
    usecase "Examiner le patient\n(motif, antécédents, diagnostic)" as UC11
    usecase "Rédiger ordonnance,\ndemandes d'examens\nou avis spécialisés" as UC12
    usecase "Demander un transfert\nvers un autre établissement" as UC13
    usecase "Modifier une demande\nde transfert" as UC14
    usecase "Imprimer ordonnance\nou fiche de transfert" as UC15
  }

  package "Hospitalisation" {
    usecase "Consulter le dossier\nd'un patient hospitalisé" as UC20
    usecase "Saisir des observations\ncliniques" as UC21
    usecase "Prescrire les soins\nà apporter au patient" as UC22
    usecase "Rédiger et valider\nle CRH de sortie" as UC23
  }
}

ACT --> UC01
ACT --> UC10
ACT --> UC11
ACT --> UC12
ACT --> UC13
ACT --> UC20
ACT --> UC21
ACT --> UC22
ACT --> UC23

UC10 ..> UC11 : <<include>>
UC11 ..> UC12 : <<extend>>
UC11 ..> UC13 : <<extend>>
UC13 ..> UC14 : <<extend>>
UC12 ..> UC15 : <<extend>>
UC13 ..> UC15 : <<include>>
UC20 ..> UC21 : <<extend>>
UC20 ..> UC22 : <<extend>>
UC20 ..> UC23 : <<extend>>

note bottom
  Le médecin travaille sur **deux modules** : la consultation ambulatoire
  et le suivi clinique des patients hospitalisés, **y compris le CRH**.

  **Transfert inter-établissement** : prescription clinique → Parc Auto
  (transport) → Parc Auto (notif.) → accueil clinique → admin à la sortie
  (ou optionnel via accompagnant + agent de saisie).

  **Infirmier chef** : entrées/sorties administratives, lits et chambres.
  **Hors de son rôle** : facturation, caisse, recouvrement, gestion des lits.
end note
@enduml
```

---

## 7. Infirmier chef (`InfirmierChef`)

> Responsable **organisation du service** : entrées/sorties, lits, chambres, mouvements.  
> **CRH** → médecin du service. Partage soins au lit avec l'infirmier.

```plantuml
@startuml UC_Role_InfirmierChef
left to right direction
skinparam packageStyle rectangle
actor "Infirmier chef" as ACT

rectangle "SIH eSanté Maroc" {

  usecase "Se connecter\nau SIH" as UC01

  package "Hospitalisation — organisation" {
    usecase "Gérer les entrées\net sorties de patients" as UC10
    usecase "Affecter chambres\net lits" as UC11
    usecase "Organiser les mouvements\nau sein de l'établissement" as UC12
    usecase "Procéder à la sortie\nadministrative du patient" as UC13
  }

  package "Hospitalisation — soins au lit" {
    usecase "Saisir observations\net suivi de la pancarte" as UC20
    usecase "Prescrire et suivre\nles soins infirmiers" as UC21
  }
}

ACT --> UC01
ACT --> UC10
ACT --> UC11
ACT --> UC12
ACT --> UC13
ACT --> UC20
ACT --> UC21

UC10 ..> UC11 : <<include>>
UC10 ..> UC12 : <<extend>>
UC12 ..> UC13 : <<extend>>
UC20 ..> UC21 : <<extend>>

note bottom
  L'infirmier chef **pilote le flux hospitalier** : entrées, lits,
  mouvements et sortie administrative.

  Le **CRH** (compte rendu d'hospitalisation) est rédigé et validé
  par le **médecin du service**, pas par l'infirmier chef.

  **Infirmier** : soins au chevet uniquement.
end note
@enduml
```

---

## 8. Infirmier (`Infirmier`)

> Module **Hospitalisation** — soins au lit uniquement.  
> **Pas** entrées/sorties ni lits/chambres → **infirmier chef**.

```plantuml
@startuml UC_Role_Infirmier
left to right direction
skinparam packageStyle rectangle
actor "Infirmier" as ACT

rectangle "SIH eSanté Maroc" {

  usecase "Se connecter\nau SIH" as UC01

  package "Hospitalisation — soins au lit" {
    usecase "Consulter le dossier\nd'un patient hospitalisé" as UC10
    usecase "Saisir observations\net suivi de la pancarte" as UC11
    usecase "Prescrire et exécuter\nles soins infirmiers" as UC12
  }
}

ACT --> UC01
ACT --> UC10
ACT --> UC11
ACT --> UC12

UC10 ..> UC11 : <<extend>>
UC10 ..> UC12 : <<extend>>

note bottom
  **Accueil clinique** du patient transféré (après alerte orale du Parc Auto) :
  prise en charge en urgences / service — **avant** tout administratif.

  Soins au chevet : pancarte, observations, soins infirmiers.

  **Agent de saisie** : administratif **obligatoire à la sortie** ;
  **optionnel à l'arrivée** si accompagnant.

  Peut être **accompagnant clinique** du transfert (désigné par le médecin).
end note
@enduml
```

---

## 9. Pharmacien (`Pharmacien`) — hors périmètre rapport PFE

> Module pharmacie et rôle `Pharmacien` existent dans le code (`Rbac.PharmacieModule`) mais ne figurent **pas** dans les diagrammes du rapport jury.

```plantuml
@startuml UC_Role_Pharmacien
left to right direction
skinparam packageStyle rectangle
actor "Pharmacien" as ACT

rectangle "SIH eSanté Maroc" {
  package "Session" {
    usecase "UC-PHA01\nS'authentifier" as UC01
    usecase "UC-PHA02\nHub /menu" as UC02
    usecase "UC-PHA03\nParamètres" as UC03
  }
  package "Pharmacie" {
    usecase "UC-PHA80\nModule pharmacie\n/mod/pharmacie" as UC80
    usecase "UC-PHA81\nTraiter prescriptions consultation" as UC81
    usecase "UC-PHA82\nLignes pharmacie admission" as UC82
  }
  package "Facturation" {
    usecase "UC-PHA50\nHub facturation" as UC50
    usecase "UC-PHA51\nDossier facturation admission" as UC51
    usecase "UC-PHA52\nGestion facturation avancée\n/mod/facturation/gestion" as UC52
    usecase "UC-PHA53\nGénérer / suivre factures" as UC53
  }
  package "Recouvrement" {
    usecase "UC-PHA70\nRecouvrement (placeholder)" as UC70
  }
}

ACT --> UC01
ACT --> UC02
ACT --> UC03
ACT --> UC80
ACT --> UC81
ACT --> UC82
ACT --> UC50
ACT --> UC51
ACT --> UC52
ACT --> UC53
ACT --> UC70

note bottom
  **Pas** patients CRUD (/patients), admissions,
  DMC, hospitalisation, régie, Parc Auto, RDV.
  RoleModules : BI, Pharmacie, Recouvrement, Facturation.
end note
@enduml
```

---

## Matrice synthèse (référence rapide)

| UC métier | AN | AL | Adm. | PA | Rég. | Méd. | IC | Inf. | Pha. |
|-----------|:--:|:--:|:----:|:--:|:----:|:----:|:--:|:----:|:----:|
| Gouvernance nationale | ✓ | | | | | | | | |
| Users HP | ✓ | ✓ | | | | | | | |
| CRUD patients | ✓ | ✓ | ✓* | | | ✓° | | | |
| Admissions | ✓ | ✓ | ✓* | | | ✓° | | | |
| DMC + prescrire transfert | ✓ | ✓ | | | | ✓ | | | |
| Hospitalisation | ✓ | ✓ | | | | ✓ | ✓ | ✓ | |
| Urgence | ✓ | ✓ | | | | ✓ | | ✓ | |
| Facturation hub | ✓ | ✓ | ✓* | | ✓ | | | | ✓ |
| Régie | ✓ | ✓ | | | ✓ | | | | |
| Recouvrement | ✓ | ✓ | △ | | ✓ | | | | ✓ |
| Pharmacie | ✓ | ✓ | | | | ✓ | ✓ | | ✓ |
| RDV | ✓ | ✓ | △ | | | ✓ | ✓ | | |
| Parc Auto (flotte) | ✓ | ✓ | | ✓ | | | ✓ | ✓ | |
| Affecter ambulance | ✓ | ✓ | | ✓ | | | | | |
| Notif. transfert « marquer lu » (Parc Auto) | ✓ | ✓ | | ✓ | | | | | |
| Admin transfert (sortie / accompagnant) | ✓ | ✓ | ✓* | | | | | | |

`*` Agent de saisie (unité **SAA**) : patients, admissions, facturation uniquement.  
`△` Administratif unité **RDV/Recouvrement** (profil élargi).  
`°` Médecin : patients/admissions **filtrés** (médecin traitant).  
**PA** = gestionnaire **Parc Auto** (rôle isolé).

---

## Fichiers PlantUML séparés

| Fichier | Contenu |
|---------|---------|
| [`UC_Global_eSante_Maroc.puml`](UC_Global_eSante_Maroc.puml) | **UC global** humanisé + hiérarchie des rôles |
| [`UC_Global_eSante_Maroc_VALIDE.puml`](UC_Global_eSante_Maroc_VALIDE.puml) | Ancienne version technique (référence code) |
| Blocs dans ce document (§1–§9) | UC détaillé **par rôle** |

Copier chaque bloc `@startuml` … `@enduml` dans [plantuml.com](https://www.plantuml.com/plantuml) ou générer les PNG pour le rapport PFE.
