using System.Net.Http.Json;
using CleanArchitecture.IntegrationTest.Models;
using CleanArchitecture.IntegrationTest.Shared.Interface;
using CleanArchitecture.Shared.Models;
using CleanArchitecture.Shared.Models.Product;

namespace CleanArchitecture.IntegrationTest.Shared.Client;

public class ProductClient : IProductClient
{
    private readonly HttpClient _client;

    public ProductClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<ApiResponse<ProductDTO, string>> Get(string id)
    {
        var response = await _client.GetAsync($"/Product/{id}");

        if (response.IsSuccessStatusCode)
        {
            var data = await response.Content.ReadFromJsonAsync<ProductDTO>();

            return new ApiResponse<ProductDTO, string>
            {
                HttpResponseMessage = response,
                Data = data!
            };
        }

        return new ApiResponse<ProductDTO, string>
        {
            HttpResponseMessage = response,
            ErrorData = await response.Content.ReadAsStringAsync()
        };
    }

    public async Task<ApiResponse<Pagination<ProductDTO>, string>> Get(
        int pageIndex,
        int pageSize,
        string? colour = null)
    {
        var url = $"/Product?pageIndex={pageIndex}&pageSize={pageSize}";

        if (!string.IsNullOrWhiteSpace(colour))
        {
            url += $"&colour={Uri.EscapeDataString(colour)}";
        }

        var response = await _client.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            var data = await response.Content.ReadFromJsonAsync<Pagination<ProductDTO>>();

            return new ApiResponse<Pagination<ProductDTO>, string>
            {
                HttpResponseMessage = response,
                Data = data!
            };
        }

        return new ApiResponse<Pagination<ProductDTO>, string>
        {
            HttpResponseMessage = response,
            ErrorData = await response.Content.ReadAsStringAsync()
        };
    }
    public async Task<ApiResponse<ProductDTO, string>> Add(AddProductRequest request)
    {
        var response = await _client.PostAsJsonAsync("/Product", request);

        if (response.IsSuccessStatusCode)
        {
            var data = await response.Content.ReadFromJsonAsync<ProductDTO>();

            return new ApiResponse<ProductDTO, string>
            {
                HttpResponseMessage = response,
                Data = data!
            };
        }

        return new ApiResponse<ProductDTO, string>
        {
            HttpResponseMessage = response,
            ErrorData = await response.Content.ReadAsStringAsync()
        };
    }
}
