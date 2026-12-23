using FinTrackr.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinTrackr.Application.Accounts.Get;

/// <summary>
/// Handles requests for retrieving all accounts.
/// </summary>
/// <param name="dbContext">The database context used to query accounts.</param>
/// <param name="logger">The logger used to report the outcome.</param>
public partial class GetAccountsHandler(IFinTrackrDbContext dbContext, ILogger<GetAccountsHandler> logger)
{
    /// <summary>
    /// Retrieves all accounts.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>All the accounts, sorted by name.</returns>
    public async Task<IReadOnlyList<AccountDto>> HandleAsync(CancellationToken cancellationToken)
    {
        var results = await dbContext.Accounts
            .AsNoTracking()
            .OrderBy(account => account.Name)
            .Select(account => AccountDto.FromModel(account))
            .ToArrayAsync(cancellationToken);

        LogAccountsRetrieved(results.Length);

        return results;
    }

    [LoggerMessage(LogLevel.Debug, "Retrieved {Count} accounts")]
    private partial void LogAccountsRetrieved(int count);
}
