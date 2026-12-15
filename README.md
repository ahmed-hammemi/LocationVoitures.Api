# LocationVoitures.Api

API REST du [TP3 de programmation Web et mobile de l’ENET’Com](https://cours-web.onebyte.tn/TP_S3/TP_ASPNET_WebAPI_Seance3.html). Elle permet de gérer les voitures et leurs catégories, puis de filtrer la flotte par catégorie.

Le projet utilise ASP.NET Core **.NET 10**, Entity Framework Core 10 et SQL Server LocalDB. Les [contrôleurs](Controllers) passent par les [repositories](Repositories) pour accéder aux données via [ApplicationDbContext](Data/ApplicationDbContext.cs).

## Démarrer sous Windows

Installer le SDK .NET 10 ou une version compatible et SQL Server Express LocalDB. La connexion `DefaultConnection` dans [appsettings.json](appsettings.json) cible la base `LocationVoitures` sur `(localdb)\MSSQLLocalDB`.

Depuis la racine du dépôt, restaurer les dépendances et compiler le projet.

```powershell
dotnet restore LocationVoitures.Api.csproj
dotnet build LocationVoitures.Api.csproj
```

Si la commande `dotnet ef` est absente, installer l’outil avec `dotnet tool install --global dotnet-ef --version 10.0.14`. Vérifier la base ciblée avant d’appliquer les [migrations](Migrations) fournies.

```powershell
dotnet ef database update --project LocationVoitures.Api.csproj
dotnet run --project LocationVoitures.Api.csproj --launch-profile https
```

Ouvrir [Swagger UI](https://localhost:7034/swagger/index.html). Dans Visual Studio, on peut aussi ouvrir [la solution](LocationVoitures.Api.slnx), sélectionner le profil **https** et lancer avec **Ctrl + F5** après la mise à jour de la base.

## Routes de l’API

| Action | Catégories | Voitures | Succès |
| --- | --- | --- | --- |
| Lister | `GET /api/Categories` | `GET /api/Voitures` | 200 |
| Consulter | `GET /api/Categories/{id}` | `GET /api/Voitures/{id}` | 200 |
| Créer | `POST /api/Categories` | `POST /api/Voitures` | 201 |
| Modifier | `PUT /api/Categories/{id}` | `PUT /api/Voitures/{id}` | 204 |
| Supprimer | `DELETE /api/Categories/{id}` | `DELETE /api/Voitures/{id}` | 204 |

**Filtrer par catégorie** avec `GET /api/Voitures/category/{categoryId}`. Cette route renvoie une liste, vide si aucune voiture ne correspond.

Pour un PUT, fournir l’objet complet avec le même `id` dans l’URL et le JSON. Une différence renvoie `400 Bad Request`. La consultation d’une voiture ou d’une catégorie inexistante par son identifiant renvoie `404 Not Found`.

> **Attention** — La suppression d’une catégorie entraîne celle des voitures associées. Vérifier son contenu avec le filtre avant de la supprimer.

## Exemple dans Swagger

1. Créer une catégorie avec `POST /api/Categories` et relever son `id` dans la réponse.

```json
{
  "libelle": "Sport",
  "description": "Voitures sportives",
  "imageUrl": "/images/categories/sport.jpg"
}
```

2. Créer une voiture avec `POST /api/Voitures`. Remplacer la valeur d’exemple `7` par l’identifiant obtenu.

```json
{
  "marque": "BMW",
  "modele": "M4",
  "matricule": "250-TN-1234",
  "annee": 2024,
  "prixJour": 350,
  "estDisponible": true,
  "categoryVoitureId": 7
}
```

3. Suivre l’URL de l’en-tête `Location` de la réponse `201 Created` pour relire la voiture avec sa catégorie. Si la catégorie a reçu l’identifiant `7`, utiliser `GET /api/Voitures/category/7` pour afficher toutes ses voitures.

## Tests Postman

Importer la [collection Postman v2.1](LocationVoitures_API.postman_collection.json), vérifier que `baseUrl` vaut `https://localhost:7034`, puis lancer **Run collection** dans l’ordre enregistré, avec l’API en cours d’exécution.

Les deux dossiers contiennent 15 requêtes et 26 assertions. Les scénarios créent leurs propres données, réutilisent les identifiants renvoyés et suppriment les enregistrements de test en fin de parcours.
