namespace SuggestionEngine.Infrastructure.Algorithms;

using SuggestionEngine.Core.Interfaces;

/// <summary>
/// Algorithme de calcul de similarité basé sur la différence de sous-chaîne.
/// </summary>
public sealed class SubstringDifferenceAlgorithm : IAlgorithm
{
    /// <summary>
    /// Calcule le meilleur score de différence entre deux chaînes.
    /// </summary>
    /// <param name="source">La chaîne source</param>
    /// <param name="destination">La chaîne de destination</param>
    /// <returns>Le score de différence minimal trouvé</returns>
    public int CalculateSimilarityScore(string source, string destination)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);

        int best = int.MaxValue;
        int sourceLength = source.Length;

        for (int start = 0; start <= destination.Length - sourceLength; start++)
        {
            int difference = CalculateDifference(source, destination, start);
            
            if (difference < best)
            {
                best = difference;
            }

            if (best == 0)
            {
                break;
            }
        }

        return best;
    }

    /// <summary>
    /// Calcule la différence de caractères entre la source et une position donnée dans la destination.
    /// </summary>
    private static int CalculateDifference(string source, string destination, int startPosition)
    {
        int difference = 0;

        for (int i = 0; i < source.Length; i++)
        {
            if (source[i] != destination[startPosition + i])
            {
                difference++;
            }

            if (difference >= int.MaxValue / 2)
            {
                break;
            }
        }

        return difference;
    }
}
