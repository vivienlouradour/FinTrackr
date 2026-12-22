namespace FinTrackr.Application.Common.Dtos;

/// <summary>
/// Represents a query whose results are paginated.
/// </summary>
/// <param name="PageNumber">The page number to retrieve, starting at 1.</param>
/// <param name="PageSize">The maximum number of items per page.</param>
public record PagedQuery(int PageNumber = 1, int PageSize = 200);
