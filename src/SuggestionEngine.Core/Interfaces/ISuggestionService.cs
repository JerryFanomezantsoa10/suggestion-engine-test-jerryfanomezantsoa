namespace SuggestionEngine.Core.Interfaces;

/// <summary>
/// Interface définissant le contrat pour le service de suggestions.
/// </summary>
public interface ISuggestionService
{
    /// <summary>
    /// Obtient des suggestions basées sur un terme et une liste de choix.
    /// </summary>
    /// <param name="term">Le terme de recherche</param>
    /// <param name="choices">Les choix disponibles</param>
    /// <param name="numberOfSuggestions">Le nombre de suggestions à retourner</param>
    /// <returns>Une collection de suggestions triées</returns>
    IEnumerable<string> GetSuggestions(string term, IEnumerable<string> choices, int numberOfSuggestions);
}
