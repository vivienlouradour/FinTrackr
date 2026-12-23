namespace FinTrackr.Application.Accounts.GetSummaries;

/// <summary>
/// Represents an account and the summary of its data returned to API clients.
/// </summary>
/// <param name="Account">The account.</param>
/// <param name="Summary">The summary of the data of the account.</param>
public sealed record AccountSummaryDto(
    AccountDto Account,
    AccountSummaryDataDto Summary);
