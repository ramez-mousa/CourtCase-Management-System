using CourtCase.API.DTOs;
using CourtCase.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourtCase.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LawyersController : ControllerBase
{
    private readonly CommitteeService _committeeService;

    public LawyersController(CommitteeService committeeService)
    {
        _committeeService = committeeService;
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<AvailableLawyerDto>>> GetAvailableLawyers([FromQuery] int? lawyerType)
    {
        var lawyers = await _committeeService.GetAvailableLawyersAsync(lawyerType);
        return Ok(lawyers);
    }
}