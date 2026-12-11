using CourtCase.API.Models;

namespace CourtCase.API.DTOs;

public class CreateCaseDto
{
    public int LawyerId { get; set; }
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool SubmitImmediately { get; set; }
}

public class UpdateCaseDto
{
    public int LawyerId { get; set; }
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool SubmitForReview { get; set; }
}

public class CaseSummaryDto
{
    public int CaseId { get; set; }
    public string CaseNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string LawyerName { get; set; } = string.Empty;
    public int? DefendantLawyerId { get; set; }
    public string? DefendantLawyerName { get; set; }
    public int? RepresentationSource { get; set; } // 1 = Defendant Family, 2 = Appointed by Judge
    public int CurrentSessionCount { get; set; }
    public CaseStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CaseDetailsDto
{
    public int CaseId { get; set; }
    public string CaseNumber { get; set; } = string.Empty;
    public int LawyerId { get; set; }
    public string LawyerName { get; set; } = string.Empty;
    public int? DefendantLawyerId { get; set; }
    public string? DefendantLawyerName { get; set; }
    public int? RepresentationSource { get; set; }
    public int CurrentSessionCount { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CaseStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? VerdictText { get; set; }
    public DateTime? DecidedAt { get; set; }
    public string? ExportedFilePath { get; set; }
    public List<CommitteeMemberDto> CommitteeMembers { get; set; } = new();
    public List<CaseSessionDto> Sessions { get; set; } = new();
}