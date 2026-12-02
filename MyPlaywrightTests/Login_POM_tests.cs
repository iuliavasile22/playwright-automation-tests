using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

[TestFixture]
public class Login_POM_tests : PageTest
{
  private string saved_email = string.Empty;
  private string saved_password = string.Empty;
  private bool _accountCreated = false;

  static Login_POM_tests()
  {
    Environment.SetEnvironmentVariable("HEADED", "1");
  }

  // Block ad requests, so ads can't cover elements or interfere with the test
  private async Task BlockAds()
  {
    await Page.RouteAsync("**/*", async route =>
    {
      var url = route.Request.Url;
      if (url.Contains("googlesyndication") ||
          url.Contains("doubleclick") ||
          url.Contains("googleads") ||
          url.Contains("adservice") ||
          url.Contains("adtrafficquality"))
      {
        await route.AbortAsync();
      }
      else
      {
        await route.ContinueAsync();
      }
    });
  }

  private async Task NavigateToHomepage()
  {
    await Page.GotoAsync("https://automationexercise.com/");

    // The cookie consent banner appears only sometimes
    try
    {
      await Page.WaitForSelectorAsync(".fc-button.fc-cta-consent.fc-primary-button",
          new PageWaitForSelectorOptions { Timeout = 3000 });
      await Page.ClickAsync(".fc-button.fc-cta-consent.fc-primary-button");
    }
    catch (TimeoutException) { }
  }

  [SetUp]
  public async Task SetUp()
  {
    await BlockAds();                      // once per test, before any navigation

    if (!_accountCreated)
    {
      await NavigateToHomepage();          // needed to register
      var helper = new AccountRegistrationHelper(Page);
      await helper.RegisterAccount();
      saved_email = helper.Email;
      saved_password = helper.Password;
      _accountCreated = true;
    }

    await NavigateToHomepage();            // every test starts from the homepage
  }

  [Test]
  public async Task ValidTest_Login_POM()
  {
    var loginPage = new LoginPage(Page);
    await loginPage.Open();
    await Expect(loginPage.LoginHeader).ToBeVisibleAsync();

    await loginPage.Login(saved_email, saved_password);

    await Expect(Page.Locator("a:has-text('Logged in as')")).ToBeVisibleAsync();
  }


  [Test]
  public async Task InvalidTest_Login_POM()
  {
    var loginPage = new LoginPage(Page);
    await loginPage.Open();
    await Expect(loginPage.LoginHeader).ToBeVisibleAsync();

    await loginPage.Login("wrong_email@gmail.com", "wrong_password");
    await Expect(loginPage.ErrorMessage).ToBeVisibleAsync();
  }
}