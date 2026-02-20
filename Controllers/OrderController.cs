using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Filters;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderController(IOrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(OrderInsertDto orderInsertDto)
    {
        return await orderService.AddOrderAsync(orderInsertDto);
    }

    [HttpPut("{orderId}")]
    public async Task<Response<string>> UpdateAsync(int orderId, OrderUpdateDto orderUpdateDto)
    {
        return await orderService.UpdateAsync(orderId, orderUpdateDto);
    }

    [HttpDelete("{orderId}")]
    public async Task<Response<string>> Delete(int orderId)
    {
        return await orderService.DeleteAsync(orderId);
    }

    [HttpGet]
    public async Task<PagedResult<Order>> GetOrder([FromQuery] OrderFiltres filter, [FromQuery] PagedQuery pagedQuery)
    {
        return await orderService.GetOrder(filter, pagedQuery);
    }

    [HttpGet("{orderId}")]
    public async Task<Response<Order>> GetOrderById(int orderId)
    {
        return await orderService.GetOrderBuyIdAsync(orderId);
    }
}