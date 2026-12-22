using FinTrackr.Application.Common.Interfaces;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace FinTrackr.Testing;

public class FinTrackrTestHostBuilder
{
    private readonly List<Func<IFinTrackrDbContext, Task>> seeders = [];

    private TimeProvider? timeProvider = null;

    private FinTrackrTestHostBuilder()
    {
    }

    public static FinTrackrTestHostBuilder Create => new();

    public FinTrackrTestHostBuilder WithTime(DateTime time)
    {
        this.timeProvider = new FakeTimeProvider(time);
        return this;
    }

    public FinTrackrTestHostBuilder WithSeedData(Func<IFinTrackrDbContext, Task> seed)
    {
        this.seeders.Add(seed);
        return this;
    }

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
