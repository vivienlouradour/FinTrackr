using System.Net;
using FinTrackr.Application.Accounts;
using FinTrackr.Application.Accounts.Delete;
using FinTrackr.Tests.Helpers;
using Microsoft.Extensions.Logging;
using static FinTrackr.Tests.Accounts.AccountTestHelper;

namespace FinTrackr.Tests.Accounts;

[TestClass]
public class DeleteAccountTests
{
    [TestMethod]
    public async Task DeleteAccount_WithExistingId_ShouldDeleteOnlyRequestedAccount()
    {
        // Arrange
        var deleted = CreateDbAccount("Deleted");
        var other = CreateDbAccount("Other");
        await using var host = await BuildHostAsync(deleted, other);

        // Act
        var result = await host.Client.DeleteAsync($"{Url}/{deleted.Id}");

        // Assert
        result.StatusCode.Should().Be(HttpStatusCode.NoContent);
        await AssertAccountsAsync(host, AccountDto.FromModel(other));
    }

    [TestMethod]
    public async Task DeleteAccount_WithUnknownId_ShouldReturnNotFound()
    {
        // Arrange
        var other = CreateDbAccount("Other");
        await using var host = await BuildHostAsync(other);
        var id = Guid.NewGuid();

        // Act
        var result = await host.Client.DeleteAsync($"{Url}/{id}");

        // Assert
        await AssertionHelper.AssertResponseProblemAsync(result, HttpStatusCode.NotFound, $"Account {id} not found");
        await AssertAccountsAsync(host, AccountDto.FromModel(other));
    }

    [TestMethod]
    public async Task DeleteAccount_WithExistingId_ShouldLogDeletion()
    {
        // Arrange
        var deleted = CreateDbAccount("Deleted wallet");
        await using var host = await BuildHostAsync(deleted);

        // Act
        await host.Client.DeleteAsync($"{Url}/{deleted.Id}");

        // Assert
        var logs = host.Logs.GetSnapshot();
        var log = logs.Should().ContainSingle(log => log.Category == typeof(DeleteAccountHandler).FullName).Subject;
        log.Level.Should().Be(LogLevel.Information);
        log.Message.Should().Be($"Account {deleted.Id} deleted");
        logs.Should().NotContain(log => log.Message.Contains(deleted.Name));
    }
}
