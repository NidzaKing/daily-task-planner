using DailyTaskPlanner.Business.Services.Interfaces;
using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DailyTaskPlanner.Api.Controllers;

[AllowAnonymous]
public class AuthController(IAuthService authService, IUsersService usersService) : ApiControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CreateUserDto request)
    {
        ResultPackage<UserResponseDto> result = await usersService.CreateUserAsync(request);

        if (!Succeeded(result.Status))
        {
            return Fail(result.Status, result.Message);
        }

        return Created($"/api/users/{result.Data!.Id}", new { user = result.Data, message = result.Message });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserDto request)
    {
        LoginResponseDto? result = await authService.LoginAsync(request);

        if (result is null)
        {
            return Fail(ResultStatus.Unauthorized, "Invalid username or password.");
        }

        return Ok(result);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutRequestDto request)
    {
        ResultPackage<bool> result = await authService.LogoutAsync(request.RefreshToken);

        if (!Succeeded(result.Status))
        {
            return Fail(result.Status, result.Message);
        }

        return Ok(new { message = result.Message });
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        ResultPackage<TokenResponseDto> result = await authService.RefreshTokensAsync(request);

        if (!Succeeded(result.Status))
        {
            return Fail(result.Status, result.Message);
        }

        return Ok(result.Data);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromQuery] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Fail(ResultStatus.BadRequest, "Email address is required.");
        }

        await authService.ResetPasswordAsync(email);

        // Isti odgovor bez obzira da li nalog postoji, da se ne otkrije ko ima nalog.
        return Ok(new { message = "If an account with that email exists, a new password has been sent." });
    }
}