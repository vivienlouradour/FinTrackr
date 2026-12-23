using FinTrackr.Application.Common.Dtos;
using FinTrackr.Application.Common.Interfaces;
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
    public async Task<PagedList<TransactionDto>> HandleAsync(GetTransactionsQuery query, CancellationToken cancellationToken)
    {
        // Implementation for handling the get transactions query
        var dbQuery = dbContext.Transactions.AsQueryable();

        if (query.AccountId.HasValue)
        {
            dbQuery = dbQuery.Where(t => t.AccountId == query.AccountId.Value);
        }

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
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(transaction => TransactionDto.FromModel(transaction))
            .ToArrayAsync(cancellationToken);

        LogTransactionsRetrieved(results.Length, totalCount);

        return new PagedList<TransactionDto>(results, totalCount);
    }

    [LoggerMessage(LogLevel.Debug, "Retrieved {Count} of {TotalCount} transactions")]
    private partial void LogTransactionsRetrieved(int count, int totalCount);
}
