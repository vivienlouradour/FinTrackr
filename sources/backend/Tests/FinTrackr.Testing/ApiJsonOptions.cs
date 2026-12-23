using System.Text.Json;
using System.Text.Json.Serialization;

namespace FinTrackr.Testing;

/// <summary>
/// Provides the JSON options matching the format of the API.
/// </summary>
public static class ApiJsonOptions
{
    /// <summary>
    /// Gets the options that read and write enums as text.
    /// </summary>
    public static JsonSerializerOptions EnumsAsText { get; } = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };
}
