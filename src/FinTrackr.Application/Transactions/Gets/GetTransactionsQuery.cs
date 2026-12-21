using FinTrackr.Application.Common.Dtos;

namespace FinTrackr.Application.Transactions.Gets;

public sealed record GetTransactionsQuery(
    int PageNumber = 1,
    int PageSize = 200,
    Guid? AccountId = null,
    Guid? AssetId = null,
    DateTime? StartTime = null,
    DateTime? EndTime = null) : PagedQuery(PageNumber, PageSize);
