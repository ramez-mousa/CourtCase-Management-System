namespace CourtCase.API.Models;

public class Judge
{
    public int JudgeId { get; set; }
    public string JudgeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsGeneralJudge { get; set; }
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<CaseCommittee> CommitteeAssignments { get; set; } = new List<CaseCommittee>();
}