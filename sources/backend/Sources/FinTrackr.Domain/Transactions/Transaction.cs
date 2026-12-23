using FinTrackr.Domain.Accounts;
using FinTrackr.Domain.Common.Exceptions;
using FinTrackr.Domain.Common.Models;

namespace FinTrackr.Domain.Transactions;

/// <summary>
/// Represents a single financial transaction on a account.
/// </summary>
public sealed class Transaction : AuditableEntity
{
    /// <summary>
    /// The maximum length of the comment.
    /// </summary>
    public const int CommentMaxLength = 1000;

    private Transaction()
        : base()
    {
    }

    /// <summary>
    /// Gets the owner account identifier of the transaction.
    /// </summary>
    public Guid AccountId { get; private set; }

    /// <summary>
    /// Gets the owner account of the transaction, or <see langword="null"/> if it is not loaded.
    /// </summary>
    public Account? Account { get; private set; }

    /// <summary>
    /// Gets the unique identifier of the transaction asset.
    /// </summary>
    public Guid AssetId { get; private set; }

    /// <summary>
    /// Gets the type of transaction.
    /// </summary>
    public TransactionType Type { get; private set; }

    /// <summary>
    /// Gets the execution time of the transaction.
    /// </summary>
    public DateTime Time { get; private set; }

    /// <summary>
    /// Gets the quantity of the transaction.
    /// </summary>
    public decimal Quantity { get; private set; }

    /// <summary>
    /// Gets the unit price of the transaction.
    /// </summary>
    public decimal Price { get; private set; }

    /// <summary>
    /// Gets the fees of the transaction.
    /// </summary>
    public decimal Fees { get; private set; } = 0m;

    /// <summary>
    /// Gets the total cost of the transaction.
    /// </summary>
    public decimal Cost => Quantity * Price;

    /// <summary>
    /// Gets the total cost of the transaction (including fees).
    /// </summary>
    public decimal TotalCost => Cost + Fees;

    /// <summary>
    /// Gets the comment associated with the transaction.
    /// </summary>
    public string? Comment { get; private set; }

    /// <summary>
    /// Creates a transaction for an account and asset.
    /// </summary>
    /// <param name="accountId">The identifier of the account that owns the transaction.</param>
    /// <param name="assetId">The identifier of the asset associated with the transaction.</param>
    /// <param name="type">The type of transaction.</param>
    /// <param name="time">The date and time of the transaction.</param>
    /// <param name="quantity">The quantity of the asset involved.</param>
    /// <param name="price">The price per unit of the asset.</param>
    /// <param name="fees">The fees associated with the transaction.</param>
    /// <param name="comment">An optional comment describing the transaction.</param>
    /// <returns>A new transaction populated with the supplied values.</returns>
    /// <exception cref="DomainArgumentException">Thrown when validation fails.</exception>
    public static Transaction Create(Guid accountId, Guid assetId, TransactionType type, DateTime time, decimal quantity, decimal price, decimal fees, string? comment = null)
    {
        DomainArgumentException.ThrowIfNullOrDefault(accountId, nameof(accountId));
        DomainArgumentException.ThrowIfNullOrDefault(assetId, nameof(assetId));
        DomainArgumentException.ThrowIfNotDefined(type, nameof(type));
        DomainArgumentException.ThrowIfNullOrDefault(time, nameof(time));
        DomainArgumentException.ThrowIfNotUtc(time, nameof(time));
        DomainArgumentException.ThrowIfNegativeOrZero(quantity, nameof(quantity));
        DomainArgumentException.ThrowIfNegative(price, nameof(price));
        DomainArgumentException.ThrowIfNegative(fees, nameof(fees));
        DomainArgumentException.ThrowIfLongerThan(comment, CommentMaxLength, nameof(comment));

        return new Transaction
        {
            AccountId = accountId,
            AssetId = assetId,
            Type = type,
            Time = time,
            Quantity = quantity,
            Price = price,
            Fees = fees,
            Comment = comment,
        };
    }
}
