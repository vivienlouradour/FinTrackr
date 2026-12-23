using FinTrackr.Application.Common.Interfaces;
using FinTrackr.Infrastructure.Persistence;
using FinTrackr.Infrastructure.Persistence.Interceptors;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FinTrackr.Infrastructure;

/// <summary>
/// Provides dependency injection extensions for the infrastructure services.
/// </summary>
public static partial class DependencyInjection
{
    /// <summary>
    /// Registers the infracstructure services with the specified service collection.
    /// </summary>
    /// <param name="services">The service collection to add the infrastructure services to.</param>
    /// <param name="configuration">The configuration to use to register services.</param>
    /// <returns>The same service collection so additional calls can be chained.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration
            .GetSection(InfrastructureOptions.SectionName)
            .Get<InfrastructureOptions>()
            ?? new InfrastructureOptions();
        var settings = InfrastructureSettings.Parse(options);

        // Ensure data directory exists
        Directory.CreateDirectory(settings.DataDirectoryPath);

        services.AddSingleton(settings);
        services.AddSingleton<AuditingInterceptor>();
        services.AddSingleton(TimeProvider.System);

        var connectionString = BuildConnectionString(settings);
        services.AddDbContext<FinTrackrDbContext>((serviceProvider, options) =>
        {
            var auditingInterceptor = serviceProvider.GetRequiredService<AuditingInterceptor>();

            options.UseSqlite(connectionString);
            options.AddInterceptors(auditingInterceptor);
        });

        services.AddScoped<IFinTrackrDbContext>(provider => provider.GetRequiredService<FinTrackrDbContext>());

        return services;
    }

    /// <summary>
    /// Applies any pending database migrations.
    /// </summary>
    /// <param name="host">The host whose services provide the database context.</param>
    /// <param name="cancellationToken">A token that cancels the migration operation.</param>
    /// <returns>A task that represents the asynchronous migration operation.</returns>
    public static async Task MigrateDatabaseAsync(this IHost host, CancellationToken cancellationToken = default)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FinTrackrDbContext>();

        var logger = scope.ServiceProvider.GetRequiredService<ILogger<FinTrackrDbContext>>();

        LogMigratingDatabase(logger, context.Database.GetDbConnection().DataSource);

        await context.Database.MigrateAsync(cancellationToken);
    }

    private static string BuildConnectionString(InfrastructureSettings settings)
    {
        var dataSource = Path.Combine(settings.DataDirectoryPath, settings.DatabaseFileName);
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dataSource,
        };

        return connectionString.ToString();
    }

    [LoggerMessage(LogLevel.Information, "Migrating database {DatabasePath}")]
    private static partial void LogMigratingDatabase(ILogger logger, string databasePath);
}
