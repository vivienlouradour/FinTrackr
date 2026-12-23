using FinTrackr.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinTrackr.Application.Transactions.Get;

/// <summary>
/// Handles queries for retrieving a single transaction.
/// </summary>
/// <param name="dbContext">The database context used to query transactions.</param>
/// <param name="logger">The logger used to report the outcome.</param>
public partial class GetTransactionHandler(IFinTrackrDbContext dbContext, ILogger<GetTransactionHandler> logger)
{
    /// <summary>
    /// Handles the get transaction query.
    /// </summary>
    /// <param name="query">The query for retrieving the transaction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transaction, or <see langword="null"/> if it does not exist.</returns>
    public async Task<TransactionDto?> HandleAsync(GetTransactionQuery query, CancellationToken cancellationToken)
    {
        var transaction = await dbContext.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == query.Id, cancellationToken);

        if (transaction is null)
        {
            LogTransactionNotFound(query.Id);
            return null;
        }

        return TransactionDto.FromModel(transaction);
    }

    [LoggerMessage(LogLevel.Warning, "Transaction {TransactionId} not found")]
    private partial void LogTransactionNotFound(Guid transactionId);
}
