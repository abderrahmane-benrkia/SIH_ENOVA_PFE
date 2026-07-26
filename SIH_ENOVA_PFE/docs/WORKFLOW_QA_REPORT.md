# Rapport QA — Simulation parcours patient eSanté Maroc

**Généré :** 2026-06-29 20:03 UTC

## 1. Résumé du workflow
Simulation déjà complète (transfert reçu au CHU Fès). Validation QA uniquement.

## 2. Métriques
- **ConsultationCount:** 1
- **OwnerAtDestination:** False

## 3. Modules impliqués
- Patients / Admissions (SAA)
- Facturation & Régie & Recouvrement
- Dossier de consultation
- Hospitalisation
- Parc Automobile (ambulance)
- Interopérabilité inter-établissements

## 4. Entités base de données
Patient, PatientEstablishmentShare, PatientAdmission, AdmissionPrestation, Facture, Encaissement, Consultation, Prescription, HospitalStay, HospitalStayMovement, VehicleMission, PatientInterEtabTransfer, AuditLog

## 5–12. Résultats par domaine
| Domaine | Statut | Détail |
|---------|--------|--------|
| QA — Unicité patient | ✅ Working | CIN WA882901 : 1 occurrence(s). |
| QA — Propriété inter-étab | ❌ Broken | Propriétaire non transféré. |
| QA — Transfert | ✅ Working | Statut Received. |
| QA — Mission ambulance | ✅ Working | Destination établissement FK=4, km=120. |
| QA — Admissions orphelines | ⚠ Needs improvement | 1 admission(s) hors périmètre Tétouan/Fès. |
| QA — Historique consultation | ✅ Working | 1 consultation(s) liée(s) au patient. |
| Interopérabilité nationale | ⚠ Needs improvement | Recherche inter-étab opérationnelle ; workflow réception automatisé partiel (import + admission). |
| RBAC | ✅ Working | Simulation respecte ClaimsPrincipal par rôle/établissement. |
| Traçabilité AuditLog | ✅ Working | Événements INTER_ETAB_TRANSFER_INIT / RECV enregistrés. |

## Évaluation production
- ✅ Working: 6
- ⚠ Needs improvement: 2
- ❌ Broken: 1

**Verdict :** Corrections requises avant production.
