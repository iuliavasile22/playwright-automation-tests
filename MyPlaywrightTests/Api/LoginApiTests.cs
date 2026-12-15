using Microsoft.Playwright;

namespace MyPlaywrightTests.Api;

[TestFixture]
[Category("api")]
public class LoginApiTests : ApiTestBase
{
    private const string Password = "TestPass_9x#2026";

    // Set only by tests that create an account, so the teardown knows what to delete
    private string? _createdEmail;

    // Runs before the base TearDown, so the request context is still available.
    // It also runs when the test fails, so no test account is left on the site.
    [TearDown]
    public async Task DeleteCreatedAccount()
    {
        if (_createdEmail is null)
        {
            return;
        }

        var form = Request.CreateFormData();
        form.Set("email", _createdEmail);
        form.Set("password", Password);
        _createdEmail = null;

        var response = await Request.DeleteAsync("/api/deleteAccount", new APIRequestContextOptions { Form = form });
        using var json = await ReadJsonAsync(response);
        Assert.That(json.RootElement.GetProperty("responseCode").GetInt32(), Is.EqualTo(200),
            $"Delete account responseCode, body: {json.RootElement}");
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

        // The HTTP status is not checked here because of issue #4:
        // the API returns HTTP 200 for error responses
        using var json = await ReadJsonAsync(response);
        var root = json.RootElement;

        // Check the error code and message inside the JSON body
        Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(404), "JSON responseCode");
        Assert.That(root.GetProperty("message").GetString(), Is.EqualTo("User not found!"), "JSON message");
    }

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
}
