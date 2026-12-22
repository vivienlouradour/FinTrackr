using System.Net;
using System.Net.Http.Json;

using FinTrackr.Application.Common.Dtos;
using FinTrackr.Application.Transactions.Gets;
using FinTrackr.Domain.Transactions;

namespace FinTrackr.Tests.Transactions;

[TestClass]
public class GetTransactionsTests
{
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(5)]
    [DataRow(10)]
    [DataRow(12)]
    public async Task GetTransactions_WithoutFilter_ShouldReturnAllTransactions_WithoutExceedingPageSize(int pageSize)
    {
        // Arrange
        var now = new DateTime(2026, 12, 21, 21, 0, 0, DateTimeKind.Utc);
        var dbTransactions = GenerateDbTransactions(now, 10);

        var host = await FinTrackrTestHostBuilder
            .Create
            .WithTime(now)
            .WithSeedData(async db =>
            {
                db.Transactions.AddRange(dbTransactions);
                await db.SaveChangesAsync(CancellationToken.None);
            })
            .BuildAsync();

        var client = host.Client;

        // Act
        var result = await client.GetAsync("/api/transactions", new GetTransactionsQuery(1, pageSize));

        // Assert
        result.StatusCode.Should().Be(HttpStatusCode.OK);

        var transactions = await result.Content.ReadFromJsonAsync<PagedList<TransactionDto>>();
        transactions.Should().NotBeNull();
        transactions.TotalCount.Should().Be(10);

        var transactionsAssertions = dbTransactions
            .Take(pageSize)
            .Select<Transaction, Action<TransactionDto>>(dbTransaction => transaction =>
            {
                transaction.Id.Should().NotBeEmpty();
                transaction.AccountId.Should().Be(dbTransaction.AccountId);
                transaction.AssetId.Should().Be(dbTransaction.AssetId);
                transaction.Type.Should().Be(dbTransaction.Type);
                transaction.Time.Should().Be(dbTransaction.Time);
                transaction.Quantity.Should().Be(dbTransaction.Quantity);
                transaction.Price.Should().Be(dbTransaction.Price);
                transaction.Fees.Should().Be(dbTransaction.Fees);
                transaction.Comment.Should().Be(dbTransaction.Comment);
            });
    }

    private static Transaction[] GenerateDbTransactions(DateTime now, int count)
    {
        return [.. Enumerable.Range(1, count).Select(i =>
        {
            var iDesc = count - i;
            return Transaction.Create(
                accountId: new Guid($"{i}0000000-0000-0000-0000-000000000001"),
                assetId: new Guid($"{i}0000000-0000-0000-0000-000000000002"),
                type: TransactionType.Buy,
                time: now.AddDays(i - count - 1),
                quantity: 10,
                price: 100,
                fees: 1,
                comment: "Test transaction 1");
        })];
    }
}
