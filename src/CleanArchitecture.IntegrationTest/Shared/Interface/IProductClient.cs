using CleanArchitecture.IntegrationTest.Models;
using CleanArchitecture.Shared.Models;
using CleanArchitecture.Shared.Models.Product;

namespace CleanArchitecture.IntegrationTest.Shared.Interface;

public interface IProductClient
{
    Task<ApiResponse<ProductDTO, string>> Get(string id);

    Task<ApiResponse<Pagination<ProductDTO>, string>> Get(
        int pageIndex,
        int pageSize,
        string? colour = null);
    Task<ApiResponse<ProductDTO, string>> Add(AddProductRequest request);
}
