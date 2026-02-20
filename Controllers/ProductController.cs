using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Filters;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController(IProductService productService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(ProductInsertDto productInsertDto)
    {
        return await productService.AddProductAsync(productInsertDto);
    }

    [HttpPut("{productId}")]
    public async Task<Response<string>> UpdateAsync(int productId, ProductUpdateDto productUpdateDto)
    {
        return await productService.UpdateAsync(productId, productUpdateDto);
    }

    [HttpDelete("{productId}")]
    public async Task<Response<string>> Delete(int productId)
    {
        return await productService.DeleteAsync(productId);
    }

    [HttpGet]
    public async Task<PagedResult<Product>> GetProduct([FromQuery] ProductFiltres filter, [FromQuery] PagedQuery pagedQuery)
    {
        return await productService.GetProduct(filter, pagedQuery);
    }

    [HttpGet("{productId}")]
    public async Task<Response<Product>> GetProductById(int productId)
    {
        return await productService.GetProductBuyIdAsync(productId);
    }
}