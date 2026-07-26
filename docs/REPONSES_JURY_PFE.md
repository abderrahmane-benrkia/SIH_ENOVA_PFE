# Réponses types — Questions du jury PFE
## SIH eSanté Maroc (SIH_ENOVA_PFE)

> Document de préparation à la soutenance. Les réponses sont alignées sur le code réel du projet (`.NET 8`, Blazor Server, EF Core 8, SQL Server).

---

## 1. Choix des technologies

### Q1. Pourquoi avoir choisi **ASP.NET Core 8** ?

**Réponse :**
Nous avons choisi ASP.NET Core 8 car c’est un framework mature, open source et largement adopté dans l’industrie. Il offre :
- une **performance** élevée et un écosystème stable ;
- une intégration native de l’**authentification**, de l’**autorisation** et de l’**injection de dépendances** ;
- une courbe d’apprentissage cohérente avec notre formation en développement .NET.

Pour un PFE hospitalier avec plusieurs modules métier (admissions, consultation, transferts, parc auto, facturation), un monolithe modulaire ASP.NET Core est **plus réaliste** qu’une architecture microservices immature.

---

### Q2. Pourquoi **Blazor Server** et pas Blazor WebAssembly ou React/Angular ?

**Réponse :**
Blazor Server permet de développer l’interface en **C#** de bout en bout, sans dupliquer la logique métier côté client. Les avantages pour notre contexte :
- **Sécurité** : la logique sensible reste côté serveur ;
- **Productivité** : pages `.razor` + services métier partagent le même langage ;
- **Temps réel** : le circuit SignalR met à jour l’UI sans rechargement complet.

Le compromis est la **dépendance au réseau** (latence SignalR), acceptable dans un SIH déployé en intranet hospitalier.

---

### Q3. Pourquoi **Entity Framework Core 8** (Code First) ?

**Réponse :**
EF Core 8 simplifie l’accès aux données via un `ApplicationDbContext` typé et des **migrations** versionnées. Nous avons choisi Code First car :
- le modèle métier évolue avec le PFE (transferts inter-HP, identité patient, notifications) ;
- les relations (Patient → Admission → Consultation → Transfert) sont expressives en C# ;
- `IDbContextFactory` évite les problèmes de concurrence en Blazor Server (un contexte par opération).

SQL brut aurait été plus verbeux pour un périmètre de ~50 entités.

---

### Q4. Pourquoi **SQL Server** ?

**Réponse :**
SQL Server est adapté aux applications transactionnelles hospitalières :
- **intégrité référentielle** (FK, contraintes d’unicité CIN par établissement) ;
- **transactions ACID** pour admissions, facturation et transferts ;
- compatibilité avec l’écosystème Microsoft déjà utilisé (.NET).

Dans notre prototype, tous les établissements partagent une **base unique** `SIH_ENOVA_PFE_DB`, avec isolation logique par `EtablissementId`.

---

### Q5. Pourquoi **QuestPDF** ?

**Réponse :**
QuestPDF génère les documents PDF (factures, quittances, fiches de transfert) côté serveur, en C#, sans dépendre d’un moteur externe payant en production. La licence Community couvre notre usage PFE.

---

### Q6. Pourquoi ne pas avoir utilisé des microservices ou une API REST complète ?

**Réponse :**
Notre objectif PFE est la **preuve de concept fonctionnelle** d’un SIH intégré, pas la scalabilité cloud à grande échelle. Le monolithe modulaire :
- réduit la complexité de déploiement (un seul exécutable) ;
- facilite la traçabilité des workflows inter-modules (transfert → ambulance → réception → facturation) ;
- reste **évolutif** : chaque module est un dossier `Services/` indépendant, extractible en microservice plus tard.

Nous avons tout de même des **API minimales** (`Program.cs`) pour PDF et profil utilisateur.

---

## 2. Sécurité

### Q7. Comment les utilisateurs s’authentifient-ils ?

**Réponse :**
L’authentification repose sur des **cookies sécurisés** (`CookieAuthentication`) :
- connexion via `/login` ;
- session de **8 heures** avec expiration glissante ;
- cookie `HttpOnly`, `SameSite=Lax` ;
- redirection vers `/access-denied` si droits insuffisants.

Les mots de passe sont hashés en **PBKDF2-HMAC-SHA256** (100 000 itérations) via `PasswordHasher`, jamais stockés en clair.

---

### Q8. Comment gérez-vous les rôles et les permissions (RBAC) ?

