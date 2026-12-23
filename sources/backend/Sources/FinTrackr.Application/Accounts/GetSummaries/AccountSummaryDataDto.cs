namespace FinTrackr.Application.Accounts.GetSummaries;

/// <summary>
/// Represents the summary of the data of an account.
/// </summary>
/// <param name="TransactionCount">The total number of transactions of the account.</param>
/// <param name="AssetCount">The number of distinct assets among the transactions of the account.</param>
public sealed record AccountSummaryDataDto(
    int TransactionCount,
    int AssetCount);
