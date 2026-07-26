# Diagrammes de classes — Mermaid

## Comment utiliser (important)

1. Ouvrir [mermaid.live](https://mermaid.live)
2. **Effacer tout** le contenu de l'éditeur
3. Ouvrir **un seul** fichier `.mmd` ci-dessous et copier **tout** son contenu
4. Coller dans Mermaid Live

**Ne pas coller :**
- le fichier `.puml` (`@startuml`)
- ce fichier `.md` entier (titres `##`, tableaux, légendes)
- les balises ` ```mermaid ` et ` ``` `

| Diagramme | Fichier à copier |
|-----------|------------------|
| **Vue simple (12 classes)** — noyau + Régie + Parc Auto | [`mermaid/DC_Simple.mmd`](mermaid/DC_Simple.mmd) |
| Noyau médical (15 classes) | [`mermaid/DC_Noyau_Medical.mmd`](mermaid/DC_Noyau_Medical.mmd) |
| Admin & logistique (14 classes) | [`mermaid/DC_Admin_Logistique.mmd`](mermaid/DC_Admin_Logistique.mmd) |

| PlantUML (autre outil) | Fichier |
|------------------------|---------|
| **Vue simple (12 classes)** | `DC_Simple_PFE.puml` |
| Noyau médical | `DC_Noyau_Medical_PFE.puml` |
| Admin & logistique | `DC_Admin_Logistique_PFE.puml` |

## Légende

| Symbole | EF Core |
|---------|---------|
| `*--` | Cascade |
| `o--` | Restrict / NoAction |
