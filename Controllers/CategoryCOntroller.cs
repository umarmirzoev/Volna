using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Filters;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(CategoryInsertDto categoryInsertDto)
    {
        return await categoryService.AddCategoryAsync(categoryInsertDto);
    }

    [HttpPut("{categoryId}")]
    public async Task<Response<string>> UpdateAsync(int categoryId, CategoryUpdateDto categoryUpdateDto)
    {
        return await categoryService.UpdateAsync(categoryId, categoryUpdateDto);
    }

    [HttpDelete("{categoryId}")]
    public async Task<Response<string>> Delete(int categoryId)
    {
        return await categoryService.DeleteAsync(categoryId);
    }

    [HttpGet]
    public async Task<PagedResult<Category>> GetCategory([FromQuery] CategoryFiltres filter, [FromQuery] PagedQuery pagedQuery)
    {
        return await categoryService.GetCategory(filter, pagedQuery);
    }

    [HttpGet("{categoryId}")]
    public async Task<Response<Category>> GetCategoryById(int categoryId)
    {
        return await categoryService.GetCategoryBuyIdAsync(categoryId);
    }
}