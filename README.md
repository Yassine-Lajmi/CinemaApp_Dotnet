# CinemaApp

Application ASP.NET Core MVC (.NET 10) de gestion et de location de films, avec Entity Framework Core, ASP.NET Core Identity et MongoDB.

## Branches

| Branche | Contenu |
|---|---|
| `main` | TP1, TP2 et TP3 : gestion des films, genres et clients, bases SQL Server, avis MongoDB |
| `tp4` | TP4 : architecture en couches (services, repositories, ViewModels), Identity, rôles, locations et gestion des accès concurrents |

Les instructions ci-dessous concernent la branche `tp4`.

## Prérequis

- SDK .NET 10
- SQL Server Express (instance `.\SQLEXPRESS`)
- MongoDB Atlas ou un serveur MongoDB local (pour les avis)
- Git

## Installation

### Récupérer les deux branches

Un seul clonage suffit : il télécharge tout le dépôt, y compris les branches `main` et `tp4`.

```bash
git clone https://github.com/Yassine-Lajmi/CinemaApp_Dotnet.git
cd CinemaApp_Dotnet

# Créer la branche locale tp4, liée à origin/tp4
git switch tp4

# Revenir à main
git switch main
```

### Restaurer les dépendances

Placez-vous sur `tp4`, puis restaurez les paquets :

```bash
git switch tp4
dotnet restore
```

## Configuration

### SQL Server

Vérifiez les chaînes de connexion dans `appsettings.json` :

| Clé | Base | Contenu |
|---|---|---|
| `DefaultConnection` | `CinemaDb` | Films et genres |
| `RentalConnection` | `RentalDb` | Clients, abonnements et locations |
| `IdentityConnection` | `CineAppIdentity` | Utilisateurs et rôles |

Elles utilisent l'instance `.\SQLEXPRESS` avec l'authentification Windows. Si votre instance porte un autre nom, modifiez la valeur `Server` dans les trois chaînes.

### Compte administrateur (obligatoire)

Exécutez à la racine du projet, avec vos propres valeurs :

```bash
dotnet user-secrets set "Admin:Email" "admin@example.com"
dotnet user-secrets set "Admin:Password" "<MotDePasseAdmin>"
```

Le mot de passe doit contenir au moins 8 caractères, avec une majuscule, une minuscule et un chiffre. L'application ne démarre pas sans ces deux valeurs.

### MongoDB (nécessaire uniquement pour les avis)

```bash
dotnet user-secrets set "MongoDb:ConnectionString" "mongodb+srv://<utilisateur>:<motdepasse>@<cluster>.mongodb.net/"
dotnet user-secrets set "MongoDb:Database" "<nom_de_la_base>"
```

Avec MongoDB Atlas, ajoutez votre adresse IP dans **Network Access**. La section `MongoDb` de `appsettings.json` peut aussi être utilisée, mais n'y publiez jamais d'identifiants.

Pour vérifier les secrets enregistrés : `dotnet user-secrets list`.

## Création des bases de données

```bash
dotnet tool install --global dotnet-ef --version "10.0.16"

dotnet ef database update --context ApplicationDbContext
dotnet ef database update --context RentalDbContext
dotnet ef database update --context AppIdentityDbContext
```

Si `dotnet-ef` est déjà installé, remplacez `install` par `update`. Les migrations existantes créent les tables et insèrent les données initiales.

## Lancement

```bash
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

Ouvrez https://localhost:xxxx. Au premier démarrage, les rôles `Admin` et `Customer` et le compte administrateur sont créés automatiquement.
