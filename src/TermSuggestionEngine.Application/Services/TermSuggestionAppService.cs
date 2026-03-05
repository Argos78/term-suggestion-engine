namespace TechnicalTest.TermSuggestionEngine.Application.Services;

internal class TermSuggestionAppService(ITermSuggestionService termSuggestionService) : ITermSuggestionAppService
{
    public async Task<TermSuggestionResponse> GetTermSuggestionsAsync(TermSuggestionRequest request)
    {
        var suggestions = await termSuggestionService.GetTermSuggestionsAsync(request.Pattern, request.NumberOfSuggestions, CancellationToken.None);

        return new TermSuggestionResponse
        {
            SuggestedTerms = suggestions
        };
    }
}
