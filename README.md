# RepairIT – Version 3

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
- Tests unitaires des services qui représentent la partie métier de l'application (xUnit, FluentAssertions, base EF Core en mémoire)
- Injection des dépendances, logging et configuration (`appsettings.json`)

## Contenu de la V2

- EF Core sur PostgreSQL (port 5432), lancé avec Docker (`docker-compose.yml`)
- Une seule base `repairit` pour tout le projet, avec des tables propres à chaque microservice
- Gestion des clients (`RepairIT.CustomerService`) : ajout, modification, export CSV
- Gestion des réparations (`RepairIT.RepairService`) : enregistrement, clôture, archivage. Chaque réparation garde le client (`ClientId`), l'ordinateur réparé (`OrdinateurId`) et l'utilisateur qui l'a faite (`UtilisateurId`)
-Communication entre microservices avec HttpClientFactory à la création d'une réparation : le client, l'ordinateur et l'utilisateur sont vérifiés auprès de leurs services
- Tests unitaires des nouveaux services

## Contenu de la V3

- Gestion des ventes (`RepairIT.SalesService`) : enregistrement d'une vente, historique filtrable par période et par client
- Tableau de bord : chiffre d'affaires (total (prix * quantité vendu) et par mois), top des produits vendus (par quantité vendue et par montant), statistiques (chiffre d'affaires du mois, panier moyen, dernières ventes), avec export CSV du chiffre d'affaires et du top produits
- Vente liée au catalogue : le prix unitaire est celui du catalogue, le stock est vérifié puis diminué à chaque vente
- Gestion du stock dans le CatalogService : retrait et ajout de stock
- Communication entre microservices avec `HttpClientFactory` : à la création d'une réparation ou d'une vente, le client, l'ordinateur et l'utilisateur sont vérifiés auprès de leurs services
- Une exception par erreur métier (`ClientNonTrouveException`, `OrdinateurNonTrouveException`, `UtilisateurNonTrouveException`, `StockInsuffisantException`), chacune avec son propre message
- LINQ et `async`/`await` : les calculs du tableau de bord (`GroupBy`, `SumAsync`, `AverageAsync`) sont faits par la base de données
- Tests unitaires des nouveaux services et des appels entre services

## Projets

| Projet | Rôle | URL (profil http) |
|---|---|---|
| `RepairIT.Client` | Front Blazor WebAssembly | http://localhost:5228 |
| `RepairIT.CatalogService` | API ordinateurs et stock | http://localhost:5234/swagger |
| `RepairIT.UserService` | API utilisateurs | http://localhost:5005/swagger |
| `RepairIT.CustomerService` | API clients | http://localhost:5007/swagger |
| `RepairIT.RepairService` | API réparations | http://localhost:5259/swagger |
| `RepairIT.SalesService` | API ventes et tableau de bord | http://localhost:5089/swagger |
| `RepairIT.AuthentificationService` | API authentification | http://localhost:5006 |
| `RepairIT.Gateway` | Passerelle d'API | http://localhost:5161 |
| `RepairIT.Shared` | Modèles, enums, DTO, exceptions, options et extensions partagés | – |
| `RepairIT.Tests` | Tests unitaires | – |

Dans chaque projet, le code se trouve dans un dossier `src/` (par exemple `RepairIT.CatalogService/src/Controllers`).

## Lancement

Prérequis : Docker Desktop et .NET 10

Lancer tous les projets :

```bat
./repairIT.bat
```

Le script démarre PostgreSQL (`docker compose up -d`), compile la solution et lance chaque projet dans sa propre fenêtre. Les API se testent avec Swagger.

