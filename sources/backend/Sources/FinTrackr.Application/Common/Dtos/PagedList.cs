namespace FinTrackr.Application.Common.Dtos;

/// <summary>
/// Represents a single page of results.
/// </summary>
/// <typeparam name="T">The type of the items.</typeparam>
/// <param name="Items">The items of the page.</param>
/// <param name="TotalCount">The total number of items across all pages.</param>
public sealed record PagedList<T>(IReadOnlyList<T> Items, int TotalCount);
