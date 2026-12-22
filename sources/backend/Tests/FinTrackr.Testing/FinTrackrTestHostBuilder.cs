using FinTrackr.Application.Common.Interfaces;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace FinTrackr.Testing;

/// <summary>
/// Configures and builds a <see cref="FinTrackrTestHost"/>.
/// </summary>
public class FinTrackrTestHostBuilder
{
    private readonly List<Func<IFinTrackrDbContext, Task>> seeders = [];

    private TimeProvider? timeProvider = null;

    private FinTrackrTestHostBuilder()
    {
    }

    /// <summary>
    /// Gets a new builder.
    /// </summary>
    public static FinTrackrTestHostBuilder Create => new();

    /// <summary>
    /// Sets the current time seen by the API.
    /// </summary>
    /// <param name="time">The current time.</param>
    /// <returns>The same builder so additional calls can be chained.</returns>
    public FinTrackrTestHostBuilder WithTime(DateTime time)
    {
        this.timeProvider = new FakeTimeProvider(time);
        return this;
    }

    /// <summary>
    /// Adds an operation that seeds the database before the host is returned.
    /// </summary>
    /// <param name="seed">The operation that seeds the database.</param>
    /// <returns>The same builder so additional calls can be chained.</returns>
    public FinTrackrTestHostBuilder WithSeedData(Func<IFinTrackrDbContext, Task> seed)
    {
        this.seeders.Add(seed);
        return this;
    }

    /// <summary>
    /// Starts the API and seeds the database.
    /// </summary>
    /// <returns>The running test host.</returns>
    public async Task<FinTrackrTestHost> BuildAsync()
    {
        var factory = new FinTrackrHostApiFactory(this.timeProvider);
        HttpClient? client = null;

        try
        {
            // Trigger API (including db) initialization by creating a client
            client = factory.CreateClient();

            // Seed data
            await using var scope = factory.Services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<IFinTrackrDbContext>();
            foreach (var seeder in this.seeders)
            {
                await seeder(dbContext);
            }

            return new FinTrackrTestHost(factory, client);
        }
        catch
        {
            client?.Dispose();
            await factory.DisposeAsync();
            throw;
        }
    }
}
