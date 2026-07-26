# Liste des abréviations — SIH eSanté Maroc (PFE)

**Projet :** `SIH_ENOVA_PFE` — eSanté Maroc

---

## Projet et documents

| Abrév. | Signification |
|--------|----------------|
| **PFE** | Projet de Fin d'Études |
| **SIH** | Système d'Information Hospitalier |
| **UC** | Cas d'Utilisation (diagrammes UML) |
| **UML** | Unified Modeling Language |
| **MERISE** | Méthode d'analyse et de conception (entités, relations) |
| **RBAC** | Role-Based Access Control — contrôle d'accès par rôles |
| **API** | Application Programming Interface |
| **EF** / **EF Core** | Entity Framework (ORM .NET) |
| **ORM** | Object-Relational Mapping |
| **UI** | Interface utilisateur |
| **BI** | Business Intelligence (tableau de bord `/menu`) |
| **PDF** | Portable Document Format (factures, impressions) |
| **HTTP** | Hypertext Transfer Protocol |
| **SQL** | Structured Query Language |

---

## Établissements et organisation (Maroc)

| Abrév. | Signification |
|--------|----------------|
| **HP** | Hôpital Provincial |
| **CHU** | Centre Hospitalier Universitaire |
| **SAA** | Service d'Accueil et d'Admission (administratif : accueil, admissions, facturation) |
| **SMUR** | Service Mobile d'Urgence et de Réanimation |
| **CNSS** | Caisse Nationale de Sécurité Sociale (organisme payeur courant en démo) |

---

## Modules du SIH (application)

| Abrév. | Signification |
|--------|----------------|
| **DMC** | Dossier Médical de Consultation (`/mod/dossier-consultation`) |
| **PA** / **Parc Auto** | Parc Automobile — flotte et missions ambulance |
| **RDV** | Rendez-vous / planification hospitalière |
| **Régie** | Module guichet — encaissements et caisse (`/mod/regie`) |

---

## Parcours clinique et administratif

| Abrév. | Signification |
|--------|----------------|
| **IPP** | Identifiant Patient Permanent (par établissement) |
| **CIN** | Carte d'Identité Nationale |
| **CRH** | Compte-Rendu d'Hospitalisation |
| **PEC** | Prise En Charge (organisme / mutuelle payeur) |
| **NGAP** | Nomenclature Générale des Actes Professionnels (tarification actes) |
| **Adm.** | Admission (prise en charge administrative d'un séjour ou passage) |

---

## Rôles et acteurs (documentation)

| Abrév. | Signification |
|--------|----------------|
| **AN** | Admin national |
| **AL** | Admin local |
| **Adm.** (matrice UC) | Agent de saisie (unité SAA) |
| **PA** (matrice UC) | Gestionnaire Parc Auto |
| **Rég.** | Régisseur (guichet) |
| **Méd.** | Médecin |
| **IC** | Infirmier chef |
| **Inf.** | Infirmier |
| **Pha.** | Pharmacien (hors périmètre rapport jury actuel) |

---

## Transfert inter-établissements

| Abrév. | Signification |
|--------|----------------|
| **Transfert inter-étab.** / **inter-HP** | Transfert d'un patient entre deux établissements du réseau |
| **Interop.** | Interopérabilité (échange de données entre systèmes) |
| **FHIR** | Fast Healthcare Interoperability Resources (standard échange santé, mention conception) |

---

## Technique (implémentation)

| Abrév. | Signification |
|--------|----------------|
| **Blazor** | Framework UI web .NET (mode Server dans ce projet) |
| **SignalR** | Communication temps réel (circuits Blazor) |
| **JWT** | JSON Web Token (non utilisé — auth par cookie dans ce PFE) |
| **MCP** | Model Context Protocol (outils IDE, hors SIH métier) |
| **Seed** | Données initiales injectées en base (démonstration) |
| **DTO** | Data Transfer Object |
| **CRUD** | Create, Read, Update, Delete |

---

## Libellés code (référence rapide)

| Constante / nom | Rôle métier |
|-----------------|-------------|
| `AdminNational` | Admin national |
| `AdminLocal` | Admin local |
| `AgentDeSaisie` | Agent de saisie |
| `Regisseur` | Régisseur |
| `Medecin` | Médecin |
| `InfirmierChef` | Infirmier chef |
| `Infirmier` | Infirmier |
| `GestionnaireParcAuto` | Gestionnaire Parc Auto (profil Parc Auto) |
| `AideSoignant` | Accompagnant clinique transfert (seed, sans portail dédié) |

---

*Dernière mise à jour : circuit métier validé — mai 2026.*
