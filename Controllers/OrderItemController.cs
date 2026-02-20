 using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Filters;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderItemController(IOrderItemService orderItemService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(OrderItemInsertDto orderItemInsertDto)
    {
        return await orderItemService.AddOrderItemAsync(orderItemInsertDto);
    }

    [HttpPut("{orderItemId}")]
    public async Task<Response<string>> UpdateAsync(int orderItemId, OrderItemUpdateDto orderItemUpdateDto)
    {
        return await orderItemService.UpdateAsync(orderItemId, orderItemUpdateDto);
    }

    [HttpDelete("{orderItemId}")]
    public async Task<Response<string>> Delete(int orderItemId)
    {
        return await orderItemService.DeleteAsync(orderItemId);
    }

    [HttpGet]
    public async Task<PagedResult<OrderItem>> GetOrderItem([FromQuery] OrderItemFiltres filter, [FromQuery] PagedQuery pagedQuery)
    {
        return await orderItemService.GetOrderItem(filter, pagedQuery);
    }

    [HttpGet("{orderItemId}")]
    public async Task<Response<OrderItem>> GetOrderItemById(int orderItemId)
    {
        return await orderItemService.GetOrderItemBuyIdAsync(orderItemId);
    }
}