namespace CourtCase.API.Models;

public class DefenseRequest
{
    public int Id { get; set; }
    public int CaseId { get; set; }
    public int LawyerId { get; set; }
    public DefenseRequestType RequestType { get; set; }
    public DefenseRequestStatus Status { get; set; } = DefenseRequestStatus.Pending;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? RespondedAt { get; set; }

    public CaseFile Case { get; set; } = null!;
    public Lawyer Lawyer { get; set; } = null!;
}