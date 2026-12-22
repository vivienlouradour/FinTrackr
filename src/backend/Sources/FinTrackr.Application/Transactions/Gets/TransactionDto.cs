using FinTrackr.Domain.Transactions;

namespace FinTrackr.Application.Transactions.Gets;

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
            Comment: transaction.Comment
        );
    }
}
