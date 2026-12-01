using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Text.RegularExpressions;

[TestFixture]
public class Side_menu_category_selection : PageTest
{
  static Side_menu_category_selection()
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
  public async Task Side_menu_category_selection_Test()
  {
    await Expect(Page).ToHaveURLAsync("https://automationexercise.com/");
    await Expect(Page).ToHaveTitleAsync("Automation Exercise");

    // Locate and expand category
    await Page.ClickAsync("a:has-text('Women')");

    await Page.ClickAsync("a:has-text('Dress')");

    // Verify filtered products page is displayed
    await Expect(Page).ToHaveURLAsync(new Regex("category_products"));


    await Expect(Page.Locator("h2.title.text-center")).ToContainTextAsync("Women - Dress Products");

    await Expect(Page.Locator(".product-image-wrapper").First).ToBeVisibleAsync();

    // Navigate back to homepage
    await Page.GotoAsync("https://automationexercise.com/");

    // Scroll down to category sidebar
    await Page.EvaluateAsync("window.scrollTo(0, 500)");

    await Page.ClickAsync("a[href='#Men']");


    await Page.ClickAsync("a[href='/category_products/3']");

    // Verify
    await Expect(Page).ToHaveURLAsync(new Regex("category_products"));
    await Expect(Page.Locator("h2.title.text-center")).ToContainTextAsync("Men - Tshirts Products");
    await Expect(Page.Locator(".product-image-wrapper").First).ToBeVisibleAsync();

    // Navigate back to homepage
    await Page.GotoAsync("https://automationexercise.com/");

    // Scroll down to make category sidebar visible
    await Page.EvaluateAsync("window.scrollTo(0, 500)");

    await Page.ClickAsync("a[href='#Kids']");

    await Page.ClickAsync("a[href='/category_products/4']");

    // Verify
    await Expect(Page).ToHaveURLAsync(new Regex("category_products"));
    await Expect(Page.Locator("h2.title.text-center")).ToContainTextAsync("Kids - Dress Products");
    await Expect(Page.Locator(".product-image-wrapper").First).ToBeVisibleAsync();
  }
}