namespace SuggestionEngine.Core.Interfaces;

/// <summary>
/// Interface définissant le contrat pour un algorithme de correspondance.
/// </summary>
public interface IAlgorithm
{
    /// <summary>
    /// Calcule un score de similarité entre deux chaînes.
    /// </summary>
    /// <param name="source">La chaîne source</param>
    /// <param name="destination">La chaîne de destination</param>
    /// <returns>Un score représentant la similarité</returns>
    int CalculateSimilarityScore(string source, string destination);
}
