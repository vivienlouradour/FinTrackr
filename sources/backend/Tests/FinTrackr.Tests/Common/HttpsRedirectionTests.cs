using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FinTrackr.Tests.Common;

[TestClass]
public class HttpsRedirectionTests
{
    [TestMethod]
    [DataRow("Development", HttpStatusCode.OK)]
    [DataRow("Production", HttpStatusCode.TemporaryRedirect)]
    public async Task HttpRequest_ShouldBeRedirectedToHttps_ExceptInDevelopment(string environment, HttpStatusCode expectedStatusCode)
    {
        // Arrange
        await using var baseFactory = new FinTrackrHostApiFactory();
        await using var factory = baseFactory.WithWebHostBuilder(builder => builder
            .UseEnvironment(environment)
            .UseSetting("HTTPS_PORT", "7008"));
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        // Act
        using var response = await client.GetAsync("/api/accounts");

        // Assert
        response.StatusCode.Should().Be(expectedStatusCode);
    }
}
