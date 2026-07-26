# Guide d’insertion des diagrammes UC — Rapport PFE

**Fichiers humanisés (français métier, sans jargon technique) :**

| Fichier | Usage |
|---------|--------|
| [`UC_Rapport_PFE.puml`](UC_Rapport_PFE.puml) | **8 figures** pour le rapport (recommandé) |
| [`UC_Global_eSante_Maroc_VALIDE.puml`](UC_Global_eSante_Maroc_VALIDE.puml) | Vue globale sur **1 page** |

**Ne pas utiliser pour le rapport :** `ANNEXE_UML_PLANTUML.md` (section technique), `UML_4_DIAGRAMMES_ALIGNES_CODE.md` (noms de code).

**Fichier source principal :** [`UC_Rapport_PFE.puml`](UC_Rapport_PFE.puml)

## Principe d’organisation

Le rapport ne doit **pas** utiliser un seul diagramme global avec toutes les flèches (illisible).  
Utiliser **8 figures numérotées**, chacune = **un bloc** `@startuml` … `@enduml` exporté en PNG/SVG.

| Figure | Nom PlantUML | Contenu | Où l’insérer dans le rapport |
|--------|----------------|---------|------------------------------|
| **1** | `UC_Rapport_Fig01_Vue_Ensemble` | Vue d’ensemble des 9 modules | Chapitre *Présentation du système* |
| **2** | `UC_Rapport_Fig02_Hierarchie_Roles` | Héritage Infirmier chef / Admin national | Chapitre *Acteurs et rôles* |
| **3** | `UC_Rapport_Fig03_Accueil_Facturation` | Agent de saisie (détail) | Chapitre *Module accueil* |
| **4** | `UC_Rapport_Fig04_DMC_Transfert` | Médecin + chaîne transfert | Chapitre *DMC* |
| **5** | `UC_Rapport_Fig05_Hospitalisation` | Infirmier + Infirmier chef | Chapitre *Hospitalisation* |
| **6** | `UC_Rapport_Fig06_Regie_ParcAuto` | Régisseur + Parc Auto | Chapitres *Facturation* / *Logistique* |
| **7** | `UC_Rapport_Fig07_Administration` | Admin local / national | Chapitre *Gouvernance SIH* |
| **8** | `UC_Rapport_Fig08_Circuit_Transfert` | Circuit ①→④ (1 page) | Chapitre *Transfert inter-HP* |

## Légendes Word (à copier sous chaque figure)

- **Figure 1 :** *Vue d’ensemble des modules du SIH eSanté Maroc et association aux rôles principaux.*
- **Figure 2 :** *Hiérarchie des rôles : spécialisation infirmier chef et administrateur national.*
- **Figure 3 :** *Cas d’utilisation du module accueil et facturation (agent de saisie).*
- **Figure 4 :** *Cas d’utilisation du dossier médical de consultation et enchaînement du transfert.*
- **Figure 5 :** *Cas d’utilisation de l’hospitalisation : soins au lit et organisation du séjour.*
- **Figure 6 :** *Cas d’utilisation de la régie (caisse) et du parc automobile.*
- **Figure 7 :** *Cas d’utilisation de l’administration locale et nationale.*
- **Figure 8 :** *Circuit métier du transfert inter-établissement.*

## Génération des images

1. Ouvrir [PlantText](https://www.planttext.com/) ou [PlantUML](https://www.plantuml.com/plantuml).
2. Copier **un seul** diagramme (ex. `@startuml UC_Rapport_Fig03_...` jusqu’à `@enduml`).
3. Exporter **SVG** (qualité rapport) ou PNG **300 dpi** si possible.
4. Figures 1, 6, 8 : format **paysage** ; figures 2, 3, 4, 5, 7 : **portrait** ou paysage selon rendu.

## Fichiers complémentaires

| Fichier | Usage |
|---------|--------|
| [`UC_Rapport_PFE.puml`](UC_Rapport_PFE.puml) | **Rapport PFE** (recommandé) |
| [`UC_Global_eSante_Maroc.puml`](UC_Global_eSante_Maroc.puml) | Soutenance : `UC_Global_Vue_Jury`, `UC_Global_Lisible` |
| [`UC_PAR_ROLE_VALIDE.md`](UC_PAR_ROLE_VALIDE.md) | UC détaillés par rôle (§1–§8) |

**Ne pas exporter** `UC_Global_Complet` en image (trop de flèches croisées).

## Inventaire UC (numérotation rapport)

| Plage | Module |
|-------|--------|
| UC-10 à UC-18 | Accueil & facturation (SAA) |
| UC-20 à UC-29 | DMC (médecin) |
| UC-30 à UC-32 | Soins infirmiers |
| UC-40 à UC-43 | Organisation hospitalisation |
| UC-50 à UC-54 | Régie |
| UC-60 à UC-67 | Parc Auto |
| UC-80 à UC-84 | Administration |
