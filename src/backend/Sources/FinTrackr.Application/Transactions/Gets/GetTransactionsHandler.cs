using FinTrackr.Application.Common.Dtos;
using FinTrackr.Application.Common.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace FinTrackr.Application.Transactions.Gets;

/// <summary>
/// Handles queries for retrieving paginated transaction records.
/// </summary>
/// <param name="dbContext">The database context used to query transactions.</param>
public class GetTransactionsHandler(IFinTrackrDbContext dbContext)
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

        return new PagedList<TransactionDto>(results, totalCount);
    }
}
