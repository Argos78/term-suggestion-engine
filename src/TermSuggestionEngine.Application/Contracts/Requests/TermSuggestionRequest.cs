namespace TechnicalTest.TermSuggestionEngine.Application.Contracts.Requests;

public class TermSuggestionRequest
{
    public string Pattern { get; init; } = null!;

    public int NumberOfSuggestions { get; init; } = 2;
}
