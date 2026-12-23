using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Testing;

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

    /// <summary>
    /// Gets the logs written by the API since it started.
    /// </summary>
    public FakeLogCollector Logs => _apiFactory.Services.GetFakeLogCollector();

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await _apiFactory.DisposeAsync();
    }
}
