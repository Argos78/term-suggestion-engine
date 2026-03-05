namespace TechnicalTest.TermSuggestionEngine.Infrastructure.Calculators;

internal class HammingDistanceCalculator : ITermsDistanceCalculator
{
    public int CalculateDistance(string term1, string term2)
    {
        if (term1.Length != term2.Length)
        {
            throw new DistanceCalculationException(DistanceErrors.HammingLengthMismatch);
        }

        return term1 == term2
            ? 0
            : term1.Where((t, i) => t != term2[i]).Count();
    }
}