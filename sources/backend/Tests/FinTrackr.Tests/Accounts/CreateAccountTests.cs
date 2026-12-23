using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using FinTrackr.Application.Accounts;
using FinTrackr.Application.Accounts.Create;
using FinTrackr.Domain.Accounts;
using FinTrackr.Tests.Helpers;
using Microsoft.Extensions.Logging;
using static FinTrackr.Tests.Accounts.AccountTestHelper;

namespace FinTrackr.Tests.Accounts;

[TestClass]
public class CreateAccountTests
{
    [TestMethod]
    public async Task CreateAccount_WithValidBody_ShouldReturnAndPersistAccount()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, CreateBody());

        // Assert
        var account = await ReadAccountAsync(result, HttpStatusCode.Created);
        account.Id.Should().NotBeEmpty();
        account.Should().Be(new AccountDto(account.Id, "Main wallet", AccountType.Crypto, Currency.EUR, "Long term savings"));
        await AssertAccountsAsync(host, account);
    }

    [TestMethod]
    public async Task CreateAccount_WithValidBody_ShouldReturnEnumsAsText()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, CreateBody());

        // Assert
        var account = await result.Content.ReadFromJsonAsync<JsonObject>();
        account.Should().NotBeNull();
        account["type"]!.ToJsonString().Should().Be("\"Crypto\"");
        account["currency"]!.ToJsonString().Should().Be("\"EUR\"");
    }

    [TestMethod]
    public async Task CreateAccount_WithoutDescription_ShouldReturnNullDescription()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, CreateBodyWithout("description"));

        // Assert
        var account = await ReadAccountAsync(result, HttpStatusCode.Created);
        account.Description.Should().BeNull();
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("  ")]
    public async Task CreateAccount_WithBlankDescription_ShouldReturnNullDescription(string? description)
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, CreateBodyWith("description", description));

        // Assert
        var account = await ReadAccountAsync(result, HttpStatusCode.Created);
        account.Description.Should().BeNull();
    }

    [TestMethod]
    public async Task CreateAccount_WithSpacesAroundName_ShouldRemoveThem()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, CreateBodyWith("name", "  Main wallet "));

        // Assert
        var account = await ReadAccountAsync(result, HttpStatusCode.Created);
        account.Name.Should().Be("Main wallet");
    }

    [TestMethod]
    public async Task CreateAccount_WithMaximumLengths_ShouldReturnCreatedAccount()
    {
        // Arrange
        await using var host = await BuildHostAsync();
        var body = CreateBody();
        body["name"] = new string('a', Account.NameMaxLength);
        body["description"] = new string('b', Account.DescriptionMaxLength);

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, body);

        // Assert
        result.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [TestMethod]
    [DataRow("name")]
    [DataRow("type")]
    [DataRow("currency")]
    public async Task CreateAccount_WithoutRequiredProperty_ShouldReturnBadRequest(string propertyName)
    {
        await AssertInvalidBodyAsync(CreateBodyWithout(propertyName));
    }

    [TestMethod]
    [DataRow("type")]
    [DataRow("currency")]
    public async Task CreateAccount_WithInvalidEnum_ShouldReturnBadRequest(string propertyName)
    {
        await AssertInvalidBodyAsync(CreateBodyWith(propertyName, "Unknown"));
        await AssertInvalidBodyAsync(CreateBodyWith(propertyName, 0));
        await AssertInvalidBodyAsync(CreateBodyWith(propertyName, null));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("  ")]
    public async Task CreateAccount_WithBlankName_ShouldReturnBadRequest(string? name)
    {
        await AssertInvalidBodyAsync(CreateBodyWith("name", name), "Cannot be null or blank. (Parameter 'name')");
    }

    [TestMethod]
    public async Task CreateAccount_WithTooLongName_ShouldReturnBadRequest()
    {
        var name = new string('a', Account.NameMaxLength + 1);

        await AssertInvalidBodyAsync(CreateBodyWith("name", name), "Cannot exceed 100 characters (found 101). (Parameter 'name')");
    }

    [TestMethod]
    public async Task CreateAccount_WithTooLongDescription_ShouldReturnBadRequest()
    {
        var description = new string('a', Account.DescriptionMaxLength + 1);

        await AssertInvalidBodyAsync(CreateBodyWith("description", description), "Cannot exceed 1000 characters (found 1001). (Parameter 'description')");
    }

    [TestMethod]
    [DataRow("Main wallet")]
    [DataRow("MAIN Wallet")]
    [DataRow(" Main wallet ")]
    public async Task CreateAccount_WithExistingName_ShouldReturnConflict(string name)
    {
        // Arrange
        var existing = CreateDbAccount("Main wallet");
        await using var host = await BuildHostAsync(existing);

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, CreateBodyWith("name", name));

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.Conflict, "An account with the same name already exists");
        await AssertAccountsAsync(host, AccountDto.FromModel(existing));
    }

    [TestMethod]
    public async Task CreateAccount_WithValidBody_ShouldLogCreationWithoutUserData()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, CreateBody());

        // Assert
        var account = await ReadAccountAsync(result, HttpStatusCode.Created);
        var logs = host.Logs.GetSnapshot();
        var log = logs.Should().ContainSingle(log => log.Category == typeof(CreateAccountHandler).FullName).Subject;
        log.Level.Should().Be(LogLevel.Information);
        log.Message.Should().Be($"Account {account.Id} created");
        logs.Should().NotContain(log => log.Message.Contains(account.Name) || log.Message.Contains(account.Description!));
    }

    [TestMethod]
    public async Task CreateAccount_WithExistingName_ShouldLogWarningWithoutUserData()
    {
        // Arrange
        await using var host = await BuildHostAsync(CreateDbAccount("Main wallet"));

        // Act
        await host.Client.PostAsJsonAsync(Url, CreateBody());

        // Assert
        var logs = host.Logs.GetSnapshot();
        var log = logs.Should().ContainSingle(log => log.Category == "FinTrackr.Api.Filters.ConflictExceptionFilter").Subject;
        log.Level.Should().Be(LogLevel.Warning);
        log.Message.Should().Be("Request rejected by a conflict: An account with the same name already exists");
        logs.Should().NotContain(log => log.Message.Contains("Main wallet"));
    }

    private static async Task AssertInvalidBodyAsync(JsonObject body, string? expectedDetail = null)
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act
        var result = await host.Client.PostAsJsonAsync(Url, body);

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.BadRequest, expectedDetail);
        await AssertAccountsAsync(host);
    }
}
