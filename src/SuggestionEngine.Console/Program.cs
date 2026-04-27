using SuggestionEngine.Application.Services;
using SuggestionEngine.Infrastructure.Algorithms;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("SuggestionEngine - Application Demo\n");

        var algorithm = new SubstringDifferenceAlgorithm();
        var service = new SuggestionService(algorithm);

        TestGros(service);
        Console.WriteLine("\n" + new string('-', 50) + "\n");

        TestExample1(service);
        TestExample2(service);
        InteractiveSearch(service);
    }

    static void TestExample1(SuggestionService service)
    {
        Console.WriteLine("Test 1 - Recherche avec le terme 'test'");
        Console.WriteLine("--------------------------------------");

        string term = "test";
        var words = new[] { "testing", "tested", "tester", "toast", "beast", "pest", "testament" };
        int count = 3;

        Console.WriteLine($"Terme : '{term}'");
        Console.WriteLine($"Mots disponibles : {string.Join(", ", words)}");
        Console.WriteLine($"Nombre de suggestions : {count}\n");

        var results = service.GetSuggestions(term, words, count).ToList();

        Console.WriteLine("Resultats :");
        for (int i = 0; i < results.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {results[i]}");
        }

        Console.WriteLine();
    }

    static void TestGros(SuggestionService service)
    {
        Console.WriteLine("Test Gros - Cas specifique");
        Console.WriteLine("---------------------------");

        string term = "gros";
        var words = new[] { "gros", "gras", "graisse", "agressif", "go", "ros", "gro" };
        int count = 5;

        Console.WriteLine($"Terme : '{term}'");
        Console.WriteLine($"Mots disponibles : {string.Join(", ", words)}");
        Console.WriteLine($"Nombre de suggestions : {count}\n");

        var results = service.GetSuggestions(term, words, count).ToList();

        Console.WriteLine("Resultats attendus : gros, gras, graisse, agressif");
        Console.WriteLine("Resultats obtenus :");
        for (int i = 0; i < results.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {results[i]}");
        }

        Console.WriteLine();
    }

    static void TestExample2(SuggestionService service)
    {
        Console.WriteLine("Test 2 - Recherche avec le terme 'prog'");
        Console.WriteLine("---------------------------------------");

        string term = "prog";
        var words = new[] { "program", "progress", "programmer", "project", "property", "proposal" };
        int count = 4;

        Console.WriteLine($"Terme : '{term}'");
        Console.WriteLine($"Mots disponibles : {string.Join(", ", words)}");
        Console.WriteLine($"Nombre de suggestions : {count}\n");

        var results = service.GetSuggestions(term, words, count).ToList();

        Console.WriteLine("Resultats :");
        for (int i = 0; i < results.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {results[i]}");
        }

        Console.WriteLine();
    }

    static void InteractiveSearch(SuggestionService service)
    {
        Console.WriteLine("Mode interactif");
        Console.WriteLine("---------------\n");

        while (true)
        {
            Console.Write("Entrez un terme (ou 'exit' pour quitter) : ");
            string input = Console.ReadLine();

            if (input?.Equals("exit", StringComparison.OrdinalIgnoreCase) ?? false)
            {
                Console.WriteLine("Fermeture de l'application.");
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Entree invalide.\n");
                continue;
            }

            Console.Write("Nombre de suggestions : ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Nombre invalide.\n");
                continue;
            }

            var words = new[]
            {
                "apple", "application", "apply", "apropos",
                "banana", "band", "bench", "ball",
                "computer", "computing", "compile", "complete",
                "design", "designer", "develop", "developer",
                "execute", "example", "exercise", "explain"
            };

            try
            {
                var results = service.GetSuggestions(input, words, count).ToList();

                if (results.Count == 0)
                {
                    Console.WriteLine("Aucune suggestion trouvee.\n");
                }
                else
                {
                    Console.WriteLine($"\nSuggestions pour '{input}' :\n");
                    for (int i = 0; i < results.Count; i++)
                    {
                        Console.WriteLine($"  {i + 1}. {results[i]}");
                    }
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}\n");
            }
        }
    }
}
