namespace SuggestionEngine.Application.Dtos;

/// <summary>
/// Représente une requête de suggestions.
/// </summary>
public sealed class SuggestionRequest
{
    /// <summary>
    /// Obtient ou définit le terme de recherche.
    /// </summary>
    public required string SearchTerm { get; init; }

    /// <summary>
    /// Obtient ou définit les choix disponibles.
    /// </summary>
    public required IEnumerable<string> Choices { get; init; }

    /// <summary>
    /// Obtient ou définit le nombre de suggestions à retourner.
    /// </summary>
    public required int MaxSuggestions { get; init; }
}
