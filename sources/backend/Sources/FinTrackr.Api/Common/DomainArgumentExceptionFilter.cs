using FinTrackr.Domain.Common.Exceptions;

namespace FinTrackr.Api.Common;

/// <summary>
/// Converts domain rule violations into 400 Bad Request responses.
/// </summary>
internal sealed class DomainArgumentExceptionFilter : IEndpointFilter
{
    /// <inheritdoc/>
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        try
        {
            return await next(context);
        }
        catch (DomainArgumentException exception)
        {
            return TypedResults.Problem(exception.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
