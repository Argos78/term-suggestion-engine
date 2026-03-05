namespace TechnicalTest.TermSuggestionEngine.Shared.Utilities;

public static class PathResolver
{
    public static string ResolveFilePath(Type anchorAssemblyType, string configuredPath)
    {
        if (string.IsNullOrWhiteSpace(configuredPath))
        {
            throw new InvalidOperationException(ConfigurationErrors.MissingTermsRepositoryFilePath);
        }

        var assemblyDir = Path.GetDirectoryName(anchorAssemblyType.Assembly.Location);
        if (string.IsNullOrWhiteSpace(assemblyDir))
        {
            assemblyDir = AppContext.BaseDirectory;
        }

        return Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(assemblyDir, configuredPath);
    }
}
