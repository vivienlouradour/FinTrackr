using FinTrackr.Application.Accounts;
using FinTrackr.Application.Accounts.Create;
using FinTrackr.Application.Accounts.Delete;
using FinTrackr.Application.Accounts.Get;
using FinTrackr.Application.Accounts.GetSummaries;
using FinTrackr.Application.Accounts.Update;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FinTrackr.Api.Accounts;

/// <summary>
/// Provides the HTTP endpoints of the accounts feature.
/// </summary>
public static class AccountsEndpoints
{
    private const string GetAccountsEndpointName = "GetAccounts";
    private const string GetAccountSummariesEndpointName = "GetAccountSummaries";
    private const string CreateAccountEndpointName = "CreateAccount";
    private const string UpdateAccountEndpointName = "UpdateAccount";
    private const string DeleteAccountEndpointName = "DeleteAccount";

    /// <summary>
    /// Maps the accounts endpoints.
    /// </summary>
    /// <param name="app">The route builder to add the endpoints to.</param>
    /// <returns>The same route builder so additional calls can be chained.</returns>
    public static IEndpointRouteBuilder MapAccountsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/accounts")
            .WithTags("Accounts");

        group.MapGet("/", GetAccountsAsync)
            .WithName(GetAccountsEndpointName);

        group.MapGet("/summaries", GetAccountSummariesAsync)
            .WithName(GetAccountSummariesEndpointName);

        group.MapPost("/", CreateAccountAsync)
            .WithName(CreateAccountEndpointName)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut("/{id:guid}", UpdateAccountAsync)
            .WithName(UpdateAccountEndpointName)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:guid}", DeleteAccountAsync)
            .WithName(DeleteAccountEndpointName)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<Ok<IReadOnlyList<AccountDto>>> GetAccountsAsync(GetAccountsHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);

        return TypedResults.Ok(result);
    }

    private static async Task<Ok<IReadOnlyList<AccountSummaryDto>>> GetAccountSummariesAsync(GetAccountSummariesHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);

        return TypedResults.Ok(result);
    }

    private static async Task<Created<AccountDto>> CreateAccountAsync(CreateAccountCommand command, CreateAccountHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(command, cancellationToken);

        // No location: there is no endpoint to retrieve a single account
        return TypedResults.Created((string?)null, result);
    }

    private static async Task<Ok<AccountDto>> UpdateAccountAsync(Guid id, UpdateAccountRequest request, UpdateAccountHandler handler, CancellationToken cancellationToken)
    {
        var command = new UpdateAccountCommand(id, request.Name, request.Type, request.Currency, request.Description);
        var result = await handler.HandleAsync(command, cancellationToken);

        return TypedResults.Ok(result);
    }

    private static async Task<NoContent> DeleteAccountAsync(Guid id, DeleteAccountHandler handler, CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new DeleteAccountCommand(id), cancellationToken);

        return TypedResults.NoContent();
    }
}