- Le RepairService et le SalesService appellent le CatalogService, le CustomerService et le UserService : ces trois services doivent tourner pour créer une réparation ou une vente (sinon l'API répond 503).

Pour les tests : `dotnet test RepairIT.slnx`

## Choix techniques

- **Organisation d'une API** : un *Controller* (HTTP) appelle un *Service* (métier) qui utilise le *DbContext* EF Core. Le service est injecté par son interface (`IOrdinateurService`, `IUtilisateurService`, `IVenteService`, ...), ce qui permet de le remplacer par un mock dans les tests.
- **Injection des dépendances** : tout est enregistré dans `Program.cs` (`AddDbContext`, `AddScoped`, `AddHttpClient`).
- **Configuration** : chaîne de connexion dans `ConnectionStrings`, options d'initialisation dans la section `Database` (classe `DatabaseOptions`), adresses des autres services dans la section `Services` (classe `ServicesOptions`).
- **Logging** : `ILogger<T>` dans les controllers pour gérer les logs API dans la console du terminal
- **Initialisation de la base** : au démarrage, `Database.Migrate()` applique les migrations en attente (et crée la base si besoin), puis des données de démonstration sont insérées si la table est vide.
- **Une seule base pour tout le projet** : tous les services utilisent la même base PostgreSQL `repairit`. Chaque service a son propre `DbContext` dans `src/Data` et ne gère que ses propres tables. Chaque service a aussi sa propre table d'historique des migrations, pour que les migrations d'un service ne gênent pas celles des autres.
- **PostgreSQL avec Docker** : `docker-compose.yml` lance un conteneur postgres sur le port 5432, avec un volume pour garder les données.

```json
"ConnectionStrings": { "SalesDb": "Host=localhost;Port=5432;Database=repairit;Username=root;Password=root" },
"Database": {
  "InsererDonneesInitiales": true
},
"Services": {
  "UserService": "http://localhost:5005",
  "CustomerService": "http://localhost:5007",
  "CatalogService": "http://localhost:5234"
}
```

Pour repartir d'une base vide (elle est recréée avec les données de démonstration au prochain démarrage) :

```bat
docker exec repairit-postgres psql -U root -d postgres -c "DROP DATABASE IF EXISTS repairit;"
```

### Communication entre microservices

- **Pas d'accès direct aux tables des autres services** : même si la base est partagée, chaque microservice reste le seul propriétaire de ses données. Il n'y a pas de clé étrangère entre les tables de services différents.
- **`HttpClientFactory`** : le RepairService et le SalesService enregistrent un `HttpClient` nommé par service (`"UserService"`, `"CustomerService"`, `"CatalogService"`), dont l'adresse vient de la section `Services` de `appsettings.json`. Les services métier reçoivent `IHttpClientFactory` par injection.
- **Extensions partagées** (`RepairIT.Shared/src/Extensions/HttpClientExtensions.cs`) :
  - `ExisteAsync(url)` : `true` si le service répond 200, `false` s'il répond 404 ;
  - `ObtenirAsync<T>(url)` : l'objet lu dans le JSON, ou `null` s'il répond 404.
  Toute autre réponse, ou un service arrêté, lève une `HttpRequestException`.
- **Vérification des identifiants** : à la création d'une réparation ou d'une vente, les trois vérifications sont lancées en parallèle (`Task.WhenAll`). Si un identifiant n'existe pas, le service lève l'exception correspondante (dans l'ordre client, ordinateur, utilisateur) et l'API répond **400** avec son message, par exemple `"Le client 12 n'existe pas"`. Si un service ne répond pas, l'API répond **503**.
- **Exceptions partagées** (`RepairIT.Shared/src/Exceptions`) : `ClientNonTrouveException`, `OrdinateurNonTrouveException` et `UtilisateurNonTrouveException` héritent de `RessourceNonTrouveeException`, ce qui permet de les intercepter avec un seul `catch` dans les controllers. `StockInsuffisantException` est à part car ce n'est pas une ressource manquante.


## Migrations (EF Core)

Outil à installer une fois : `dotnet tool install --global dotnet-ef`

Chaque microservice a ses propres migrations (dossier `Migrations` du projet). Les commandes se lancent depuis le dossier du service concerné ; `dotnet ef` lit la chaîne de connexion dans son `appsettings.json` :

```bat
cd RepairIT.CatalogService
dotnet ef migrations add NomDeLaMigration --output-dir Migrations
dotnet ef database update
```

(idem dans `RepairIT.UserService`, `RepairIT.CustomerService`, `RepairIT.RepairService` et `RepairIT.SalesService`)

Après une modification d'un modèle ou d'un `DbContext`, il suffit d'ajouter une migration dans le service concerné : elle sera appliquée automatiquement au prochain démarrage de l'API.

## Modèles de données

Base `repairit` :

| Service | Tables |
|---|---|
| CatalogService | `Ordinateurs` |
| UserService | `Utilisateurs` |
| CustomerService | `Clients` |
| RepairService | `Reparations` |
| SalesService | `Ventes` |

Les modèles sont dans `RepairIT.Shared/src/Models`. Les enums sont stockés en texte (ex. `"EnCours"`) et les dates en UTC.

Les services ne partagent pas de clés étrangères en base : `ClientId`, `OrdinateurId` et `UtilisateurId` d'une réparation ou d'une vente sont de simples identifiants qui renvoient vers les tables des autres microservices. Leur existence est vérifiée par appel HTTP à la création (voir *Communication entre microservices*).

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
| `Prix` | décimal (10,2) | prix de vente utilisé par le SalesService |
| `QuantiteEnStock` | int | diminué à chaque vente |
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

**Ventes** (SalesService)

| Colonne | Type | Contraintes |
|---|---|---|
| `Id` | int | clé primaire, auto-incrémentée |
| `DateVente` | date | indexée (filtres par période et tableau de bord) |
| `Quantite` | int | de 1 à 1000 |
| `PrixUnitaire` | décimal (10,2) | prix du catalogue au moment de la vente |
| `Montant` | décimal (12,2) | `Quantite × PrixUnitaire`, calculé par le service |
| `ClientId` | int | identifiant du client (CustomerService) |
| `OrdinateurId` | int | identifiant de l'ordinateur vendu (CatalogService) |
| `UtilisateurId` | int | identifiant de l'utilisateur qui a fait la vente (UserService) |

## Endpoints

Les créations renvoient **201** avec l'objet créé et l'en-tête `Location`, les lectures et modifications renvoient l'objet directement, et les erreurs renvoient `{ "message": "..." }`.

**CatalogService**

| Méthode | Route | Réponses |
|---|---|---|
| GET | `/api/ordinateurs` | 200 |
| GET | `/api/ordinateurs/{id}` | 200, 404 |
| POST | `/api/ordinateurs` | 201, 400 |
| PUT | `/api/ordinateurs/{id}` | 200, 400, 404 |
| PUT | `/api/ordinateurs/{id}/stock/retirer` | 200, 400 (quantité invalide ou stock insuffisant), 404 |
| PUT | `/api/ordinateurs/{id}/stock/ajouter` | 200, 400, 404 |
| DELETE | `/api/ordinateurs/{id}` | 204, 404 |

Corps des routes de stock : `{ "quantite": 2 }` (de 1 à 1000).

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
| POST | `/api/reparations` | 201, 400 (infos invalides, client, ordinateur ou utilisateur inexistant), 503 (service indisponible) |
| PUT | `/api/reparations/{id}/cloturer` | 200, 400, 404 |
| PUT | `/api/reparations/{id}/archiver` | 200, 400, 404 |

**SalesService**

| Méthode | Route | Réponses |
|---|---|---|
| GET | `/api/ventes?dateDebut=&dateFin=&clientId=` | 200, 400 (date de début après la date de fin ) avec les paramètre en optionnel |
| GET | `/api/ventes/{id}` | 200, 404 |
| POST | `/api/ventes` | 201, 400 (infos invalides, client, ordinateur ou utilisateur inexistant, stock insuffisant), 503 (service indisponible) |
| GET | `/api/statistiques` | 200 (tableau de bord) |
| GET | `/api/statistiques/chiffre-affaires` | 200 |
| GET | `/api/statistiques/chiffre-affaires/export` | 200 (fichier `chiffre-affaires.csv`) |
| GET | `/api/statistiques/top-produits?nombre=5` | 200, 400 (nombre inférieur à 1) |
| GET | `/api/statistiques/top-produits/export?nombre=5` | 200 (fichier `top-produits.csv`), 400 |

## Tests unitaires

`RepairIT.Tests` teste les services, car ils contiennent la logique métier de l'application (les classes du dossier `Services`). Les controllers ne sont pas testés : ils ne font qu'appeler le service et renvoyer le code HTTP.

- Chaque test utilise sa propre base EF Core en mémoire (`UseInMemoryDatabase(Guid.NewGuid().ToString())`).
- Les appels vers les autres microservices sont simulés, sans réseau, par deux classes du dossier `src/Fakes` :
  - `FauxHttpMessageHandler` répond 200 par défaut, 404 pour les URL déclarées introuvables, ou une réponse JSON choisie. Il garde aussi la liste des requêtes reçues, pour vérifier par exemple que le stock a bien été retiré ;
  - `FausseHttpClientFactory` fournit des `HttpClient` qui passent par ce handler.

Tests par service :
- `OrdinateurServiceTests` : création, liste, lecture, modification, suppression, cas introuvables, retrait de stock (stock diminué, retrait refusé si le stock est insuffisant), ajout de stock
- `UtilisateurServiceTests` : création, lecture, liste triée par nom, cas introuvable
- `ClientServiceTests` : création, modification, cas introuvable, export CSV (y compris les valeurs contenant `;` ou des guillemets)
- `ReparationServiceTests` : enregistrement, liste triée de la plus récente à la plus ancienne, clôture puis archivage, clôture refusée si déjà terminée, archivage refusé si pas finie, cas introuvables (clôture et archivage), refus si le client, l'ordinateur ou l'utilisateur n'existe pas
- `VenteServiceTests` : enregistrement avec le prix du catalogue et le montant calculé, liste triée de la plus récente à la plus ancienne, filtres par période (dernier jour inclus) et par client, période invalide, refus si le client, l'ordinateur ou l'utilisateur n'existe pas, retrait du stock, refus si le stock est insuffisant (aucune vente enregistrée), refus si le CatalogService refuse le retrait, stock remis si la vente ne peut pas être enregistrée
- `StatistiquesVenteServiceTests` : chiffre d'affaires total et par mois, top produits agrégé, nombre de produits invalide, tableau de bord sans vente et avec ventes, exports CSV
