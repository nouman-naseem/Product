using System.Net;
using System.Net.Http.Json;
using CleanArchitecture.Shared.Models;
using CleanArchitecture.Shared.Models.Product;

namespace CleanArchitecture.IntegrationTest.TestCase;

public class ProductTest :
    IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductTest(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_ShouldReturnSuccess()
    {
        var response = await _client.GetAsync("/api/Product");

        response.EnsureSuccessStatusCode();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetProducts_FilterByColour_ShouldReturnOnlyBlackProducts()
    {
        var response =
            await _client.GetAsync("/api/Product?colour=Black");

        response.EnsureSuccessStatusCode();

        var result =
            await response.Content.ReadFromJsonAsync<Pagination<ProductDTO>>();

        Assert.NotNull(result);

        Assert.All(result.Items,
            x => Assert.Equal("Black", x.Colour));
    }

    [Fact]
    public async Task AddProduct_ShouldReturnSuccess()
    {
        var request = new AddProductRequest
        {
            Name = $"Product-{Guid.NewGuid()}",
            Price = 200,
            Colour = "Blue"
        };

        var response =
            await _client.PostAsJsonAsync("/api/Product", request);

        response.EnsureSuccessStatusCode();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.Created);
    }
}
