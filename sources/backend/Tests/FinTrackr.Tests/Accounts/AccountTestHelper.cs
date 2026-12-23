using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using FinTrackr.Application.Accounts;
using FinTrackr.Domain.Accounts;

namespace FinTrackr.Tests.Accounts;

/// <summary>
/// Provides operations shared by the accounts tests.
/// </summary>
internal static class AccountTestHelper
{
    /// <summary>
    /// The URL of the accounts endpoints.
    /// </summary>
    public const string Url = "/api/accounts";

    /// <summary>
    /// Starts the API with accounts in the database.
    /// </summary>
    /// <param name="dbAccounts">The accounts to store.</param>
    /// <returns>The running test host.</returns>
    public static Task<FinTrackrTestHost> BuildHostAsync(params Account[] dbAccounts)
    {
        return FinTrackrTestHostBuilder
            .Create
            .WithSeedData(async db =>
            {
                db.Accounts.AddRange(dbAccounts);
                await db.SaveChangesAsync(CancellationToken.None);
            })
            .BuildAsync();
    }

    /// <summary>
    /// Creates an account entity.
    /// </summary>
    /// <param name="name">The name of the account.</param>
    /// <param name="description">The description of the account.</param>
    /// <returns>The account.</returns>
    public static Account CreateDbAccount(string name, string? description = null)
    {
        return Account.Create(name, AccountType.Crypto, Currency.EUR, description);
    }

    /// <summary>
    /// Creates a valid request body, as sent by an API client.
    /// </summary>
    /// <returns>The request body.</returns>
    public static JsonObject CreateBody()
    {
        return new JsonObject
        {
            ["name"] = "Main wallet",
            ["type"] = "Crypto",
            ["currency"] = "EUR",
            ["description"] = "Long term savings",
        };
    }

    /// <summary>
    /// Creates a valid request body, with one property replaced.
    /// </summary>
    /// <param name="propertyName">The name of the property to replace.</param>
    /// <param name="value">The new value of the property.</param>
    /// <returns>The request body.</returns>
    public static JsonObject CreateBodyWith(string propertyName, JsonNode? value)
    {
        var body = CreateBody();
        body[propertyName] = value;

        return body;
    }

    /// <summary>
    /// Creates a valid request body, with one property removed.
    /// </summary>
    /// <param name="propertyName">The name of the property to remove.</param>
    /// <returns>The request body.</returns>
    public static JsonObject CreateBodyWithout(string propertyName)
    {
        var body = CreateBody();
        body.Remove(propertyName).Should().BeTrue();

        return body;
    }

    /// <summary>
    /// Reads the account returned by the API.
    /// </summary>
    /// <param name="response">The HTTP response.</param>
    /// <param name="expectedStatusCode">The expected status code.</param>
    /// <returns>The account.</returns>
    public static async Task<AccountDto> ReadAccountAsync(HttpResponseMessage response, HttpStatusCode expectedStatusCode)
    {
        response.StatusCode.Should().Be(expectedStatusCode);

        var account = await response.Content.ReadFromJsonAsync<AccountDto>(ApiJsonOptions.EnumsAsText);
        account.Should().NotBeNull();

        return account;
    }

    /// <summary>
    /// Asserts that the API returns exactly the expected accounts, in order.
    /// </summary>
    /// <param name="host">The running test host.</param>
    /// <param name="expectedAccounts">The expected accounts.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public static async Task AssertAccountsAsync(FinTrackrTestHost host, params AccountDto[] expectedAccounts)
    {
        var accounts = await host.Client.GetFromJsonAsync<AccountDto[]>(Url, ApiJsonOptions.EnumsAsText);
        accounts.Should().Equal(expectedAccounts);
    }
}
