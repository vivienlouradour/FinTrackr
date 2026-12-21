namespace FinTrackr.Domain.Transactions;

/// <summary>
/// Specifies the type of a transaction.
/// </summary>
public enum TransactionType
{
    /// <summary>
    /// A transaction that represents a purchase..
    /// </summary>
    Buy = 0,

    /// <summary>
    /// A transaction that represents a sale.
    /// </summary>
    Sell = 10,

    /// <summary>
    /// A transaction that represents an incoming transfer.
    /// </summary>
    TransferIn = 20,

    /// <summary>
    /// A transaction that represents an outgoing transfer.
    /// </summary>
    TransferOut = 25,

    /// <summary>
    /// A transaction that represents interest earned.
    /// </summary>
    Interest = 30,

    /// <summary>
    /// A transaction that represents a dividend payment.
    /// </summary>
    Dividend = 40,
}
