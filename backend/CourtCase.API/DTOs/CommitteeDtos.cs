namespace CourtCase.API.DTOs;

public class AssignCommitteeDto
{
    public int GeneralJudgeId { get; set; }
    public List<int> JudgeIds { get; set; } = new();
}

public class CommitteeMemberDto
{
    public int JudgeId { get; set; }
    public string JudgeCode { get; set; } = string.Empty;
    public string JudgeName { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
    public string? Notes { get; set; }
}

public class AddCommitteeNoteDto
{
    public int JudgeId { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public class IssueVerdictDto
{
    public int JudgeId { get; set; }
    public string VerdictText { get; set; } = string.Empty;
}

public class JudgeSummaryDto
{
    public int JudgeId { get; set; }
    public string JudgeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsGeneralJudge { get; set; }
    public int? SpecialtyCategoryId { get; set; }
    public string? SpecialtyName { get; set; }
    public int ActiveCasesCount { get; set; }
    public string WorkloadStatus { get; set; } = "متفرغ";
    public bool IsAvailable { get; set; } = true;
}

public class CrimeCategoryDto
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class AvailableLawyerDto
{
    public int LawyerId { get; set; }
    public string LawyerCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int LawyerType { get; set; } // 1 = CourtLawyer, 2 = PrivateLawyer
    public string LawyerTypeName { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}

public class CreateDefenseRequestDto
{
    public int LawyerId { get; set; }
    public int LawyerType { get; set; } // 1 or 2
    public string? ClientNotes { get; set; }
}

public class AppointLawyerDto
{
    public int JudgeId { get; set; }
    public int LawyerId { get; set; }
}

public class RespondDefenseRequestDto
{
    public int LawyerId { get; set; }
    public bool IsAccepted { get; set; }
    public string? ResponseNote { get; set; }
}

public class DefenseRequestDto
{
    public int Id { get; set; }
    public int CaseId { get; set; }
    public int LawyerId { get; set; }
    public string LawyerName { get; set; } = string.Empty;
    public int RequestType { get; set; } // 1 = Family Representation, 2 = Judge Appointment
    public int Status { get; set; } // 1 = Pending, 2 = Accepted, 3 = Rejected
    public DateTime CreatedAt { get; set; }
    public DateTime? RespondedAt { get; set; }
}

public class NextSessionRequestDto
{
    public int JudgeId { get; set; }
    public string? CurrentSessionNotes { get; set; }
    public DateTime NextSessionDate { get; set; }
    public bool IsVerdictSession { get; set; }
}

public class CaseSessionDto
{
    public int Id { get; set; }
    public int CaseId { get; set; }
    public int SessionNumber { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string? Notes { get; set; }
    public bool IsVerdictSession { get; set; }
    public bool IsCompleted { get; set; }
}

public class NotificationDto
{
    public int Id { get; set; }
    public int RecipientUserId { get; set; }
    public int? CaseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}