using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Shared.Models;
using CleanArchitecture.Shared.Models.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace CleanArchitecture.Web.Controller;

public class ProductController(IProductService ProductService) : BaseController
{
    private readonly IProductService _ProductService = ProductService;

    /// <summary>
    /// get a Product by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    [SwaggerResponse(200, "Product details retrieved successfully.", typeof(ProductDTO))]
    [SwaggerResponse(404, "Product not found.")]
    public async Task<IActionResult> Get(int id)
        => Ok(await _ProductService.Get(id));

    /// <summary>
    /// get a list of Products
    /// </summary>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    [HttpGet]
    [SwaggerResponse(200, "Products retrieved successfully.", typeof(Pagination<ProductDTO>))]
    public async Task<IActionResult> Get(int pageIndex = 0, int pageSize = 10, string? colour = null)
        => Ok(await _ProductService.Get(pageIndex, pageSize, colour));

    /// <summary>
    /// add a Product
    /// </summary>
    /// <param name="request"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    [HttpPost]
    [SwaggerResponse(201, "Product added successfully.", typeof(ProductDTO))]
    [SwaggerResponse(400, "Invalid request.")]
    public async Task<IActionResult> Add(AddProductRequest request, CancellationToken token)
        => Ok(await _ProductService.Add(request, token));

    /// <summary>
    /// update a Product
    /// </summary>
    /// <param name="request"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    [Authorize]
    [HttpPut]
    [SwaggerResponse(200, "Product updated successfully.", typeof(ProductDTO))]
    [SwaggerResponse(400, "Invalid request.")]
    [SwaggerResponse(404, "Product not found.")]
    public async Task<IActionResult> Update(UpdateProductRequest request, CancellationToken token)
        => Ok(await _ProductService.Update(request, token));

    /// <summary>
    /// delete a Product by id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    [Authorize]
    [HttpDelete("{id}")]
    [SwaggerResponse(200, "Product deleted successfully.")]
    [SwaggerResponse(404, "Product not found.")]
    public async Task<IActionResult> Delete(int id, CancellationToken token)
        => Ok(await _ProductService.Delete(id, token));
}
