using FinTrackr.Application.Common.Interfaces;
using FinTrackr.Domain.Transactions;

namespace FinTrackr.Application.Transactions.Create;

/// <summary>
/// Handles commands for creating a transaction.
/// </summary>
/// <param name="dbContext">The database context used to store the transaction.</param>
public class CreateTransactionHandler(IFinTrackrDbContext dbContext)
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

        return TransactionDto.FromModel(transaction);
    }
}
