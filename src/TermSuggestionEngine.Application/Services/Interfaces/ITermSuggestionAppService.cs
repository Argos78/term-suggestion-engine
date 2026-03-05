namespace TechnicalTest.TermSuggestionEngine.Application.Services.Interfaces;

public interface ITermSuggestionAppService
{
    Task<TermSuggestionResponse> GetTermSuggestionsAsync(TermSuggestionRequest request);
}
