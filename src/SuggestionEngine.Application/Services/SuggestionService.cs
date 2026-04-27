namespace SuggestionEngine.Application.Services;

using SuggestionEngine.Core.Domain;
using SuggestionEngine.Core.Interfaces;

/// <summary>
/// Service principal pour obtenir des suggestions basées sur un terme de recherche.
/// </summary>
public sealed class SuggestionService : ISuggestionService
{
    private readonly IAlgorithm _algorithm;

    /// <summary>
    /// Initialise une nouvelle instance de <see cref="SuggestionService"/>.
    /// </summary>
    /// <param name="algorithm">L'algorithme de similarité à utiliser</param>
    /// <exception cref="ArgumentNullException">Levée si l'algorithme est null</exception>
    public SuggestionService(IAlgorithm algorithm)
    {
        _algorithm = algorithm ?? throw new ArgumentNullException(nameof(algorithm));
    }

    /// <summary>
    /// Obtient des suggestions basées sur un terme et une liste de choix.
    /// </summary>
    /// <param name="term">Le terme de recherche</param>
    /// <param name="choices">Les choix disponibles</param>
    /// <param name="numberOfSuggestions">Le nombre de suggestions à retourner</param>
    /// <returns>Une collection de suggestions triées</returns>
    public IEnumerable<string> GetSuggestions(string term, IEnumerable<string> choices, int numberOfSuggestions)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(term);
        ArgumentNullException.ThrowIfNull(choices);
        
        if (numberOfSuggestions <= 0)
        {
            throw new ArgumentException("numberOfSuggestions must be greater than 0", nameof(numberOfSuggestions));
        }

        string normalizedTerm = term.ToLowerInvariant();

        var results = choices
            .Where(choice => !string.IsNullOrWhiteSpace(choice))
            .Select(choice => new SimilarityResult
            {
                Choice = choice.ToLowerInvariant(),
                SimilarityScore = _algorithm.CalculateSimilarityScore(normalizedTerm, choice.ToLowerInvariant()),
                LengthDifference = Math.Abs(choice.Length - term.Length)
            })
            .OrderBy(result => result.SimilarityScore)
            .ThenBy(result => result.LengthDifference)
            .ThenBy(result => result.Choice)
            .Take(numberOfSuggestions)
            .Select(result => result.Choice);

        return results;
    }
}
