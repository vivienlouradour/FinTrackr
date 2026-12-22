namespace FinTrackr.Application.Transactions.Get;

/// <summary>
/// Represents a query for retrieving a single transaction.
/// </summary>
/// <param name="Id">The unique identifier of the transaction to retrieve.</param>
public sealed record GetTransactionQuery(Guid Id);
