namespace TechnicalTest.TermSuggestionEngine.Domain.UnitTests;

public class TermSuggestionServiceTests(AppTestFixture appTestFixture) : IClassFixture<AppTestFixture>
{
    private readonly ITermsDistanceCalculator _termsDistanceCalculatorMock = Substitute.For<ITermsDistanceCalculator>();
    private readonly ITermsRepository _termsRepositoryMock = Substitute.For<ITermsRepository>();
    private readonly IOptions<TermSuggestionOptions> _options = appTestFixture.GetService<IOptions<TermSuggestionOptions>>();
    private readonly ILogger<TermSuggestionService> _logger = appTestFixture.GetService<ILogger<TermSuggestionService>>();

    [Fact]
    public async Task ShouldNotGiveAnySuggestionForAnEmptyCandidatesList()
    {
        //Arrange
        var pattern = "gros";

        _termsRepositoryMock.GetAllTermsAsync(CancellationToken.None).Returns([]);

        var termSuggestionService = new TermSuggestionService(_termsDistanceCalculatorMock, _termsRepositoryMock, _options, _logger);

        //Act
        var results = await termSuggestionService.GetTermSuggestionsAsync(pattern, 2, CancellationToken.None);

        //Assert
        results.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotGiveAnySuggestionOnDistanceCalculationFailure()
    {
        //Arrange
        var pattern = "gros";
        var candidates = new List<string> { "gre", "gra", "gri", "gru"};

        _termsRepositoryMock.GetAllTermsAsync(CancellationToken.None).Returns(candidates);
        _termsDistanceCalculatorMock.CalculateDistance(pattern, Arg.Any<string>()).Throws(new DistanceCalculationException(DistanceErrors.HammingLengthMismatch));

        var termSuggestionService = new TermSuggestionService(_termsDistanceCalculatorMock, _termsRepositoryMock, _options, _logger);

        //Act
        var results = await termSuggestionService.GetTermSuggestionsAsync(pattern, 2, CancellationToken.None);

        //Assert
        results.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldGiveSuggestionsOnlyWithinRelevantCandidatesFromList()
    {
        //Arrange
        var pattern = "gros";
        var candidates = new List<string> { "gre", "gris", "gru", "gras" };

        _termsRepositoryMock.GetAllTermsAsync(CancellationToken.None).Returns(candidates);
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "gre").Throws(new DistanceCalculationException(DistanceErrors.HammingLengthMismatch));
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "gris").Returns(1);
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "gru").Throws(new DistanceCalculationException(DistanceErrors.HammingLengthMismatch));
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "gras").Returns(1);

        var termSuggestionService = new TermSuggestionService(_termsDistanceCalculatorMock, _termsRepositoryMock, _options, _logger);

        //Act
        var results = await termSuggestionService.GetTermSuggestionsAsync(pattern, 4, CancellationToken.None);

        //Assert
        results.Count().Should().Be(2);
        results.Should().BeEquivalentTo(["gras", "gris"]);
    }

    [Fact]
    public async Task ShouldGiveAsManySuggestionsAsNumberOfSuggestionsOptionValueWhenTermsListIsLargeEnough()
    {
        //Arrange
        var pattern = "gros";
        var candidates = new List<string> { "gre", "gris", "gru", "gras" };

        _termsRepositoryMock.GetAllTermsAsync(CancellationToken.None).Returns(candidates);
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "gre").Throws(new DistanceCalculationException(DistanceErrors.HammingLengthMismatch));
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "gris").Returns(1);
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "gru").Throws(new DistanceCalculationException(DistanceErrors.HammingLengthMismatch));
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "gras").Returns(1);

        var termSuggestionService = new TermSuggestionService(_termsDistanceCalculatorMock, _termsRepositoryMock, _options, _logger);

        //Act
        var results = await termSuggestionService.GetTermSuggestionsAsync(pattern, 4, CancellationToken.None);

        //Assert
        results.Count().Should().Be(2);
        results.Should().BeEquivalentTo(["gras", "gris"]);
    }

    [Fact]
    public async Task ShouldGiveTheWholeSuggestionsWhenNumberOfSuggestionsOptionValueIsGreaterThanTermsListCount()
    {
        //Arrange
        var pattern = "gros";
        var candidates = new List<string> { "grise", "gris", "grasse", "gras" };

        _termsRepositoryMock.GetAllTermsAsync(CancellationToken.None).Returns(candidates);
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "grise").Returns(1);
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "gris").Returns(1);
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "grasse").Returns(1);
        _termsDistanceCalculatorMock.CalculateDistance(pattern, "gras").Returns(1);

        var termSuggestionService = new TermSuggestionService(_termsDistanceCalculatorMock, _termsRepositoryMock, _options, _logger);

        //Act
        var results = await termSuggestionService.GetTermSuggestionsAsync(pattern, 5, CancellationToken.None);

        //Assert
        results.Count().Should().Be(4);
        results.Should().ContainInOrder(["gras", "gris", "grise", "grasse"]);
    }
}
