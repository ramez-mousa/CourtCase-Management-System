namespace CourtCase.API.DTOs;

public class AssignCommitteeDto // عند تشكيل لجنة من قِبل القاضي العام لقضية مُرسلة
{
    public int GeneralJudgeId { get; set; }
    public List<int> JudgeIds { get; set; } = new();
}

public class CommitteeMemberDto // لعرض بيانات كل عضو لجنة داخل تفاصيل القضية
{
    public int JudgeId { get; set; }
    public string JudgeCode { get; set; } = string.Empty;
    public string JudgeName { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
    public string? Notes { get; set; }
}

public class AddCommitteeNoteDto // عند إضافة أو تحديث ملاحظة من قِبل قاضي عضو في اللجنة
{
    public int JudgeId { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public class IssueVerdictDto // عند إصدار الحكم النهائي وإغلاق القضية
{
    public int JudgeId { get; set; }
    public string VerdictText { get; set; } = string.Empty;
}

public class JudgeSummaryDto // يعرض قائمة القضاة المتاحين للقاضي العام عند تشكيل اللجنة
{
    public int JudgeId { get; set; }
    public string JudgeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsGeneralJudge { get; set; }
}

public class CrimeCategoryDto // للقوائم المنسدلة في الواجهة مثل: "جنح"، "جنايات"، "مخالفات"، إلخ
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
}