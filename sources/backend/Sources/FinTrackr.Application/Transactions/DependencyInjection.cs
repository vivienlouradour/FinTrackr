using FinTrackr.Application.Transactions.Create;
using FinTrackr.Application.Transactions.Get;
using Microsoft.Extensions.DependencyInjection;

namespace FinTrackr.Application.Transactions;

/// <summary>
/// Provides dependency injection extensions for the transactions feature.
/// </summary>
internal static class DependencyInjection
{
    /// <summary>
    /// Registers the application services with the specified service collection.
    /// </summary>
    /// <param name="services">The service collection to add the application services to.</param>
    /// <returns>The same service collection so additional calls can be chained.</returns>
    public static IServiceCollection AddTransactions(this IServiceCollection services)
    {
        // Register transaction-related services here
        services.AddScoped<GetTransactionsHandler>();
        services.AddScoped<GetTransactionHandler>();
        services.AddScoped<CreateTransactionHandler>();

        return services;
    }
}
