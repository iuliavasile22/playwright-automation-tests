using System.Runtime.CompilerServices;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

[TestFixture]
public class SearchProduct : PageTest
{
  static SearchProduct()
  {
    Environment.SetEnvironmentVariable("HEADED", "1");
  }


  [SetUp]
  public async Task SetUp()
  {
    await Page.AddInitScriptAsync("window.alert = () => true;"); // disables pop-ups so they can't block the test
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

  public async Task SearchProduct_Test()
  {
    await Expect(Page).ToHaveURLAsync("https://automationexercise.com/");
    await Expect(Page).ToHaveTitleAsync("Automation Exercise");
    //Click products button
    await Page.ClickAsync("a:has-text('Products')");

    // Remove ads on the page
    await Page.EvaluateAsync(@"
            document.querySelectorAll('ins, .adsbygoogle, iframe[id*=""google""]').forEach(el => el.remove());
        ");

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