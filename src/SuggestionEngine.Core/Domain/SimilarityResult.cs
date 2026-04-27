namespace SuggestionEngine.Core.Domain;

/// <summary>
/// Représente le résultat d'une comparaison de similarité.
/// </summary>
public sealed class SimilarityResult
{
    /// <summary>
    /// Obtient le choix comparé.
    /// </summary>
    public required string Choice { get; init; }

    /// <summary>
    /// Obtient le score de similarité.
    /// </summary>
    public required int SimilarityScore { get; init; }

    /// <summary>
    /// Obtient la différence de longueur entre les chaînes.
    /// </summary>
    public required int LengthDifference { get; init; }
}
