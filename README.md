# RepairIT – Version 2

Application de vente et de réparation d'ordinateurs en microservices ASP.NET Core (.NET 10).
Module ALTN71 – EFREI 2026-2027.

## Équipe

| Membre |
|---|
| Davis YU |
| Shrijith SANTHAKUMAR |
| Leonardo MOLAWKA |

## Contenu de la V1

- Création de la solution `RepairIT.slnx` et des projets (front et APIs)
- CRUD des ordinateurs (`RepairIT.CatalogService`)
- Gestion des utilisateurs : création (`RepairIT.UserService`). Le champ `UserIdKeycloak` prend la valeur par défaut `"non-associe"` pour le moment
- EF Core pour `CatalogService` et `UserService`, chacun avec ses propres migrations
- Application des migrations et données initiales au démarrage
- Tests unitaires des services qui reprensentent la partie métier de l'application (xUnit, FluentAssertions, base EF Core en mémoire)
- Injection des dépendances, logging et configuration (`appsettings.json`)

## Contenu de la V2

- EF Core sur PostgreSQL (port 5432), lancé avec Docker (`docker-compose.yml`)
- Une seule base `repairit` pour tout le projet, avec des tables propres à chaque microservice
- Gestion des clients (`RepairIT.CustomerService`) : ajout, modification, export CSV
- Gestion des réparations (`RepairIT.RepairService`) : enregistrement, cloture, archivage. Chaque réparation garde le client (`ClientId`), l'ordinateur réparé (`OrdinateurId`) et l'utilisateur qui l'a faite (`UtilisateurId`)
- Tests unitaires des nouveaux services

## Projets

| Projet | Rôle | URL (profil http) |
|---|---|---|
| `RepairIT.Client` | Front Blazor WebAssembly| http://localhost:5228 |
| `RepairIT.CatalogService` | API CRUD ordinateurs | http://localhost:5234/swagger |
| `RepairIT.UserService` | API utilisateurs | http://localhost:5005/swagger |
| `RepairIT.CustomerService` | API clients | http://localhost:5007/swagger |
| `RepairIT.RepairService` | API réparations | http://localhost:5259/swagger |
| `RepairIT.SalesService` | API ventes | http://localhost:5089 |
| `RepairIT.AuthentificationService` | API authentification | http://localhost:5006 |
| `RepairIT.Gateway` | Passerelle d'API (configurée en V4) | http://localhost:5161 |
| `RepairIT.Shared` | Modèles, enums, DTO et options partagés | – |
| `RepairIT.Tests` | Tests unitaires | – |

Dans chaque projet, le code se trouve dans un dossier `src/` (par exemple `RepairIT.CatalogService/src/Controllers`).

## Lancement

Prérequis : Docker Desktop et .NET 10

Lancer tous les projets :

```bat
./repairIT.bat
```

Le script démarre PostgreSQL (`docker compose up -d`), compile la solution et lance chaque projet dans sa propre fenêtre. Les API se testent avec Swagger.

Pour les tests : `dotnet test RepairIT.slnx`

## Choix techniques

- **Organisation d'une API** : un *Controller* (HTTP) appelle un *Service* (métier) qui utilise le *DbContext* EF Core. Le service est injecté par son interface (`IOrdinateurService`, `IUtilisateurService`), ce qui permet de le remplacer par un mock dans les tests.
- **Injection des dépendances** : tout est enregistré dans `Program.cs` (`AddDbContext`, `AddScoped`).
- **Configuration** : chaîne de connexion dans `ConnectionStrings`, options d'initialisation dans la section `Database` (classe `DatabaseOptions`).
- **Logging** : `ILogger<T>` dans les controllers pour gérer les logs API dans la console du terminal.
- **Initialisation de la base** : au démarrage, `Database.Migrate()` applique les migrations en attente (et crée la base si besoin), puis des données de démonstration sont insérées si la table est vide.
- **Une seule base pour tout le projet** : tous les services utilisent la même base PostgreSQL `repairit`. Chaque service a son propre `DbContext` dans `src/Data` et ne gère que ses propres tables. Chaque service a aussi sa propre table d'historique des migrations, pour que les migrations d'un service ne genent pas celles des autres.
- **PostgreSQL avec Docker** : `docker-compose.yml` lance un conteneur postgres sur le port 5432, avec un volume pour garder les données.

