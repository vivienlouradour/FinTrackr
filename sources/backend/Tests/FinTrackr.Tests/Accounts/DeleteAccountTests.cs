using System.Net;
using System.Net.Http.Json;
using FinTrackr.Application.Accounts;
using FinTrackr.Application.Accounts.Delete;
using FinTrackr.Application.Common.Dtos;
using FinTrackr.Application.Transactions;
using FinTrackr.Domain.Accounts;
using FinTrackr.Domain.Transactions;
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
    public async Task DeleteAccount_WithTransactions_ShouldDeleteOnlyItsTransactions()
    {
        // Arrange
        var deleted = CreateDbAccount("Deleted");
        var other = CreateDbAccount("Other");
        var deletedTransaction = CreateDbTransaction(deleted);
        var otherTransaction = CreateDbTransaction(other);
        await using var host = await BuildHostWithTransactionsAsync([deleted, other], [deletedTransaction, otherTransaction]);

        // Act
        var result = await host.Client.DeleteAsync($"{Url}/{deleted.Id}");

        // Assert
        result.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var transaction = await host.Client.GetAsync($"/api/transactions/{deletedTransaction.Id}");
        transaction.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var otherTransactions = await host.Client.GetFromJsonAsync<PagedList<TransactionDto>>($"/api/transactions?accountId={other.Id}", ApiJsonOptions.EnumsAsText);
        otherTransactions.Should().NotBeNull();
        otherTransactions.Items.Should().Equal(TransactionDto.FromModel(otherTransaction));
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
    public async Task DeleteAccount_WithExistingId_ShouldLogDeletionWithTransactionCount()
    {
        // Arrange
        var deleted = CreateDbAccount("Deleted wallet");
        await using var host = await BuildHostWithTransactionsAsync([deleted], [CreateDbTransaction(deleted), CreateDbTransaction(deleted)]);

        // Act
        await host.Client.DeleteAsync($"{Url}/{deleted.Id}");

        // Assert
        var logs = host.Logs.GetSnapshot();
        var log = logs.Should().ContainSingle(log => log.Category == typeof(DeleteAccountHandler).FullName).Subject;
        log.Level.Should().Be(LogLevel.Information);
        log.Message.Should().Be($"Account {deleted.Id} deleted with 2 transactions");
        logs.Should().NotContain(log => log.Message.Contains(deleted.Name));
    }

    private static Task<FinTrackrTestHost> BuildHostWithTransactionsAsync(Account[] dbAccounts, Transaction[] dbTransactions)
    {
        return FinTrackrTestHostBuilder
            .Create
            .WithSeedData(async db =>
            {
                db.Accounts.AddRange(dbAccounts);
                db.Transactions.AddRange(dbTransactions);
                await db.SaveChangesAsync(CancellationToken.None);
            })
            .BuildAsync();
    }

    private static Transaction CreateDbTransaction(Account account)
    {
        return Transaction.Create(
            accountId: account.Id,
            assetId: Guid.NewGuid(),
            type: TransactionType.Buy,
            time: new DateTime(2026, 12, 21, 21, 0, 0, DateTimeKind.Utc),
            quantity: 10,
            price: 100,
            fees: 1);
    }
}
