using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AcdSupportManager.Business.Interfaces;
using AcdSupportManager.Business.DTOs;

namespace AcdSupportManager.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApiController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly IJwtService _jwtService;

    public ApiController(IAuthenticationService authenticationService, IJwtService jwtService)
    {
        _authenticationService = authenticationService;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var user = await _authenticationService.AuthenticateAsync(loginDto);
        
        if (user == null)
        {
            return Unauthorized(new { message = "Invalid credentials" });
        }

        var token = _jwtService.GenerateToken(user);
        
        return Ok(new 
        { 
            token = token,
            user = new
            {
                id = user.Id,
                username = user.UserName,
                email = user.Email,
                fullName = user.FullName,
                role = user.Role
            }
        });
    }

    [Authorize]
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        return Ok(new 
        { 
            message = "JWT Authentication is working!",
            user = new
            {
                id = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                username = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value,
                email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
                fullName = User.FindFirst(System.Security.Claims.ClaimTypes.GivenName)?.Value,
                role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
            }
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin-only")]
    public IActionResult AdminOnly()
    {
        return Ok(new { message = "This endpoint is only accessible by Admins!" });
    }

    [Authorize(Roles = "Admin,Developer")]
    [HttpGet("admin-developer-only")]
    public IActionResult AdminDeveloperOnly()
    {
        return Ok(new { message = "This endpoint is accessible by Admins and Developers!" });
    }
} 
