namespace TechnicalTest.TermSuggestionEngine.Domain.Interfaces;

public interface ITermsDistanceCalculator
{
    int CalculateDistance(string str1, string str2);
}