namespace TechnicalTest.TermSuggestionEngine.Domain.UnitTests.Utils;

public class AppTestFixture
{
    private readonly IServiceProvider _serviceProvider;

    public AppTestFixture()
    {
        _serviceProvider = new ServiceCollection()
            .AddLogging()
            .BuildServiceProvider();
    }

    public T GetService<T>() => _serviceProvider.GetService<T>()!;
}