```json
"ConnectionStrings": { "CatalogDb": "Host=localhost;Port=5432;Database=repairit;Username=root;Password=root" },
"Database": {
  "InsererDonneesInitiales": true
}
```

Pour repartir d'une base vide (elle est recréée avec les données de démonstration au prochain démarrage) :

```bat
docker exec repairit-postgres psql -U root -d postgres -c "DROP DATABASE IF EXISTS repairit;"
```

## Migrations (EF Core)

Outil à installer une fois : `dotnet tool install --global dotnet-ef`

Chaque microservice a ses propres migrations (dossier `Migrations` du projet). Les commandes se lancent depuis le dossier du service concerné ; `dotnet ef` lit la chaîne de connexion dans son `appsettings.json` :

```bat
cd RepairIT.CatalogService
dotnet ef migrations add NomDeLaMigration --output-dir Migrations
dotnet ef database update
```

(idem dans `RepairIT.UserService`, `RepairIT.CustomerService` et `RepairIT.RepairService`)

Après une modification d'un modèle ou d'un `DbContext`, il suffit d'ajouter une migration dans le service concerné : elle sera appliquée automatiquement au prochain démarrage de l'API.

## Modèles de données
Base `repairit` :

| Service | Tables |
|---|---|
| CatalogService | `Ordinateurs` |
| UserService | `Utilisateurs` |
| CustomerService | `Clients` |
| RepairService | `Reparations` |

Les modèles sont dans `RepairIT.Shared/src/Models`. Les enums sont stockés en texte (ex. `"EnCours"`) et les dates en UTC.

Les services ne partagent pas de clés étrangères en base : `ClientId`, `OrdinateurId` et `UtilisateurId` d'une réparation sont de simples identifiants qui renvoient vers les tables des autres microservices.

**Limite actuelle (V2)** : à la création d'une réparation, l'existence du client, de l'ordinateur et de l'utilisateur n'est pas encore vérifiée (seul un identifiant ≥ 1 est exigé).

Nous avons choisi de ne pas lire directement les tables des autres services, ni d'ajouter de clés étrangères entre elles, même si la base est partagée : chaque microservice doit rester le seul propriétaire de ses données.

Cette vérification sera ajoutée en V4 : `RepairService` appellera les API de `CustomerService`, `CatalogService` et `UserService` via `HttpClientFactory`, et renverra une erreur 400 si l'un des identifiants n'existe pas.

**Ordinateurs** (CatalogService)

| Colonne | Type | Contraintes |
|---|---|---|
| `Id` | int | clé primaire, auto-incrémentée |
| `Nom` | texte | obligatoire, 100 caractères max |
| `Marque` | texte | obligatoire, 50 caractères max |
| `Processeur` | texte | obligatoire, 100 caractères max |
| `RamGo` | int | |
| `StockageGo` | int | |
| `Type` | enum `TypeOrdinateur` | `Portable`, `Fixe`, `Serveur` |
| `Etat` | enum `EtatOrdinateur` | `Neuf`, `Reconditionne`, `Occasion` |
| `Prix` | décimal (10,2) | |
| `QuantiteEnStock` | int | |
| `DateAjout` | date | |

**Utilisateurs** (UserService)

| Colonne | Type | Contraintes |
|---|---|---|
| `Id` | int | clé primaire, auto-incrémentée |
| `UserIdKeycloak` | texte | obligatoire, 100 caractères max, `"non-associe"` par défaut |
| `Nom` | texte | obligatoire, 100 caractères max |
| `Prenom` | texte | obligatoire, 100 caractères max |
| `Email` | texte | obligatoire, 200 caractères max |
| `Role` | enum `RoleUtilisateur` | `Gestionnaire`, `Administrateur` |
| `EstActif` | booléen | `true` par défaut |
| `DateCreation` | date | |

Aucun mot de passe n'est stocké : l'authentification sera gérée par Keycloak.

**Clients** (CustomerService)

