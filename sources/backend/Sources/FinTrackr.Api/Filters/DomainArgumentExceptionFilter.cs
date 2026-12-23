using FinTrackr.Domain.Common.Exceptions;

namespace FinTrackr.Api.Filters;

/// <summary>
/// Converts domain rule violations into 400 Bad Request responses.
/// </summary>
/// <param name="logger">The logger used to report the violations.</param>
internal sealed partial class DomainArgumentExceptionFilter(ILogger<DomainArgumentExceptionFilter> logger) : IEndpointFilter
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
            LogDomainRuleViolated(exception.Message);

            return TypedResults.Problem(exception.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }

    [LoggerMessage(LogLevel.Warning, "Request rejected by a domain rule: {Reason}")]
    private partial void LogDomainRuleViolated(string reason);
}
