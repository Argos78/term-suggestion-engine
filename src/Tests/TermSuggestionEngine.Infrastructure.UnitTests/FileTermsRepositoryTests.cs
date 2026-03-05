namespace TechnicalTest.TermSuggestionEngine.Infrastructure.UnitTests;

public class FileTermsRepositoryTests
{
    [Fact]
    public void ShouldThrowArgumentExceptionForNonExistingFilePath()
    {
        //Arrange
        var filePath = "notExistingFilePath";

        //Act
        var act = () => new FileTermsRepository(filePath);

        //Assert
        act.Should().Throw<FileNotFoundException>().WithMessage($"Terms file not found: {filePath}");
    }

    [Fact]
    public void ShouldThrowArgumentExceptionForNullFilePath()
    {
        //Arrange
        string filePath = null!;

        //Act
        var act = () => new FileTermsRepository(filePath);

        //Assert
        act.Should().Throw<FileNotFoundException>().WithMessage($"Terms file not found: {filePath}");
    }

    [Theory]
    [InlineData("testdata/terms1.txt", 3)]
    [InlineData("testdata/terms2.txt", 6)]
    public async Task ShouldGetAllTermsFromCorrespondingFilePath(string filePath, int expectedTermsCount)
    {
        //Arrange
        var termsRepository = new FileTermsRepository(filePath);

        //Act
        var result = await termsRepository.GetAllTermsAsync();

        //Assert
        result.Count().Should().Be(expectedTermsCount);
    }
}
