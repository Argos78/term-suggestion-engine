namespace TechnicalTest.TermSuggestionEngine.Infrastructure.Configuration;

public static class ServiceCollectionExtension
{
    public static IServiceCollection ConfigureInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var appSettings = services.AddConfigSection<TermSuggestionEngineSettings>(configuration);

        ArgumentNullException.ThrowIfNull(appSettings);

        return services
            .ConfigureDomainServices()
            .ConfigureApplicationServices()
            .AddRepositories(appSettings)
            .AddSingleton<ITermsDistanceCalculator, HammingDistanceCalculator>();
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services, TermSuggestionEngineSettings appSettings)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(appSettings);

        AddFileTermsRepository(services, appSettings);

        return services;
    }

    private static void AddFileTermsRepository(IServiceCollection services, TermSuggestionEngineSettings appSettings)
    {
        var configuredPath = appSettings.TermsRepository.FilePath ?? string.Empty;
        var absolutePath = PathResolver.ResolveFilePath(typeof(FileTermsRepository), configuredPath);

        services.AddSingleton<ITermsRepository>(_ => new FileTermsRepository(absolutePath));
    }

    private static TConfig AddConfigSection<TConfig>(this IServiceCollection services, IConfiguration configuration)
        where TConfig : class, new()
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(services);

        var config = new TConfig();

        configuration.Bind(config);
        services.AddSingleton(config);

        return config;
    }
}
