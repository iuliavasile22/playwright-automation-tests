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

    /// Reads the response body as text and parses it as JSON.
    protected static async Task<JsonDocument> ReadJsonAsync(IAPIResponse response)
    {
        var body = await response.TextAsync();
        return JsonDocument.Parse(body);
    }
}
