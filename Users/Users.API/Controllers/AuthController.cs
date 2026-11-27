using System.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Users.API.Application;
using Users.API.Application.DTOs;

namespace Users.API.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(AuthService authService) : ControllerBase {
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken token) {
        try {
            var result = await authService.Register(request, token);
            return Ok(result);
        } catch (InvalidOperationException ex) {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken token) {
        try {
            var result = await authService.Login(request, token);
            return Ok(result);
        } catch (UnauthorizedAccessException ex) {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken token) {
        try {
            var result = await authService.Refresh(request.RefreshToken, token);
            return Ok(result);
        } catch (SecurityException ex) {
            return Unauthorized(new { message = ex.Message });
        } catch (InvalidOperationException ex) {
            return NotFound(new { message = ex.Message });
        }
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request) {
        await authService.LogoutAsync(request.RefreshToken);
        return NoContent();
    }
}