| Colonne | Type | Contraintes |
|---|---|---|
| `Id` | int | clé primaire, auto-incrémentée |
| `Nom` | texte | obligatoire, 100 caractères max |
| `Prenom` | texte | obligatoire, 100 caractères max |
| `Telephone` | texte | obligatoire, 20 caractères max |
| `AdressePostale` | texte | obligatoire, 250 caractères max |
| `Email` | texte | facultatif, 150 caractères max |
| `DateCreation` | date | |

**Reparations** (RepairService)

| Colonne | Type | Contraintes |
|---|---|---|
| `Id` | int | clé primaire, auto-incrémentée |
| `Type` | enum `TypeReparation` | `Diagnostic`, `ReinstallationWindows`, `NettoyageComplet`, `ChangementEcran`, `ChangementSsd`, `ChangementRam`, `ChangementBatterie`, `SuppressionVirus`, `RecuperationDonnees` |
| `Description` | texte | obligatoire, 500 caractères max |
| `Montant` | décimal (10,2) | |
| `Statut` | enum `StatutReparation` | `EnAttente`, `Diagnostic`, `EnCours`, `Termine`, `Livre`, `Annule` |
| `EstArchivee` | booléen | `false` à la création |
| `DateDepot` | date | |
| `DateCloture` | date | facultative, remplie à la clôture |
| `ClientId` | int | identifiant du client (CustomerService) |
| `OrdinateurId` | int | identifiant de l'ordinateur (CatalogService) |
| `UtilisateurId` | int | identifiant de l'utilisateur qui a enregistré la réparation (UserService) |

Cycle de vie d'une réparation : elle est créée en `EnAttente`, la clôture la passe en `Termine` (avec `DateCloture`), puis une réparation `Termine`, `Livre` ou `Annule` peut être archivée (`EstArchivee = true`). L'archivage est un indicateur séparé du statut, pour garder l'information de fin de la réparation.

## Endpoints

**CatalogService**

| Méthode | Route | Réponses |
|---|---|---|
| GET | `/api/ordinateurs` | 200 |
| GET | `/api/ordinateurs/{id}` | 200, 404 |
| POST | `/api/ordinateurs` | 201, 400 |
| PUT | `/api/ordinateurs/{id}` | 200, 400, 404 |
| DELETE | `/api/ordinateurs/{id}` | 204, 404 |

**UserService**

| Méthode | Route | Réponses |
|---|---|---|
| GET | `/api/utilisateurs` | 200 |
| GET | `/api/utilisateurs/{id}` | 200, 404 |
| POST | `/api/utilisateurs` | 201, 400 |

**CustomerService**

| Méthode | Route | Réponses |
|---|---|---|
| GET | `/api/clients` | 200 |
| GET | `/api/clients/{id}` | 200, 404 |
| POST | `/api/clients` | 201, 400 |
| PUT | `/api/clients/{id}` | 200, 400, 404 |
| GET | `/api/clients/export` | 200 (fichier `clients.csv`) |

**RepairService**

| Méthode | Route | Réponses |
|---|---|---|
| GET | `/api/reparations` | 200 |
| GET | `/api/reparations/{id}` | 200, 404 |
| POST | `/api/reparations` | 201, 400 |
| PUT | `/api/reparations/{id}/cloturer` | 200, 400, 404 |
| PUT | `/api/reparations/{id}/archiver` | 200, 400, 404 |

## Tests unitaires

`RepairIT.Tests` teste uniquement les services car ils représentent la logique métier (donc uniquement les classe Service présent dans le dossier `Services` sont couverts) de l'application. Les controllers ne sont pas testés finalement, ils ne font qu'appeler le service et renvoyer le code HTTP. Chaque test utilise sa propre base EF Core en mémoire (`UseInMemoryDatabase(Guid.NewGuid().ToString())`) :
- `OrdinateurServiceTests` : création, liste triée par nom, lecture, modification, suppression, cas introuvables
- `UtilisateurServiceTests` : création , lecture, liste triée par nom, cas introuvable
- `ClientServiceTests` : création, modification, cas introuvable, export CSV (y compris les valeurs contenant `;` ou des guillemets)
- `ReparationServiceTests` : enregistrement, liste triée de la plus récente à la plus ancienne, cloture puis archivage, cloture refusée si déjà terminée, archivage refusé si pas finie, cas introuvables (cloture et archivage)