using System.Text.Json;
using Microsoft.Playwright;

namespace MyPlaywrightTests.Api;

[TestFixture]
[Category("api")]
public class ProductsApiTests : ApiTestBase
{
    [Test]
    public async Task GetProductsList_ReturnsProducts()
    {
        // Send the GET request and wait for the response
        var response = await Request.GetAsync("/api/productsList");

        // Check the HTTP status first: if this fails, the body may not be JSON at all
        Assert.That(response.Status, Is.EqualTo(200), "HTTP status");

        // Parse the body so we can look inside the JSON
        using var json = await ReadJsonAsync(response);
        var root = json.RootElement;

        // The API also reports its own result code inside the JSON body
        Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(200), "JSON responseCode");

        // Check that there is at least one product.
        var products = root.GetProperty("products");
        Assert.That(products.GetArrayLength(), Is.GreaterThan(0), "Number of products");

        // Check that the first product contains real data, not just an empty object
        var firstProductName = products[0].GetProperty("name").GetString();
        Assert.That(firstProductName, Is.Not.Null.And.Not.Empty, "First product name");
    }

    [Test]
    public async Task PostProductsList_ReturnsMethodNotAllowed()
    {
        // Send a POST to an endpoint that only supports GET
        var response = await Request.PostAsync("/api/productsList");

        await AssertApiErrorAsync(response, 405, "This request method is not supported.");
    }

    [Test]
    public async Task SearchProduct_WithTerm_ReturnsMatchingProducts()
    {
        const string searchTerm = "top";

        // Send the search term as a form field, the way an HTML form would
        var form = Request.CreateFormData();
        form.Set("search_product", searchTerm);
        var response = await Request.PostAsync("/api/searchProduct", new APIRequestContextOptions { Form = form });

        // Check the HTTP status before parsing the body
        Assert.That(response.Status, Is.EqualTo(200), "HTTP status");

        using var json = await ReadJsonAsync(response);
        var root = json.RootElement;
        Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(200), "JSON responseCode");

        // Make sure there are results: with an empty list, the matching check
        // below would pass without checking anything
        var products = root.GetProperty("products");
        Assert.That(products.GetArrayLength(), Is.GreaterThan(0), "Number of products found");

        // Collect the products that don't match the search term. The search looks at
        // the category too, so a product can match without "top" in its name.
        var nonMatchingProducts = products.EnumerateArray()
            .Where(product => !NameOrCategoryContains(product, searchTerm))
            .Select(product => product.GetProperty("name").GetString())
            .ToList();

        // The list should be empty; if it isn't, the failure message shows the product names
        Assert.That(nonMatchingProducts, Is.Empty, $"Products without '{searchTerm}' in name or category");
    }

    [Test]
    public async Task SearchProduct_WithUnknownTerm_ReturnsEmptyList()
    {
        // Search for a term that no product contains
        var form = Request.CreateFormData();
        form.Set("search_product", "zzzxqnotfound");
        var response = await Request.PostAsync("/api/searchProduct", new APIRequestContextOptions { Form = form });

        // Check the HTTP status before parsing the body
        Assert.That(response.Status, Is.EqualTo(200), "HTTP status");

        // Finding nothing is not an error: the API reports success with an empty list
        using var json = await ReadJsonAsync(response);
        var root = json.RootElement;
        Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(200), "JSON responseCode");
        Assert.That(root.GetProperty("products").GetArrayLength(), Is.EqualTo(0), "Number of products found");
    }

    [Test]
    public async Task SearchProduct_WithoutParameter_ReturnsBadRequest()
    {
        // Send the search request without the required search_product field
        var response = await Request.PostAsync("/api/searchProduct");

        await AssertApiErrorAsync(response, 400, "Bad request, search_product parameter is missing in POST request.");
    }

    [Test, Category("KnownBug")]
    [Ignore("Known bug #4: API returns HTTP 200 for error responses")]
    public async Task ErrorResponses_UseCorrectHttpStatusCodes()
    {
        // Send a POST to an endpoint that only supports GET
        var response = await Request.PostAsync("/api/productsList");

        // Expected: the HTTP status itself reports the error, not only the JSON body.
        // Remove [Ignore] when the bug is fixed.
        Assert.That(response.Status, Is.EqualTo(405), "HTTP status");
    }

    // Returns true if the product's name or category contains the term, ignoring upper/lower case
    private static bool NameOrCategoryContains(JsonElement product, string term)
    {
        var name = product.GetProperty("name").GetString() ?? string.Empty;

        // The category name is nested: "category": { "usertype": {...}, "category": "Tops" }
        var category = product.GetProperty("category").GetProperty("category").GetString() ?? string.Empty;

        return name.Contains(term, StringComparison.OrdinalIgnoreCase)
            || category.Contains(term, StringComparison.OrdinalIgnoreCase);
    }
}
