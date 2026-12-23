using FinTrackr.Domain.Accounts;

namespace FinTrackr.Application.Accounts;

/// <summary>
/// Represents an account returned to API clients.
/// </summary>
/// <param name="Id">The unique identifier of the account.</param>
/// <param name="Name">The name of the account.</param>
/// <param name="Type">The type of account.</param>
/// <param name="Currency">The currency of the account.</param>
/// <param name="Description">The optional description of the account.</param>
public sealed record AccountDto(
    Guid Id,
    string Name,
    AccountType Type,
    Currency Currency,
    string? Description)
{
    /// <summary>
    /// Creates a DTO from an account entity.
    /// </summary>
    /// <param name="account">The account to convert.</param>
    /// <returns>A DTO populated with the values of the account.</returns>
    public static AccountDto FromModel(Account account)
    {
        return new AccountDto(
            Id: account.Id,
            Name: account.Name,
            Type: account.Type,
            Currency: account.Currency,
            Description: account.Description);
    }
}
