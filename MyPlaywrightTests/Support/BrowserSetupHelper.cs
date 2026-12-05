using Microsoft.Playwright;

namespace MyPlaywrightTests.Support;

/// <summary>
/// Site-specific browser setup shared by the Reqnroll hooks and steps:
/// ad blocking and the optional cookie consent banner.
/// </summary>
public static class BrowserSetupHelper
{
    public const string BaseUrl = "https://automationexercise.com/";

    private const string CookieConsentButton = ".fc-button.fc-cta-consent.fc-primary-button";

    private static readonly string[] AdUrlFragments =
    [
        "googlesyndication",
        "doubleclick",
        "googleads",
        "adservice",
        "adtrafficquality",
    ];

    /// <summary>
    /// Aborts ad requests for every page in the context, so ads can't cover elements.
    /// Only ad URLs are intercepted; all other requests go through untouched.
    /// </summary>
    public static Task BlockAdsAsync(IBrowserContext context) =>
        context.RouteAsync(
            url => AdUrlFragments.Any(fragment => url.Contains(fragment, StringComparison.OrdinalIgnoreCase)),
            route => route.AbortAsync());

    /// <summary>
    /// Clicks "Consent" on the cookie banner if it shows up; the banner appears only sometimes.
    /// </summary>
    public static async Task AcceptCookiesIfPresentAsync(IPage page, float timeoutMs = 3000)
    {
        try
        {
            await page.Locator(CookieConsentButton).ClickAsync(new LocatorClickOptions { Timeout = timeoutMs });
        }
        catch (TimeoutException)
        {
            // No banner this time.
        }
    }

    public static async Task NavigateToHomepageAsync(IPage page)
    {
        await page.GotoAsync(BaseUrl);
        await AcceptCookiesIfPresentAsync(page);
    }
}
