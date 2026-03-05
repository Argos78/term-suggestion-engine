namespace TechnicalTest.TermSuggestionEngine.Infrastructure.Repositories;

public class FileTermsRepository : ITermsRepository
{
    private IReadOnlyList<string>? _terms;
    private readonly string _filePath;
    private readonly Lock _syncLock = new();

    public FileTermsRepository(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Terms file not found: {filePath}");
        }

        _filePath = filePath;
    }

    public async Task<IReadOnlyList<string>> GetAllTermsAsync(CancellationToken cancellationToken = default)
    {
        if (_terms != null)
        {
            return _terms;
        }

        var lines = await File.ReadAllLinesAsync(_filePath, cancellationToken)
                                     .ConfigureAwait(false);

        var list = lines
                   .Select(line => line.Trim().ToLowerInvariant())
                   .Where(line => !string.IsNullOrWhiteSpace(line))
                   .Distinct()
                   .ToList()
                   .AsReadOnly();

        lock (_syncLock)
        {
            _terms ??= list;

            return _terms;
        }
    }
}
