using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

[TestFixture]
public class Invalid_search_input : PageTest
{

  static Invalid_search_input()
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

    await NavigateToHomepage();
  }

  [Test]
  public async Task Invalid_search_input_Test()
  {
    await Page.GotoAsync("https://automationexercise.com/products");

    //Fill the search input with invalid characters
    await Page.FillAsync("[id='search_product']", "cgdgfdtfgd");
    await Page.ClickAsync("[id='submit_search']");

    // Verify searched products heading is visible
    await Expect(Page.Locator("h2:has-text('Searched Products')")).ToBeVisibleAsync();

    //Fill the search input with invalid characters
    await Page.FillAsync("[id='search_product']", "!$*");

    await Page.ClickAsync("[id='submit_search']");

    await Expect(Page.Locator("h2:has-text('Searched Products')")).ToBeVisibleAsync();

    //Fill the search input with "." to demonstrate bug
    await Page.FillAsync("[id='search_product']", ".");

    await Page.ClickAsync("[id='submit_search']");

    await Expect(Page.Locator("h2:has-text('Searched Products')")).ToBeVisibleAsync();
  }
}