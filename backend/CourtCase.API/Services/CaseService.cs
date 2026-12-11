using System.Text;
using CourtCase.API.Data;
using CourtCase.API.DTOs;
using CourtCase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CourtCase.API.Services;

public class CaseService
{
    private readonly AppDbContext _context;
    private readonly string _casesFolderPath;

    public CaseService(AppDbContext context, IConfiguration configuration, IWebHostEnvironment environment)
    {
        _context = context;

        string configuredPath = configuration["StorageSettings:CasesFolderPath"] ?? "../../../CasesFiles";
        _casesFolderPath = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.GetFullPath(Path.Combine(environment.ContentRootPath, configuredPath));
    }

    public async Task<CaseDetailsDto?> CreateCaseAsync(CreateCaseDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Description))
        {
            return null;
        }

        var lawyerExists = await _context.Lawyers
            .AsNoTracking()
            .AnyAsync(l => l.LawyerId == dto.LawyerId);

        var categoryExists = await _context.CrimeCategories
            .AsNoTracking()
            .AnyAsync(c => c.CategoryId == dto.CategoryId);

        if (!lawyerExists || !categoryExists)
        {
            return null;
        }

        string caseNumber = await GenerateUniqueCaseNumberAsync();
        DateTime now = DateTime.UtcNow;

        var caseEntity = new CaseFile
        {
            CaseNumber = caseNumber,
            LawyerId = dto.LawyerId,
            CategoryId = dto.CategoryId,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Status = dto.SubmitImmediately ? CaseStatus.SubmittedToCourt : CaseStatus.Draft,
            CurrentSessionCount = 0,
            CreatedAt = now
        };

        _context.Cases.Add(caseEntity);
        await _context.SaveChangesAsync();

        var details = await GetCaseDetailsAsync(caseEntity.CaseId);
        if (details is not null)
        {
            string exportedPath = await WriteCaseFileAsync(details);
            caseEntity.ExportedFilePath = exportedPath;
            await _context.SaveChangesAsync();
            details.ExportedFilePath = exportedPath;
        }

        return details;
    }

    public async Task<(bool Success, string? ErrorMessage, CaseDetailsDto? Data)> UpdateCaseAsync(int caseId, UpdateCaseDto dto)
    {
        var caseEntity = await _context.Cases
            .FirstOrDefaultAsync(c => c.CaseId == caseId);

        if (caseEntity is null)
        {
            return (false, "القضية غير موجودة.", null);
        }

        if (caseEntity.LawyerId != dto.LawyerId)
        {
            return (false, "غير مصرح لك بتعديل هذه القضية.", null);
        }

        // يسمح بالتعديل فقط في حالتي المسودة أو المرسلة للمحكمة وقبل الاعتماد/الإغلاق
        bool isEditableStatus = caseEntity.Status == CaseStatus.Draft || caseEntity.Status == CaseStatus.SubmittedToCourt;
        if (!isEditableStatus || caseEntity.ApprovedAt.HasValue)
        {
            return (false, "لا يمكن تعديل القضية بعد اعتمادها أو دخولها مراحل التوكيل والجلسات أو الإغلاق.", null);
        }

        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Description))
        {
            return (false, "عنوان القضية ووصفها مطلوبان.", null);
        }

        var categoryExists = await _context.CrimeCategories
            .AsNoTracking()
            .AnyAsync(c => c.CategoryId == dto.CategoryId);

        if (!categoryExists)
        {
            return (false, "تصنيف الجريمة المحدد غير موجود.", null);
        }

        caseEntity.CategoryId = dto.CategoryId;
        caseEntity.Title = dto.Title.Trim();
        caseEntity.Description = dto.Description.Trim();

        if (dto.SubmitForReview && caseEntity.Status == CaseStatus.Draft)
        {
            caseEntity.Status = CaseStatus.SubmittedToCourt;
        }

        await _context.SaveChangesAsync();

        var details = await GetCaseDetailsAsync(caseEntity.CaseId);
        if (details is not null)
        {
            string exportedPath = await WriteCaseFileAsync(details);
            caseEntity.ExportedFilePath = exportedPath;
            await _context.SaveChangesAsync();
            details.ExportedFilePath = exportedPath;
        }

        return (true, null, details);
    }

    public async Task<List<CaseSummaryDto>> GetAllCasesAsync()
    {
        return await _context.Cases
            .AsNoTracking()
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CaseSummaryDto
            {
                CaseId = c.CaseId,
                CaseNumber = c.CaseNumber,
                Title = c.Title,
                CategoryName = c.Category.CategoryName,
                LawyerName = c.Lawyer.FullName,
                DefendantLawyerId = c.DefendantLawyerId,
                DefendantLawyerName = c.DefendantLawyer != null ? c.DefendantLawyer.FullName : null,
                RepresentationSource = c.RepresentationSource.HasValue ? (int)c.RepresentationSource.Value : null,
                CurrentSessionCount = c.CurrentSessionCount,
                Status = c.Status,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<List<CaseSummaryDto>> GetCasesByLawyerAsync(int lawyerId)
    {
        return await _context.Cases
            .AsNoTracking()
            .Where(c => c.LawyerId == lawyerId || c.DefendantLawyerId == lawyerId)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CaseSummaryDto
            {
                CaseId = c.CaseId,
                CaseNumber = c.CaseNumber,
                Title = c.Title,
                CategoryName = c.Category.CategoryName,
                LawyerName = c.Lawyer.FullName,
                DefendantLawyerId = c.DefendantLawyerId,
                DefendantLawyerName = c.DefendantLawyer != null ? c.DefendantLawyer.FullName : null,
                RepresentationSource = c.RepresentationSource.HasValue ? (int)c.RepresentationSource.Value : null,
                CurrentSessionCount = c.CurrentSessionCount,
                Status = c.Status,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<CaseDetailsDto?> GetCaseDetailsAsync(int caseId)
    {
        return await _context.Cases
            .AsNoTracking()
            .Where(c => c.CaseId == caseId)
            .Select(c => new CaseDetailsDto
            {
                CaseId = c.CaseId,
                CaseNumber = c.CaseNumber,
                LawyerId = c.LawyerId,
                LawyerName = c.Lawyer.FullName,
                DefendantLawyerId = c.DefendantLawyerId,
                DefendantLawyerName = c.DefendantLawyer != null ? c.DefendantLawyer.FullName : null,
                RepresentationSource = c.RepresentationSource.HasValue ? (int)c.RepresentationSource.Value : null,
                CurrentSessionCount = c.CurrentSessionCount,
                CategoryId = c.CategoryId,
                CategoryName = c.Category.CategoryName,
                Title = c.Title,
                Description = c.Description,
                Status = c.Status,
                CreatedAt = c.CreatedAt,
                VerdictText = c.FinalDecision,
                DecidedAt = c.ClosedAt,
                ExportedFilePath = c.ExportedFilePath,
                CommitteeMembers = c.CommitteeMembers
                    .Select(m => new CommitteeMemberDto
                    {
                        JudgeId = m.JudgeId,
                        JudgeCode = m.Judge.JudgeCode,
                        JudgeName = m.Judge.FullName,
                        AssignedAt = m.AssignedAt,
                        Notes = m.Notes
                    })
                    .ToList(),
                Sessions = c.Sessions
                    .OrderBy(s => s.SessionNumber)
                    .Select(s => new CaseSessionDto
                    {
                        Id = s.Id,
                        CaseId = s.CaseId,
                        SessionNumber = s.SessionNumber,
                        ScheduledAt = s.ScheduledAt,
                        Notes = s.Notes,
                        IsVerdictSession = s.IsVerdictSession,
                        IsCompleted = s.IsCompleted
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    private async Task<string> GenerateUniqueCaseNumberAsync()
    {
        string datePrefix = $"CASE-{DateTime.UtcNow:yyyyMMdd}-";
        string candidate;

        do
        {
            int randomPart = Random.Shared.Next(1000, 10000);
            candidate = $"{datePrefix}{randomPart}";
        }
        while (await _context.Cases.AnyAsync(c => c.CaseNumber == candidate));

        return candidate;
    }

    private async Task<string> WriteCaseFileAsync(CaseDetailsDto caseDetails)
    {
        Directory.CreateDirectory(_casesFolderPath);

        string safeFileName = $"{caseDetails.CaseNumber}.txt";
        string fullPath = Path.Combine(_casesFolderPath, safeFileName);

        var sb = new StringBuilder();
        sb.AppendLine($"رقم القضية: {caseDetails.CaseNumber}");
        sb.AppendLine($"العنوان: {caseDetails.Title}");
        sb.AppendLine($"التصنيف: {caseDetails.CategoryName}");
        sb.AppendLine($"محامي المدعي: {caseDetails.LawyerName} (ID: {caseDetails.LawyerId})");
        if (!string.IsNullOrWhiteSpace(caseDetails.DefendantLawyerName))
        {
            sb.AppendLine($"محامي الدفاع: {caseDetails.DefendantLawyerName} (ID: {caseDetails.DefendantLawyerId})");
        }
        sb.AppendLine($"عدد الجلسات: {caseDetails.CurrentSessionCount}");
        sb.AppendLine($"الحالة: {caseDetails.Status}");
        sb.AppendLine($"تاريخ الإنشاء (UTC): {caseDetails.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine("----------------------------------------");
        sb.AppendLine("الوصف:");
        sb.AppendLine(caseDetails.Description);

        if (!string.IsNullOrWhiteSpace(caseDetails.VerdictText))
        {
            sb.AppendLine("----------------------------------------");
            sb.AppendLine($"الحكم النهائي: {caseDetails.VerdictText}");
            if (caseDetails.DecidedAt.HasValue)
            {
                sb.AppendLine($"تاريخ الحكم (UTC): {caseDetails.DecidedAt.Value:yyyy-MM-dd HH:mm:ss}");
            }
        }

        await File.WriteAllTextAsync(fullPath, sb.ToString(), Encoding.UTF8);
        return fullPath;
    }
}