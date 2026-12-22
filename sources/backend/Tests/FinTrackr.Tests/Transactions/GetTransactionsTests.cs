using System.Net;
using System.Net.Http.Json;
using FinTrackr.Application.Common.Dtos;
using FinTrackr.Application.Transactions;
using FinTrackr.Application.Transactions.Get;
using FinTrackr.Domain.Transactions;
using FinTrackr.Tests.Helpers;

namespace FinTrackr.Tests.Transactions;

[TestClass]
public class GetTransactionsTests
{
    private const string Url = "/api/transactions";

    private static readonly DateTime s_utcNow = new(2026, 12, 21, 21, 0, 0, DateTimeKind.Utc);

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(5)]
    [DataRow(10)]
    [DataRow(12)]
    public async Task GetTransactions_WithoutFilter_ShouldReturnAllTransactions_WithoutExceedingPageSize(int pageSize)
    {
        // Arrange
        var dbTransactions = GenerateDbTransactions(s_utcNow, 10);
        await using var host = await BuildHostAsync(dbTransactions);

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(1, pageSize));

        // Assert
        var transactions = await ReadTransactionsAsync(result);
        transactions.TotalCount.Should().Be(10);

        var transactionsAssertions = dbTransactions
            .OrderByDescending(dbTransaction => dbTransaction.Time)
            .Take(pageSize)
            .Select<Transaction, Action<TransactionDto>>(dbTransaction => transaction =>
            {
                transaction.Id.Should().Be(dbTransaction.Id);
                transaction.AccountId.Should().Be(dbTransaction.AccountId);
                transaction.AssetId.Should().Be(dbTransaction.AssetId);
                transaction.Type.Should().Be(dbTransaction.Type);
                transaction.Time.Should().Be(dbTransaction.Time);
                transaction.Time.Kind.Should().Be(DateTimeKind.Utc);
                transaction.Quantity.Should().Be(dbTransaction.Quantity);
                transaction.Price.Should().Be(dbTransaction.Price);
                transaction.Fees.Should().Be(dbTransaction.Fees);
                transaction.Comment.Should().Be(dbTransaction.Comment);
            });
        transactions.Items.Should().SatisfyRespectively(transactionsAssertions);
    }

    [TestMethod]
    public async Task GetTransactions_WithoutTransactions_ShouldReturnEmptyList()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery());

        // Assert
        await AssertTransactionsAsync(result, 0);
    }

    [TestMethod]
    public async Task GetTransactions_WithoutParameters_ShouldReturnFirstPageWithDefaultPageSize()
    {
        // Arrange
        var dbTransactions = GenerateDbTransactions(s_utcNow, 201);
        await using var host = await BuildHostAsync(dbTransactions);

        // Act
        var result = await host.Client.GetAsync(Url);

        // Assert
        await AssertTransactionsAsync(result, 201, [.. dbTransactions.Reverse().Take(200)]);
    }

    [TestMethod]
    [DataRow(1, 4)]
    [DataRow(2, 4)]
    [DataRow(3, 2)]
    [DataRow(4, 0)]
    public async Task GetTransactions_WithPageNumber_ShouldReturnRequestedPage(int pageNumber, int expectedCount)
    {
        // Arrange
        var dbTransactions = GenerateDbTransactions(s_utcNow, 10);
        await using var host = await BuildHostAsync(dbTransactions);

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(pageNumber, 4));

        // Assert
        var expected = dbTransactions.Reverse().Skip((pageNumber - 1) * 4).Take(expectedCount);
        await AssertTransactionsAsync(result, 10, [.. expected]);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public async Task GetTransactions_WithPageNumberBelowOne_ShouldReturnFirstPage(int pageNumber)
    {
        // Arrange
        var dbTransactions = GenerateDbTransactions(s_utcNow, 10);
        await using var host = await BuildHostAsync(dbTransactions);

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(pageNumber, 4));

        // Assert
        await AssertTransactionsAsync(result, 10, [.. dbTransactions.Reverse().Take(4)]);
    }

    [TestMethod]
    public async Task GetTransactions_WithAccountId_ShouldReturnOnlyAccountTransactions()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var older = CreateDbTransaction(s_utcNow.AddDays(-3), accountId: accountId);
        var other = CreateDbTransaction(s_utcNow.AddDays(-2));
        var newer = CreateDbTransaction(s_utcNow.AddDays(-1), accountId: accountId);
        await using var host = await BuildHostAsync(older, other, newer);

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(AccountId: accountId));

        // Assert
        await AssertTransactionsAsync(result, 2, newer, older);
    }

    [TestMethod]
    public async Task GetTransactions_WithAssetId_ShouldReturnOnlyAssetTransactions()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var older = CreateDbTransaction(s_utcNow.AddDays(-3), assetId: assetId);
        var other = CreateDbTransaction(s_utcNow.AddDays(-2));
        var newer = CreateDbTransaction(s_utcNow.AddDays(-1), assetId: assetId);
        await using var host = await BuildHostAsync(older, other, newer);

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(AssetId: assetId));

        // Assert
        await AssertTransactionsAsync(result, 2, newer, older);
    }

    [TestMethod]
    public async Task GetTransactions_WithUnknownAccountId_ShouldReturnEmptyList()
    {
        // Arrange
        await using var host = await BuildHostAsync(GenerateDbTransactions(s_utcNow, 3));

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(AccountId: Guid.NewGuid()));

        // Assert
        await AssertTransactionsAsync(result, 0);
    }

    [TestMethod]
    public async Task GetTransactions_WithStartTime_ShouldReturnTransactionsFromStartTimeIncluded()
    {
        // Arrange
        var before = CreateDbTransaction(s_utcNow.AddSeconds(-1));
        var exact = CreateDbTransaction(s_utcNow);
        var after = CreateDbTransaction(s_utcNow.AddSeconds(1));
        await using var host = await BuildHostAsync(before, exact, after);

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(StartTime: s_utcNow));

        // Assert
        await AssertTransactionsAsync(result, 2, after, exact);
    }

    [TestMethod]
    public async Task GetTransactions_WithEndTime_ShouldReturnTransactionsUntilEndTimeIncluded()
    {
        // Arrange
        var before = CreateDbTransaction(s_utcNow.AddSeconds(-1));
        var exact = CreateDbTransaction(s_utcNow);
        var after = CreateDbTransaction(s_utcNow.AddSeconds(1));
        await using var host = await BuildHostAsync(before, exact, after);

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(EndTime: s_utcNow));

        // Assert
        await AssertTransactionsAsync(result, 2, exact, before);
    }

    [TestMethod]
    public async Task GetTransactions_WithAllFilters_ShouldPaginateTransactionsMatchingEveryFilter()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var assetId = Guid.NewGuid();
        var startTime = s_utcNow.AddDays(-10);
        var endTime = s_utcNow.AddDays(-5);

        var first = CreateDbTransaction(startTime, accountId, assetId);
        var second = CreateDbTransaction(s_utcNow.AddDays(-7), accountId, assetId);
        var third = CreateDbTransaction(endTime, accountId, assetId);

        await using var host = await BuildHostAsync(
            first,
            second,
            third,
            CreateDbTransaction(s_utcNow.AddDays(-7), accountId: accountId),
            CreateDbTransaction(s_utcNow.AddDays(-7), assetId: assetId),
            CreateDbTransaction(startTime.AddSeconds(-1), accountId, assetId),
            CreateDbTransaction(endTime.AddSeconds(1), accountId, assetId));

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(2, 2, accountId, assetId, startTime, endTime));

        // Assert
        await AssertTransactionsAsync(result, 3, first);
    }

    [TestMethod]
    [DataRow("PageNumber")]
    [DataRow("PageSize")]
    [DataRow("AccountId")]
    [DataRow("AssetId")]
    [DataRow("StartTime")]
    [DataRow("EndTime")]
    public async Task GetTransactions_WithMalformedParameter_ShouldReturnBadRequest(string parameterName)
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.GetAsync($"{Url}?{parameterName}=invalid");

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.BadRequest);
    }

    private static Task<FinTrackrTestHost> BuildHostAsync(params Transaction[] dbTransactions)
    {
        return FinTrackrTestHostBuilder
            .Create
            .WithTime(s_utcNow)
            .WithSeedData(async db =>
            {
                db.Transactions.AddRange(dbTransactions);
                await db.SaveChangesAsync(CancellationToken.None);
            })
            .BuildAsync();
    }

    private static async Task<PagedList<TransactionDto>> ReadTransactionsAsync(HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var transactions = await response.Content.ReadFromJsonAsync<PagedList<TransactionDto>>();
        transactions.Should().NotBeNull();

        return transactions;
    }

    private static async Task AssertTransactionsAsync(HttpResponseMessage response, int expectedTotalCount, params Transaction[] expectedTransactions)
    {
        var transactions = await ReadTransactionsAsync(response);

        transactions.TotalCount.Should().Be(expectedTotalCount);
        transactions.Items.Select(transaction => transaction.Id)
            .Should().Equal(expectedTransactions.Select(dbTransaction => dbTransaction.Id));
    }

    private static Transaction CreateDbTransaction(DateTime time, Guid? accountId = null, Guid? assetId = null)
    {
        return Transaction.Create(
            accountId: accountId ?? Guid.NewGuid(),
            assetId: assetId ?? Guid.NewGuid(),
            type: TransactionType.Buy,
            time: time,
            quantity: 10,
            price: 100,
            fees: 1);
    }

    // Transactions are generated from the oldest to the most recent
    private static Transaction[] GenerateDbTransactions(DateTime now, int count)
    {
        return [
            .. Enumerable.Range(1, count).Select(i => Transaction.Create(
                accountId: new Guid($"10000000-0000-0000-0000-{i:D12}"),
                assetId: new Guid($"20000000-0000-0000-0000-{i:D12}"),
                type: i % 2 == 0 ? TransactionType.Buy : TransactionType.Sell,
                time: now.AddDays(i - count - 1),
                quantity: 10.5m + i,
                price: 100.25m + i,
                fees: 1.1m + i,
                comment: $"Test transaction {i}")),
        ];
    }
}
