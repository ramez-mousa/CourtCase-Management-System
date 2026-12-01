using CourtCase.API.Data;
using CourtCase.API.DTOs;
using CourtCase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CourtCase.API.Services;

public class CommitteeService
{
    private readonly AppDbContext _context;

    public CommitteeService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<(bool Success, string? ErrorMessage)> AssignCommitteeAsync(int caseId, AssignCommitteeDto dto)
    {
        if (dto.JudgeIds is null || dto.JudgeIds.Count == 0)
        {
            return (false, "يجب تحديد قاضٍ واحد على الأقل لتشكيل اللجنة.");
        }

        var generalJudge = await _context.Judges
            .AsNoTracking()
            .FirstOrDefaultAsync(j => j.JudgeId == dto.GeneralJudgeId);

        if (generalJudge is null || !generalJudge.IsGeneralJudge)
        {
            return (false, "فقط القاضي العام مخول بتشكيل لجنة للقضية.");
        }

        var caseEntity = await _context.Cases
            .Include(c => c.CommitteeMembers)
            .FirstOrDefaultAsync(c => c.CaseId == caseId);

        if (caseEntity is null)
        {
            return (false, "القضية غير موجودة.");
        }

        if (caseEntity.Status == CaseStatus.Draft)
        {
            return (false, "لا يمكن تشكيل لجنة لقضية ما زالت مسودة ولم تُرسل للمحكمة.");
        }

        if (caseEntity.Status == CaseStatus.Closed)
        {
            return (false, "لا يمكن تعديل لجنة قضية مغلقة.");
        }

        var distinctJudgeIds = dto.JudgeIds.Distinct().ToList();

        var validJudgeIds = await _context.Judges
            .AsNoTracking()
            .Where(j => distinctJudgeIds.Contains(j.JudgeId))
            .Select(j => j.JudgeId)
            .ToListAsync();

        if (validJudgeIds.Count != distinctJudgeIds.Count)
        {
            return (false, "أحد القضاة المحددين غير موجود في النظام.");
        }

        var existingJudgeIds = caseEntity.CommitteeMembers
            .Select(m => m.JudgeId)
            .ToHashSet();

        DateTime now = DateTime.UtcNow;

        foreach (int judgeId in validJudgeIds)
        {
            if (!existingJudgeIds.Contains(judgeId))
            {
                _context.CaseCommittees.Add(new CaseCommittee
                {
                    CaseId = caseId,
                    JudgeId = judgeId,
                    AssignedAt = now,
                    Notes = null
                });
            }
        }

        caseEntity.Status = CaseStatus.UnderReview;
        caseEntity.ApprovedAt ??= now;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> AddOrUpdateNoteAsync(int caseId, AddCommitteeNoteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Notes))
        {
            return (false, "نص الملاحظة مطلوب.");
        }

        var caseEntity = await _context.Cases
            .FirstOrDefaultAsync(c => c.CaseId == caseId);

        if (caseEntity is null)
        {
            return (false, "القضية غير موجودة.");
        }

        if (caseEntity.Status == CaseStatus.Closed)
        {
            return (false, "لا يمكن إضافة أو تعديل ملاحظات بعد إغلاق القضية.");
        }

        var member = await _context.CaseCommittees
            .FirstOrDefaultAsync(m => m.CaseId == caseId && m.JudgeId == dto.JudgeId);

        if (member is null)
        {
            return (false, "القاضي ليس عضواً في لجنة هذه القضية.");
        }

        member.Notes = dto.Notes.Trim();
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> IssueVerdictAsync(int caseId, IssueVerdictDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.VerdictText))
        {
            return (false, "نص الحكم النهائي مطلوب.");
        }

        var caseEntity = await _context.Cases
            .FirstOrDefaultAsync(c => c.CaseId == caseId);

        if (caseEntity is null)
        {
            return (false, "القضية غير موجودة.");
        }

        if (caseEntity.Status == CaseStatus.Closed)
        {
            return (false, "القضية مغلقة مسبقاً ولا يمكن إصدار حكم جديد لها.");
        }

        bool isCommitteeMember = await _context.CaseCommittees
            .AsNoTracking()
            .AnyAsync(m => m.CaseId == caseId && m.JudgeId == dto.JudgeId);

        if (!isCommitteeMember)
        {
            return (false, "فقط عضو في لجنة القضية مخول بإصدار الحكم النهائي.");
        }

        DateTime now = DateTime.UtcNow;
        caseEntity.FinalDecision = dto.VerdictText.Trim();
        caseEntity.ClosedAt = now;
        caseEntity.Status = CaseStatus.Closed;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<List<JudgeSummaryDto>> GetAvailableJudgesAsync()
    {
        return await _context.Judges
            .AsNoTracking()
            .OrderBy(j => j.FullName)
            .Select(j => new JudgeSummaryDto
            {
                JudgeId = j.JudgeId,
                JudgeCode = j.JudgeCode,
                FullName = j.FullName,
                IsGeneralJudge = j.IsGeneralJudge
            })
            .ToListAsync();
    }

    public async Task<List<CrimeCategoryDto>> GetCrimeCategoriesAsync()
    {
        return await _context.CrimeCategories
            .AsNoTracking()
            .OrderBy(c => c.CategoryId)
            .Select(c => new CrimeCategoryDto
            {
                CategoryId = c.CategoryId,
                Name = c.CategoryName
            })
            .ToListAsync();
    }
}