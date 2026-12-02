using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
[TestFixture]
public class View_cart_after_navigation : PageTest
{
  private string saved_email = "testuser_" + DateTime.Now.Ticks + "@email.com";

  private string saved_password = "TestPassword";

  private bool _accountCreated = false;


  static View_cart_after_navigation()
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
    await BlockAds();

    if (!_accountCreated)
    {
      await NavigateToHomepage();          // needed to register
      var helper = new AccountRegistrationHelper(Page);
      await helper.RegisterAccount();
      saved_email = helper.Email;
      saved_password = helper.Password;
      _accountCreated = true;
    }

    await NavigateToHomepage();
  }

  [Test]
  public async Task View_cart_after_navigation_Test()
  {
    await Expect(Page).ToHaveURLAsync("https://automationexercise.com/");
    await Expect(Page).ToHaveTitleAsync("Automation Exercise");

    await Page.ClickAsync("a:has-text('Signup / Login')");

    //Verify that 'Login to your account is visible'
    await Expect(Page.Locator("h2:has-text('Login to your account')")).ToBeVisibleAsync();

    //Enter correct email address and password
    await Page.FillAsync("[data-qa='login-email']", saved_email);
    await Page.FillAsync("[data-qa='login-password']", saved_password);
    await Page.ClickAsync("[data-qa='login-button']");

    await Expect(Page.Locator("a:has-text('Logged in as')")).ToBeVisibleAsync();

    // Add first product to cart
    await Page.Locator(".product-image-wrapper").Nth(0).HoverAsync();
    await Page.ClickAsync(".add-to-cart[data-product-id='1']");
    await Page.ClickAsync(".modal-footer .btn:has-text('Continue Shopping')");

    // Add second product to cart
    await Page.Locator(".product-image-wrapper").Nth(1).HoverAsync();
    await Page.ClickAsync(".add-to-cart[data-product-id='2']");

    await Page.ClickAsync("a[href='/view_cart']");

    await Page.GotoAsync("https://automationexercise.com/products");

    await Page.GotoAsync("https://automationexercise.com/view_cart");

    // Verify prices, quantity and total
    await Expect(Page.Locator("td.cart_price").Nth(0)).ToContainTextAsync("Rs. 500");
    await Expect(Page.Locator("td.cart_quantity").Nth(0)).ToContainTextAsync("1");
    await Expect(Page.Locator("td.cart_total").Nth(0)).ToContainTextAsync("Rs. 500");

    await Expect(Page.Locator("td.cart_price").Nth(1)).ToContainTextAsync("Rs. 400");
    await Expect(Page.Locator("td.cart_quantity").Nth(1)).ToContainTextAsync("1");
    await Expect(Page.Locator("td.cart_total").Nth(1)).ToContainTextAsync("Rs. 400");
  }
}