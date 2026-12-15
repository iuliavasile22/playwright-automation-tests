using System.Text.Json;
using Microsoft.Playwright;

namespace MyPlaywrightTests.Api;

public abstract class ApiTestBase
{
    private const string BaseUrl = "https://automationexercise.com";

    private IPlaywright? _playwright;
    private IAPIRequestContext? _request;

    // Gives the test classes access to the request context created in SetUp
    protected IAPIRequestContext Request =>
        _request ?? throw new InvalidOperationException("The API request context was not created; check the SetUp output.");

    [SetUp]
    public async Task SetUp()
    {
        // APIRequestContext sends HTTP requests directly, without opening a browser page
        _playwright = await Playwright.CreateAsync();
        _request = await _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
        {
            BaseURL = BaseUrl,
        });
    }

    [TearDown]
    public async Task TearDown()
    {
        // Release the resources in reverse order of creation
        if (_request is not null)
        {
            await _request.DisposeAsync();
            _request = null;
        }

        _playwright?.Dispose();
        _playwright = null;
    }

    // Checks the error code and message inside the JSON body of an error response.
    // The HTTP status is not checked here because of issue #4:
    // the API returns HTTP 200 for error responses
    protected static async Task AssertApiErrorAsync(IAPIResponse response, int expectedCode, string expectedMessage)
    {
        using var json = await ReadJsonAsync(response);
        var root = json.RootElement;

        Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(expectedCode), "JSON responseCode");
        Assert.That(root.GetProperty("message").GetString(), Is.EqualTo(expectedMessage), "JSON message");
    }

    /// Reads the response body as text and parses it as JSON.
    protected static async Task<JsonDocument> ReadJsonAsync(IAPIResponse response)
    {
        var body = await response.TextAsync();
        try
        {
            return JsonDocument.Parse(body);
        }
        catch (JsonException)
        {
            // When the site is overloaded it returns an HTML page instead of JSON.
            // Show the start of the body, so the real cause is visible in the test output.
            var bodyStart = body[..Math.Min(body.Length, 300)];
            throw new AssertionException($"Expected JSON but got HTTP {response.Status} with body: {bodyStart}");
        }
    }
}
