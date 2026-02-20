using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Filters;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(UserInsertDto userInsertDto)
    {
        return await userService.AddUserAsync(userInsertDto);
    }

    [HttpPut("{userId}")]
    public async Task<Response<string>> UpdateAsync(string userId, UserUpdateDto userUpdateDto)
    {
        return await userService.UpdateAsync(userId, userUpdateDto);
    }

    [HttpDelete("{userId}")]
    public async Task<Response<string>> Delete(string userId)
    {
        return await userService.DeleteAsync(userId);
    }

    [HttpGet]
    public async Task<PagedResult<ApplicationUser>> GetUser([FromQuery] UserFiltres filter, [FromQuery] PagedQuery pagedQuery)
    {
        return await userService.GetUser(filter, pagedQuery);
    }

    [HttpGet("{userId}")]
    public async Task<Response<ApplicationUser>> GetUserById(string userId)
    {
        return await userService.GetUserBuyIdAsync(userId);
    }
}