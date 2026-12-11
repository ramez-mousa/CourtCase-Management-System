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
    PendingDefense = 3,    // قيد التوكيل / المراجعة
    UnderReview = 4,       // قيد النظر والجلسات
    Closed = 5             // مغلقة / محكومة
}

public enum LawyerType
{
    CourtLawyer = 1,       // محامي محكمة
    PrivateLawyer = 2      // محامي حر من خارج المحكمة
}

public enum RepresentationSource
{
    DefendantFamily = 1,   // توكيل من أهل المدعى عليه
    AppointedByJudge = 2   // انتداب من القاضي
}

public enum DefenseRequestType
{
    FamilyRepresentation = 1, // طلب توكيل مقدم من المحامي عن الأهل
    JudgeAppointment = 2       // طلب انتداب مرسل من القاضي للمحامي
}

public enum DefenseRequestStatus
{
    Pending = 1,           // قيد الانتظار
    Accepted = 2,          // مقبول
    Rejected = 3           // مرفوض
}