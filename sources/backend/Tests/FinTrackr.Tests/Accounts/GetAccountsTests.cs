using FinTrackr.Application.Accounts;
using static FinTrackr.Tests.Accounts.AccountTestHelper;

namespace FinTrackr.Tests.Accounts;

[TestClass]
public class GetAccountsTests
{
    [TestMethod]
    public async Task GetAccounts_WithoutAccounts_ShouldReturnEmptyList()
    {
        // Arrange
        await using var host = await BuildHostAsync();

        // Act and assert
        await AssertAccountsAsync(host);
    }

    [TestMethod]
    public async Task GetAccounts_ShouldReturnAllAccountsSortedByNameIgnoringCase()
    {
        // Arrange
        var second = CreateDbAccount("beta", "With a description");
        var third = CreateDbAccount("Gamma");
        var first = CreateDbAccount("Alpha");
        await using var host = await BuildHostAsync(second, third, first);

        // Act and assert
        await AssertAccountsAsync(host, AccountDto.FromModel(first), AccountDto.FromModel(second), AccountDto.FromModel(third));
    }
}
