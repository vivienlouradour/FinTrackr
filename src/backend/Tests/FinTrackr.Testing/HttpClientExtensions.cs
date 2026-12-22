using Microsoft.AspNetCore.WebUtilities;

namespace FinTrackr.Testing;

public static class HttpClientExtensions
{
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
