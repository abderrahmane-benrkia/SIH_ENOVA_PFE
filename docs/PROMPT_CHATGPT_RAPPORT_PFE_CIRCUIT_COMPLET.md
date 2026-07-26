# PROMPT ChatGPT — Rédaction rapport PFE — SIH eSanté Maroc

**Instructions :** Copie tout ce document dans ChatGPT et demande : *« Rédige les chapitres du rapport PFE à partir de ce cahier des charges métier, en français académique, avec introduction, description des modules, circuit fonctionnel détaillé, tableau des acteurs, conclusion. N'invente pas de fonctionnalités hors de ce texte. N'inclus pas le module pharmacie. »*

---

## 1. Présentation du projet

**SIH eSanté Maroc** (SIH_ENOVA_PFE) est un **Système d'Information Hospitalier** web, orienté hôpitaux marocains, multi-établissements. Il couvre les parcours administratifs, médicaux, financiers et logistiques, avec une **séparation stricte des rôles** et des **modules** activés par utilisateur.

**Modules centraux du scénario décrit :**
- **Patients & admissions** (accueil administratif)
- **Facturation** (prestations, dossier de facturation)
- **Régie** (guichet, encaissements)
- **Dossier médical de consultation (DMC)**
- **Parc Auto** (flotte ambulance, transferts inter-établissements)
- **Hospitalisation / Urgences** (soins, accueil clinique)
- **Administration** (gouvernance HP et nationale)

**Hors périmètre rapport :** module pharmacie et rôle pharmacien.

---

## 2. Acteurs et hiérarchie

| Acteur | Rôle principal |
|--------|----------------|
| **Admin national** (super-admin) | Référentiel des **établissements**, création des **admins locaux**, sélection d'un HP, gestion utilisateurs nationale ; supervision de tous les modules. |
| **Admin local** | **Son hôpital uniquement** : création des comptes (agent de saisie, médecin, régisseur, gestionnaire Parc Auto, infirmiers…), attribution **rôles** et **modules** ; accès à **tous** les parcours métier pour supervision. **Hérite** de tous les rôles opérationnels + gestion utilisateurs HP. |
| **Agent de saisie** | Accueil **administratif** : patient, admission, prestations, facturation. **Ne fait pas** la caisse ni la consultation médicale ni la notification Parc Auto. |
| **Régisseur** | **Caisse** : encaissement factures/avances, transferts de caisse, remboursements. **Ne crée pas** patient ni admission. |
| **Médecin** | **DMC** : consultation, ordonnances, **fiche de transfert** inter-établissement, CRH en hospitalisation. |
| **Gestionnaire Parc Auto** | **Parc Auto** isolé : flotte, missions, affectation ambulance ; **notification** transfert → **marquer lu** → **alerte orale** du service clinique. |
| **Infirmier** | Soins au lit, **accueil clinique** (urgences) du patient transféré après alerte orale. |
| **Infirmier chef** | **Hérite** infirmier + organisation : entrées/sorties, chambres/lits, mouvements, sortie administrative. |

---

## 3. Circuit standard — patient dans un même hôpital

### Phase A — Administration et facturation (amont)

**Acteur : Agent de saisie**  
**Modules : Patients / Admissions + Facturation**

1. Se connecter au SIH, accéder au menu des modules autorisés.
2. **Rechercher** un patient existant **ou enregistrer** un nouveau patient.
3. **Créer ou ouvrir une admission** (prise en charge administrative).
4. **Saisir les prestations** et actes facturables (NGAP / lignes de facturation).
5. **Constituer et suivre le dossier de facturation** de l'admission (préparation de la facture).

### Phase B — Encaissement

**Acteur : Régisseur**  
**Module : Régie**

6. **Consulter** le dossier de facturation préparé par l'agent de saisie.
7. **Encaisser** la facture ou une avance patient au guichet.

### Phase C — Consultation médicale (si besoin)

**Acteur : Médecin**  
**Module : Dossier médical de consultation (DMC)**

8. **Consulter** le patient (motif, examen, diagnostic).
9. Rédiger ordonnances, demandes d'examens ou avis.
10. En hospitalisation : observations cliniques, prescriptions, **CRH** à la sortie médicale.

**Règle :** l'agent de saisie prépare le financier ; le régisseur encaisse ; le médecin soigne — **pas de mélange des rôles**.

---

## 4. Circuit transfert inter-établissement (complet et validé)

### 4.1. Établissement d'origine

**Étape 1 — Médecin (module DMC)**  
- Consultation du patient.  
- Décision d'orientation vers un **autre hôpital**.  
- Rédaction de la **fiche de transfert inter-établissement** (données cliniques, destination, urgence, etc.).  
- Impression éventuelle de la fiche.

**Étape 2 — Gestionnaire Parc Auto (module Parc Auto)**  
- Réception de la **demande de transport** dans le système.  
- **Affectation** d'un véhicule ambulance et d'un **chauffeur**.  
- **Organisation et suivi** de la mission jusqu'à la destination.

### 4.2. Établissement destinataire — ce que signifie « réception »

