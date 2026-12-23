using FinTrackr.Application.Common.Interfaces;
using FinTrackr.Domain.Transactions;
using Microsoft.Extensions.Logging;

namespace FinTrackr.Application.Transactions.Create;

/// <summary>
/// Handles commands for creating a transaction.
/// </summary>
/// <param name="dbContext">The database context used to store the transaction.</param>
/// <param name="logger">The logger used to report the outcome.</param>
public partial class CreateTransactionHandler(IFinTrackrDbContext dbContext, ILogger<CreateTransactionHandler> logger)
{
    /// <summary>
    /// Handles the create transaction command.
    /// </summary>
    /// <param name="command">The command for creating the transaction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created transaction.</returns>
    public async Task<TransactionDto> HandleAsync(CreateTransactionCommand command, CancellationToken cancellationToken)
    {
        var transaction = Transaction.Create(
            accountId: command.AccountId,
            assetId: command.AssetId,
            type: command.Type,
            time: command.Time,
            quantity: command.Quantity,
            price: command.Price,
            fees: command.Fees,
            comment: command.Comment);

        dbContext.Transactions.Add(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);

        LogTransactionCreated(transaction.Id, transaction.AccountId);

        return TransactionDto.FromModel(transaction);
    }

    [LoggerMessage(LogLevel.Information, "Transaction {TransactionId} created for account {AccountId}")]
    private partial void LogTransactionCreated(Guid transactionId, Guid accountId);
}
