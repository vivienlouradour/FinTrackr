using FinTrackr.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinTrackr.Application.Accounts.GetSummaries;

/// <summary>
/// Handles requests for retrieving all accounts with the summary of their data.
/// </summary>
/// <param name="dbContext">The database context used to query accounts.</param>
/// <param name="logger">The logger used to report the outcome.</param>
public partial class GetAccountSummariesHandler(IFinTrackrDbContext dbContext, ILogger<GetAccountSummariesHandler> logger)
{
    /// <summary>
    /// Retrieves all accounts with the summary of their data.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summaries of all the accounts, sorted by account name.</returns>
    public async Task<IReadOnlyList<AccountSummaryDto>> HandleAsync(CancellationToken cancellationToken)
    {
        var results = await dbContext.Accounts
            .AsNoTracking()
            .OrderBy(account => account.Name)
            .Select(account => new AccountSummaryDto(
                AccountDto.FromModel(account),
                new AccountSummaryDataDto(
                    account.Transactions.Count,
                    account.Transactions.Select(transaction => transaction.AssetId).Distinct().Count())))
            .ToArrayAsync(cancellationToken);

        LogAccountSummariesRetrieved(results.Length);

        return results;
    }

    [LoggerMessage(LogLevel.Debug, "Retrieved {Count} account summaries")]
    private partial void LogAccountSummariesRetrieved(int count);
}
