namespace TechnicalTest.TermSuggestionEngine.Api.Setup;

internal static class ServiceCollectionExtensions
{
    internal static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.ConfigureInfrastructureServices(configuration);

        return services;
    }
}
