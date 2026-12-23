using FinTrackr.Application.Accounts;
using FinTrackr.Application.Transactions;
using Microsoft.Extensions.DependencyInjection;

namespace FinTrackr.Application;

/// <summary>
/// Provides dependency injection extensions for the application services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the application services with the specified service collection.
    /// </summary>
    /// <param name="services">The service collection to add the application services to.</param>
    /// <returns>The same service collection so additional calls can be chained.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Add accounts feature services
        services.AddAccounts();

        // Add transactions feature services
        services.AddTransactions();

        return services;
    }
}
