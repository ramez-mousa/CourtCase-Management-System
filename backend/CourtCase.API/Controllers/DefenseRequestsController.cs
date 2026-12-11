using CourtCase.API.DTOs;
using CourtCase.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourtCase.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DefenseRequestsController : ControllerBase
{
    private readonly CommitteeService _committeeService;

    public DefenseRequestsController(CommitteeService committeeService)
    {
        _committeeService = committeeService;
    }

    [HttpPut("{requestId:int}/respond")]
    public async Task<IActionResult> Respond(int requestId, [FromBody] RespondDefenseRequestDto dto)
    {
        var (success, errorMessage) = await _committeeService.RespondToDefenseRequestAsync(requestId, dto);
        if (!success)
        {
            return BadRequest(new { message = errorMessage ?? "تعذر تسجيل الرد على الطلب." });
        }

        return Ok(new { message = "تم تسجيل رد المحامي وإرسال الإشعار بنجاح." });
    }
}