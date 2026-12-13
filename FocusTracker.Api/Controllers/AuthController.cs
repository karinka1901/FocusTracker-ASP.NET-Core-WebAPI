using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.Auth;
using FocusTracker.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusTracker.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IUserService usersService) : BaseApiController
{
    [HttpPost("register")] // POST api/auth/register
    [AllowAnonymous]
    public async Task<ActionResult<RegisteredUserDto>> Register(RegisterUserDto registerUserDto)
    {
        var result = await usersService.RegisterAsync(registerUserDto);
        return ToActionResult(result);
    }

    [HttpPost("login")] // POST api/auth/login
    [AllowAnonymous]
    public async Task<ActionResult<string>> Login(LoginUserDto loginUserDto)
    {
        var result = await usersService.LoignAsync(loginUserDto);
        return ToActionResult(result);
    }

    [HttpPost("promote-admin")]
    public async Task<IActionResult> PromoteAdmin([FromBody] string adminEmail)
    {
        var result = await usersService.PromoteToAdminAsync(adminEmail);

        return Ok();
    }
}
