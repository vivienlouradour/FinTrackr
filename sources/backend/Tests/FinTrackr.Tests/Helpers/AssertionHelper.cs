using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace FinTrackr.Tests.Helpers;

/// <summary>
/// Provides assertions shared by the tests.
/// </summary>
internal static class AssertionHelper
{
    /// <summary>
    /// Asserts that a response is an error described by problem details.
    /// </summary>
    /// <param name="response">The HTTP response to check.</param>
    /// <param name="expectedStatusCode">The expected status code.</param>
    /// <param name="expectedDetail">The expected detail, or <see langword="null"/> if the problem must not have any.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public static async Task AssertResponseProblemAsync(HttpResponseMessage response, HttpStatusCode expectedStatusCode, string? expectedDetail = null)
    {
        response.StatusCode.Should().Be(expectedStatusCode);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem.Status.Should().Be((int)expectedStatusCode);
        problem.Title.Should().Be(ReasonPhrases.GetReasonPhrase((int)expectedStatusCode));
        problem.Detail.Should().Be(expectedDetail);
    }
}
