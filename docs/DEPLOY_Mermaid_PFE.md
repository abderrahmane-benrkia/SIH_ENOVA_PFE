# Diagramme de déploiement — Mermaid

## Comment utiliser

1. Ouvrir [mermaid.live](https://mermaid.live)
2. **Effacer tout** le contenu de l'éditeur
3. Copier **tout** le contenu de [`mermaid/DEPLOY_Simple.mmd`](mermaid/DEPLOY_Simple.mmd)
4. Coller dans Mermaid Live

**Ne pas coller** ce fichier `.md` entier (titres, tableaux).

| Diagramme | Fichier |
|-----------|---------|
| **Déploiement simple (3 couches)** — recommandé rapport | [`mermaid/DEPLOY_Simple.mmd`](mermaid/DEPLOY_Simple.mmd) |
| PlantUML (autre outil) | `DEPLOY_Simple_PFE.puml` |

## Vue déployée (résumé)

```
Postes hospitaliers (navigateur)
        │  HTTPS + SignalR
        ▼
Serveur Web — ASP.NET Core 8 / Blazor Server
  · Pages · Services · Security · EF Core
        │  TCP 1433
        ▼
SQL Server — SIH_ENOVA_PFE_DB
```

## Stack

| Composant | Technologie |
|-----------|-------------|
| Client | Navigateur web (poste utilisateur) |
| Hôte | Kestrel ou IIS — .NET 8 |
| Application | Blazor Server (circuit serveur) |
| Auth | Cookie Authentication + RBAC |
| ORM | Entity Framework Core 8 |
| SGBD | SQL Server 2019+ |
| PDF | QuestPDF (rendu serveur) |
