namespace FinTrackr.Application.Common.Dtos;

public sealed record PagedList<T>(IReadOnlyList<T> Items, int TotalCount);
