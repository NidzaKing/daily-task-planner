using DailyTaskPlanner.Business.Services.Interfaces;
using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Common.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DailyTaskPlanner.Api.Controllers;

public class UsersController(IUsersService usersService) : ApiControllerBase
{
    [HttpGet("get-all")]
    public async Task<IActionResult> GetAllUsers()
    {
        List<UserResponseDto> users = await usersService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchUser([FromQuery] string? username, [FromQuery] string? email)
    {
        if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(email))
        {
            return Fail(ResultStatus.BadRequest, "You must provide either a username or an email.");
        }

        UserResponseDto? user = await usersService.SearchUserAsync(username, email);

        if (user is null)
        {
            return Fail(ResultStatus.NotFound, "User not found.");
        }

        return Ok(user);
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        UserResponseDto? user = await usersService.GetUserAsync(CurrentUserId);

        if (user is null)
        {
            return Fail(ResultStatus.NotFound, "User not found.");
        }

        return Ok(user);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUser(int id)
    {
        UserResponseDto? user = await usersService.GetUserAsync(id);

        if (user is null)
        {
            return Fail(ResultStatus.NotFound, $"User with ID {id} not found.");
        }

        return Ok(user);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto updatedUser)
    {
        if (id != CurrentUserId)
        {
            return Fail(ResultStatus.Forbidden, "You can only update your own profile.");
        }

        ResultPackage<bool> result = await usersService.UpdateUserAsync(id, updatedUser);

        if (!Succeeded(result.Status))
        {
            return Fail(result.Status, result.Message);
        }

        return NoContent();
    }
}