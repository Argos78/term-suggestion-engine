namespace TechnicalTest.TermSuggestionEngine.Application.Contracts.Responses;

public class TermSuggestionResponse
{
    public IEnumerable<string>? SuggestedTerms { get; init; }
}
