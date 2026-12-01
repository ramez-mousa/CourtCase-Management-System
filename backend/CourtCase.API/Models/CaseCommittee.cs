namespace CourtCase.API.Models;

public class CaseCommittee
{
    public int CaseId { get; set; } // مفتاح اجنبي مرتبط بالقضية
    public int JudgeId { get; set; } // مفتاح اجنبي مرتبط بالقاضي
    public DateTime AssignedAt { get; set; }
    public string? Notes { get; set; }

    public CaseFile Case { get; set; } = null!;
    public Judge Judge { get; set; } = null!;
}