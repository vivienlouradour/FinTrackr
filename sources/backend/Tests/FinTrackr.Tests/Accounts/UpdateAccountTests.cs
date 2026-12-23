using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using FinTrackr.Application.Accounts;
using FinTrackr.Application.Accounts.Update;
using FinTrackr.Domain.Accounts;
using FinTrackr.Tests.Helpers;
using Microsoft.Extensions.Logging;
using static FinTrackr.Tests.Accounts.AccountTestHelper;

namespace FinTrackr.Tests.Accounts;

[TestClass]
public class UpdateAccountTests
{
    [TestMethod]
    public async Task UpdateAccount_WithValidBody_ShouldReplaceOnlyRequestedAccount()
    {
        // Arrange
        var other = CreateDbAccount("Another wallet", "Untouched");
        var updated = CreateDbAccount("Old name", "Old description");
        await using var host = await BuildHostAsync(other, updated);

        // Act
        var result = await host.Client.PutAsJsonAsync($"{Url}/{updated.Id}", CreateBody());

        // Assert
        var account = await ReadAccountAsync(result, HttpStatusCode.OK);
        account.Should().Be(new AccountDto(updated.Id, "Main wallet", AccountType.Crypto, Currency.EUR, "Long term savings"));
        await AssertAccountsAsync(host, AccountDto.FromModel(other), account);
    }

    [TestMethod]
    [DataRow("Main wallet")]
    [DataRow("MAIN WALLET")]
    public async Task UpdateAccount_WithItsOwnName_ShouldReturnUpdatedAccount(string name)
    {
        // Arrange
        var updated = CreateDbAccount("Main wallet");
        await using var host = await BuildHostAsync(updated);

        // Act
        var result = await host.Client.PutAsJsonAsync($"{Url}/{updated.Id}", CreateBodyWith("name", name));

        // Assert
        var account = await ReadAccountAsync(result, HttpStatusCode.OK);
        account.Name.Should().Be(name);
        await AssertAccountsAsync(host, account);
    }

    [TestMethod]
    public async Task UpdateAccount_WithoutDescription_ShouldRemoveDescription()
    {
        // Arrange
        var updated = CreateDbAccount("Main wallet", "Old description");
        await using var host = await BuildHostAsync(updated);

        // Act
        var result = await host.Client.PutAsJsonAsync($"{Url}/{updated.Id}", CreateBodyWithout("description"));

        // Assert
        var account = await ReadAccountAsync(result, HttpStatusCode.OK);
        account.Description.Should().BeNull();
        await AssertAccountsAsync(host, account);
    }

    [TestMethod]
    [DataRow("name")]
    [DataRow("type")]
    [DataRow("currency")]
    public async Task UpdateAccount_WithoutRequiredProperty_ShouldReturnBadRequest(string propertyName)
    {
        await AssertRejectedAsync(CreateBodyWithout(propertyName), HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task UpdateAccount_WithBlankName_ShouldReturnBadRequest()
    {
        await AssertRejectedAsync(CreateBodyWith("name", " "), HttpStatusCode.BadRequest, "Cannot be null or blank. (Parameter 'name')");
    }

    [TestMethod]
    public async Task UpdateAccount_WithTooLongDescription_ShouldReturnBadRequest()
    {
        var description = new string('a', Account.DescriptionMaxLength + 1);

        await AssertRejectedAsync(CreateBodyWith("description", description), HttpStatusCode.BadRequest, "Cannot exceed 1000 characters (found 1001). (Parameter 'description')");
    }

    [TestMethod]
    [DataRow("Another wallet")]
    [DataRow("another WALLET")]
    public async Task UpdateAccount_WithNameOfAnotherAccount_ShouldReturnConflict(string name)
    {
        await AssertRejectedAsync(CreateBodyWith("name", name), HttpStatusCode.Conflict, "An account with the same name already exists");
    }

    [TestMethod]
    public async Task UpdateAccount_WithUnknownId_ShouldReturnNotFound()
    {
        // Arrange
        await using var host = await BuildHostAsync();
        var id = Guid.NewGuid();

        // Act
        var result = await host.Client.PutAsJsonAsync($"{Url}/{id}", CreateBody());

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.NotFound, $"Account {id} not found");
        await AssertAccountsAsync(host);
    }

    [TestMethod]
    public async Task UpdateAccount_WithValidBody_ShouldLogUpdateWithoutUserData()
    {
        // Arrange
        var updated = CreateDbAccount("Old name");
        await using var host = await BuildHostAsync(updated);

        // Act
        await host.Client.PutAsJsonAsync($"{Url}/{updated.Id}", CreateBody());

        // Assert
        var logs = host.Logs.GetSnapshot();
        var log = logs.Should().ContainSingle(log => log.Category == typeof(UpdateAccountHandler).FullName).Subject;
        log.Level.Should().Be(LogLevel.Information);
        log.Message.Should().Be($"Account {updated.Id} updated");
        logs.Should().NotContain(log => log.Message.Contains("Main wallet") || log.Message.Contains("Long term savings"));
    }

    private static async Task AssertRejectedAsync(JsonObject body, HttpStatusCode expectedStatusCode, string? expectedDetail = null)
    {
        // Arrange
        var other = CreateDbAccount("Another wallet");
        var updated = CreateDbAccount("Old name", "Old description");
        await using var host = await BuildHostAsync(other, updated);

        // Act
        var result = await host.Client.PutAsJsonAsync($"{Url}/{updated.Id}", body);

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, expectedStatusCode, expectedDetail);
        await AssertAccountsAsync(host, AccountDto.FromModel(other), AccountDto.FromModel(updated));
    }
}
