using FinTrackr.Infrastructure.Persistence;
using FinTrackr.Infrastructure.Persistence.Interceptors;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FinTrackr.Testing;

public class FinTrackrHostApiFactory : WebApplicationFactory<Program>
{
    private readonly string connectionString = $"Data Source={Guid.NewGuid():N};Mode=Memory;Cache=Shared";
    private readonly TimeProvider? timeProvider;
    private readonly SqliteConnection connection;

    public FinTrackrHostApiFactory(TimeProvider? timeProvider = null)
    {
        this.timeProvider = timeProvider;

        // Create and open the SQLite connection for in-memory database
        // Keep the connection open for the lifetime of the factory to ensure the in-memory database persists across requests
        this.connection = new SqliteConnection(this.connectionString);
        this.connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // Set database path just to ensure no exception is thrown, the database will not be created
        builder.UseSetting("Database:SqlitePath", "data/test.db");

        builder.ConfigureTestServices(services =>
        {
            // Replace the existing DbContext with a new one that uses the in-memory SQLite connection
            services.RemoveAll<FinTrackrDbContext>();
            services.RemoveAll<DbContextOptions<FinTrackrDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<FinTrackrDbContext>>();
            services.AddDbContext<FinTrackrDbContext>((serviceProvider, options) =>
            {
                options.UseSqlite(this.connection);
                var s = serviceProvider.GetRequiredService<AuditingInterceptor>();
                options.AddInterceptors(s);
            });

            if (this.timeProvider is not null)
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton(this.timeProvider);
            }
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            this.connection.Dispose();
        }
    }
}
