using CourtCase.API.DTOs;
using CourtCase.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourtCase.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CasesController : ControllerBase
{
    private readonly CaseService _caseService;

    public CasesController(CaseService caseService)
    {
        _caseService = caseService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CaseSummaryDto>>> GetCases([FromQuery] int? lawyerId)
    {
        var cases = lawyerId.HasValue
            ? await _caseService.GetCasesByLawyerAsync(lawyerId.Value)
            : await _caseService.GetAllCasesAsync();

        return Ok(cases);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CaseDetailsDto>> GetCaseById(int id)
    {
        var caseDetails = await _caseService.GetCaseDetailsAsync(id);
        if (caseDetails is null)
        {
            return NotFound(new { message = "القضية غير موجودة." });
        }

        return Ok(caseDetails);
    }

    [HttpPost]
    public async Task<ActionResult<CaseDetailsDto>> CreateCase([FromBody] CreateCaseDto dto)
    {
        var createdCase = await _caseService.CreateCaseAsync(dto);
        if (createdCase is null)
        {
            return BadRequest(new { message = "تعذر إنشاء القضية. تحقق من صحة البيانات ومعرف المحامي وتصنيف الجريمة." });
        }

        return CreatedAtAction(nameof(GetCaseById), new { id = createdCase.CaseId }, createdCase);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CaseDetailsDto>> UpdateCase(int id, [FromBody] UpdateCaseDto dto)
    {
        var (success, errorMessage, data) = await _caseService.UpdateCaseAsync(id, dto);
        if (!success || data is null)
        {
            return BadRequest(new { message = errorMessage ?? "تعذر تعديل القضية." });
        }

        return Ok(data);
    }
}