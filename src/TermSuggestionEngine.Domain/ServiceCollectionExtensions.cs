namespace TechnicalTest.TermSuggestionEngine.Domain;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection ConfigureDomainServices(this IServiceCollection services)
    {
        return services.AddSingleton<ITermSuggestionService, TermSuggestionService>();
    }
}
