using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

namespace FinTrackr.Tests.Common;

[TestClass]
public class HttpLoggingTests
{
    private const string HttpLoggingCategory = "Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware";

    [TestMethod]
    [DataRow("/api/transactions", "200")]
    [DataRow("/api/unknown", "404")]
    public async Task Request_ShouldLogMethodPathAndStatusCode_WithoutQueryString(string path, string expectedStatusCode)
    {
        // Arrange
        await using var host = await FinTrackrTestHostBuilder.Create.BuildAsync();

        // Act
        await host.Client.GetAsync($"{path}?pageSize=42");

        // Assert
        var log = await WaitForHttpLogAsync(host.Logs);
        log.Level.Should().Be(LogLevel.Information);
        log.GetStructuredStateValue("Method").Should().Be("GET");
        log.GetStructuredStateValue("Path").Should().Be(path);
        log.GetStructuredStateValue("StatusCode").Should().Be(expectedStatusCode);
        log.GetStructuredStateValue("Duration").Should().NotBeNullOrEmpty();
        log.Message.Should().NotContain("pageSize");
    }

    // The request is logged once it is complete, which can be after the client receives the response
    private static async Task<FakeLogRecord> WaitForHttpLogAsync(FakeLogCollector logs)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));

        while (true)
        {
            if (logs.GetSnapshot().FirstOrDefault(log => log.Category == HttpLoggingCategory) is { } log)
            {
                return log;
            }

            await Task.Delay(10, timeout.Token);
        }
    }
}
