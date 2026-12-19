using Microsoft.Playwright;
using MyPlaywrightTests.Support;
using Reqnroll;
using Reqnroll.BoDi;

namespace MyPlaywrightTests.Hooks;

/// <summary>
/// Browser lifecycle for Reqnroll scenarios: one browser shared by all scenarios,
/// started by the first one, and a fresh context and page per scenario. The page is registered in the
/// scenario container so step classes can take IPage in their constructor.
/// </summary>
[Binding]
public sealed class PlaywrightHooks
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;

    private readonly IObjectContainer _container;
    private IBrowserContext? _context;

    public PlaywrightHooks(IObjectContainer container)
    {
        _container = container;
    }

    // Not a BeforeTestRun hook: that runs for every test run in this project,
    // so API-only and NUnit-only runs would start a browser they don't use.
    // Scenarios run one at a time; running them in parallel would need a lock here.
    private static async Task<IBrowser> GetBrowserAsync()
    {
        _playwright ??= await Playwright.CreateAsync();
        _browser ??= await _playwright.Chromium.LaunchAsync();

        return _browser;
    }

    [AfterTestRun]
    public static async Task StopBrowserAsync()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
            _browser = null;
        }

        _playwright?.Dispose();
        _playwright = null;
    }

    [BeforeScenario(Order = 0)]
    public async Task CreatePageAsync()
    {
        var browser = await GetBrowserAsync();
        _context = await browser.NewContextAsync();
        await BrowserSetupHelper.BlockAdsAsync(_context);

        var page = await _context.NewPageAsync();
        _container.RegisterInstanceAs(page);
    }

    // Runs after the default-order (10000) AfterScenario hooks, so step-level
    // cleanup can still use the page.
    [AfterScenario(Order = 20000)]
    public async Task ClosePageAsync()
    {
        if (_context is not null)
        {
            await _context.CloseAsync();
            _context = null;
        }
    }
}
