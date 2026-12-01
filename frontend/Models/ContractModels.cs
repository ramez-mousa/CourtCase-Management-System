using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CourtCaseSystem.Frontend.Models
{
    public enum UserRole
    {
        Lawyer = 1,
        GeneralJudge = 2,
        CommitteeJudge = 3
    }

    public enum CaseCategory
    {
        Felonies = 1,
        Misdemeanors = 2,
        CivilCommercial = 3,
        Administrative = 4
    }

    public enum CaseStatus
    {
        Draft = 1,
        SubmittedToCourt = 2,
        UnderReview = 3,
        Closed = 4
    }

    public class LoginRequest
    {
        public string UserCode { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UserSessionDto
    {
        public int UserId { get; set; }
        public string UserCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }

    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CommitteeMemberInfoDto
    {
        public int JudgeId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }

    public class CaseFileDto
    {
        public int CaseId { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public int LawyerId { get; set; }
        public string LawyerName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        [JsonIgnore]
        public CaseCategory Category
        {
            get => Enum.IsDefined(typeof(CaseCategory), CategoryId) ? (CaseCategory)CategoryId : CaseCategory.Felonies;
            set => CategoryId = (int)value;
        }

        [JsonIgnore]
        public string DisplayCategory => !string.IsNullOrWhiteSpace(CategoryName) ? CategoryName : Category.ToString();

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public CaseStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? DecidedAt { get; set; }
        public string? VerdictText { get; set; }
        public string? ExportedFilePath { get; set; }
        public List<CommitteeMemberInfoDto>? CommitteeMembers { get; set; }

        [JsonIgnore]
        public string? FinalDecision
        {
            get => VerdictText;
            set => VerdictText = value;
        }

        [JsonIgnore]
        public DateTime? ClosedAt
        {
            get => DecidedAt;
            set => DecidedAt = value;
        }
    }

    public class CreateCaseRequest
    {
        public int LawyerId { get; set; }
        public int CategoryId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool SubmitImmediately { get; set; } = true;

        [JsonIgnore]
        public CaseCategory Category
        {
            get => (CaseCategory)CategoryId;
            set => CategoryId = (int)value;
        }

        [JsonIgnore]
        public bool IsDraft
        {
            get => !SubmitImmediately;
            set => SubmitImmediately = !value;
        }
    }

    public class UpdateCaseRequest
    {
        public int LawyerId { get; set; }
        public int CategoryId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool SubmitForReview { get; set; } = true;

        [JsonIgnore]
        public CaseCategory Category
        {
            get => (CaseCategory)CategoryId;
            set => CategoryId = (int)value;
        }

        [JsonIgnore]
        public bool SubmitNow
        {
            get => SubmitForReview;
            set => SubmitForReview = value;
        }
    }

    public class JudgeDto
    {
        public int JudgeId { get; set; }
        public string JudgeCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool IsGeneralJudge { get; set; }

        [JsonIgnore]
        public bool IsSelected { get; set; }
    }

    public class ApproveAndAssignCommitteeRequest
    {
        public int GeneralJudgeId { get; set; }
        public List<int> JudgeIds { get; set; } = new();
    }

    public class SaveJudgeNotesRequest
    {
        public int JudgeId { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class SubmitFinalDecisionRequest
    {
        public int JudgeId { get; set; }
        public string VerdictText { get; set; } = string.Empty;

        [JsonIgnore]
        public string FinalDecision
        {
            get => VerdictText;
            set => VerdictText = value;
        }
    }
}