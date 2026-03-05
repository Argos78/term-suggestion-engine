namespace TechnicalTest.TermSuggestionEngine.Domain.Services;

internal class TermSuggestionService(
    ITermsDistanceCalculator termsDistanceCalculator,
    ITermsRepository termsRepository,
    IOptions<TermSuggestionOptions> options,
    ILogger<TermSuggestionService> logger) : ITermSuggestionService
{
    public async Task<IEnumerable<string>> GetTermSuggestionsAsync(string pattern, int numberOfSuggestions, CancellationToken ct)
    {
        var suggestionsByDistance = new Dictionary<int, List<string>>();
        var terms = await termsRepository.GetAllTermsAsync(CancellationToken.None);

        foreach (var term in terms)
        {
            try
            {
                var matchingPrefixIndex = term.IndexOf(pattern[..options.Value.MatchingPrefixLength], StringComparison.Ordinal);

                if (TryGetCandidateSegment(term, pattern, matchingPrefixIndex, out var candidateSegment))
                {
                    var distance = termsDistanceCalculator.CalculateDistance(pattern, candidateSegment);

                    if (!suggestionsByDistance.TryGetValue(distance, out var suggestionsForDistance))
                    {
                        suggestionsForDistance = [];
                        suggestionsByDistance[distance] = suggestionsForDistance;
                    }

                    suggestionsForDistance.Add(term);
                }
            }
            catch (DistanceCalculationException e)
            {
                logger.LogError(LogMessages.DistanceCalculationError, pattern, term, e.Message);
            }
        }

        var suggestions = suggestionsByDistance.OrderBy(g => g.Key)
                     .SelectMany(g => g.Value
                        .OrderBy(t => t.Length)
                        .ThenBy(t => t))
                     .Take(numberOfSuggestions).ToList();

        return suggestions;
    }

    private static bool TryGetCandidateSegment(string term, string pattern, int startIndex, out string candidateSegment)
    {
        if (startIndex < 0 || startIndex + pattern.Length > term.Length)
        {
            candidateSegment = string.Empty;

            return false;
        }

        candidateSegment = term.Substring(startIndex, pattern.Length);

        return true;
    }
}
