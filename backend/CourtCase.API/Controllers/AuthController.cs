using CourtCase.API.DTOs;
using CourtCase.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourtCase.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);
        if (result is null)
        {
            return Unauthorized(new { message = "كود المستخدم أو كلمة المرور غير صحيحة." });
        }

        return Ok(result);
    }
}