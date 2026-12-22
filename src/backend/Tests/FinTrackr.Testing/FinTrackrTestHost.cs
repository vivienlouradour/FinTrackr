namespace FinTrackr.Testing;

public sealed class FinTrackrTestHost : IAsyncDisposable
{
    private readonly FinTrackrHostApiFactory apiFactory;
    private readonly HttpClient httpClient;

    internal FinTrackrTestHost(FinTrackrHostApiFactory apiFactory, HttpClient httpClient)
    {
        this.apiFactory = apiFactory;
        this.httpClient = httpClient;
    }

    public HttpClient Client => this.httpClient;

    public async ValueTask DisposeAsync()
    {
        this.httpClient.Dispose();
        await this.apiFactory.DisposeAsync();
    }
}
