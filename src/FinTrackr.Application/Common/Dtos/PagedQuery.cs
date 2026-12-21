namespace FinTrackr.Application.Common.Dtos;

public record PagedQuery(int PageNumber = 1, int PageSize = 200);
