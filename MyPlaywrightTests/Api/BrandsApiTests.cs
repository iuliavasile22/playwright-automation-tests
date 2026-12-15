namespace MyPlaywrightTests.Api;

[TestFixture]
[Category("api")]
public class BrandsApiTests : ApiTestBase
{
    [Test]
    public async Task GetBrandsList_ReturnsBrands()
    {
        var response = await Request.GetAsync("/api/brandsList");

        // Check the HTTP status before parsing the body
        Assert.That(response.Status, Is.EqualTo(200), "HTTP status");

        using var json = await ReadJsonAsync(response);
        var root = json.RootElement;
        Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(200), "JSON responseCode");

        // Make sure there are brands: with an empty list, the name check
        // below would pass without checking anything
        var brands = root.GetProperty("brands");
        Assert.That(brands.GetArrayLength(), Is.GreaterThan(0), "Number of brands");

        // Every brand should have a name
        var brandNames = brands.EnumerateArray()
            .Select(brand => brand.GetProperty("brand").GetString())
            .ToList();
        Assert.That(brandNames, Has.None.Null.And.None.Empty, "Brand names");
    }

    [Test]
    public async Task PutBrandsList_ReturnsMethodNotAllowed()
    {
        // Send a PUT to an endpoint that only supports GET
        var response = await Request.PutAsync("/api/brandsList");

        await AssertApiErrorAsync(response, 405, "This request method is not supported.");
    }
}
