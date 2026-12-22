using FinTrackr.Application.Common.Dtos;

namespace FinTrackr.Application.Transactions.Gets;

/// <summary>
/// Represents a query for retrieving transactions, with optional filters.
/// </summary>
/// <param name="PageNumber">The page number to retrieve, starting at 1.</param>
/// <param name="PageSize">The maximum number of items per page.</param>
/// <param name="AccountId">The identifier of the account to filter on, or <see langword="null"/> for all accounts.</param>
/// <param name="AssetId">The identifier of the asset to filter on, or <see langword="null"/> for all assets.</param>
/// <param name="StartTime">The inclusive lower bound of the transaction time, or <see langword="null"/> for no lower bound.</param>
/// <param name="EndTime">The inclusive upper bound of the transaction time, or <see langword="null"/> for no upper bound.</param>
public sealed record GetTransactionsQuery(
    int PageNumber = 1,
    int PageSize = 200,
    Guid? AccountId = null,
    Guid? AssetId = null,
    DateTime? StartTime = null,
    DateTime? EndTime = null) : PagedQuery(PageNumber, PageSize);
