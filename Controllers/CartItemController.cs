using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Filters;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartItemController(ICartItemService cartItemService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(CartItemInsertDto cartItemInsertDto)
    {
        return await cartItemService.AddCartItemAsync(cartItemInsertDto);
    }

    [HttpPut("{cartId}")]
    public async Task<Response<string>> UpdateAsync(int cartId, CartItemUpdateDto cartItemUpdateDto)
    {
        return await cartItemService.UpdateAsync(cartId, cartItemUpdateDto);
    }

    [HttpDelete("{cartId}")]
    public async Task<Response<string>> Delete(int cartId)
    {
        return await cartItemService.DeleteAsync(cartId);
    }

    [HttpGet]
    public async Task<PagedResult<CartItem>> GetCartItem([FromQuery] CartItemFiltres filter, [FromQuery] PagedQuery pagedQuery)
    {
        return await cartItemService.GetCartItme(filter, pagedQuery);
    }

    [HttpGet("{cartId}")]
    public async Task<Response<CartItem>> GetCartItemById(int cartId)
    {
        return await cartItemService.GetCartItemBuyIdAsync(cartId);
    }
}