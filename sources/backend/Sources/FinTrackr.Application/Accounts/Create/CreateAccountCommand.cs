using FinTrackr.Domain.Accounts;

namespace FinTrackr.Application.Accounts.Create;

/// <summary>
/// Represents a command for creating an account.
/// </summary>
/// <param name="Name">The name of the account, unique among all accounts.</param>
/// <param name="Type">The type of account.</param>
/// <param name="Currency">The currency of the account.</param>
/// <param name="Description">The optional description of the account.</param>
public sealed record CreateAccountCommand(
    string Name,
    AccountType Type,
    Currency Currency,
    string? Description = null);
