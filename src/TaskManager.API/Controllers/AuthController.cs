using Microsoft.AspNetCore.Mvc;
using TaskManager.API.DTOs;
using TaskManager.API.Services;

namespace TaskManager.API.Controllers;

/// <summary>
/// Auth controller: Register and Login endpoints.
/// Interview topics:
/// - Why return 400 vs 401 vs 403?
///   400 Bad Request: invalid input (missing fields)
///   401 Unauthorized: no/invalid credentials
///   403 Forbidden: authenticated but not allowed
/// - Where to store JWT on client: localStorage (simple but XSS risk) vs httpOnly cookies (CSRF risk).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>POST /api/auth/register</summary>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);

        if (result is null)
            return Conflict(new { message = "Email or username already in use." });

        return Ok(result);
    }

    /// <summary>POST /api/auth/login</summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);

        if (result is null)
            return Unauthorized(new { message = "Invalid email or password." });

        return Ok(result);
    }
}
