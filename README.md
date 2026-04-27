# SuggestionEngine

Un projet .NET 8 complet suivant les principes Clean Code et SOLID, implémentant un moteur de suggestions.

## Structure du Projet

```
SuggestionEngine/
├── src/
│   ├── SuggestionEngine.Core/              # Couche de domaine et interfaces
│   │   ├── Domain/                        # Objets du domaine
│   │   │   └── SimilarityResult.cs        # Résultat de comparaison
│   │   └── Interfaces/                    # Contrats
│   │       ├── ISuggestionService.cs      # Interface du service
│   │       └── IAlgorithm.cs              # Interface de l'algorithme
│   │
│   ├── SuggestionEngine.Application/       # Couche application
│   │   ├── Services/                      # Services applicatifs
│   │   │   └── SuggestionService.cs       # Service principal
│   │   └── Dtos/                          # Transfert de données
│   │       ├── SuggestionRequest.cs       # Requête
│   │       └── SuggestionResponse.cs      # Réponse
│   │
│   └── SuggestionEngine.Infrastructure/    # Couche infrastructure
│       └── Algorithms/
│           └── SubstringDifferenceAlgorithm.cs  # Implémentation
│
├── tests/
│   └── SuggestionEngine.Tests/             # Tests unitaires xUnit
│       └── SuggestionServiceTests.cs       # Tests du service
│
├── SuggestionEngine.sln                    # Fichier solution
└── README.md                               # Ce fichier
```

## Principes Appliqués

### Clean Code
- ✅ Noms explicites et significatifs
- ✅ Fonctions petites et responsabilité unique
- ✅ Documentation XML complète
- ✅ Pas de "magic numbers"
- ✅ Gestion d'erreurs appropriée

### SOLID
- **S**ingle Responsibility: Chaque classe a une seule raison de changer
- **O**pen/Closed: Ouvert à l'extension, fermé à la modification
- **L**iskov Substitution: Les implémentations peuvent remplacer les abstractions
- **I**nterface Segregation: Interfaces petit et spécialisées
- **D**ependency Inversion: Dépend des abstractions, pas des concrétions

### Architecture en Couches
- **Core**: Logique métier pure et interfaces
- **Application**: Cas d'usage et DTOs
- **Infrastructure**: Implémentations techniques

## Prérequis

- .NET SDK 8.0 ou supérieur
- Visual Studio 2022, VS Code ou autre IDE compatible

## Installation

1. Clonez le projet
2. Naviguez dans le répertoire du projet
3. Restaurez les dépendances:

```bash
dotnet restore
```

## Build

```bash
dotnet build
```

## Tests

```bash
dotnet test
```

## Utilisation

```csharp
using SuggestionEngine.Application.Services;
using SuggestionEngine.Infrastructure.Algorithms;

// Créer l'algorithme
var algorithm = new SubstringDifferenceAlgorithm();

// Créer le service
var suggestionService = new SuggestionService(algorithm);

// Utiliser le service
var choices = new[] { "apple", "application", "apply", "app" };
var suggestions = suggestionService.GetSuggestions("app", choices, 3);

foreach (var suggestion in suggestions)
{
    Console.WriteLine(suggestion);
}
```

## Fonctionnalités

- **Recherche de suggestions** basée sur la similarité de chaînes
- **Algorithme configurable** via l'interface IAlgorithm
- **Validation robuste** des entrées
- **Tri intelligent** par score de similarité, longueur et ordre alphabétique
- **Tests unitaires complets** avec xUnit

## Extensibilité

Pour ajouter un nouvel algorithme:

1. Créez une classe implémentant `IAlgorithm` dans le dossier `Algorithms`
2. Injectez-la dans `SuggestionService`
3. Ajoutez les tests correspondants

## Licence

MIT
