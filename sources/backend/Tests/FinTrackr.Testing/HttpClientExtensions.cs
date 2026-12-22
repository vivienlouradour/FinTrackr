using Microsoft.AspNetCore.WebUtilities;

namespace FinTrackr.Testing;

/// <summary>
/// Provides extensions for <see cref="HttpClient"/>.
/// </summary>
public static class HttpClientExtensions
{
    /// <summary>
    /// Sends a GET request with the properties of an object as query string parameters.
    /// </summary>
    /// <typeparam name="T">The type of the parameters object.</typeparam>
    /// <param name="client">The HTTP client used to send the request.</param>
    /// <param name="url">The URL to request.</param>
    /// <param name="parameters">The object whose non-null properties are added to the query string.</param>
    /// <returns>The HTTP response.</returns>
    public static Task<HttpResponseMessage> GetAsync<T>(this HttpClient client, string url, T parameters)
    {
        var queryParameters = parameters?.GetType()
                .GetProperties()
                .Where(p => p.GetValue(parameters) is not null)
                .ToDictionary(
                    p => p.Name,
                    p => p.GetValue(parameters)!.ToString()) ?? [];

        var query = QueryHelpers.AddQueryString(url, queryParameters);

        return client.GetAsync(query);
    }
}
