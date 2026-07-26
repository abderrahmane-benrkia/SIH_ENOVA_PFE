# Fiche antisèche — Soutenance PFE eSanté Maroc (SIH_ENOVA_PFE)

**Stack :** .NET 8 · Blazor Server · EF Core 8 · SQL Server · Cookie Auth · RBAC  
**4 modules livrés :** Administration · Admissions/Facturation · Dossier consultation · Parc Auto

---

## Fonctionnel (à savoir par cœur)

| Question jury | Réponse en 1 ligne |
|---------------|-------------------|
| Problématique ? | Silos hospitaliers → un SIH modulaire unifie patient, consultation, facturation et transport inter-HP. |
| 4 modules implémentés ? | Admin, Admissions/Facturation, Dossier consultation, Parc Automobile. |
| Identifiant patient ? | **IPP** + **CIN** ; âge calculé depuis `BirthDate`, pas stocké. |
| Multi-établissement ? | Plusieurs HP dans une même base PFE, filtrage par `EtablissementId`. |
| Admin National vs Local ? | National = référentiel national ; Local = son hôpital uniquement. |
| Admission vs consultation ? | Admission = entrée admin ; consultation = acte médical du médecin sur cette admission. |
| Parcours facturation ? | Patient → admission → prestations → `FacturationService` → facture + PDF QuestPDF. |
| Consultations du jour ? | Liste admissions du jour du service, filtres En attente / En cours / Terminé. |
| Prendre en charge ? | Ouvre la session ; statut passe à **En cours**, temps d'attente figé. |
| Actes médecin ? | Diagnostic, bilans, ordonnance, avis spécialisé, antécédents — `SaveConsultationAsync`. |
| Transfert inter-HP ? | Médecin prescrit → validation HP destination → Parc Auto affecte ambulance → réception. |
| Qui affecte l'ambulance ? | Le **Parc Automobile**, pas le médecin. |
| Chauffeur en texte ? | Hors périmètre RH PFE ; saisie libre à l'affectation de mission. |
| Hors périmètre ? | Pharmacie, urgences, mot de passe oublié, hub national réel (simulé). |

---

## Sécurité (questions fréquentes)

| Question jury | Réponse en 1 ligne |
|---------------|-------------------|
| Pourquoi Blazor Server ? | Logique et données côté serveur ; moins d'exposition clinique dans le navigateur. |
| Authentification ? | Cookie ASP.NET Core après vérif `AuthService` + `PasswordHasher`. |
| Mot de passe oublié ? | Non implémenté → retiré de l'UI pour ne pas tromper l'utilisateur. |
| Se souvenir identifiant ? | Seul le **login** est mémorisé (JS) ; jamais le mot de passe. |
| 8 rôles ? | AdminNational, AdminLocal, Administratif, Régisseur, Médecin, InfirmierChef, Infirmier, Pharmacien. |
| RBAC ? | `Rbac.cs` + `[Authorize]` + contrôles métier dans les services. |
| Agent SAA bloqué comment ? | `AgentHttpAccess` : liste blanche HTTP (patients, facturation seulement). |
| Médecin voit tout ? | **Non** : son établissement + admissions dont il est **médecin traitant**. |
| Isolation données ? | Filtrage `EtablissementId` dans les requêtes EF Core. |
| SQL injection ? | EF Core paramétré, pas de SQL concaténé depuis l'UI. |
| Chiffrement BDD ? | Non en démo PFE ; en prod : TLS, chiffrement au repos, audit CNDP. |
| Prod : quoi ajouter ? | HTTPS, MFA admins, audit complet, sauvegardes, pentest. |

---

## Diagrammes (ne pas confondre)

| Question jury | Réponse en 1 ligne |
|---------------|-------------------|
| `<<include>>` vs `<<extend>>` ? | Include = obligatoire ; extend = optionnel (ex. imprimer ordonnance). |
| Session centrale UC ? | Tout passe par **Ouvrir session** (`DossierConsultationSession`). |
| Séquence transfert ? | UI → `ConsultationInterEtabTransferService` → notification → `VehicleMissionService` → BDD. |
| Classes assemblé ? | Chaîne : Établissement → Patient → Admission → Consultation → Transfert → Mission. |
| Transfert ↔ Mission ? | `PatientInterEtabTransfer.VehicleMissionId` (pas l'inverse). |
| Architecture 4 colonnes ? | Présentation → Services → `IDbContextFactory` → SQL Server. |
| MCD / MLD / MPD ? | Conceptuel → tables → schéma SQL (migrations EF Core). |
| Diagrammes = code ? | Oui, alignés sur `Pages/`, `Services/`, `Models/` ; corrigés si écart. |

---

## Technique (si on creuse)

| Question jury | Réponse en 1 ligne |
|---------------|-------------------|
| Pourquoi `IDbContextFactory` ? | Blazor Server : un DbContext par opération, évite conflits async/thread. |
| Rôle `Program.cs` ? | DI, middleware, auth, endpoints API PDF, bootstrap Blazor. |
| PDF facture ? | `FacturePdfRenderer` (QuestPDF) appelé par `FacturationService`. |
| Pièces jointes transfert ? | Fichiers serveur + chemin relatif en base (`InterEtabTransferAttachmentStorage`). |
| Microservices ? | Non : **monolithe modulaire** adapté au PFE. |
| Hub national ? | Vision documentée ; démo = multi-établissements dans une base. |

---

## Phrases d'ouverture (30 secondes)

> « Notre projet **eSanté Maroc** est un SIH web modulaire en **.NET 8 Blazor Server**, centré sur quatre modules : administration, admissions/facturation, dossier de consultation et parc automobile, avec un workflow fort de **transfert inter-hôpital**. La sécurité repose sur l'**authentification cookie**, le **RBAC** par rôles et modules, et le filtrage par **établissement**. »

## Phrase de clôture si question difficile

> « En PFE nous avons priorisé la **traçabilité du parcours patient** et la **cohérence diagrammes/code**. En production, nous ajouterions l'interopérabilité nationale, le chiffrement renforcé et les tests automatisés. »

---

*Imprimer cette page — garder sous le rapport ou sur téléphone le jour J.*
