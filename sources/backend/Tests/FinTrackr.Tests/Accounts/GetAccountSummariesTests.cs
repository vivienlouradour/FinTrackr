using System.Net.Http.Json;
using FinTrackr.Application.Accounts;
using FinTrackr.Application.Accounts.GetSummaries;
using FinTrackr.Domain.Accounts;
using FinTrackr.Domain.Transactions;
using static FinTrackr.Tests.Accounts.AccountTestHelper;

namespace FinTrackr.Tests.Accounts;

[TestClass]
public class GetAccountSummariesTests
{
    private const string SummariesUrl = $"{Url}/summaries";

    [TestMethod]
    public async Task GetAccountSummaries_WithoutAccounts_ShouldReturnEmptyList()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var summaries = await GetSummariesAsync(host);

        // Assert
        summaries.Should().BeEmpty();
    }

    [TestMethod]
    public async Task GetAccountSummaries_WithoutTransactions_ShouldReturnZeroCountsSortedByNameIgnoringCase()
    {
        // Arrange
        var second = CreateDbAccount("beta", "With a description");
        var third = CreateDbAccount("Gamma");
        var first = CreateDbAccount("Alpha");
        await using var host = await BuildHostAsync(second, third, first);

        // Act
        var summaries = await GetSummariesAsync(host);

        // Assert
        summaries.Should().Equal(
            CreateSummary(first, 0, 0),
            CreateSummary(second, 0, 0),
            CreateSummary(third, 0, 0));
    }

    [TestMethod]
    public async Task GetAccountSummaries_WithTransactions_ShouldCountTransactionsAndDistinctAssetsOfEachAccount()
    {
        // Arrange
        var first = CreateDbAccount("Alpha");
        var second = CreateDbAccount("Beta");
        var empty = CreateDbAccount("Gamma");
        var sharedAssetId = Guid.NewGuid();

        await using var host = await FinTrackrTestHostBuilder
            .Create
            .WithSeedData(async db =>
            {
                db.Accounts.AddRange(first, second, empty);
                db.Transactions.AddRange(
                    CreateDbTransaction(first, sharedAssetId),
                    CreateDbTransaction(first, sharedAssetId, TransactionType.Sell),
                    CreateDbTransaction(first, Guid.NewGuid()),
                    CreateDbTransaction(second, sharedAssetId));
                await db.SaveChangesAsync(CancellationToken.None);
            })
            .BuildAsync();

        // Act
        var summaries = await GetSummariesAsync(host);

        // Assert
        summaries.Should().Equal(
            CreateSummary(first, 3, 2),
            CreateSummary(second, 1, 1),
            CreateSummary(empty, 0, 0));
    }

    private static Task<AccountSummaryDto[]?> GetSummariesAsync(FinTrackrTestHost host)
    {
        return host.Client.GetFromJsonAsync<AccountSummaryDto[]>(SummariesUrl, ApiJsonOptions.EnumsAsText);
    }

    private static AccountSummaryDto CreateSummary(Account account, int transactionCount, int assetCount)
    {
        return new AccountSummaryDto(AccountDto.FromModel(account), new AccountSummaryDataDto(transactionCount, assetCount));
    }

    private static Transaction CreateDbTransaction(Account account, Guid assetId, TransactionType type = TransactionType.Buy)
    {
        return Transaction.Create(
            accountId: account.Id,
            assetId: assetId,
            type: type,
            time: new DateTime(2026, 12, 21, 21, 0, 0, DateTimeKind.Utc),
            quantity: 10,
            price: 100,
            fees: 1);
    }
}
