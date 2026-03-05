namespace TechnicalTest.TermSuggestionEngine.Domain.Interfaces;

public interface ITermsRepository
{
    Task<IReadOnlyList<string>> GetAllTermsAsync(CancellationToken ct);
}
