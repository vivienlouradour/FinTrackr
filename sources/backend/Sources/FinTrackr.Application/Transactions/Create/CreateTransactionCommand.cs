using FinTrackr.Domain.Transactions;

namespace FinTrackr.Application.Transactions.Create;

/// <summary>
/// Represents a command for creating a transaction.
/// </summary>
/// <param name="AccountId">The identifier of the account that owns the transaction.</param>
/// <param name="AssetId">The identifier of the asset associated with the transaction.</param>
/// <param name="Type">The type of transaction.</param>
/// <param name="Time">The execution time of the transaction, in UTC.</param>
/// <param name="Quantity">The quantity of the asset involved.</param>
/// <param name="Price">The price per unit of the asset.</param>
/// <param name="Fees">The fees associated with the transaction.</param>
/// <param name="Comment">The optional comment describing the transaction.</param>
public sealed record CreateTransactionCommand(
    Guid AccountId,
    Guid AssetId,
    TransactionType Type,
    DateTime Time,
    decimal Quantity,
    decimal Price,
    decimal Fees = 0m,
    string? Comment = null);
