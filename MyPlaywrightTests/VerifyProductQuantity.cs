using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

[TestFixture]
public class VerifyProductQuantity : PageTest
{
  static VerifyProductQuantity()
  {
    Environment.SetEnvironmentVariable("HEADED", "1");
  }

  [SetUp]
  public async Task SetUp()
  {
    // Block Google ads completely
    await Page.RouteAsync("**/*googlesyndication*/**", route => route.AbortAsync());
    await Page.RouteAsync("**/*doubleclick*/**", route => route.AbortAsync());
    await Page.RouteAsync("**/*google_vignette*/**", route => route.AbortAsync());

    await Page.GotoAsync("https://automationexercise.com/");
    try
    {
      await Page.WaitForSelectorAsync(".fc-button.fc-cta-consent.fc-primary-button",
          new PageWaitForSelectorOptions { Timeout = 3000 });
      await Page.ClickAsync(".fc-button.fc-cta-consent.fc-primary-button");
    }
    catch (TimeoutException) { }
  }

  [Test]
  public async Task VerifyProductQuantity_Test()
  {
    await Expect(Page).ToHaveURLAsync("https://automationexercise.com/");
    await Expect(Page).ToHaveTitleAsync("Automation Exercise");

    await Page.ClickAsync(" a[href='/product_details/1']");

    await Page.Locator("input#quantity").FillAsync("4");

    await Page.ClickAsync("button.btn.btn-default.cart");

    await Page.ClickAsync("#cartModal a[href='/view_cart']");

    // Verify product quantity in cart
    await Expect(Page.Locator("td.cart_quantity button")).ToContainTextAsync("4");
  }
}