**Réponse :**
Le RBAC est centralisé dans `Security/Rbac.cs` avec 8 rôles métier :
`AdminNational`, `AdminLocal`, `Administratif` (SAA), `Regisseur`, `Medecin`, `InfirmierChef`, `Infirmier`, `Pharmacien`.

Trois niveaux de contrôle :
1. **Attribut `[Authorize(Roles = ...)]`** sur les pages Razor ;
2. **Policies** (`AuthPolicies`) pour les modules sensibles (Régie, Parc Auto, Transferts) ;
3. **Middleware HTTP** (`AgentHttpAccess`) qui restreint les URLs accessibles au profil agent SAA.

Les modules assignés par utilisateur (`UserModules`) sont chargés dans les **claims** à la connexion (`AuthSessionRefreshService`).

---

### Q9. Comment isolez-vous les données entre établissements ?

**Réponse :**
Isolation **multi-tenant logique** :
- chaque `User` est rattaché à un `EtablissementId` ;
- les requêtes métier filtrent par l’établissement effectif (`CurrentEstablishmentService` + `ResolveEffectiveEstablishmentIdAsync`) ;
- l’`AdminNational` peut sélectionner un établissement dans la barre supérieure pour naviguer en mode « super-admin ».

Un utilisateur de HP Tanger ne voit pas les patients propriétaires de HP Casa en recherche **intra**.

---

### Q10. Quelles protections contre les attaques web courantes ?

**Réponse :**

| Menace | Mesure dans le projet |
|--------|------------------------|
| **CSRF** | `AddAntiforgery` + token sur les formulaires |
| **XSS** | Blazor encode le HTML ; cookies HttpOnly |
| **Brute force mot de passe** | Hash PBKDF2 + politique changement obligatoire (`MustChangePassword`) |
| **Élévation de privilèges** | RBAC + middleware agent + vérification rôle à chaque action sensible |
| **Accès direct URL** | `[Authorize]` + contrôle établissement dans les services |

En production, nous préconisons **HTTPS obligatoire** (`UseHsts`, `UseHttpsRedirection` hors développement).

---

### Q11. Comment un médecin n’accède-t-il qu’à « ses » patients ?

**Réponse :**
Contrairement au personnel administratif, le médecin n’a pas accès à tout le répertoire patient. `PatientService.SearchAsync` filtre les patients pour lesquels il existe une **admission** avec `TreatingDoctorId` égal à son profil médecin, dans son établissement.

Il n’y a **pas de lien direct** `Doctor → Patient` : l’accès passe toujours par `PatientAdmission` ou `Consultation`.

---

## 3. Architecture du projet

### Q12. Quelle est l’architecture globale ?

**Réponse :**
Architecture **monolithique modulaire en N-tiers** :

```
Navigateur (HTTPS + SignalR)
        ↓
Présentation — Pages/Components Blazor (.razor)
        ↓
Métier — Services/ (Patients, Admissions, Transferts, ParkAuto…)
        ↓
Données — EF Core 8 / ApplicationDbContext
        ↓
SQL Server — SIH_ENOVA_PFE_DB
```

Chaque couche a une responsabilité claire. La présentation **ne contient pas** de logique SQL : elle appelle les services injectés par DI (`Program.cs`).

---

### Q13. Comment les modules communiquent-ils entre eux ?

**Réponse :**
Par **appels de services C#** dans le même processus (pas de message broker). Exemples :
- `ReceiveAtDestinationAsync` appelle `PatientService.ImportToCurrentEstablishmentAsync` puis `AdmissionService.CreateAsync` ;
- `ConsultationInterEtabTransferService` appelle `EstablishmentNotificationService` pour alerter le Parc Auto destination ;
- `FacturationService` s’appuie sur les prestations d’admission.

Les **notifications inter-établissements** (`EtablissementNotification`) simulent le flux asynchrone (file d’attente en base, lue par le module Parc Auto).

---

### Q14. Pourquoi `IDbContextFactory` et pas un `DbContext` scoped unique ?

**Réponse :**
En Blazor Server, un circuit utilisateur est long. Un `DbContext` scoped peut être conservé trop longtemps et causer des données obsolètes ou des erreurs de thread. Chaque service crée un contexte avec `await using var db = await _dbFactory.CreateDbContextAsync()`, puis le libère — pattern recommandé par Microsoft pour Blazor + EF Core.

---

### Q15. Combien de modules métier comporte l’application ?

