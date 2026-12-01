using CourtCase.API.DTOs;
using CourtCase.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourtCase.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommitteeController : ControllerBase
{
    private readonly CommitteeService _committeeService;

    public CommitteeController(CommitteeService committeeService)
    {
        _committeeService = committeeService;
    }

    [HttpGet("judges")]
    public async Task<ActionResult<List<JudgeSummaryDto>>> GetJudges()
    {
        var judges = await _committeeService.GetAvailableJudgesAsync();
        return Ok(judges);
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<CrimeCategoryDto>>> GetCategories()
    {
        var categories = await _committeeService.GetCrimeCategoriesAsync();
        return Ok(categories);
    }

    [HttpPost("cases/{caseId:int}/assign")]
    public async Task<IActionResult> AssignCommittee(int caseId, [FromBody] AssignCommitteeDto dto)
    {
        var (success, errorMessage) = await _committeeService.AssignCommitteeAsync(caseId, dto);
        if (!success)
        {
            return BadRequest(new { message = errorMessage ?? "تعذر تشكيل اللجنة." });
        }

        return Ok(new { message = "تم تشكيل اللجنة بنجاح." });
    }

    [HttpPut("cases/{caseId:int}/notes")]
    public async Task<IActionResult> AddOrUpdateNote(int caseId, [FromBody] AddCommitteeNoteDto dto)
    {
        var (success, errorMessage) = await _committeeService.AddOrUpdateNoteAsync(caseId, dto);
        if (!success)
        {
            return BadRequest(new { message = errorMessage ?? "تعذر حفظ الملاحظة." });
        }

        return Ok(new { message = "تم حفظ الملاحظة بنجاح." });
    }

    [HttpPost("cases/{caseId:int}/verdict")]
    public async Task<IActionResult> IssueVerdict(int caseId, [FromBody] IssueVerdictDto dto)
    {
        var (success, errorMessage) = await _committeeService.IssueVerdictAsync(caseId, dto);
        if (!success)
        {
            return BadRequest(new { message = errorMessage ?? "تعذر إصدار الحكم النهائي." });
        }

        return Ok(new { message = "تم إصدار الحكم النهائي وإغلاق القضية بنجاح." });
    }
}