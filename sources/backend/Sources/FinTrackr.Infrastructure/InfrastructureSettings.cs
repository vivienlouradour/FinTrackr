using System.Text.RegularExpressions;

namespace FinTrackr.Infrastructure;

/// <summary>
/// Represents the validated infrastructure settings.
/// </summary>
internal sealed partial class InfrastructureSettings
{
    private InfrastructureSettings(string dataDirectoryPath, string databaseFileName)
    {
        this.DataDirectoryPath = dataDirectoryPath;
        this.DatabaseFileName = databaseFileName;
    }

    /// <summary>
    /// Gets the path to the directory used for application data.
    /// </summary>
    public string DataDirectoryPath { get; }

    /// <summary>
    /// Gets the file name for the application database.
    /// </summary>
    public string DatabaseFileName { get; }

    /// <summary>
    /// Validates the options and converts them to settings.
    /// </summary>
    /// <param name="options">The options to parse.</param>
    /// <returns>The validated settings.</returns>
    /// <exception cref="InvalidOperationException">Thrown when an option is invalid.</exception>
    public static InfrastructureSettings Parse(InfrastructureOptions options)
    {
        if (!DatabaseFileNameRegex().IsMatch(options.DatabaseFileName))
        {
            throw new InvalidOperationException($"Incorrect '{InfrastructureOptions.SectionName}:{nameof(options.DatabaseFileName)}' option : '{options.DatabaseFileName}. Expected format : 'file-name_example01.db'.");
        }

        if (string.IsNullOrWhiteSpace(options.DataDirectory))
        {
            throw new InvalidOperationException($"Incorrect '{InfrastructureOptions.SectionName}:{nameof(options.DatabaseFileName)}' option : '{options.DatabaseFileName}. Cannot be empty.");
        }

        var dataDirectoryFullPath = Path.IsPathFullyQualified(options.DataDirectory)
            ? Path.GetFullPath(options.DataDirectory)
            : Path.GetFullPath(options.DataDirectory, AppContext.BaseDirectory);

        return new InfrastructureSettings(dataDirectoryFullPath, options.DatabaseFileName);
    }

    [GeneratedRegex(@"^[a-zA-Z0-9_-]+\.db$")]
    private static partial Regex DatabaseFileNameRegex();
}
