using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
[TestFixture]
public class SearchProduct : PageTest
{

  static SearchProduct()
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

  public async Task SearchProduct_Test()
  {
    await Expect(Page).ToHaveURLAsync("https://automationexercise.com/");
    await Expect(Page).ToHaveTitleAsync("Automation Exercise");
    //Click products button
    await Page.ClickAsync("a:has-text('Products')");

    await Page.GotoAsync("https://automationexercise.com/products");

    //Fill the search input field
    await Page.FillAsync("[id='search_product']", "Winter Top");
    await Page.ClickAsync("[id='submit_search']");

    // Verify the search results page loaded
    await Expect(Page.Locator("h2:has-text('Searched Products')")).ToBeVisibleAsync();


    var productNames = Page.Locator(".productinfo p");
    var count = await productNames.CountAsync();

    // Make sure the search returned at least one product;
    Assert.That(count, Is.GreaterThan(0), "The search returned no products");

    // Verify that every product name contains the searched term
    for (int i = 0; i < count; i++)
    {
      var productText = await productNames.Nth(i).InnerTextAsync();
      Assert.That(productText.ToLower(), Does.Contain("winter top"),
          $"Product '{productText}' does not match the search term");
    }
  }
}