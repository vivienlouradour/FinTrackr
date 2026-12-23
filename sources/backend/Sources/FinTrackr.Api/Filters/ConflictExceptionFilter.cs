using FinTrackr.Application.Common.Exceptions;

namespace FinTrackr.Api.Filters;

/// <summary>
/// Converts conflicts with existing data into 409 Conflict responses.
/// </summary>
/// <param name="logger">The logger used to report the conflicts.</param>
internal sealed partial class ConflictExceptionFilter(ILogger<ConflictExceptionFilter> logger) : IEndpointFilter
{
    /// <inheritdoc/>
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        try
        {
            return await next(context);
        }
        catch (ConflictException exception)
        {
            LogConflict(exception.Message);

            return TypedResults.Problem(exception.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    [LoggerMessage(LogLevel.Warning, "Request rejected by a conflict: {Reason}")]
    private partial void LogConflict(string reason);
}
