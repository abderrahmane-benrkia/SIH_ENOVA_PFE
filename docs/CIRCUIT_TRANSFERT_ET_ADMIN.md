# Circuit transfert inter-établissement et administratif — eSanté Maroc

**Version métier validée** — à utiliser pour le rapport PFE / prompt ChatGPT.

---

## 1. Ce que signifie « réception » selon les acteurs

| Acteur | « Réception » dans le SIH / à l'hôpital |
|--------|----------------------------------------|
| **Gestionnaire Parc Auto** | Reçoit la **notification** dans le module Parc Auto, clique sur **« Marquer lu »**, puis **alerte oralement** le service concerné (ex. urgences). **Pas** d'accueil du patient. |
| **Service clinique (urgences / infirmier)** | **Accueil clinique** du patient à l'arrivée : prise en charge, soins, traitement. **Hors** le guichet administratif. |
| **Agent de saisie** | **Règlement administratif** : patient, admission, prestations, facturation. **Pas** à l'arrivée obligatoirement (voir §2). |
| **Régisseur** | **Encaissement** après préparation du dossier par l'agent de saisie. |

---

## 2. Règle administratif — arrivée vs sortie

### À l'arrivée du patient transféré

- L'hôpital **accueille d'abord cliniquement** le patient (après alerte orale du Parc Auto).
- Le **règlement administratif n'est pas obligatoire** à l'arrivée.
- **Cas optionnel** : si le patient arrive avec un **accompagnant**, l'accompagnant **peut** régler les formalités avec l'**agent de saisie** (création/MAJ patient, admission, prestations) — **ce n'est pas obligatoire**.

### À la sortie du patient

- Le **règlement administratif est obligatoire** : l'**agent de saisie** finalise le dossier (admission si besoin, prestations, facturation) ; le **régisseur** encaisse si paiement au guichet.

---

## 3. Enchaînement complet (circuit narratif)

1. **Médecin** (établissement d'origine) — consultation, **fiche de transfert** inter-établissement.  
2. **Gestionnaire Parc Auto** — affectation ambulance, mission de transport ; à destination, **notification** → **marquer lu** → **alerte orale** du service (urgences).  
3. **Urgences / infirmier** — **accueil clinique**, traitement du patient.  
4. **(Optionnel)** **Accompagnant** + **agent de saisie** — formalités administratives à l'arrivée.  
5. **À la sortie** — **agent de saisie** (obligatoire) : admission/prestations/facturation → **régisseur** : encaissement.

**Admins** : paramétrage en amont ; supervision possible sur tous les modules.

---

## 4. Parcours Facturation / Régie / DMC / Parc Auto (rappel)

| Étape | Module | Acteur |
|-------|--------|--------|
| Prescription transfert | DMC | Médecin |
| Transport | Parc Auto | Gestionnaire Parc Auto |
| Notification lue | Parc Auto | Gestionnaire Parc Auto |
| Soins | Urgences / hospitalisation | Infirmier, médecin |
| Admin (sortie ou option accompagnant) | Patients + Facturation | Agent de saisie |
| Caisse | Régie | Régisseur |

---

## 5. Écart éventuel avec le prototype

La page « Transferts entrants » et l'action **Réceptionner** (création d'admission à l'arrivée) sont une **simplification technique** du prototype. Le **circuit métier cible** pour le rapport est celui décrit ci-dessus (admin à la sortie, notification Parc Auto = marquer lu).
