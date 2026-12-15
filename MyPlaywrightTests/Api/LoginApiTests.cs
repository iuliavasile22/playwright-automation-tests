using Microsoft.Playwright;

namespace MyPlaywrightTests.Api;

[TestFixture]
[Category("api")]
public class LoginApiTests : ApiTestBase
{
    private const string Password = "TestPass_9x#2026";

    // Set only by tests that create an account, so the teardown knows what to delete
    private string? _createdEmail;

    // Creates an account with a unique email through the API and returns the email
    private async Task<string> CreateAccountAsync()
    {
        var email = $"api_test_{Guid.NewGuid():N}@example.com";

        var form = Request.CreateFormData();
        form.Set("name", "Test User");
        form.Set("email", email);
        form.Set("password", Password);
        form.Set("title", "Mr");
        form.Set("birth_date", "10");
        form.Set("birth_month", "4");
        form.Set("birth_year", "1994");
        form.Set("firstname", "Test");
        form.Set("lastname", "User");
        form.Set("company", "Test Company");
        form.Set("address1", "123 Test Street");
        form.Set("address2", "456 Test Street");
        form.Set("country", "India");
        form.Set("zipcode", "12345");
        form.Set("state", "Test State");
        form.Set("city", "Test City");
        form.Set("mobile_number", "1234567890");

        // Saved before the request, so the account is deleted even if reading the response fails
        _createdEmail = email;
        var response = await Request.PostAsync("/api/createAccount", new APIRequestContextOptions { Form = form });

        using var json = await ReadJsonAsync(response);
        Assert.That(json.RootElement.GetProperty("responseCode").GetInt32(), Is.EqualTo(201),
            $"Create account responseCode, body: {json.RootElement}");

        return email;
    }

    // Runs before the base TearDown, so the request context is still available.
    // It also runs when the test fails, so the test account is still cleaned up.
    // Best effort: a cleanup failure is logged, not reported as a test failure.
    [TearDown]
    public async Task DeleteCreatedAccount()
    {
        if (_createdEmail is null)
        {
            return;
        }

        var email = _createdEmail;
        _createdEmail = null;

        try
        {
            var form = Request.CreateFormData();
            form.Set("email", email);
            form.Set("password", Password);
            var response = await Request.DeleteAsync("/api/deleteAccount", new APIRequestContextOptions { Form = form });

            // A plain "if" instead of Assert: NUnit records a failed Assert even when it is caught
            using var json = await ReadJsonAsync(response);
            if (json.RootElement.GetProperty("responseCode").GetInt32() != 200)
            {
                TestContext.Out.WriteLine($"Warning: Could not delete test account {email}: {json.RootElement}");
            }
        }
        catch (Exception ex)
        {
            // Any error here (timeout, network, non-JSON response) only affects the cleanup
            TestContext.Out.WriteLine($"Warning: Could not delete test account {email}: {ex.Message}");
        }
    }

    [Test]
    public async Task VerifyLogin_WithValidCredentials_ReturnsUserExists()
    {
        // Create a new user, so the test doesn't depend on an existing account
        var email = await CreateAccountAsync();

        var form = Request.CreateFormData();
        form.Set("email", email);
        form.Set("password", Password);
        var response = await Request.PostAsync("/api/verifyLogin", new APIRequestContextOptions { Form = form });

        // Check the HTTP status before parsing the body
        Assert.That(response.Status, Is.EqualTo(200), "HTTP status");

        using var json = await ReadJsonAsync(response);
        var root = json.RootElement;
        Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(200), "JSON responseCode");
        Assert.That(root.GetProperty("message").GetString(), Is.EqualTo("User exists!"), "JSON message");
    }

    [Test]
    public async Task VerifyLogin_WithInvalidCredentials_ReturnsUserNotFound()
    {
        // Send the login details of a user that doesn't exist as form fields
        var form = Request.CreateFormData();
        form.Set("email", "fake_user_12345@example.com");
        form.Set("password", "wrong");
        var response = await Request.PostAsync("/api/verifyLogin", new APIRequestContextOptions { Form = form });

        await AssertApiErrorAsync(response, 404, "User not found!");
    }

    [Test]
    public async Task VerifyLogin_WithoutEmail_ReturnsBadRequest()
    {
        // Send only the password, without the required email field
        var form = Request.CreateFormData();
        form.Set("password", Password);
        var response = await Request.PostAsync("/api/verifyLogin", new APIRequestContextOptions { Form = form });

        await AssertApiErrorAsync(response, 400, "Bad request, email or password parameter is missing in POST request.");
    }

    [Test]
    public async Task DeleteVerifyLogin_ReturnsMethodNotAllowed()
    {
        // Send a DELETE to an endpoint that only supports POST
        var response = await Request.DeleteAsync("/api/verifyLogin");

        await AssertApiErrorAsync(response, 405, "This request method is not supported.");
    }
}
