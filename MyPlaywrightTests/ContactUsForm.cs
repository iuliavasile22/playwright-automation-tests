using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

[TestFixture]
public class ContactUsForm : PageTest
{
  static ContactUsForm()
  {
    Environment.SetEnvironmentVariable("HEADED", "1");
  }

  [SetUp]
  public async Task SetUp()
  {
    await Page.AddInitScriptAsync("window.alert = () => true;");

    // Block ad requests, so ads can't cover elements or interfere with the test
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

  [Test]
  public async Task ContactUsForm_Test()
  {
    // Verify homepage
    await Expect(Page).ToHaveURLAsync("https://automationexercise.com/");
    await Expect(Page.Locator("img[alt='Website for automation practice']")).ToBeVisibleAsync();

    // Navigate to Contact Us page
    await Page.ClickAsync("a:has-text('Contact us')");
    await Expect(Page.Locator("h2:has-text('Get In Touch')")).ToBeVisibleAsync();

    // Fill in the form
    await Page.FillAsync("[data-qa='name']", "Mockup User1234");
    await Page.FillAsync("[data-qa='email']", "Mockup_User1234@gmail.com");
    await Page.FillAsync("[data-qa='subject']", "Test Subject");
    await Page.FillAsync("[data-qa='message']", "This is a test.");

    // Upload a test file (path relative to the test directory, works on any machine)
    var filePath = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "form_test_file.txt");
    await Page.SetInputFilesAsync("input[name='upload_file']", filePath);

    // Make sure the form is still filled in before submitting
    await Expect(Page.Locator("[data-qa='name']")).ToHaveValueAsync("Mockup User1234");
    await Expect(Page.Locator("[data-qa='email']")).ToHaveValueAsync("Mockup_User1234@gmail.com");

    // Accept the confirmation dialog that appears on submit
    Page.Dialog += async (_, dialog) => await dialog.AcceptAsync();

    // Submit the form and capture the server's response
    var response = await Page.RunAndWaitForResponseAsync(
        async () => await Page.ClickAsync("[data-qa='submit-button']"),
        r => r.Url.Contains("contact_us") && r.Request.Method == "POST");

    // Verify the server accepted the submission.
    // The success message is checked in the server response
    Assert.That(response.Status, Is.EqualTo(200));
    var body = await response.TextAsync();
    Assert.That(body, Does.Contain("Success! Your details have been submitted successfully."));

    // Return to the homepage
    await Page.GotoAsync("https://automationexercise.com/");
    await Expect(Page.Locator("img[alt='Website for automation practice']")).ToBeVisibleAsync();
  }
}