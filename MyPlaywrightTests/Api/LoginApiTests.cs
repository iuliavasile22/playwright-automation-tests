using Microsoft.Playwright;

namespace MyPlaywrightTests.Api;

[TestFixture]
[Category("api")]
public class LoginApiTests : ApiTestBase
{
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
}
