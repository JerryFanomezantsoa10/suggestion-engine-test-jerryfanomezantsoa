namespace SuggestionEngine.Application.Dtos;

/// <summary>
/// Représente une réponse de suggestions.
/// </summary>
public sealed class SuggestionResponse
{
    /// <summary>
    /// Obtient ou définit les suggestions retournées.
    /// </summary>
    public required IEnumerable<string> Suggestions { get; init; }

    /// <summary>
    /// Obtient ou définit le nombre de suggestions trouvées.
    /// </summary>
    public int SuggestionCount => Suggestions.Count();
}
