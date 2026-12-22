using FinTrackr.Application.Common.Dtos;
using FinTrackr.Application.Transactions;
using FinTrackr.Application.Transactions.Get;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FinTrackr.Api.Transactions;

/// <summary>
/// Provides the HTTP endpoints of the transactions feature.
/// </summary>
public static class TransactionsEndpoints
{
    /// <summary>
    /// Maps the transactions endpoints.
    /// </summary>
    /// <param name="app">The route builder to add the endpoints to.</param>
    /// <returns>The same route builder so additional calls can be chained.</returns>
    public static IEndpointRouteBuilder MapTransactionsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/transactions")
            .WithTags("Transactions");

        group.MapGet("/", GetTransactionsAsync)
            .WithName("GetTransactions")
            .Produces(StatusCodes.Status200OK);

        return app;
    }

    private static async Task<Ok<PagedList<TransactionDto>>> GetTransactionsAsync([AsParameters] GetTransactionsQuery query, GetTransactionsHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(query, cancellationToken);

        return TypedResults.Ok(result);
    }
}
