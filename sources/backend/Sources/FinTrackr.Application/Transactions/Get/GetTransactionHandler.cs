using FinTrackr.Application.Common.Exceptions;
using FinTrackr.Application.Common.Interfaces;
using FinTrackr.Domain.Transactions;
using Microsoft.EntityFrameworkCore;

namespace FinTrackr.Application.Transactions.Get;

/// <summary>
/// Handles queries for retrieving a single transaction.
/// </summary>
/// <param name="dbContext">The database context used to query transactions.</param>
public class GetTransactionHandler(IFinTrackrDbContext dbContext)
{
    /// <summary>
    /// Handles the get transaction query.
    /// </summary>
    /// <param name="query">The query for retrieving the transaction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transaction.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when the transaction does not exist.</exception>
    public async Task<TransactionDto> HandleAsync(GetTransactionQuery query, CancellationToken cancellationToken)
    {
        var transaction = await dbContext.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == query.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Transaction), query.Id);

        return TransactionDto.FromModel(transaction);
    }
}
