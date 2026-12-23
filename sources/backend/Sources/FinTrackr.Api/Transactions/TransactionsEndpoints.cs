using FinTrackr.Application.Common.Dtos;
using FinTrackr.Application.Transactions;
using FinTrackr.Application.Transactions.Create;
using FinTrackr.Application.Transactions.Get;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FinTrackr.Api.Transactions;

/// <summary>
/// Provides the HTTP endpoints of the transactions feature.
/// </summary>
public static class TransactionsEndpoints
{
    private const string GetTransactionsEndpointName = "GetTransactions";
    private const string GetTransactionEndpointName = "GetTransaction";
    private const string CreateTransactionEndpointName = "CreateTransaction";

    /// <summary>
    /// Maps the transactions endpoints.
    /// </summary>
    /// <param name="app">The route builder to add the endpoints to.</param>
    /// <returns>The same route builder so additional calls can be chained.</returns>
    public static IEndpointRouteBuilder MapTransactionsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/transactions")
            .WithTags("Transactions");

        group.MapGet("/", GetTransactionsAsync)
            .WithName(GetTransactionsEndpointName)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapGet("/{id:guid}", GetTransactionAsync)
            .WithName(GetTransactionEndpointName)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateTransactionAsync)
            .WithName(CreateTransactionEndpointName)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<Ok<PagedList<TransactionDto>>> GetTransactionsAsync([AsParameters] GetTransactionsQuery query, GetTransactionsHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(query, cancellationToken);

        return TypedResults.Ok(result);
    }

    private static async Task<Ok<TransactionDto>> GetTransactionAsync(Guid id, GetTransactionHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetTransactionQuery(id), cancellationToken);

        return TypedResults.Ok(result);
    }

    private static async Task<CreatedAtRoute<TransactionDto>> CreateTransactionAsync(CreateTransactionCommand command, CreateTransactionHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(command, cancellationToken);

        return TypedResults.CreatedAtRoute(result, GetTransactionEndpointName, new { id = result.Id });
    }
}
