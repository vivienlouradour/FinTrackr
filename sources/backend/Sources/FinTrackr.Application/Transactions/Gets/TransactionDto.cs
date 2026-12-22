using FinTrackr.Domain.Transactions;

namespace FinTrackr.Application.Transactions.Gets;

/// <summary>
/// Represents a transaction returned to API clients.
/// </summary>
/// <param name="Id">The unique identifier of the transaction.</param>
/// <param name="AccountId">The identifier of the account that owns the transaction.</param>
/// <param name="AssetId">The identifier of the asset associated with the transaction.</param>
/// <param name="Type">The type of transaction.</param>
/// <param name="Time">The execution time of the transaction.</param>
/// <param name="Quantity">The quantity of the asset involved.</param>
/// <param name="Price">The price per unit of the asset.</param>
/// <param name="Fees">The fees associated with the transaction.</param>
/// <param name="Comment">The optional comment describing the transaction.</param>
public sealed record TransactionDto(
    Guid Id,
    Guid AccountId,
    Guid AssetId,
    TransactionType Type,
    DateTime Time,
    decimal Quantity,
    decimal Price,
    decimal Fees,
    string? Comment)
{
    /// <summary>
    /// Creates a DTO from a transaction entity.
    /// </summary>
    /// <param name="transaction">The transaction to convert.</param>
    /// <returns>A DTO populated with the values of the transaction.</returns>
    public static TransactionDto FromModel(Transaction transaction)
    {
        return new TransactionDto(
            Id: transaction.Id,
            AccountId: transaction.AccountId,
            AssetId: transaction.AssetId,
            Type: transaction.Type,
            Time: transaction.Time,
            Quantity: transaction.Quantity,
            Price: transaction.Price,
            Fees: transaction.Fees,
            Comment: transaction.Comment);
    }
}