**Réponse :**
Cinq domaines principaux du PFE :
1. **Administration** — établissements, utilisateurs, modules, rôles ;
2. **Admissions & Facturation** — patient, admission, prestations, factures, régies ;
3. **Dossier consultation** — consultations, prescriptions, historique médical ;
4. **Transferts inter-HP** — prescription, validation, ambulance, réception ;
5. **Parc automobile** — véhicules, missions, maintenance.

Plus des services transversaux : `MenuService`, `CurrentEstablishmentService`, `AuthService`, `ProfileService`.

---

## 4. Fonctionnement de l’application

### Q16. Décrivez le parcours patient type dans l’application.

**Réponse :**
1. **SAA** crée l’identité patient (`PatientService.CreateAsync`) → IPP généré, `EtablissementId` = HP courant ;
2. **Admission** ouverte (`AdmissionService`) avec service, médecin traitant, couverture AMO ;
3. **Consultation** médicale (`DoctorConsultationService`) liée à l’admission ;
4. Si besoin d’évacuation : **transfert inter-HP** prescrit par le médecin ;
5. **Parc Auto** affecte une ambulance et suit la mission ;
6. **Réception** au HP destination → import du dossier + nouvelle admission ;
7. **Facturation & Régie** : génération facture PDF, encaissement, quittance.

Chaque étape est tracée en base (admission, transfert, mission, facture).

---

### Q17. Qu’est-ce que l’IPP et comment est-il géré ?

**Réponse :**
L’**IPP** (Identifiant Permanent Patient) est unique par établissement propriétaire (ex. `HP_TANGER-00042`). Il est attribué à la création et **conservé** même après un transfert de propriété vers un autre HP — c’est l’ancre d’identité nationale du dossier, sans duplication de ligne `Patient`.

---

### Q18. Quelle est la différence entre recherche intra et inter ?

**Réponse :**

| Mode | Règle | Exemple |
|------|-------|---------|
| **Intra** | `Patient.EtablissementId == HP courant` | Otmane propriétaire de Casa → visible à Casa en intra |
| **Inter** | Propriétaire = autre HP, pas encore importé localement | Otmane propriétaire de Casa → visible à Tanger en inter |

La recherche inter exige au moins un critère d’identité (nom, CIN, IPP…) pour éviter l’exposition massive de données.

---

### Q19. Que se passe-t-il quand on clique sur « Importer localement » ?

**Réponse :**
`ImportToCurrentEstablishmentAsync` :
1. vérifie que le patient n’est pas déjà propriétaire du HP courant ;
2. contrôle les conflits d’identité (CIN/passeport déjà utilisés dans l’établissement) ;
3. supprime d’éventuels partages legacy ;
4. met à jour **`Patient.EtablissementId`** vers le HP importateur.

Résultat : **un seul dossier national**, pas de doublon. L’ancien HP ne le voit plus en intra ; il doit le retrouver en inter s’il en a besoin.

---

### Q20. Comment fonctionne le module Parc Automobile dans le transfert ?

**Réponse :**
1. Le médecin initie un transfert depuis la consultation ;
2. Le HP destination reçoit une **notification** (`EtablissementNotification`) ;
3. Le gestionnaire Parc Auto consulte sa **boîte entrante**, affecte un véhicule (`AssignAmbulanceAndDispatchAsync`) ;
4. Une `VehicleMission` est créée avec origine, destination, patient, kilométrage ;
5. À l’arrivée, la mission est clôturée et le véhicule redevient disponible.

---

## 5. Interconnexion entre hôpitaux

### Q21. Comment les hôpitaux sont-ils interconnectés dans votre SIH ?

**Réponse :**
Dans notre prototype, l’interconnexion est **logique et centralisée** : tous les HP partagent la même base SQL Server, mais chaque donnée est **scopée** par `EtablissementId`. Il n’y a pas encore d’API fédérée entre sites physiques distincts — c’est une **simulation réaliste** du futur SIH national eSanté Maroc.

L’interopérabilité repose sur :
- un **référentiel patient national** (une ligne `Patient`, un propriétaire à la fois) ;
- des **transferts tracés** (`PatientInterEtabTransfer`) avec snapshot d’identité ;
- l’**import contrôlé** du dossier au HP destination.

---

### Q22. Pourquoi ne pas dupliquer le patient à chaque transfert ?

**Réponse :**
La duplication créerait :
- des **incohérences** cliniques (allergies, antécédents divergents) ;
- des **doublons de facturation** ;
- une perte de traçabilité nationale.

