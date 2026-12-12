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

    public async Task<List<JudgeSummaryDto>> GetRecommendedJudgesAsync(int? categoryId)
    {
        var judgesQuery = _context.Judges
            .AsNoTracking()
            .Include(j => j.SpecialtyCategory)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            judgesQuery = judgesQuery.Where(j => j.SpecialtyCategoryId == categoryId.Value);
        }

        var judges = await judgesQuery.ToListAsync();

        var activeCounts = await _context.CaseCommittees
            .AsNoTracking()
            .Where(cc => cc.Case.Status != CaseStatus.Closed)
            .GroupBy(cc => cc.JudgeId)
            .Select(g => new { JudgeId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.JudgeId, x => x.Count);

        return judges
            .Select(j =>
            {
                int activeCount = activeCounts.GetValueOrDefault(j.JudgeId, 0);
                return new JudgeSummaryDto
                {
                    JudgeId = j.JudgeId,
                    JudgeCode = j.JudgeCode,
                    FullName = j.FullName,
                    IsGeneralJudge = j.IsGeneralJudge,
                    SpecialtyCategoryId = j.SpecialtyCategoryId,
                    SpecialtyName = j.SpecialtyCategory?.CategoryName,
                    ActiveCasesCount = activeCount,
                    WorkloadStatus = activeCount >= 4 ? "مزدحم" : (activeCount >= 2 ? "متوسط" : "متفرغ"),
                    IsAvailable = j.IsAvailable
                };
            })
            .OrderBy(j => j.ActiveCasesCount)
            .ThenBy(j => j.FullName)
            .ToList();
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

        var selectedJudges = await _context.Judges
            .AsNoTracking()
            .Where(j => distinctJudgeIds.Contains(j.JudgeId))
            .ToListAsync();

        if (selectedJudges.Count != distinctJudgeIds.Count)
        {
            return (false, "أحد القضاة المحددين غير موجود في النظام.");
        }

        // التحقق من تطابق اختصاص القاضي مع تصنيف القضية إذا كان محدداً له
        bool hasMismatch = selectedJudges.Any(j => j.SpecialtyCategoryId.HasValue && j.SpecialtyCategoryId.Value != caseEntity.CategoryId);
        if (hasMismatch)
        {
            return (false, "أحد القضاة المختارين لا يتطابق اختصاصه مع تصنيف القضية.");
        }

        var existingJudgeIds = caseEntity.CommitteeMembers
            .Select(m => m.JudgeId)
            .ToHashSet();

        DateTime now = DateTime.UtcNow;

        foreach (var judge in selectedJudges)
        {
            if (!existingJudgeIds.Contains(judge.JudgeId))
            {
                _context.CaseCommittees.Add(new CaseCommittee
                {
                    CaseId = caseId,
                    JudgeId = judge.JudgeId,
                    AssignedAt = now,
                    Notes = null
                });
            }
        }

        caseEntity.ApprovedAt ??= now;
        if (caseEntity.Status == CaseStatus.SubmittedToCourt)
        {
            caseEntity.Status = caseEntity.DefendantLawyerId.HasValue
                ? CaseStatus.UnderReview
                : CaseStatus.PendingDefense;
        }

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<List<AvailableLawyerDto>> GetAvailableLawyersAsync(int? lawyerType)
    {
        var query = _context.Lawyers
            .AsNoTracking()
            .Where(l => l.IsAvailable)
            .AsQueryable();

        if (lawyerType.HasValue && Enum.IsDefined(typeof(LawyerType), lawyerType.Value))
        {
            var typeEnum = (LawyerType)lawyerType.Value;
            query = query.Where(l => l.LawyerType == typeEnum);
        }

        return await query
            .OrderBy(l => l.FullName)
            .Select(l => new AvailableLawyerDto
            {
                LawyerId = l.LawyerId,
                LawyerCode = l.LawyerCode,
                FullName = l.FullName,
                LawyerType = (int)l.LawyerType,
                LawyerTypeName = l.LawyerType == LawyerType.CourtLawyer ? "محامي محكمة" : "محامي حر",
                IsAvailable = l.IsAvailable
            })
            .ToListAsync();
    }

    public async Task<(bool Success, string? ErrorMessage, DefenseRequestDto? Data)> CreateDefenseRequestAsync(int caseId, CreateDefenseRequestDto dto)
    {
        var caseEntity = await _context.Cases.FirstOrDefaultAsync(c => c.CaseId == caseId);
        if (caseEntity is null)
        {
            return (false, "القضية غير موجودة.", null);
        }

        if (caseEntity.Status == CaseStatus.Closed)
        {
            return (false, "القضية مغلقة ولا يمكن تقديم طلب توكيل عليها.", null);
        }

        var lawyer = await _context.Lawyers.FirstOrDefaultAsync(l => l.LawyerId == dto.LawyerId);
        if (lawyer is null)
        {
            return (false, "المحامي غير موجود.", null);
        }

        var request = new DefenseRequest
        {
            CaseId = caseId,
            LawyerId = dto.LawyerId,
            RequestType = DefenseRequestType.FamilyRepresentation,
            Status = DefenseRequestStatus.Pending,
            Notes = dto.ClientNotes,
            CreatedAt = DateTime.UtcNow
        };

        if (caseEntity.Status == CaseStatus.SubmittedToCourt)
        {
            caseEntity.Status = CaseStatus.PendingDefense;
        }

        _context.DefenseRequests.Add(request);
        await _context.SaveChangesAsync();

        return (true, null, new DefenseRequestDto
        {
            Id = request.Id,
            CaseId = request.CaseId,
            LawyerId = request.LawyerId,
            LawyerName = lawyer.FullName,
            RequestType = (int)request.RequestType,
            Status = (int)request.Status,
            CreatedAt = request.CreatedAt
        });
    }

    public async Task<(bool Success, string? ErrorMessage, DefenseRequestDto? Data)> AppointLawyerAsync(int caseId, AppointLawyerDto dto)
    {
        var caseEntity = await _context.Cases.FirstOrDefaultAsync(c => c.CaseId == caseId);
        if (caseEntity is null)
        {
            return (false, "القضية غير موجودة.", null);
        }

        if (caseEntity.Status == CaseStatus.Closed)
        {
            return (false, "لا يمكن انتداب محامٍ لقضية مغلقة.", null);
        }

        var judge = await _context.Judges.AsNoTracking().FirstOrDefaultAsync(j => j.JudgeId == dto.JudgeId);
        if (judge is null)
        {
            return (false, "القاضي غير موجود.", null);
        }

        var lawyer = await _context.Lawyers.FirstOrDefaultAsync(l => l.LawyerId == dto.LawyerId);
        if (lawyer is null)
        {
            return (false, "المحامي غير موجود.", null);
        }

        DateTime now = DateTime.UtcNow;

        var request = new DefenseRequest
        {
            CaseId = caseId,
            LawyerId = dto.LawyerId,
            RequestType = DefenseRequestType.JudgeAppointment,
            Status = DefenseRequestStatus.Pending,
            Notes = $"انتداب من القاضي {judge.FullName}",
            CreatedAt = now
        };

        _context.DefenseRequests.Add(request);

        _context.Notifications.Add(new NotificationItem
        {
            RecipientUserId = lawyer.LawyerId,
            CaseId = caseId,
            Title = "طلب انتداب دفاع جديد",
            Message = $"قام القاضي {judge.FullName} بانتدابك للدفاع عن المدعى عليه في القضية رقم {caseEntity.CaseNumber}.",
            Type = "LawyerAppointment",
            IsRead = false,
            CreatedAt = now
        });

        await _context.SaveChangesAsync();

        return (true, null, new DefenseRequestDto
        {
            Id = request.Id,
            CaseId = request.CaseId,
            LawyerId = request.LawyerId,
            LawyerName = lawyer.FullName,
            RequestType = (int)request.RequestType,
            Status = (int)request.Status,
            CreatedAt = request.CreatedAt
        });
    }

    public async Task<(bool Success, string? ErrorMessage)> RespondToDefenseRequestAsync(int requestId, RespondDefenseRequestDto dto)
    {
        var request = await _context.DefenseRequests
            .Include(r => r.Case)
            .Include(r => r.Lawyer)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request is null)
        {
            return (false, "طلب التوكيل/الانتداب غير موجود.");
        }

        if (request.LawyerId != dto.LawyerId)
        {
            return (false, "هذا الطلب غير مخصص لهذا المحامي.");
        }

        DateTime now = DateTime.UtcNow;
        request.Status = dto.IsAccepted ? DefenseRequestStatus.Accepted : DefenseRequestStatus.Rejected;
        request.RespondedAt = now;

        if (dto.IsAccepted)
        {
            request.Case.DefendantLawyerId = request.LawyerId;
            request.Case.RepresentationSource = request.RequestType == DefenseRequestType.FamilyRepresentation
                ? RepresentationSource.DefendantFamily
                : RepresentationSource.AppointedByJudge;
            request.Case.Status = CaseStatus.UnderReview;
            request.Lawyer.IsAvailable = false;
        }

        var committeeJudgeIds = await _context.CaseCommittees
            .Where(cc => cc.CaseId == request.CaseId)
            .Select(cc => cc.JudgeId)
            .ToListAsync();

        string decisionText = dto.IsAccepted ? "قبول" : "رفض";
        foreach (int judgeId in committeeJudgeIds)
        {
            _context.Notifications.Add(new NotificationItem
            {
                RecipientUserId = judgeId,
                CaseId = request.CaseId,
                Title = $"رد المحامي بالـ {decisionText}",
                Message = $"قام المحامي {request.Lawyer.FullName} بـ {decisionText} تمثيل الدفاع في القضية رقم {request.Case.CaseNumber}. {(dto.ResponseNote ?? string.Empty)}".Trim(),
                Type = "AppointmentResponse",
                IsRead = false,
                CreatedAt = now
            });
        }

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<List<CaseSessionDto>> GetCaseSessionsAsync(int caseId)
    {
        return await _context.CaseSessions
            .AsNoTracking()
            .Where(s => s.CaseId == caseId)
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
            .ToListAsync();
    }

    public async Task<(bool Success, string? ErrorMessage, CaseSessionDto? Session)> ScheduleNextSessionAsync(int caseId, NextSessionRequestDto dto)
    {
        var caseEntity = await _context.Cases
            .Include(c => c.Sessions)
            .FirstOrDefaultAsync(c => c.CaseId == caseId);

        if (caseEntity is null)
        {
            return (false, "القضية غير موجودة.", null);
        }

        if (caseEntity.Status == CaseStatus.Closed)
        {
            return (false, "القضية مغلقة ولا يمكن جدولة جلسات إضافية لها.", null);
        }

        bool hasCompletedVerdictSession = caseEntity.Sessions.Any(s => s.IsVerdictSession && s.IsCompleted);
        if (hasCompletedVerdictSession)
        {
            return (false, "تم عقد جلسة النطق بالحكم مسبقاً ولا يُسمح بإضافة جلسات جديدة.", null);
        }

        bool isMember = await _context.CaseCommittees
            .AsNoTracking()
            .AnyAsync(cc => cc.CaseId == caseId && cc.JudgeId == dto.JudgeId);

        if (!isMember)
        {
            return (false, "القاضي غير معين ضمن لجنة هذه القضية.", null);
        }

        var lastSession = caseEntity.Sessions.OrderByDescending(s => s.SessionNumber).FirstOrDefault();
        if (lastSession is not null && !lastSession.IsCompleted)
        {
            lastSession.IsCompleted = true;
            if (!string.IsNullOrWhiteSpace(dto.CurrentSessionNotes))
            {
                lastSession.Notes = dto.CurrentSessionNotes.Trim();
            }
        }

        int nextNumber = caseEntity.CurrentSessionCount + 1;
        caseEntity.CurrentSessionCount = nextNumber;
        caseEntity.Status = CaseStatus.UnderReview;

        var nextSession = new CaseSession
        {
            CaseId = caseId,
            SessionNumber = nextNumber,
            ScheduledAt = dto.NextSessionDate,
            Notes = dto.CurrentSessionNotes?.Trim(),
            IsVerdictSession = dto.IsVerdictSession,
            IsCompleted = false
        };

        _context.CaseSessions.Add(nextSession);
        await _context.SaveChangesAsync();

        return (true, null, new CaseSessionDto
        {
            Id = nextSession.Id,
            CaseId = nextSession.CaseId,
            SessionNumber = nextSession.SessionNumber,
            ScheduledAt = nextSession.ScheduledAt,
            Notes = nextSession.Notes,
            IsVerdictSession = nextSession.IsVerdictSession,
            IsCompleted = nextSession.IsCompleted
        });
    }

    public async Task<List<NotificationDto>> GetUserNotificationsAsync(int userId)
    {
        return await _context.Notifications
            .AsNoTracking()
            .Where(n => n.RecipientUserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                RecipientUserId = n.RecipientUserId,
                CaseId = n.CaseId,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<bool> MarkNotificationAsReadAsync(int notificationId)
    {
        var notif = await _context.Notifications.FirstOrDefaultAsync(n => n.Id == notificationId);
        if (notif is null)
        {
            return false;
        }

        notif.IsRead = true;
        await _context.SaveChangesAsync();
        return true;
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
            .Include(c => c.Sessions)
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

        var activeVerdictSession = caseEntity.Sessions
            .OrderByDescending(s => s.SessionNumber)
            .FirstOrDefault(s => s.IsVerdictSession && !s.IsCompleted);

        if (activeVerdictSession is not null)
        {
            activeVerdictSession.IsCompleted = true;
        }

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<List<JudgeSummaryDto>> GetAvailableJudgesAsync()
    {
        return await GetRecommendedJudgesAsync(null);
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