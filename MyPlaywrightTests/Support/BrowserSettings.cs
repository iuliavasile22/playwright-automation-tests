namespace MyPlaywrightTests.Support;

/// <summary>
/// Browser options for the Reqnroll scenarios, read from environment variables.
/// </summary>
public static class BrowserSettings
{
    /// <summary>
    /// HEADLESS=1/true/yes runs headless, HEADLESS=0/false/no runs headed.
    /// If HEADLESS is not set, CI=true (set by GitHub Actions, Azure Pipelines, etc.)
    /// runs headless; otherwise the browser is headed, which is the local default.
    /// </summary>
    public static bool Headless => ReadBool("HEADLESS") ?? ReadBool("CI") ?? false;

    private static bool? ReadBool(string name) =>
        Environment.GetEnvironmentVariable(name)?.Trim().ToLowerInvariant() switch
        {
            "1" or "true" or "yes" => true,
            "0" or "false" or "no" => false,
            _ => null,
        };
}
