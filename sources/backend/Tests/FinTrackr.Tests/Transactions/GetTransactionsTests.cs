using System.Net;
using System.Net.Http.Json;
using FinTrackr.Application.Common.Dtos;
using FinTrackr.Application.Transactions;
using FinTrackr.Application.Transactions.Get;
using FinTrackr.Domain.Accounts;
using FinTrackr.Domain.Transactions;
using FinTrackr.Tests.Accounts;
using FinTrackr.Tests.Helpers;

namespace FinTrackr.Tests.Transactions;

[TestClass]
public class GetTransactionsTests
{
    private const string Url = "/api/transactions";

    private static readonly DateTime s_utcNow = new(2026, 12, 21, 21, 0, 0, DateTimeKind.Utc);

    private readonly Account _account = AccountTestHelper.CreateDbAccount("Main wallet");
    private readonly Account _otherAccount = AccountTestHelper.CreateDbAccount("Other wallet");

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(5)]
    [DataRow(10)]
    [DataRow(12)]
    public async Task GetTransactions_WithoutFilter_ShouldReturnAllAccountTransactions_WithoutExceedingPageSize(int pageSize)
    {
        // Arrange
        var dbTransactions = GenerateDbTransactions(s_utcNow, 10);
        await using var host = await BuildHostAsync(dbTransactions);

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(_account.Id, 1, pageSize));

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
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(_account.Id));

        // Assert
        await AssertTransactionsAsync(result, 0);
    }

    [TestMethod]
    public async Task GetTransactions_WithoutPagination_ShouldReturnFirstPageWithDefaultPageSize()
    {
        // Arrange
        var dbTransactions = GenerateDbTransactions(s_utcNow, 201);
        await using var host = await BuildHostAsync(dbTransactions);

        // Act
        var result = await host.Client.GetAsync($"{Url}?accountId={_account.Id}");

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
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(_account.Id, pageNumber, 4));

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
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(_account.Id, pageNumber, 4));

        // Assert
        await AssertTransactionsAsync(result, 10, [.. dbTransactions.Reverse().Take(4)]);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public async Task GetTransactions_WithPageSizeBelowOne_ShouldReturnOneTransaction(int pageSize)
    {
        // Arrange
        var dbTransactions = GenerateDbTransactions(s_utcNow, 3);
        await using var host = await BuildHostAsync(dbTransactions);

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(_account.Id, 2, pageSize));

        // Assert
        await AssertTransactionsAsync(result, 3, dbTransactions[1]);
    }

    [TestMethod]
    public async Task GetTransactions_ShouldReturnOnlyAccountTransactions()
    {
        // Arrange
        var older = CreateDbTransaction(s_utcNow.AddDays(-3));
        var other = CreateDbTransaction(s_utcNow.AddDays(-2), account: _otherAccount);
        var newer = CreateDbTransaction(s_utcNow.AddDays(-1));
        await using var host = await BuildHostAsync(older, other, newer);

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(_account.Id));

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
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(_account.Id, AssetId: assetId));

        // Assert
        await AssertTransactionsAsync(result, 2, newer, older);
    }

    [TestMethod]
    public async Task GetTransactions_WithUnknownAccountId_ShouldReturnNotFound()
    {
        // Arrange
        await using var host = await BuildHostAsync(GenerateDbTransactions(s_utcNow, 3));
        var accountId = Guid.NewGuid();

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(accountId));

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.NotFound, $"Account {accountId} not found");
    }

    [TestMethod]
    public async Task GetTransactions_WithoutAccountId_ShouldReturnBadRequest()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.GetAsync(Url);

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.BadRequest);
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
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(_account.Id, StartTime: s_utcNow));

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
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(_account.Id, EndTime: s_utcNow));

        // Assert
        await AssertTransactionsAsync(result, 2, exact, before);
    }

    [TestMethod]
    public async Task GetTransactions_WithAllFilters_ShouldPaginateTransactionsMatchingEveryFilter()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var startTime = s_utcNow.AddDays(-10);
        var endTime = s_utcNow.AddDays(-5);

        var first = CreateDbTransaction(startTime, assetId);
        var second = CreateDbTransaction(s_utcNow.AddDays(-7), assetId);
        var third = CreateDbTransaction(endTime, assetId);

        await using var host = await BuildHostAsync(
            first,
            second,
            third,
            CreateDbTransaction(s_utcNow.AddDays(-7)),
            CreateDbTransaction(s_utcNow.AddDays(-7), assetId, _otherAccount),
            CreateDbTransaction(startTime.AddSeconds(-1), assetId),
            CreateDbTransaction(endTime.AddSeconds(1), assetId));

        // Act
        var result = await host.Client.GetAsync(Url, new GetTransactionsQuery(_account.Id, 2, 2, assetId, startTime, endTime));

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

        var accountId = parameterName == "AccountId" ? string.Empty : $"&accountId={_account.Id}";

        // Act
        var result = await host.Client.GetAsync($"{Url}?{parameterName}=invalid{accountId}");

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.BadRequest);
    }

    private static async Task<PagedList<TransactionDto>> ReadTransactionsAsync(HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var transactions = await response.Content.ReadFromJsonAsync<PagedList<TransactionDto>>(ApiJsonOptions.EnumsAsText);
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

    private Task<FinTrackrTestHost> BuildHostAsync(params Transaction[] dbTransactions)
    {
        return FinTrackrTestHostBuilder
            .Create
            .WithTime(s_utcNow)
            .WithSeedData(async db =>
            {
                db.Accounts.AddRange(_account, _otherAccount);
                db.Transactions.AddRange(dbTransactions);
                await db.SaveChangesAsync(CancellationToken.None);
            })
            .BuildAsync();
    }

    private Transaction CreateDbTransaction(DateTime time, Guid? assetId = null, Account? account = null)
    {
        return Transaction.Create(
            accountId: (account ?? _account).Id,
            assetId: assetId ?? Guid.NewGuid(),
            type: TransactionType.Buy,
            time: time,
            quantity: 10,
            price: 100,
            fees: 1);
    }

    // Transactions are generated from the oldest to the most recent
    private Transaction[] GenerateDbTransactions(DateTime now, int count)
    {
        return [
            .. Enumerable.Range(1, count).Select(i => Transaction.Create(
                accountId: _account.Id,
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
