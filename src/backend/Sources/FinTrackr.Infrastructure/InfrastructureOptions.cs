namespace FinTrackr.Infrastructure;

internal sealed record InfrastructureOptions
{
    public const string SectionName = "Infrastructure";

    public string DataDirectory { get; init; } = "data";

    public string DatabaseFileName { get; init; } = "fintrackr.db";
}
