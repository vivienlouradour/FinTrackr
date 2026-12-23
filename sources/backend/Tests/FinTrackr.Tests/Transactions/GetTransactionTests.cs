using System.Net;
using System.Net.Http.Json;
using FinTrackr.Application.Transactions;
using FinTrackr.Domain.Accounts;
using FinTrackr.Domain.Transactions;
using FinTrackr.Tests.Accounts;
using FinTrackr.Tests.Helpers;
using Microsoft.Extensions.Logging;

namespace FinTrackr.Tests.Transactions;

[TestClass]
public class GetTransactionTests
{
    private const string Url = "/api/transactions";

    private static readonly DateTime s_utcNow = new(2026, 12, 21, 21, 0, 0, DateTimeKind.Utc);

    private readonly Account _account = AccountTestHelper.CreateDbAccount("Main wallet");

    [TestMethod]
    public async Task GetTransaction_WithExistingId_ShouldReturnTransaction()
    {
        // Arrange
        var expected = CreateDbTransaction("Expected");
        await using var host = await BuildHostAsync(CreateDbTransaction("Before"), expected, CreateDbTransaction("After"));

        // Act
        var result = await host.Client.GetAsync($"{Url}/{expected.Id}");

        // Assert
        result.StatusCode.Should().Be(HttpStatusCode.OK);

        var transaction = await result.Content.ReadFromJsonAsync<TransactionDto>(ApiJsonOptions.EnumsAsText);
        transaction.Should().Be(TransactionDto.FromModel(expected));
        transaction.Time.Kind.Should().Be(DateTimeKind.Utc);
    }

    [TestMethod]
    public async Task GetTransaction_WithUnknownId_ShouldReturnNotFound()
    {
        // Arrange
        await using var host = await BuildHostAsync(CreateDbTransaction("Other"));
        var id = Guid.NewGuid();

        // Act
        var result = await host.Client.GetAsync($"{Url}/{id}");

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.NotFound, $"Transaction {id} not found");
    }

    [TestMethod]
    public async Task GetTransaction_WithMalformedId_ShouldReturnNotFound()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.GetAsync($"{Url}/invalid");

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.NotFound);
    }

    [TestMethod]
    public async Task GetTransaction_WithUnknownId_ShouldLogWarning()
    {
        // Arrange
        await using var host = await BuildHostAsync();
        var id = Guid.NewGuid();

        // Act
        await host.Client.GetAsync($"{Url}/{id}");

        // Assert
        var log = host.Logs.GetSnapshot().Should().ContainSingle(log => log.Category == "FinTrackr.Api.Filters.EntityNotFoundExceptionFilter").Subject;
        log.Level.Should().Be(LogLevel.Warning);
        log.Message.Should().Be($"Transaction {id} not found");
    }

    private Task<FinTrackrTestHost> BuildHostAsync(params Transaction[] dbTransactions)
    {
        return FinTrackrTestHostBuilder
            .Create
            .WithTime(s_utcNow)
            .WithSeedData(async db =>
            {
                db.Accounts.Add(_account);
                db.Transactions.AddRange(dbTransactions);
                await db.SaveChangesAsync(CancellationToken.None);
            })
            .BuildAsync();
    }

    private Transaction CreateDbTransaction(string comment)
    {
        return Transaction.Create(
            accountId: _account.Id,
            assetId: Guid.NewGuid(),
            type: TransactionType.Sell,
            time: s_utcNow.AddDays(-1),
            quantity: 10.5m,
            price: 100.25m,
            fees: 1.1m,
            comment: comment);
    }
}
