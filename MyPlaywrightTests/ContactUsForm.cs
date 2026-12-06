using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

[TestFixture]
public class ContactUsForm : PageTest
{
  private const string SuccessMessage = "Success! Your details have been submitted successfully.";

  static ContactUsForm()
  {
    Environment.SetEnvironmentVariable("HEADED", "1");
  }

  [SetUp]
  public async Task SetUp()
  {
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


    try
    {
      await Page.WaitForSelectorAsync(".fc-button.fc-cta-consent.fc-primary-button",
          new PageWaitForSelectorOptions { Timeout = 3000 });
      await Page.ClickAsync(".fc-button.fc-cta-consent.fc-primary-button");
    }
    catch (TimeoutException) { }
  }


  [Test]
  public async Task ContactUsForm_SubmitsSuccessfully()
  {
    var response = await FillAndSubmitContactFormAsync();

    // The "Success!" text in the page is client-side JavaScript that runs before the
    // server responds, not a server confirmation. Checking the response body for it
    // is a false positive, so only the status code is verified here.
    Assert.That(response.Status, Is.EqualTo(200));
  }

  [Test, Category("KnownBug")]
  [Ignore("Known bug #1: success message is shown client-side before the server responds and disappears after page reload")]
  public async Task ContactUsForm_ShowsPersistentSuccessMessage()
  {
    await FillAndSubmitContactFormAsync();

    // Expected: the success message stays visible after the submission completes
    await Expect(Page.Locator(".status.alert-success")).ToHaveTextAsync(SuccessMessage);

    // Go back using the real Home button
    await Page.ClickAsync("a.btn-success");
    await Expect(Page.Locator("img[alt='Website for automation practice']")).ToBeVisibleAsync();
  }

  /// <summary>
  /// Navigates to Contact Us, fills in the form, uploads a file, accepts the
  /// confirmation dialog and submits. Returns the server's response to the POST.
  /// </summary>
  private async Task<IResponse> FillAndSubmitContactFormAsync()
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

    // Submit the form and return the server's response
    return await Page.RunAndWaitForResponseAsync(
        async () => await Page.ClickAsync("[data-qa='submit-button']"),
        r => r.Url.Contains("contact_us") && r.Request.Method == "POST");
  }
}