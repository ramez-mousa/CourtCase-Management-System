namespace CourtCase.API.Models;

public enum UserRole
{
    Lawyer = 1,
    GeneralJudge = 2,
    CommitteeJudge = 3
}

public enum CaseCategory
{
    Felonies = 1,          // جنايات
    Misdemeanors = 2,      // جنح
    CivilCommercial = 3,   // مدنية تجارية
    Administrative = 4     // إدارية
}

public enum CaseStatus
{
    Draft = 1,             // مسودة
    SubmittedToCourt = 2,  // مرسلة للمحكمة
    UnderReview = 3,       // قيد النظر
    Closed = 4             // مغلقة / محكومة
}