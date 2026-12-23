using FinTrackr.Application.Accounts.Create;
using FinTrackr.Application.Accounts.Delete;
using FinTrackr.Application.Accounts.Get;
using FinTrackr.Application.Accounts.GetSummaries;
using FinTrackr.Application.Accounts.Update;
using Microsoft.Extensions.DependencyInjection;

namespace FinTrackr.Application.Accounts;

/// <summary>
/// Provides dependency injection extensions for the accounts feature.
/// </summary>
internal static class DependencyInjection
{
    /// <summary>
    /// Registers the accounts services with the specified service collection.
    /// </summary>
    /// <param name="services">The service collection to add the accounts services to.</param>
    /// <returns>The same service collection so additional calls can be chained.</returns>
    public static IServiceCollection AddAccounts(this IServiceCollection services)
    {
        services.AddScoped<GetAccountsHandler>();
        services.AddScoped<GetAccountSummariesHandler>();
        services.AddScoped<CreateAccountHandler>();
        services.AddScoped<UpdateAccountHandler>();
        services.AddScoped<DeleteAccountHandler>();

        return services;
    }
}
