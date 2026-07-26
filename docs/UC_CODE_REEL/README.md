# Diagrammes UML — code réel (eSanté Maroc)

## Avant de générer les images

1. Lire `00_ANALYSE_PRE_GENERATION.md` (rôles, fonctionnalités, exclusions).
2. Ouvrir [PlantText](https://www.planttext.com/) ou [PlantUML](https://www.plantuml.com/plantuml).
3. Copier **un seul fichier `.puml`** à la fois.
4. Exporter PNG ou SVG.

## Fichiers

| Fichier | Description |
|---------|-------------|
| `UC_Global_eSante_Maroc.puml` | **Étape 1** — Vue globale (8 rôles, UC implémentés) |
| `UC_AdminNational.puml` | **Étape 2** — Par rôle |
| `UC_AdminLocal.puml` | Par rôle |
| `UC_Administratif.puml` | Agent de saisie |
| `UC_Regisseur.puml` | Par rôle |
| `UC_Medecin.puml` | Par rôle |
| `UC_Infirmier.puml` | Par rôle |
| `UC_InfirmierChef.puml` | Par rôle |
| `UC_Pharmacien.puml` | Par rôle (facturation seule — pharmacie UI = placeholder) |

## Acteurs volontairement absents

- **Patient** — pas de compte utilisateur dans le code.
- **Gestionnaire Parc Auto** — pas de rôle ; accès via `ParkAutoModule` (Administratif, Médecin, Infirmiers, Admins).

## Version rapport humanisée (8 figures séparées)

Pour un rapport plus lisible : `docs/UC_Rapport_PFE.puml` (1 bloc `@startuml` à la fois).
