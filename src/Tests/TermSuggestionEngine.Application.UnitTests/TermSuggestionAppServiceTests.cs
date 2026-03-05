namespace TechnicalTest.TermSuggestionEngine.Application.UnitTests;

public class TermSuggestionAppServiceTests
{
    [Fact]
    public async Task TermSuggestionAppServiceShouldRelyOnUnderlyingTermSuggestionService()
    {
        //Arrange
        var termSuggestionServiceMock = Substitute.For<ITermSuggestionService>();
        var termSuggestionAppService = new TermSuggestionAppService(termSuggestionServiceMock);

        //Act
        await termSuggestionAppService.GetTermSuggestionsAsync(new TermSuggestionRequest { Pattern = "test", NumberOfSuggestions = 2 });

        //Assert
        await termSuggestionServiceMock.Received().GetTermSuggestionsAsync("test", 2, CancellationToken.None);
    }

    [Fact]
    public async Task GetTermSuggestionsShouldReturnResponseWithSuggestedTerms()
    {
        // Arrange
        var termSuggestionService = Substitute.For<ITermSuggestionService>();
        var expected = new List<string> { "alpha", "beta" };

        termSuggestionService.GetTermSuggestionsAsync(Arg.Any<string>(), Arg.Any<int>(), CancellationToken.None)
                             .Returns(Task.FromResult(expected.AsEnumerable()));

        var sut = new TermSuggestionAppService(termSuggestionService);

        var request = new TermSuggestionRequest { Pattern = "p", NumberOfSuggestions = 2 };

        // Act
        var result = await sut.GetTermSuggestionsAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.SuggestedTerms.Should().BeEquivalentTo(expected);
    }
}
