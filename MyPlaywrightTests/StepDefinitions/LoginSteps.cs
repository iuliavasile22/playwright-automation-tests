using Microsoft.Playwright;
using MyPlaywrightTests.Support;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace MyPlaywrightTests.StepDefinitions;

[Binding]
public sealed class LoginSteps
{
    private readonly IPage _page;
    private readonly LoginPage _loginPage;
    private readonly IReqnrollOutputHelper _output;

    // Set before registration starts, so cleanup still runs if registration fails partway.
    private AccountRegistrationHelper? _account;

    private ILocator LoggedInAs => _page.Locator("a:has-text('Logged in as')");

    public LoginSteps(IPage page, IReqnrollOutputHelper output)
    {
        _page = page;
        _output = output;
        _loginPage = new LoginPage(page);
    }

    [Given("I am on the Automation Exercise homepage")]
    public async Task GivenIAmOnTheHomepage()
    {
        await BrowserSetupHelper.NavigateToHomepageAsync(_page);
        await Expect(_page).ToHaveURLAsync(BrowserSetupHelper.BaseUrl);
        await Expect(_page).ToHaveTitleAsync("Automation Exercise");
    }

    [Given("I have a registered account")]
    public async Task GivenIHaveARegisteredAccount()
    {
        _account = new AccountRegistrationHelper(_page);
        await _account.RegisterAccount();

        // Registration ends on the homepage; the cookie banner can show again there.
        await BrowserSetupHelper.AcceptCookiesIfPresentAsync(_page);
    }

    [When("I open the login page")]
    public async Task WhenIOpenTheLoginPage()
    {
        await _loginPage.Open();
        await Expect(_loginPage.LoginHeader).ToBeVisibleAsync();
    }

    [When("I log in with my registered credentials")]
    public async Task WhenILogInWithMyRegisteredCredentials()
    {
        if (_account is null)
        {
            throw new InvalidOperationException("No registered account; add 'Given I have a registered account' first.");
        }

        await _loginPage.Login(_account.Email, _account.Password);
    }

    [When("I log in with email {string} and password {string}")]
    public async Task WhenILogInWith(string email, string password)
    {
        await _loginPage.Login(email, password);
    }

    [Then("I should see that I am logged in")]
    public async Task ThenIShouldSeeThatIAmLoggedIn()
    {
        await Expect(LoggedInAs).ToBeVisibleAsync();
    }

    [Then("I should see the error {string}")]
    public async Task ThenIShouldSeeTheError(string expectedText)
    {
        await Expect(_loginPage.ErrorMessage).ToHaveTextAsync(expectedText);
    }

    /// <summary>
    /// Deletes the account created by the scenario, logging in first if needed.
    /// Best effort: a cleanup failure is logged, not reported as a test failure.
    /// </summary>
    [AfterScenario]
    public async Task DeleteRegisteredAccountAsync()
    {
        // Email is empty if registration failed before the signup form was filled in.
        if (_account is null || _account.Email.Length == 0)
        {
            return;
        }

        try
        {
            if (!await LoggedInAs.IsVisibleAsync())
            {
                await BrowserSetupHelper.NavigateToHomepageAsync(_page);
                await _loginPage.Open();
                await _loginPage.Login(_account.Email, _account.Password);
            }

            await _page.ClickAsync("a:has-text('Delete Account')");
            await Expect(_page.Locator("h2:has-text('Account deleted!')")).ToBeVisibleAsync();
        }
        // Playwright timeouts throw System.TimeoutException, which is not a PlaywrightException.
        catch (Exception ex) when (ex is PlaywrightException or TimeoutException)
        {
            _output.WriteLine($"Could not delete test account {_account.Email}: {ex.Message}");
        }
    }
}
