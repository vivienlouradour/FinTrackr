namespace FinTrackr.Infrastructure;

/// <summary>
/// Represents the infrastructure options read from the application configuration.
/// </summary>
internal sealed record InfrastructureOptions
{
    /// <summary>
    /// The name of the configuration section holding the options.
    /// </summary>
    public const string SectionName = "Infrastructure";

    /// <summary>
    /// Gets the directory used for application data, either absolute or relative to the application directory.
    /// </summary>
    public string DataDirectory { get; init; } = "data";

    /// <summary>
    /// Gets the file name of the application database.
    /// </summary>
    public string DatabaseFileName { get; init; } = "fintrackr.db";
}
