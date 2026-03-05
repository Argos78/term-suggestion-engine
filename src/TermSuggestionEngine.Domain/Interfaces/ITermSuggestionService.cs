namespace TechnicalTest.TermSuggestionEngine.Domain.Interfaces;

public interface ITermSuggestionService
{
    Task<IEnumerable<string>> GetTermSuggestionsAsync(string pattern, int numberOfSuggestions, CancellationToken ct);
}