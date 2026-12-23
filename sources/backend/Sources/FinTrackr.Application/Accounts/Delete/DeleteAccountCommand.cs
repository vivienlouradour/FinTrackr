namespace FinTrackr.Application.Accounts.Delete;

/// <summary>
/// Represents a command for deleting an account and its transactions.
/// </summary>
/// <param name="Id">The unique identifier of the account to delete.</param>
public sealed record DeleteAccountCommand(Guid Id);
