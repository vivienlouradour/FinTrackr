using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using FinTrackr.Application.Common.Dtos;
using FinTrackr.Application.Transactions;
using FinTrackr.Application.Transactions.Create;
using FinTrackr.Domain.Transactions;
using FinTrackr.Tests.Helpers;
using Microsoft.Extensions.Logging;

namespace FinTrackr.Tests.Transactions;

[TestClass]
public class CreateTransactionTests
{
    private const string Url = "/api/transactions";

    private static readonly DateTime s_utcNow = new(2026, 12, 21, 21, 0, 0, DateTimeKind.Utc);

    private static readonly CreateTransactionCommand s_validCommand = new(
        AccountId: new Guid("10000000-0000-0000-0000-000000000001"),
        AssetId: new Guid("20000000-0000-0000-0000-000000000001"),
        Type: TransactionType.Sell,
        Time: s_utcNow.AddDays(-1),
        Quantity: 10.5m,
        Price: 100.25m,
        Fees: 1.1m,
        Comment: "Test transaction");

    [TestMethod]
    public async Task CreateTransaction_WithValidCommand_ShouldReturnCreatedTransaction()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, s_validCommand);

        // Assert
        result.StatusCode.Should().Be(HttpStatusCode.Created);

        var transaction = await ReadTransactionAsync(result);
        transaction.Id.Should().NotBeEmpty();
        transaction.Should().Be(new TransactionDto(
            transaction.Id,
            s_validCommand.AccountId,
            s_validCommand.AssetId,
            s_validCommand.Type,
            s_validCommand.Time,
            s_validCommand.Quantity,
            s_validCommand.Price,
            s_validCommand.Fees,
            s_validCommand.Comment));
    }

    [TestMethod]
    public async Task CreateTransaction_WithValidCommand_ShouldPersistTransactionAtReturnedLocation()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, s_validCommand);

        // Assert
        var created = await ReadTransactionAsync(result);
        result.Headers.Location.Should().NotBeNull();
        result.Headers.Location.AbsolutePath.Should().Be($"{Url}/{created.Id}");

        var persisted = await host.Client.GetFromJsonAsync<TransactionDto>(result.Headers.Location);
        persisted.Should().Be(created);
    }

    [TestMethod]
    public async Task CreateTransaction_WithoutOptionalProperties_ShouldUseDefaultValues()
    {
        // Arrange
        await using var host = await BuildHostAsync();
        var body = CreateBodyWithout(nameof(CreateTransactionCommand.Fees), nameof(CreateTransactionCommand.Comment));

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, body);

        // Assert
        result.StatusCode.Should().Be(HttpStatusCode.Created);

        var transaction = await ReadTransactionAsync(result);
        transaction.Fees.Should().Be(0m);
        transaction.Comment.Should().BeNull();
    }

    [TestMethod]
    [DataRow(nameof(CreateTransactionCommand.AccountId))]
    [DataRow(nameof(CreateTransactionCommand.AssetId))]
    [DataRow(nameof(CreateTransactionCommand.Type))]
    [DataRow(nameof(CreateTransactionCommand.Time))]
    [DataRow(nameof(CreateTransactionCommand.Quantity))]
    [DataRow(nameof(CreateTransactionCommand.Price))]
    public async Task CreateTransaction_WithoutRequiredProperty_ShouldReturnBadRequest(string propertyName)
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, CreateBodyWithout(propertyName));

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.BadRequest);
        await AssertNoTransactionAsync(host);
    }

    [TestMethod]
    public async Task CreateTransaction_WithEmptyAccountId_ShouldReturnBadRequest()
    {
        await AssertInvalidCommandAsync(s_validCommand with { AccountId = Guid.Empty }, "Cannot be null or default. (Parameter 'accountId')");
    }

    [TestMethod]
    public async Task CreateTransaction_WithEmptyAssetId_ShouldReturnBadRequest()
    {
        await AssertInvalidCommandAsync(s_validCommand with { AssetId = Guid.Empty }, "Cannot be null or default. (Parameter 'assetId')");
    }

    [TestMethod]
    public async Task CreateTransaction_WithNonUtcTime_ShouldReturnBadRequest()
    {
        var time = DateTime.SpecifyKind(s_utcNow, DateTimeKind.Unspecified);

        await AssertInvalidCommandAsync(s_validCommand with { Time = time }, "Must be in UTC format (found 'Unspecified'). (Parameter 'time')");
    }

    [TestMethod]
    public async Task CreateTransaction_WithUndefinedType_ShouldReturnBadRequest()
    {
        await AssertInvalidCommandAsync(s_validCommand with { Type = (TransactionType)5 }, "Must be a defined TransactionType (found '5'). (Parameter 'type')");
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public async Task CreateTransaction_WithNegativeOrZeroQuantity_ShouldReturnBadRequest(int quantity)
    {
        await AssertInvalidCommandAsync(s_validCommand with { Quantity = quantity }, "Must be greater than zero. (Parameter 'quantity')");
    }

    [TestMethod]
    public async Task CreateTransaction_WithNegativePrice_ShouldReturnBadRequest()
    {
        await AssertInvalidCommandAsync(s_validCommand with { Price = -0.01m }, "Cannot be negative. (Parameter 'price')");
    }

    [TestMethod]
    public async Task CreateTransaction_WithNegativeFees_ShouldReturnBadRequest()
    {
        await AssertInvalidCommandAsync(s_validCommand with { Fees = -0.01m }, "Cannot be negative. (Parameter 'fees')");
    }

    [TestMethod]
    public async Task CreateTransaction_WithTooLongComment_ShouldReturnBadRequest()
    {
        var comment = new string('a', Transaction.CommentMaxLength + 1);

        await AssertInvalidCommandAsync(s_validCommand with { Comment = comment }, "Cannot exceed 1000 characters (found 1001). (Parameter 'comment')");
    }

    [TestMethod]
    public async Task CreateTransaction_WithBoundaryValues_ShouldReturnCreatedTransaction()
    {
        // Arrange
        await using var host = await BuildHostAsync();
        var command = s_validCommand with
        {
            Price = 0m,
            Fees = 0m,
            Comment = new string('a', Transaction.CommentMaxLength),
        };

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, command);

        // Assert
        result.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [TestMethod]
    public async Task CreateTransaction_WithValidCommand_ShouldLogCreationWithoutFinancialData()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, s_validCommand);

        // Assert
        var transaction = await ReadTransactionAsync(result);
        var log = host.Logs.GetSnapshot().Should().ContainSingle(log => log.Category == typeof(CreateTransactionHandler).FullName).Subject;
        log.Level.Should().Be(LogLevel.Information);
        log.Message.Should().Be($"Transaction {transaction.Id} created for account {s_validCommand.AccountId}");
        host.Logs.GetSnapshot().Should().NotContain(log => log.Message.Contains(s_validCommand.Comment!));
    }

    [TestMethod]
    public async Task CreateTransaction_WithInvalidCommand_ShouldLogRejectionAsWarning()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        await host.Client.PostAsJsonAsync(Url, s_validCommand with { Quantity = -1 });

        // Assert
        var logs = host.Logs.GetSnapshot();
        var log = logs.Should().ContainSingle(log => log.Category == "FinTrackr.Api.Filters.DomainArgumentExceptionFilter").Subject;
        log.Level.Should().Be(LogLevel.Warning);
        log.Message.Should().Be("Request rejected by a domain rule: Must be greater than zero. (Parameter 'quantity')");
        logs.Should().NotContain(log => log.Category == typeof(CreateTransactionHandler).FullName);
    }

    private static Task<FinTrackrTestHost> BuildHostAsync()
    {
        return FinTrackrTestHostBuilder
            .Create
            .WithTime(s_utcNow)
            .BuildAsync();
    }

    private static JsonObject CreateBodyWithout(params string[] propertyNames)
    {
        var body = JsonSerializer.SerializeToNode(s_validCommand, JsonSerializerOptions.Web)!.AsObject();
        foreach (var propertyName in propertyNames)
        {
            body.Remove(JsonNamingPolicy.CamelCase.ConvertName(propertyName)).Should().BeTrue();
        }

        return body;
    }

    private static async Task<TransactionDto> ReadTransactionAsync(HttpResponseMessage response)
    {
        var transaction = await response.Content.ReadFromJsonAsync<TransactionDto>();
        transaction.Should().NotBeNull();

        return transaction;
    }

    private static async Task AssertInvalidCommandAsync(CreateTransactionCommand command, string expectedDetail)
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, command);

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.BadRequest, expectedDetail);
        await AssertNoTransactionAsync(host);
    }

    private static async Task AssertNoTransactionAsync(FinTrackrTestHost host)
    {
        var transactions = await host.Client.GetFromJsonAsync<PagedList<TransactionDto>>(Url);
        transactions.Should().NotBeNull();
        transactions.TotalCount.Should().Be(0);
    }
}
