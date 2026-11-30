namespace CourtCase.API.Models;

public class CaseFile
{
    public int CaseId { get; set; }
    public string CaseNumber { get; set; } = string.Empty;
    public int LawyerId { get; set; }
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CaseStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string? FinalDecision { get; set; }
    public string? ExportedFilePath { get; set; }

    public Lawyer Lawyer { get; set; } = null!;
    public CrimeCategory Category { get; set; } = null!;
    public ICollection<CaseCommittee> CommitteeMembers { get; set; } = new List<CaseCommittee>();
}