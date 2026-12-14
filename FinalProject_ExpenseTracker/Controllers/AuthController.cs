using Microsoft.AspNetCore.Mvc;
using FinalProject_ExpenseTracker.Application;
using FinalProject_ExpenseTracker.Dtos;

namespace FinalProject_ExpenseTracker.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterDto dto)
    {
        try
        {
            _auth.Register(dto.Username, dto.Password);
            return StatusCode(StatusCodes.Status201Created, new { message = "Registered. You can now log in." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public ActionResult<AuthResponseDto> Login(LoginDto dto)
    {
        string? token = _auth.Login(dto.Username, dto.Password);

        if (token == null)
        {
            return Unauthorized(new { message = "Wrong username or password." });
        }

        return Ok(new AuthResponseDto { Token = token });
    }
}