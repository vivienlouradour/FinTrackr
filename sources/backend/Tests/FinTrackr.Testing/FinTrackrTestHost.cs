namespace FinTrackr.Testing;

/// <summary>
/// Represents a running FinTrackr API that tests can call.
/// </summary>
public sealed class FinTrackrTestHost : IAsyncDisposable
{
    private readonly FinTrackrHostApiFactory _apiFactory;

    /// <summary>
    /// Initializes a new instance of the <see cref="FinTrackrTestHost"/> class.
    /// </summary>
    /// <param name="apiFactory">The factory hosting the API.</param>
    /// <param name="httpClient">The HTTP client connected to the API.</param>
    internal FinTrackrTestHost(FinTrackrHostApiFactory apiFactory, HttpClient httpClient)
    {
        _apiFactory = apiFactory;
        Client = httpClient;
    }

    /// <summary>
    /// Gets the HTTP client connected to the API.
    /// </summary>
    public HttpClient Client { get; }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await _apiFactory.DisposeAsync();
    }
}
