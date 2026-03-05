namespace TechnicalTest.TermSuggestionEngine.Infrastructure.UnitTests;

public class HammingDistanceCalculatorTests
{
    [Fact]
    public void ShouldThrowArgumentExceptionOnStringLengthsMismatch()
    {
        //Arrange
        var shortString = "s";
        var longString = "aLongString";
        var hammingDistanceCalculator = new HammingDistanceCalculator();

        //Act
        var act = () => hammingDistanceCalculator.CalculateDistance(shortString, longString);

        //Assert
        act.Should().Throw<DistanceCalculationException>().WithMessage(DistanceErrors.HammingLengthMismatch);
    }

    [Theory]
    [InlineData("gros", "gros", 0)]
    [InlineData("gros", "gris", 1)]
    [InlineData("gros", "grue", 2)]
    [InlineData("gros", "glue", 3)]
    public void ShouldCalculateTheExpectedEditDistance(string str1, string str2, int expectedEditDistance)
    {
        //Arrange
        var hammingDistanceCalculator = new HammingDistanceCalculator();

        //Act
        var result = hammingDistanceCalculator.CalculateDistance(str1, str2);

        //Assert
        result.Should().Be(expectedEditDistance);
    }
}
