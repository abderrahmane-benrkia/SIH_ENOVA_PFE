# Diagrammes UML — code PlantUML (eSanté Maroc PFE)

## Cas d'utilisation (modules)

| Fichier | Diagramme |
|---------|-----------|
| `UC_MODULE_ADMINISTRATION.puml` | Administration système |
| `UC_MODULE_ADMISSIONS_FACTURATION.puml` | Admissions & facturation |
| `UC_MODULE_PARC_AUTO.puml` | Parc automobile |

## Séquences

| Fichier | Contenu |
|---------|---------|
| `../auth/AUTH_SEQUENCE.puml` | Connexion, déconnexion, MDP, accès module |
| `../dossier_medical/DOSSIER_MEDICAL_SEQUENCE.puml` | Consultation du jour, transfert médecin |
| `../parc_auto/PARC_AUTO_SEQUENCE_TRANSFERT.puml` | Transfert inter-HP (0–3 + slides) |
| `../parc_auto/PARC_AUTO_SEQUENCE_FLOTTE.puml` | Mission ambulance manuelle |

## Authentification UC

`../auth/AUTH_USE_CASES.puml`

## Rapport complet (figures Word)

`../UC_Rapport_PFE.puml` — un bloc `@startuml` à la fois.

Rendu : https://www.plantuml.com/plantuml ou `java -jar plantuml.jar <fichier>.puml`
