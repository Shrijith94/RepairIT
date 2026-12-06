# RepairIT – Version 1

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

## Projets

| Projet | Rôle | URL (profil http) |
|---|---|---|
| `RepairIT.Client` | Front Blazor WebAssembly| http://localhost:5228 |
| `RepairIT.CatalogService` | API CRUD ordinateurs | http://localhost:5234/swagger |
| `RepairIT.UserService` | API utilisateurs | http://localhost:5005/swagger |
| `RepairIT.RepairService` | API réparations | http://localhost:5259 |
| `RepairIT.SalesService` | API ventes | http://localhost:5089 |
| `RepairIT.AuthentificationService` | API authentification | http://localhost:5006 |
| `RepairIT.Gateway` | Passerelle d'API (configurée en V4) | http://localhost:5161 |
| `RepairIT.Shared` | Modèles, enums, DTO et options partagés | – |
| `RepairIT.Tests` | Tests unitaires | – |

Dans chaque projet, le code se trouve dans un dossier `src/` (par exemple `RepairIT.CatalogService/src/Controllers`).

## Lancement

Prérequis : Docker Desktop et .NET 10

Démarrer PostgreSQL :

```bat
docker compose up -d
```

Lancer tous les projets :

```bat
./repairIT.bat
```

Le script compile la solution et lance chaque projet dans sa propre fenêtre. Les API se testent avec Swagger.

Pour les tests : `dotnet test RepairIT.slnx`

## Choix techniques

- **Organisation d'une API** : un *Controller* (HTTP) appelle un *Service* (métier) qui utilise le *DbContext* EF Core. Le service est injecté par son interface (`IOrdinateurService`, `IUtilisateurService`), ce qui permet de le remplacer par un mock dans les tests.
- **Injection des dépendances** : tout est enregistré dans `Program.cs` (`AddDbContext`, `AddScoped`).
- **Configuration** : chaîne de connexion dans `ConnectionStrings`, options d'initialisation dans la section `Database` (classe `DatabaseOptions`).
- **Logging** : `ILogger<T>` dans les controllers pour gérer les logs API dans la console du terminal.
- **Initialisation de la base** : au démarrage, `Database.Migrate()` applique les migrations en attente (et crée la base si besoin), puis des données de démonstration sont insérées si la table est vide.
- **Une seule base pour tout le projet** : tous les services utilisent la même base PostgreSQL `repairit`. Chaque service a son propre `DbContext` dans `src/Data` (`CatalogDbContext`, `UserDbContext`, `CustomerDbContext`) et ne gère que ses propres tables. Chaque service a aussi sa propre table d'historique des migrations (`__EFMigrationsHistory_Catalog`, `_Users`, `_Customers`), pour que les migrations d'un service ne gênent pas celles des autres. Un service ne lit jamais les tables d'un autre : il garde seulement leurs identifiants (`ClientId`, `UtilisateurId`...).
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

(idem dans `RepairIT.UserService` et `RepairIT.CustomerService`)

Après une modification d'un modèle ou d'un `DbContext`, il suffit d'ajouter une migration dans le service concerné : elle sera appliquée automatiquement au prochain démarrage de l'API.

## Modèles de données
Base `repairit` :

| Service | Tables |
|---|---|
| CatalogService | `Ordinateurs` |
| UserService | `Utilisateurs` |
| CustomerService | `Clients` |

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

## Tests unitaires

`RepairIT.Tests` teste uniquement les services car ils représentent la logique métier (donc uniquement les classe Service présent dans le dossier `Services` sont couverts) de l'application. Chaque test utilise sa propre base EF Core en mémoire (`UseInMemoryDatabase(Guid.NewGuid().ToString())`) :
- `OrdinateurServiceTests` : création, liste triée par nom, lecture, modification, suppression, cas introuvables
- `UtilisateurServiceTests` : création , lecture, liste triée par nom, cas introuvable
