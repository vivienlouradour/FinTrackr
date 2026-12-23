using FinTrackr.Application.Common.Dtos;
using FinTrackr.Application.Common.Exceptions;
using FinTrackr.Application.Common.Interfaces;
using FinTrackr.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinTrackr.Application.Transactions.Get;

/// <summary>
/// Handles queries for retrieving paginated transaction records.
/// </summary>
/// <param name="dbContext">The database context used to query transactions.</param>
/// <param name="logger">The logger used to report the outcome.</param>
public partial class GetTransactionsHandler(IFinTrackrDbContext dbContext, ILogger<GetTransactionsHandler> logger)
{
    /// <summary>
    /// Handles the get transactions query.
    /// </summary>
    /// <param name="query">The query for retrieving transactions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A paginated list of transactions.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when the account does not exist.</exception>
    public async Task<PagedList<TransactionDto>> HandleAsync(GetTransactionsQuery query, CancellationToken cancellationToken)
    {
        if (!await dbContext.Accounts.AnyAsync(a => a.Id == query.AccountId, cancellationToken))
        {
            throw new EntityNotFoundException(nameof(Account), query.AccountId);
        }

        var dbQuery = dbContext.Transactions.Where(t => t.AccountId == query.AccountId);

        if (query.AssetId.HasValue)
        {
            dbQuery = dbQuery.Where(t => t.AssetId == query.AssetId.Value);
        }

        if (query.StartTime.HasValue)
        {
            dbQuery = dbQuery.Where(t => t.Time >= query.StartTime.Value);
        }

        if (query.EndTime.HasValue)
        {
            dbQuery = dbQuery.Where(t => t.Time <= query.EndTime.Value);
        }

        var totalCount = await dbQuery.CountAsync(cancellationToken);

        var pageNumber = query.PageNumber > 0 ? query.PageNumber : 1;
        var pageSize = query.PageSize > 0 ? query.PageSize : 1;
        var results = await dbQuery
            .OrderByDescending(t => t.Time)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(transaction => TransactionDto.FromModel(transaction))
            .ToArrayAsync(cancellationToken);

        LogTransactionsRetrieved(results.Length, totalCount);

        return new PagedList<TransactionDto>(results, totalCount);
    }

    [LoggerMessage(LogLevel.Debug, "Retrieved {Count} of {TotalCount} transactions")]
    private partial void LogTransactionsRetrieved(int count, int totalCount);
}
