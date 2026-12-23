using FinTrackr.Application.Common.Exceptions;

namespace FinTrackr.Api.Filters;

/// <summary>
/// Converts missing entities into 404 Not Found responses.
/// </summary>
/// <param name="logger">The logger used to report the missing entities.</param>
internal sealed partial class EntityNotFoundExceptionFilter(ILogger<EntityNotFoundExceptionFilter> logger) : IEndpointFilter
{
    /// <inheritdoc/>
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        try
        {
            return await next(context);
        }
        catch (EntityNotFoundException exception)
        {
            LogEntityNotFound(exception.EntityName, exception.EntityId);

            return TypedResults.Problem(exception.Message, statusCode: StatusCodes.Status404NotFound);
        }
    }

    [LoggerMessage(LogLevel.Warning, "{EntityName} {EntityId} not found")]
    private partial void LogEntityNotFound(string entityName, Guid entityId);
}
