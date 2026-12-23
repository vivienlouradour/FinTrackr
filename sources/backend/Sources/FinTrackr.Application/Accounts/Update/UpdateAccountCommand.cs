using FinTrackr.Domain.Accounts;

namespace FinTrackr.Application.Accounts.Update;

/// <summary>
/// Represents a command for replacing the values of an account.
/// </summary>
/// <param name="Id">The unique identifier of the account to update.</param>
/// <param name="Name">The name of the account, unique among all accounts.</param>
/// <param name="Type">The type of account.</param>
/// <param name="Currency">The currency of the account.</param>
/// <param name="Description">The optional description of the account.</param>
public sealed record UpdateAccountCommand(
    Guid Id,
    string Name,
    AccountType Type,
    Currency Currency,
    string? Description);
