using CleanArchitecture.Shared.Models;
using CleanArchitecture.Shared.Models.Product;

namespace CleanArchitecture.Application.Common.Interfaces;

public interface IProductService
{
    Task<Pagination<ProductDTO>> Get(int pageIndex, int pageSize, string? colour);
    Task<ProductDTO> Get(int id);
    Task<ProductDTO> Add(AddProductRequest request, CancellationToken token);
    Task<ProductDTO> Update(UpdateProductRequest request, CancellationToken token);
    Task<ProductDTO> Delete(int id, CancellationToken token);
}
