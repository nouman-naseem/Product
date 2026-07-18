using AutoMapper;
using CleanArchitecture.Application.Common.Exceptions;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Shared.Models;
using CleanArchitecture.Shared.Models.Product;

namespace CleanArchitecture.Application.Services;

public class ProductService(IUnitOfWork unitOfWork, IMapper mapper) : IProductService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;

    public async Task<Pagination<ProductDTO>> Get(int pageIndex, int pageSize, string? colour = null)
    {
        var books = await _unitOfWork.ProductRepository.ToPagination(
        pageIndex: pageIndex,
        pageSize: pageSize,
        filter: string.IsNullOrWhiteSpace(colour)
            ? null
            : x => x.Colour.ToLower() == colour.ToLower(),
        orderBy: x => x.Name,
        ascending: true,
        selector: x => new ProductDTO
        {
            Name = x.Name,
            Price = x.Price,
            Colour = x.Colour
        });

        return books;
    }

    public async Task<ProductDTO> Get(int id)
    {
        var book = await _unitOfWork.ProductRepository.FirstOrDefaultAsync(x => x.Id == id);
        return _mapper.Map<ProductDTO>(book);
    }

    public async Task<ProductDTO> Add(AddProductRequest request, CancellationToken token)
    {
        var product = _mapper.Map<Product>(request);
        await _unitOfWork.ExecuteTransactionAsync(async () => await _unitOfWork.ProductRepository.AddAsync(product), token);
        return _mapper.Map<ProductDTO>(product);
    }

    public async Task<ProductDTO> Update(UpdateProductRequest request, CancellationToken token)
    {
        if (await _unitOfWork.ProductRepository.AnyAsync(x => x.Id != request.Id))
            throw new UserFriendlyException("Product not found", "Product not found");

        var book = _mapper.Map<Product>(request);
        await _unitOfWork.ExecuteTransactionAsync(() => _unitOfWork.ProductRepository.Update(book), token);
        return _mapper.Map<ProductDTO>(book);
    }

    public async Task<ProductDTO> Delete(int id, CancellationToken token)
    {

        var existBook = await _unitOfWork.ProductRepository.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new UserFriendlyException("Product not found", "Product not found");

        await _unitOfWork.ExecuteTransactionAsync(() => _unitOfWork.ProductRepository.Delete(existBook), token);
        return _mapper.Map<ProductDTO>(existBook);
    }
}
