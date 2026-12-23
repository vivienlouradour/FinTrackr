using FinTrackr.Domain.Accounts;

namespace FinTrackr.Api.Accounts;

/// <summary>
/// Represents the body of a request for updating an account, whose identifier is in the route.
/// </summary>
/// <param name="Name">The name of the account, unique among all accounts.</param>
/// <param name="Type">The type of account.</param>
/// <param name="Currency">The currency of the account.</param>
/// <param name="Description">The optional description of the account. Leaving it out removes the current one.</param>
public sealed record UpdateAccountRequest(
    string Name,
    AccountType Type,
    Currency Currency,
    string? Description = null);
