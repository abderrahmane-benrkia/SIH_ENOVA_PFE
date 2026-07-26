# Rôles métier — SIH eSanté Maroc (modélisation validée)

**Version :** Juin 2026 — alignée sur les règles métier PFE et le code `Rbac.cs` corrigé.

> Cette modélisation décrit les **responsabilités métier** du système, pas des permissions techniques héritées.
> Le code source a été aligné sur ces règles (voir commit / fichiers `Rbac.cs`, `FacturationService.cs`, `TransfertsEntrants.razor`).

---

## Circuit transfert inter-établissements (métier)

```mermaid
flowchart LR
  MED[Médecin — prescrit] --> PA[Responsable Parc Auto — mission ambulance]
  PA --> AGENT[Agent d'admission destination — réception administrative]
```

| Acteur | Responsabilité | Hors périmètre |
|--------|----------------|----------------|
| **Médecin** | Prescrire le transfert depuis la consultation | Réception, ambulance, facturation |
| **Responsable Parc Auto** | Affecter véhicule, lancer mission, suivre transport | Prescription, accueil patient, caisse |
| **Agent d'admission** | Réception administrative à l'arrivée (`/mod/transferts-entrants`) | Prescription, logistique ambulance |
| **Infirmier(ère)** | — | **Aucune intervention** dans le circuit transfert |

---

## Circuit facturation (métier)

| Acteur | Responsabilité | Hors périmètre |
|--------|----------------|----------------|
| **Agent d'admission** | Générer / annuler facture ; PEC ; gratuités ; exonérations ; dossier admission | Encaissement ; quittance |
| **Régisseur** | Consulter facture ; encaisser ; quittance PDF/impression ; annuler encaissement | Créer facture ; saisir prestations ; PEC |

Constantes code : `FacturationGestionBillingRoles` (agent + admins), `CanPerformRegieEncaissement` (régisseur seul).

---

## 1. Agent d'Admission (`Administratif`)

**Modules :** Facturation, Patients, Transferts entrants (réception), Parc Auto (si profil gestionnaire).

**Fonctions :** CRUD patient ; admission ; prestations ; génération facture ; PEC/gratuités ; réception transfert entrant.

**Interdit :** Encaissement guichet ; prescription médicale ; soins infirmiers.

---

## 2. Médecin (`Medecin`)

**Modules :** DMC, Hospitalisation (clinique), RDV (placeholder).

**Fonctions :** Consultation ; ordonnance ; examens ; **prescription transfert inter-étab** ; suivi clinique hospitalisation.

**Interdit :** Réception transfert ; Parc Auto ; facturation ; encaissement.

---

## 3. Infirmier (`Infirmier`)

**Modules :** Hospitalisation uniquement.

**Fonctions :** Hospitaliser ; observations ; soins ; pancarte ; suivi séjour.

**Interdit :** Transferts inter-étab (prescription, réception, parc auto) ; facturation ; DMC.

---

## 4. Infirmier Chef (`InfirmierChef`)

**Modules :** Hospitalisation, Pharmacie (placeholder), RDV (placeholder).

**Fonctions :** Tout l'infirmier + transferts lits ; sorties administratives séjour.

**Interdit :** Transferts inter-étab ; réception transfert ; facturation.

---

## 5. Régisseur (`Regisseur`)

**Modules :** Régie, Facturation (consultation), Recouvrement (placeholder).

**Fonctions :** Encaissement ; quittance ; annulation encaissement ; transferts caisses ; remboursements ; versements.

**Interdit :** Créer facture ; saisir prestations ; créer patient/admission.

---

## 6. Responsable Parc Automobile (profil `Administratif` + `ParkAutoManageRoles`)

**Modules :** Parc Automobile.

**Fonctions :** Flotte ; missions ; maintenance ; carburant ; affectation ambulance ; notifications.

**Interdit :** Prescription médicale ; réception patient ; facturation ; caisse.

---

## 7. Administrateur Local / 8. Administrateur National

Supervision complète + gouvernance. Encaissement guichet réservé au régisseur en exploitation normale.

---

## Tableau récapitulatif

| Rôle | Modules | Fonctions principales | Exclusif métier |
|------|---------|----------------------|-----------------|
| Agent d'admission | Facturation, Transferts entrants | Patient, admission, facture, PEC, réception transfert | Génération facture ; réception administrative transfert |
| Médecin | DMC, Hospitalisation | Consultation, prescription transfert | Prescription transfert |
| Infirmier | Hospitalisation | Soins, pancarte, hospitalisation | — (hors transferts) |
| Infirmier chef | Hospitalisation | + sorties, mouvements lits | Organisation plateau |
| Régisseur | Régie | Encaissement, quittance | Seul encaisseur guichet |
| Resp. Parc Auto | Parc Auto | Mission ambulance, dispatch | Logistique transport |
| Admin local/national | Tous | Gouvernance, supervision | Établissements (national) |
