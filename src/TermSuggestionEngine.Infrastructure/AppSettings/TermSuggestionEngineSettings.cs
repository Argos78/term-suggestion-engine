namespace TechnicalTest.TermSuggestionEngine.Infrastructure.AppSettings;

public class TermSuggestionEngineSettings
{
    public TermsRepositorySettings TermsRepository { get; set; } = null!;
    public TermSuggestionSettings TermSuggestionSettings { get; set; } = null!;
}
