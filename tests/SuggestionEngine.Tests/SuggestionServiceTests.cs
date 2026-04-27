namespace SuggestionEngine.Tests;

using Xunit;
using SuggestionEngine.Application.Services;
using SuggestionEngine.Infrastructure.Algorithms;

/// <summary>
/// Tests pour le service de suggestions.
/// </summary>
public sealed class SuggestionServiceTests
{
    private readonly SuggestionService _suggestionService;

    public SuggestionServiceTests()
    {
        var algorithm = new SubstringDifferenceAlgorithm();
        _suggestionService = new SuggestionService(algorithm);
    }

    [Fact]
    public void GetSuggestions_WithValidInputs_ReturnsSuggestions()
    {
        // Arrange
        string searchTerm = "test";
        var choices = new[] { "testing", "tested", "tester", "toast", "beast" };
        int maxSuggestions = 3;

        // Act
        var result = _suggestionService.GetSuggestions(searchTerm, choices, maxSuggestions).ToList();

        // Assert
        Assert.NotEmpty(result);
        Assert.True(result.Count <= maxSuggestions);
    }

    [Fact]
    public void GetSuggestions_WithNullOrEmptyTerm_ThrowsArgumentException()
    {
        // Arrange
        var choices = new[] { "apple", "banana" };

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            _suggestionService.GetSuggestions(null!, choices, 5));
    }

    [Fact]
    public void GetSuggestions_WithNullChoices_ThrowsArgumentNullException()
    {
        // Arrange
        string searchTerm = "test";

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            _suggestionService.GetSuggestions(searchTerm, null!, 5));
    }

    [Fact]
    public void GetSuggestions_WithInvalidNumberOfSuggestions_ThrowsArgumentException()
    {
        // Arrange
        string searchTerm = "test";
        var choices = new[] { "testing", "tested" };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
            _suggestionService.GetSuggestions(searchTerm, choices, 0));
    }

    [Fact]
    public void GetSuggestions_WithEmptyChoices_ReturnsEmpty()
    {
        // Arrange
        string searchTerm = "test";
        var choices = Array.Empty<string>();
        int maxSuggestions = 5;

        // Act
        var result = _suggestionService.GetSuggestions(searchTerm, choices, maxSuggestions).ToList();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void GetSuggestions_WithCaseInsensitive_ReturnsCaseInsensitiveSuggestions()
    {
        // Arrange
        string searchTerm = "TEST";
        var choices = new[] { "Testing", "TESTED", "tester" };
        int maxSuggestions = 3;

        // Act
        var result = _suggestionService.GetSuggestions(searchTerm, choices, maxSuggestions).ToList();

        // Assert
        Assert.NotEmpty(result);
        Assert.All(result, r => Assert.True(r.All(c => char.IsLower(c))));
    }
}