Notre modèle garantit **une identité, un dossier**, avec changement de propriétaire (`EtablissementId`) lors de l’import. L’historique des admissions reste lié au même `PatientId`.

---

### Q23. Quel rôle joue `PatientInterEtabTransfer` ?

**Réponse :**
C’est l’entité pivot du workflow inter-HP. Elle stocke :
- origine et destination (`OriginEtablissementId`, `DestinationEtablissementId`) ;
- snapshot patient (`PatientDisplayName`, `PatientCinSnapshot`) visible avant import ;
- statut (`PendingValidation` → `Accepted` → `InTransit` → `Received`) ;
- liens vers admission origine, séjour, mission ambulance, admission destination ;
- fiches ambulancier et infirmier, pièces jointes.

Elle assure la **continuité du circuit** sans exposer tout le dossier avant réception.

---

### Q24. Le transfert crée-t-il automatiquement le patient au HP destination ?

**Réponse :**
**Non** — et c’est volontaire. Le transfert **annonce** l’arrivée et fige l’identité. Le dossier n’est rattaché au HP destination que lors de :
- l’action **« Importer localement »** (recherche inter) ;
- ou la **réception SAA** (`ReceiveAtDestinationAsync`), qui importe puis crée l’admission de réception.

Cela évite qu’un patient apparaisse en intra au destination **avant** validation administrative.

---

### Q25. Comment les notifications entre établissements fonctionnent-elles ?

**Réponse :**
`EstablishmentNotificationService` enregistre des notifications en base (`EtablissementNotification`) ciblant un module (`TargetModule` = Parc Auto, Transferts entrants…). Le HP destination consulte sa liste, marque comme lues les notifications traitées.

`TransferNotificationBootstrap` (au démarrage) rattrape les notifications manquantes et corrige les données legacy (partages prématurés, promotion de propriété).

---

### Q26. Que se passe-t-il si le patient retourne à son HP d’origine ?

**Réponse :**
Exemple **Otmane** : créé à Tanger, importé à Casa (propriétaire = Casa).
- À **Tanger** : recherche intra → **aucun résultat** ;
- Recherche inter → trouve Otmane (propriétaire Casa) → **Importer localement** si Tanger doit le reprendre ;
- L’import transfère à nouveau la propriété vers Tanger, sans créer un second dossier.

---

### Q27. Comment évoluerait cette interconnexion en production nationale ?

**Réponse :**
Le modèle actuel est une **base centralisée** ; en production on pourrait :
- déployer une **API nationale eSanté** (FHIR ou REST) par établissement ;
- synchroniser les transferts par **messages sécurisés** (HL7, bus d’événements) ;
- conserver le même principe métier : **propriétaire unique + import explicite**.

Notre PFE pose les **fondations métier** (workflow, RBAC, traçabilité) indépendamment du protocole d’échange.

---

## 6. Questions pièges — réponses courtes

| Question | Réponse courte |
|----------|----------------|
| *C’est un microservice ?* | Non, monolithe modulaire ASP.NET Core 8. |
| *Plusieurs bases par hôpital ?* | Non, une base, isolation par `EtablissementId`. |
| *JWT ou cookie ?* | Cookie d’authentification pour le portail Blazor. |
| *Patient partagé entre 2 HP en même temps ?* | Un seul propriétaire ; partage legacy supprimé à l’import. |
| *Médecin voit tous les patients ?* | Non, seulement ceux avec admission où il est traitant. |
| *SignalR sert à quoi ?* | Circuit Blazor Server (UI temps réel). |
| *Où est la logique métier ?* | `Services/`, pas dans les pages `.razor`. |
| *Tests automatisés ?* | Simulation workflow `MoroccanHospitalWorkflowSimulation` + QA report. |

---

## 7. Phrases de conclusion (si le jury demande « en une phrase »)

- **Technologie :** « Nous avons choisi .NET 8 et Blazor Server pour un SIH intégré, sécurisé et maintenable, avec EF Core et SQL Server pour la persistance transactionnelle. »

- **Sécurité :** « L’accès est contrôlé par rôles, modules, établissement et middleware, avec mots de passe hashés PBKDF2 et protection CSRF. »

- **Architecture :** « Monolithe modulaire en N-tiers : présentation Blazor, services métier, EF Core, SQL Server. »

- **Interopérabilité :** « Un dossier patient national unique, propriétaire par HP, transfert tracé et import explicite — sans duplication. »

---

*Document généré pour la soutenance PFE — SIH eSanté Maroc (SIH_ENOVA_PFE).*
