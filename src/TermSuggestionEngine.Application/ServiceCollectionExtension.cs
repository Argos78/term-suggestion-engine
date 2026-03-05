namespace TechnicalTest.TermSuggestionEngine.Application;

public static class ServiceCollectionExtension
{
    public static IServiceCollection ConfigureApplicationServices(this IServiceCollection services)
    {
        return services.AddSingleton<ITermSuggestionAppService, TermSuggestionAppService>();
    }
}