| Qui | Action | Dans le SIH ? |
|-----|--------|----------------|
| **Gestionnaire Parc Auto** | Reçoit la **notification** de transfert entrant → clique **« Marquer lu »** → **alerte oralement** le service concerné (ex. urgences) | **Oui** (notification + marquer lu) |
| **Service clinique (urgences / infirmier)** | **Accueil clinique** du patient : prise en charge, soins, traitement | Clinique (hors guichet admin) |
| **Agent de saisie** | Règlement **administratif** (patient, admission, prestations, facturation) | Selon règles § 4.3 |
| **Régisseur** | Encaissement | Après dossier agent de saisie |

**Important :** le gestionnaire Parc Auto **ne reçoit pas** le patient physiquement à l'accueil. Sa « réception » = **traitement de la notification** + **alerte orale**.

### 4.3. Règle administratif — arrivée vs sortie (transfert)

**À l'arrivée du patient transféré :**
- L'hôpital accueille **d'abord cliniquement** le patient (après alerte orale du Parc Auto).
- Le **règlement administratif n'est PAS obligatoire** à l'arrivée.
- **Optionnel :** si le patient arrive avec un **accompagnant**, l'accompagnant **peut** régler les formalités avec l'**agent de saisie** (fiche patient, admission, prestations) — **ce n'est pas obligatoire**.

**À la sortie du patient :**
- Le **règlement administratif est OBLIGATOIRE**.
- L'**agent de saisie** finalise : admission si nécessaire, prestations, dossier et facturation.
- Le **régisseur** procède à l'**encaissement** au guichet.

### 4.4. Enchaînement numéroté (transfert)

```
[AMONT — Gouvernance]
0a. Admin national  → établissements, admins locaux, utilisateurs
0b. Admin local     → comptes et modules de son HP

[ORIGINE]
1. Médecin          → consultation + fiche de transfert (DMC)
2. Parc Auto        → ambulance + mission de transport

[DESTINATION]
3. Parc Auto        → notification → « Marquer lu » → alerte ORALE urgences
4. Urgences/Infirmier → accueil CLINIQUE + traitements
5. (Optionnel) Accompagnant + Agent de saisie → admin à l'arrivée
6. (Obligatoire à la SORTIE) Agent de saisie → admin + facturation
7. (Obligatoire si paiement guichet) Régisseur → encaissement
```

---

## 5. Synthèse modules × acteurs

| Module | Acteurs principaux | Fonctions clés |
|--------|-------------------|----------------|
| **Administration** | Admin national, Admin local | Établissements, users HP, modules, supervision |
| **Patients / Admissions** | Agent de saisie | CRUD patient, admission |
| **Facturation** | Agent de saisie | Prestations, dossier facturation |
| **Régie** | Régisseur | Encaissement, caisse |
| **DMC** | Médecin | Consultation, transfert prescrit |
| **Parc Auto** | Gestionnaire Parc Auto | Flotte, mission, notif. marquer lu |
| **Urgences / Hospitalisation** | Infirmier, Médecin | Accueil clinique, soins, CRH |
| **Organisation lits** | Infirmier chef | Entrées/sorties, lits, mouvements |

---

## 6. Principes pour le rapport (à respecter)

1. **Séparation des tâches** : un acteur = un métier ; pas de cumul accueil admin + caisse + prescription + ambulance.
2. **Transfert** : prescription **médecin** → logistique **Parc Auto** → accueil **clinique** → administratif **à la sortie** (ou option accompagnant à l'arrivée).
3. **Réception Parc Auto** = **notification lue**, pas accueil patient.
4. **Admins** : national = pays ; local = un HP ; local hérite des parcours métier pour supervision.
5. **Contexte marocain** : SIH multi-établissements, traçabilité des transferts, continuité des soins.
6. **Ne pas décrire** le module pharmacie dans le rapport fonctionnel.

---

## 7. Consignes de rédaction pour ChatGPT

Rédiger en **français académique** (style mémoire / rapport PFE), structuré :

1. **Introduction** — contexte e-santé Maroc, problématique, objectifs du SIH.  
2. **Présentation des modules** — Facturation, Régie, DMC, Parc Auto, Patients/Admissions.  
3. **Acteurs et gouvernance** — admin national, admin local, rôles métier.  
4. **Circuit fonctionnel standard** — parcours patient classique (agent de saisie → régisseur → médecin).  
5. **Circuit transfert inter-établissement** — détailler les étapes 0 à 7 avec la règle arrivée/sortie.  
6. **Tableau récapitulatif** — acteurs, modules, responsabilités.  
7. **Conclusion** — intérêt de la traçabilité, séparation des rôles, continuité des soins.

**Longueur indicative :** 4 à 8 pages selon le chapitre demandé.  
**Ton :** professionnel, clair pour un jury universitaire.  
**Ne pas inventer** de fonctionnalités, API ou écrans non mentionnés ci-dessus.

---

*Document généré pour le projet SIH_ENOVA_PFE — circuit métier validé avec le porteur de projet.*
