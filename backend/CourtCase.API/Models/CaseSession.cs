namespace CourtCase.API.Models;

public class CaseSession
{
    public int Id { get; set; }
    public int CaseId { get; set; }
    public int SessionNumber { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string? Notes { get; set; }
    public bool IsVerdictSession { get; set; }
    public bool IsCompleted { get; set; }

    public CaseFile Case { get; set; } = null!;
}