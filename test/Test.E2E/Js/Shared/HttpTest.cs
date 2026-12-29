using Microsoft.Playwright;
using System.Text.Json;
using static Microsoft.Playwright.Assertions;

namespace POC.Ajax.Test.E2E.Js.Shared;

[TestFixture]
[Category("E2E")]
internal class HttpTest : BrowserTest
{
    private const string GenericErrorMessage = "Sorry, an error occurred during your request.";

    [Test]
    [Description("Verifies that the HTML of the response is returned.")]
    public async Task GetHtml_SuccessResponse_ShouldReturnHtml()
    {
        //Arrange
        await RespondAsync(200, "text/html", "<p>Test</p>");

        //Act
        var result = await GetHtmlAsync();

        //Assert
        Assert.That(result, Is.EqualTo("<p>Test</p>"));
    }

    [Test]
    [Description("Verifies that an error response is a RequestError with the generic message.")]
    [TestCaseSource(typeof(HttpTestCaseSource), nameof(HttpTestCaseSource.GetHtml_ErrorResponse_ShouldThrowRequestError))]
    public async Task GetHtml_ErrorResponse_ShouldThrowRequestError(int status)
    {
        //Arrange
        await RespondAsync(status, "text/html", "<p>Details of the error</p>");

        //Act
        var result = await GetHtmlAsync();

        //Assert
        Assert.That(result, Is.EqualTo($"RequestError: {GenericErrorMessage}"));
    }

    [Test]
    [Description("Verifies that the message and the status of a JSON error are read, although the expected response is HTML.")]
    public async Task GetHtml_JsonErrorResponse_ShouldThrowRequestErrorWithMessage()
    {
        //Arrange
        await RespondAsync(404, "application/json", """{ "success": false, "message": "Not found!" }""");

        //Act
        var result = await GetHtmlAsync();
        var status = await Page.EvaluateAsync<int>("async () => (await import('/js/shared/http.js')).getHtml('/test').catch(error => error.status)");

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.EqualTo("RequestError: Not found!"));
            Assert.That(status, Is.EqualTo(404));
        }
    }

    [Test]
    [Description("Verifies that the data is sent as JSON in a POST, and that the message of the response is returned.")]
    public async Task PostJson_SuccessResponse_ShouldSendJsonAndReturnMessage()
    {
        //Arrange
        IRequest request = null;
        await Page.RouteAsync("**/test", route =>
        {
            request = route.Request;
            return FulfillAsync(route, 200, "application/json", """{ "success": true, "message": "Done!" }""");
        });

        //Act
        var result = await PostJsonAsync();

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.EqualTo("Done!"));
            Assert.That(request.Method, Is.EqualTo("POST"));
            Assert.That(request.Headers["content-type"], Does.StartWith("application/json"));
            Assert.That(request.PostData, Is.EqualTo("""{"id":1,"name":"Ana"}"""));
        }
    }

    [Test]
    [Description("Verifies that a response that does not indicate success is a RequestError, with the message of the server when there is one.")]
    [TestCaseSource(typeof(HttpTestCaseSource), nameof(HttpTestCaseSource.PostJson_FailureResponse_ShouldThrowRequestError))]
    public async Task PostJson_FailureResponse_ShouldThrowRequestError(int status, string body, string expectedMessage)
    {
        //Arrange
        await RespondAsync(status, "application/json", body);

        //Act
        var result = await PostJsonAsync();

        //Assert
        Assert.That(result, Is.EqualTo($"RequestError: {expectedMessage}"));
    }

    [Test]
    [Description("Verifies that a request without response is a RequestError with the generic message.")]
    public async Task PostJson_ServerUnreachable_ShouldThrowRequestError()
    {
        //Arrange
        await Page.RouteAsync("**/test", route => route.AbortAsync());

        //Act
        var result = await PostJsonAsync();

        //Assert
        Assert.That(result, Is.EqualTo($"RequestError: {GenericErrorMessage}"));
    }

    [Test]
    [Description("Verifies that the loader is displayed until the last of the running requests finishes.")]
    public async Task Request_TwoAtTheSameTime_ShouldDisplayLoaderUntilLastFinishes()
    {
        //Arrange
        var loader = Page.Locator("#div-loader");
        var release = new TaskCompletionSource();
        await RespondAsync(200, "text/html", string.Empty);
        await Page.RouteAsync("**/slow", async route =>
        {
            await release.Task;
            await FulfillAsync(route, 200, "text/html", string.Empty);
        });
        await Expect(loader).ToBeHiddenAsync();

        //Act
        await Page.EvaluateAsync("""
            async () => {
                const { getHtml } = await import("/js/shared/http.js");
                getHtml("/slow");
                await getHtml("/test");
            }
            """);

        //Assert
        await Expect(loader).ToBeVisibleAsync();
        release.SetResult();
        await Expect(loader).ToBeHiddenAsync();
    }

    [Test]
    [Description("Verifies that the loader is hidden after a request that failed.")]
    public async Task Request_ErrorResponse_ShouldHideLoader()
    {
        //Arrange
        await RespondAsync(500, "text/html", string.Empty);

        //Act
        await GetHtmlAsync();

        //Assert
        await Expect(Page.Locator("#div-loader")).ToBeHiddenAsync();
    }

    private Task RespondAsync(int status, string contentType, string body) =>
        Page.RouteAsync("**/test", route => FulfillAsync(route, status, contentType, body));

    private static Task FulfillAsync(IRoute route, int status, string contentType, string body) =>
        route.FulfillAsync(new RouteFulfillOptions { Status = status, ContentType = contentType, Body = body });

    private Task<string> GetHtmlAsync() => CallAsync("http.getHtml('/test')");

    private Task<string> PostJsonAsync() => CallAsync($"http.postJson('/test', {JsonSerializer.Serialize(new { id = 1, name = "Ana" })})");

    private Task<string> CallAsync(string call)
    {
        return Page.EvaluateAsync<string>($$"""
            async () => {
                const http = await import("/js/shared/http.js");

                try {
                    return await {{call}};
                }
                catch (error) {
                    return `${error instanceof http.RequestError ? "RequestError" : "Other"}: ${error.message}`;
                }
            }
            """);
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class HttpTestCaseSource
{
    private const string GenericErrorMessage = "Sorry, an error occurred during your request.";

    public static readonly object[] GetHtml_ErrorResponse_ShouldThrowRequestError =
    [
        new object[] { 400 },
        new object[] { 404 },
        new object[] { 500 }
    ];

    public static readonly object[] PostJson_FailureResponse_ShouldThrowRequestError =
    [
        new object[] { 200, """{ "success": false, "message": "Not found!" }""", "Not found!" },
        new object[] { 200, """{ "success": false }""", GenericErrorMessage },
        new object[] { 200, """{ "message": "Without success" }""", "Without success" },
        new object[] { 200, "null", GenericErrorMessage },
        new object[] { 200, "<p>Not a JSON</p>", GenericErrorMessage },
        new object[] { 400, """{ "success": false, "message": "Invalid!" }""", "Invalid!" },
        new object[] { 400, """{ "success": false }""", GenericErrorMessage },
        new object[] { 500, "<p>Not a JSON</p>", GenericErrorMessage }
    ];
}
