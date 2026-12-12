/*
    PROJECT: CourtCase-Management-System
    DATABASE: CourtCaseDB
    OWNER: Database - Muhammad Ward
    VERSION: v2.0 Create Tables & Seed Data (Excluding Deleted Records)
*/

IF DB_ID(N'CourtCaseDB') IS NULL
BEGIN
    CREATE DATABASE [CourtCaseDB];
END;
GO

USE [CourtCaseDB];
GO

SET XACT_ABORT ON;
GO

/* ============================================================================
   1. إنشاء الجداول (Tables)
   ============================================================================ */

IF OBJECT_ID(N'dbo.CrimeCategories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CrimeCategories
    (
        CategoryId   INT           NOT NULL CONSTRAINT PK_CrimeCategories PRIMARY KEY,
        CategoryName NVARCHAR(100) NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.Lawyers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Lawyers
    (
        LawyerId     INT           IDENTITY(1,1) NOT NULL CONSTRAINT PK_Lawyers PRIMARY KEY,
        LawyerCode   NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Lawyers_LawyerCode UNIQUE,
        FullName     NVARCHAR(150) NOT NULL,
        CountryCode  NVARCHAR(10)  NOT NULL CONSTRAINT DF_Lawyers_CountryCode DEFAULT (N'SY'),
        PasswordHash NVARCHAR(256) NOT NULL,
        LawyerType   INT           NOT NULL CONSTRAINT DF_Lawyers_LawyerType DEFAULT (1),
        IsAvailable  BIT           NOT NULL CONSTRAINT DF_Lawyers_IsAvailable DEFAULT (1)
    );
END;
GO

IF OBJECT_ID(N'dbo.Judges', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Judges
    (
        JudgeId             INT           IDENTITY(1,1) NOT NULL CONSTRAINT PK_Judges PRIMARY KEY,
        JudgeCode           NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Judges_JudgeCode UNIQUE,
        FullName            NVARCHAR(150) NOT NULL,
        IsGeneralJudge      BIT           NOT NULL,
        PasswordHash        NVARCHAR(256) NOT NULL,
        SpecialtyCategoryId INT           NULL CONSTRAINT FK_Judges_CrimeCategories
            REFERENCES dbo.CrimeCategories (CategoryId)
    );
END;
GO

IF OBJECT_ID(N'dbo.Cases', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Cases
    (
        CaseId               INT           IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cases PRIMARY KEY,
        CaseNumber           NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Cases_CaseNumber UNIQUE,
        LawyerId             INT           NOT NULL CONSTRAINT FK_Cases_Lawyers
            REFERENCES dbo.Lawyers (LawyerId),
        CategoryId           INT           NOT NULL CONSTRAINT FK_Cases_CrimeCategories
            REFERENCES dbo.CrimeCategories (CategoryId),
        Title                NVARCHAR(200) NOT NULL,
        Description          NVARCHAR(MAX) NULL,
        Status               INT           NOT NULL,
        CreatedAt            DATETIME2     NOT NULL CONSTRAINT DF_Cases_CreatedAt DEFAULT (GETUTCDATE()),
        ApprovedAt           DATETIME2     NULL,
        ClosedAt             DATETIME2     NULL,
        FinalDecision        NVARCHAR(MAX) NULL,
        ExportedFilePath     NVARCHAR(500) NULL,
        DefendantLawyerId    INT           NULL CONSTRAINT FK_Cases_DefendantLawyer
            REFERENCES dbo.Lawyers (LawyerId),
        RepresentationSource INT           NULL,
        CurrentSessionCount  INT           NOT NULL CONSTRAINT DF_Cases_CurrentSessionCount DEFAULT (0)
    );
END;
GO

IF OBJECT_ID(N'dbo.CaseCommittee', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CaseCommittee
    (
        Id      INT           IDENTITY(1,1) NOT NULL CONSTRAINT PK_CaseCommittee PRIMARY KEY,
        CaseId  INT           NOT NULL CONSTRAINT FK_CaseCommittee_Cases
            REFERENCES dbo.Cases (CaseId),
        JudgeId INT           NOT NULL CONSTRAINT FK_CaseCommittee_Judges
            REFERENCES dbo.Judges (JudgeId),
        Notes   NVARCHAR(MAX) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.DefenseRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DefenseRequests
    (
        Id           INT           IDENTITY(1,1) NOT NULL CONSTRAINT PK_DefenseRequests PRIMARY KEY,
        CaseId       INT           NOT NULL CONSTRAINT FK_DefenseRequests_Cases
            REFERENCES dbo.Cases (CaseId),
        LawyerId     INT           NOT NULL CONSTRAINT FK_DefenseRequests_Lawyers
            REFERENCES dbo.Lawyers (LawyerId),
        RequestType  INT           NOT NULL,
        Status       INT           NOT NULL CONSTRAINT DF_DefenseRequests_Status DEFAULT (1),
        ClientNotes  NVARCHAR(MAX) NULL,
        ResponseNote NVARCHAR(MAX) NULL,
        CreatedAt    DATETIME2     NOT NULL CONSTRAINT DF_DefenseRequests_CreatedAt DEFAULT (GETUTCDATE()),
        RespondedAt  DATETIME2     NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.CaseSessions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CaseSessions
    (
        Id               INT           IDENTITY(1,1) NOT NULL CONSTRAINT PK_CaseSessions PRIMARY KEY,
        CaseId           INT           NOT NULL CONSTRAINT FK_CaseSessions_Cases
            REFERENCES dbo.Cases (CaseId),
        SessionNumber    INT           NOT NULL,
        ScheduledAt      DATETIME2     NOT NULL,
        Notes            NVARCHAR(MAX) NULL,
        IsVerdictSession BIT           NOT NULL CONSTRAINT DF_CaseSessions_IsVerdictSession DEFAULT (0),
        IsCompleted      BIT           NOT NULL CONSTRAINT DF_CaseSessions_IsCompleted DEFAULT (0)
    );
END;
GO

IF OBJECT_ID(N'dbo.Notifications', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notifications
    (
        Id              INT           IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notifications PRIMARY KEY,
        RecipientUserId INT           NOT NULL,
        CaseId          INT           NULL CONSTRAINT FK_Notifications_Cases
            REFERENCES dbo.Cases (CaseId),
        Title           NVARCHAR(200) NOT NULL,
        Message         NVARCHAR(MAX) NOT NULL,
        [Type]          INT           NOT NULL,
        IsRead          BIT           NOT NULL CONSTRAINT DF_Notifications_IsRead DEFAULT (0),
        CreatedAt       DATETIME2     NOT NULL CONSTRAINT DF_Notifications_CreatedAt DEFAULT (GETUTCDATE())
    );
END;
GO

/* ============================================================================
   2. إدخال البيانات (Seed Data - بدون البيانات المحذوفة)
   ============================================================================ */

DECLARE @LawyerPasswordHash NVARCHAR(256) =
N'10027cfb20141cc4ad7b3f1af7c359b666f9ea7039d6c8ba214c3f8fb9053406';

DECLARE @GeneralJudgePasswordHash NVARCHAR(256) =
N'c6ce5ac628b24ed47961678136b412081650f136cfcf2a54368af6301cc81b26';

DECLARE @CommitteePasswordHash NVARCHAR(256) =
N'88f5a1b4eac228776d8edd9a3d40657ab6db0857abc8e3939aa5153dd5903add';

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. تصنيفات القضايا (CrimeCategories)
    INSERT INTO dbo.CrimeCategories (CategoryId, CategoryName)
    SELECT V.CategoryId, V.CategoryName
    FROM (VALUES
        (1, N'Felonies'),
        (2, N'Misdemeanors'),
        (3, N'CivilCommercial'),
        (4, N'Administrative')
    ) AS V (CategoryId, CategoryName)
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.CrimeCategories CC
        WHERE CC.CategoryId = V.CategoryId
    );

    -- 2. المحامون (18 محامياً: 101-SY-LW إلى 118-SY-LW بدون المحذوفين)
    INSERT INTO dbo.Lawyers (LawyerCode, FullName, CountryCode, PasswordHash, LawyerType, IsAvailable)
    SELECT V.LawyerCode, V.FullName, V.CountryCode, @LawyerPasswordHash, V.LawyerType, V.IsAvailable
    FROM (VALUES
        (N'101-SY-LW', N'أحمد محمد العلي',        N'SY', 1, 1),
        (N'102-SY-LW', N'خالد محمود الحسن',      N'SY', 2, 1),
        (N'103-SY-LW', N'نور الدين خالد المصري', N'SY', 1, 1),
        (N'104-SY-LW', N'ليلى عمر الشامي',        N'SY', 2, 1),
        (N'105-SY-LW', N'طارق حسام النجار',      N'SY', 1, 0),
        (N'106-SY-LW', N'سارة مازن الكيلاني',    N'SY', 2, 0),
        (N'107-SY-LW', N'رامي عدنان زين الدين',  N'SY', 1, 1),
        (N'108-SY-LW', N'دانية محمود القدسي',    N'SY', 2, 1),
        (N'109-SY-LW', N'هيثم سامي عواد',       N'SY', 1, 1),
        (N'110-SY-LW', N'رشا نبيل الخوري',       N'SY', 2, 1),
        (N'111-SY-LW', N'مجد وليد منصور',        N'SY', 1, 0),
        (N'112-SY-LW', N'نغم فادي سليمان',       N'SY', 2, 1),
        (N'113-SY-LW', N'بشار توفيق حمزة',      N'SY', 1, 1),
        (N'114-SY-LW', N'جنى حسين بركات',        N'SY', 2, 0),
        (N'115-SY-LW', N'كرم أنور شحادة',       N'SY', 1, 1),
        (N'116-SY-LW', N'لمى زياد غانم',        N'SY', 2, 1),
        (N'117-SY-LW', N'وائل حسن صباغ',        N'SY', 1, 1),
        (N'118-SY-LW', N'ميساء عمر ديب',         N'SY', 2, 1)
    ) AS V (LawyerCode, FullName, CountryCode, LawyerType, IsAvailable)
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Lawyers L
        WHERE L.LawyerCode = V.LawyerCode
    );

    -- 3. القضاة (14 قاضياً: 3 قضاة عامين + 11 قاضي لجان)
    INSERT INTO dbo.Judges (JudgeCode, FullName, IsGeneralJudge, PasswordHash, SpecialtyCategoryId)
    SELECT
        V.JudgeCode,
        V.FullName,
        V.IsGeneralJudge,
        CASE WHEN V.IsGeneralJudge = 1 THEN @GeneralJudgePasswordHash ELSE @CommitteePasswordHash END,
        V.SpecialtyCategoryId
    FROM (VALUES
        (N'JDG-01', N'سامر ناصر الأحمد',     1, NULL),
        (N'JDG-02', N'فادي يوسف الخطيب',     0, 1),
        (N'JDG-03', N'مروان إبراهيم الدرويش', 0, 2),
        (N'JDG-04', N'رائد حسن الحسن',       0, 3),
        (N'JDG-05', N'مازن عدنان القاسم',     0, 4),
        (N'JDG-06', N'هالة سعيد العبدالله',   0, 2),
        (N'JDG-07', N'بسام فؤاد الحلبي',     0, 1),
        (N'JDG-08', N'حسان محمد السالم',      1, NULL),
        (N'JDG-09', N'منى إبراهيم الفهد',     1, NULL),
        (N'JDG-10', N'عمر يوسف العلي',       0, 3),
        (N'JDG-11', N'سمر أحمد درويش',       0, 4),
        (N'JDG-12', N'زياد كمال نصر',        0, 1),
        (N'JDG-13', N'رنا علي محمود',        0, 2),
        (N'JDG-14', N'نبيل جورج خوري',       0, 3)
    ) AS V (JudgeCode, FullName, IsGeneralJudge, SpecialtyCategoryId)
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Judges J
        WHERE J.JudgeCode = V.JudgeCode
    );

    -- جلب معرّفات المحامين والقضاة لتفادي أي ربط ثابت خاطئ
    DECLARE @L1  INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'101-SY-LW');
    DECLARE @L2  INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'102-SY-LW');
    DECLARE @L3  INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'103-SY-LW');
    DECLARE @L4  INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'104-SY-LW');
    DECLARE @L7  INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'107-SY-LW');
    DECLARE @L8  INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'108-SY-LW');
    DECLARE @L9  INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'109-SY-LW');
    DECLARE @L10 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'110-SY-LW');
    DECLARE @L12 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'112-SY-LW');
    DECLARE @L13 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'113-SY-LW');
    DECLARE @L15 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'115-SY-LW');
    DECLARE @L16 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'116-SY-LW');
    DECLARE @L17 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'117-SY-LW');
    DECLARE @L18 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'118-SY-LW');

    -- 4. القضايا (22 قضية موزعة على الحالات 1..5)
    INSERT INTO dbo.Cases
    (
        CaseNumber, LawyerId, CategoryId, Title, Description, Status,
        ApprovedAt, ClosedAt, FinalDecision, ExportedFilePath,
        DefendantLawyerId, RepresentationSource, CurrentSessionCount
    )
    SELECT
        V.CaseNumber, V.LawyerId, V.CategoryId, V.Title, V.Description, V.Status,
        V.ApprovedAt, V.ClosedAt, V.FinalDecision, NULL,
        V.DefendantLawyerId, V.RepresentationSource, V.CurrentSessionCount
    FROM (VALUES
        (N'CASE-2026-0001', @L1,  3, N'نزاع عقد توريد معدات طبية', N'دعوى مطالبة بتنفيذ التزامات عقد توريد أجهزة ومستلزمات طبية وتأخر التسليم.', 1, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0002', @L2,  2, N'جنحة اعتداء على أملاك عامة', N'ملف محال للمحكمة بخصوص إضرار بمرافق خدمة عامة والادعاء بالحق المدني.', 2, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0003', @L1,  1, N'جناية تزوير وثائق رسمية', N'ملف جنائي معتمد من القاضي العام وبانتظار تثبيت محامي الدفاع عن المدعى عليه.', 3, DATEADD(DAY, -4, GETUTCDATE()), NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0004', @L3,  2, N'جنحة إخلال بالالتزامات التعاقدية التجارية', N'قضية قيد النظر والجلسات أمام لجنة مختصة مع تعيين محامي دفاع.', 4, DATEADD(DAY, -10, GETUTCDATE()), NULL, NULL, @L4, 1, 2),
        (N'CASE-2026-0005', @L2,  4, N'طعن بقرار إداري حول رخصة تشغيل', N'دعوى إدارية تم الفصل فيها نهائياً بعد استكمال الجلسات وجلسة النطق بالحكم.', 5, DATEADD(DAY, -20, GETUTCDATE()), DATEADD(DAY, -2, GETUTCDATE()), N'قبول الطعن شكلاً وموضوعاً وإلغاء القرار الإداري المطعون فيه مع تضمين الجهة الإدارية الرسوم.', @L1, 2, 2),
        (N'CASE-2026-0006', @L7,  1, N'جناية احتيال مالي عابر للمحافظات', N'مسودة دعوى جنائية قيد استكمال المرفقات والمستندات قبل الإرسال.', 1, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0007', @L8,  3, N'نزاع شراكة في شركة مقاولات', N'مسودة مطالبة بتصفية حصص الشركاء وتوزيع الأرباح التجارية.', 1, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0008', @L9,  4, N'دعوى إبطال قرار نقل وظيفي', N'ملف إداري مرسل للمحكمة بانتظار اعتماد القاضي العام وتشكيل اللجنة.', 2, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0009', @L10, 1, N'جناية اختلاس أموال عامة', N'ملف جنائي محال إلى المحكمة للنظر في وقائع الإخلال بالواجب الوظيفي.', 2, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0010', @L3,  3, N'مطالبة مالية ناتجة عن شيكات مرتجعة', N'دعوى تجارية مرسلة للمحكمة لتحصيل قيمة سندات تجارية مستحقة.', 2, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0011', @L12, 2, N'جنحة إقلاق راحة عامة وتعدٍ لفظي', N'قضية معتمدة بانتظار قبول طلب التوكيل أو الانتداب لمحامي الدفاع.', 3, DATEADD(DAY, -3, GETUTCDATE()), NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0012', @L13, 1, N'جناية سرقة موصوفة داخل منشأة', N'قضية جنائية معتمدة وبانتظار تثبيت محامي الدفاع عن المدعى عليه.', 3, DATEADD(DAY, -5, GETUTCDATE()), NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0013', @L15, 1, N'جناية تزوير سندات ملكية عقارية', N'قضية جنائية قيد الجلسات أمام اللجنة المختصة.', 4, DATEADD(DAY, -12, GETUTCDATE()), NULL, NULL, @L16, 1, 2),
        (N'CASE-2026-0014', @L1,  3, N'نزاع عقد إيجار تجاري طويل الأمد', N'قضية مدنية تجارية قيد النظر مع جلسة قادمة مخصصة للنطق بالحكم.', 4, DATEADD(DAY, -15, GETUTCDATE()), NULL, NULL, @L4, 2, 3),
        (N'CASE-2026-0015', @L7,  4, N'طعن بقرار فرض غرامة بلدية', N'دعوى إدارية قيد الجلسات ومناقشة دفوع الجهة الإدارية.', 4, DATEADD(DAY, -8, GETUTCDATE()), NULL, NULL, @L10, 1, 1),
        (N'CASE-2026-0016', @L8,  2, N'جنحة تسبب بإيذاء غير مقصود', N'قضية جنح قيد المداولة وسماع الشهود.', 4, DATEADD(DAY, -9, GETUTCDATE()), NULL, NULL, @L12, 2, 1),
        (N'CASE-2026-0017', @L9,  3, N'مطالبة بتعويض ضرر مادي في عقد نقل', N'قضية تجارية مغلقة بعد صدور الحكم النهائي.', 5, DATEADD(DAY, -25, GETUTCDATE()), DATEADD(DAY, -4, GETUTCDATE()), N'إلزام المدعى عليه بدفع التعويض المقدر وفق تقرير الخبرة مع الفائدة القانونية.', @L16, 1, 2),
        (N'CASE-2026-0018', @L15, 2, N'جنحة مخالفة أنظمة البناء والترخيص', N'قضية جنح مغلقة نهائياً بعد جلسة النطق بالحكم.', 5, DATEADD(DAY, -22, GETUTCDATE()), DATEADD(DAY, -1, GETUTCDATE()), N'إدانة المدعى عليه وتغريمه بالغرامة المقررة قانوناً وإلزامه بإزالة المخالفة.', @L10, 2, 1),
        (N'CASE-2026-0019', @L13, 1, N'جناية حيازة وترويج مواد محظورة', N'ملف جنائي محال إلى المحكمة بانتظار اعتماد القاضي العام وتشكيل لجنة النظر.', 2, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0020', @L16, 3, N'نزاع محاسبي على حسابات شركة تجارية', N'قضية تجارية معتمدة وبانتظار إتمام إجراءات توكيل أو انتداب محامي الدفاع.', 3, DATEADD(DAY, -2, GETUTCDATE()), NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0021', @L17, 4, N'طعن بقرار استملاك عقار للمنفعة العامة', N'دعوى إدارية قيد الجلسات أمام اللجنة المختصة للنظر في تقدير البدلات والقرار.', 4, DATEADD(DAY, -7, GETUTCDATE()), NULL, NULL, @L18, 2, 1),
        (N'CASE-2026-0022', @L18, 1, N'جناية اختلاس عهدة مالية في مؤسسة', N'قضية جنائية تم الفصل فيها نهائياً بعد استكمال الجلسات والنطق بالحكم.', 5, DATEADD(DAY, -18, GETUTCDATE()), DATEADD(DAY, -1, GETUTCDATE()), N'إدانة المدعى عليه بالجرم المسند إليه والحكم عليه بالعقوبة القانونية وإلزامه برد المبلغ المختلس.', @L12, 1, 2)
    ) AS V (
        CaseNumber, LawyerId, CategoryId, Title, Description, Status,
        ApprovedAt, ClosedAt, FinalDecision, DefendantLawyerId, RepresentationSource, CurrentSessionCount
    )
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Cases C
        WHERE C.CaseNumber = V.CaseNumber
    );

    DECLARE @J2  INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-02');
    DECLARE @J3  INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-03');
    DECLARE @J4  INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-04');
    DECLARE @J5  INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-05');
    DECLARE @J6  INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-06');
    DECLARE @J7  INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-07');
    DECLARE @J10 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-10');
    DECLARE @J11 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-11');
    DECLARE @J12 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-12');
    DECLARE @J13 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-13');
    DECLARE @J14 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-14');

    DECLARE @C3  INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0003');
    DECLARE @C4  INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0004');
    DECLARE @C5  INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0005');
    DECLARE @C11 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0011');
    DECLARE @C12 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0012');
    DECLARE @C13 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0013');
    DECLARE @C14 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0014');
    DECLARE @C15 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0015');
    DECLARE @C16 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0016');
    DECLARE @C17 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0017');
    DECLARE @C18 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0018');
    DECLARE @C20 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0020');
    DECLARE @C21 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0021');
    DECLARE @C22 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0022');

    -- 5. لجان النظر بالقضايا (CaseCommittee)
    INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes)
    SELECT V.CaseId, V.JudgeId, V.Notes
    FROM (VALUES
        (@C4,  @J3,  N'تم الاطلاع على لائحة الدعوى وتحديد مواعيد المرافعة.'),
        (@C4,  @J6,  N'بانتظار تقديم المستندات الداعمة من الطرفين.'),
        (@C5,  @J5,  N'استكمال المداولة وإصدار الحكم النهائي.'),
        (@C13, @J2,  N'مراجعة قيود السجل العقاري والوثائق المبرزة.'),
        (@C13, @J7,  N'مطابقة التواقيع والأختام مع الخبرة الفنية.'),
        (@C13, @J12, N'استكمال سماع إفادات الشهود.'),
        (@C14, @J4,  N'تدقيق بنود عقد الإيجار التجاري والدفعات.'),
        (@C14, @J10, N'تهيئة الملف لجلسة النطق بالحكم.'),
        (@C15, @J5,  N'مراجعة القرار الإداري ومدى التزامه بالاختصاص.'),
        (@C15, @J11, N'دراسة مذكرة رد الجهة الإدارية.'),
        (@C16, @J13, N'استعراض التقرير الطبي الأولي.'),
        (@C17, @J14, N'اعتماد تقرير الخبير وصياغة منطوق الحكم.'),
        (@C18, @J3,  N'إغلاق الملف بعد صدور الحكم النهائي.'),
        (@C21, @J5,  N'الاطلاع على قرار الاستملاك والمخططات التنظيمية.'),
        (@C21, @J11, N'متابعة مذكرات الطرفين قبل تحديد الجلسة القادمة.'),
        (@C22, @J2,  N'تدقيق القيود المالية وتقارير الجرد.'),
        (@C22, @J7,  N'إصدار الحكم النهائي وإغلاق ملف القضية.')
    ) AS V (CaseId, JudgeId, Notes)
    WHERE V.CaseId IS NOT NULL
      AND V.JudgeId IS NOT NULL
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.CaseCommittee CC
          WHERE CC.CaseId = V.CaseId
            AND CC.JudgeId = V.JudgeId
      );

    -- 6. طلبات الدفاع / التوكيل والانتداب (DefenseRequests)
    INSERT INTO dbo.DefenseRequests (CaseId, LawyerId, RequestType, Status, ClientNotes, ResponseNote, RespondedAt)
    SELECT V.CaseId, V.LawyerId, V.RequestType, V.Status, V.ClientNotes, V.ResponseNote, V.RespondedAt
    FROM (VALUES
        (@C3,  @L2,  2, 1, N'انتداب محامٍ للدفاع عن المدعى عليه لعدم وجود محامٍ موكل.', NULL, NULL),
        (@C4,  @L4,  1, 2, N'توكيل من ذوي المدعى عليه.', N'تم قبول التوكيل والبدء بمتابعة الجلسات.', DATEADD(DAY, -8, GETUTCDATE())),
        (@C11, @L4,  1, 1, N'توكيل من ذوي المدعى عليه لمتابعة الدعوى.', NULL, NULL),
        (@C12, @L7,  2, 1, N'انتداب محامٍ من القاضي لضمان تمثيل الدفاع.', NULL, NULL),
        (@C13, @L16, 1, 2, N'توكيل رسمي من المدعى عليه.', N'تم قبول التوكيل.', DATEADD(DAY, -10, GETUTCDATE())),
        (@C14, @L2,  2, 3, N'طلب انتداب أولي.', N'اعتذار عن الانتداب لارتباط بمواعيد أخرى.', DATEADD(DAY, -14, GETUTCDATE())),
        (@C14, @L4,  2, 2, N'انتداب بديل بعد الاعتذار.', N'تم قبول الانتداب.', DATEADD(DAY, -13, GETUTCDATE())),
        (@C20, @L18, 1, 1, N'توكيل من ذوي المدعى عليه لمتابعة النزاع التجاري.', NULL, NULL),
        (@C21, @L18, 2, 2, N'انتداب محامٍ للدفاع في الطعن الإداري.', N'تم قبول الانتداب.', DATEADD(DAY, -6, GETUTCDATE())),
        (@C22, @L12, 1, 2, N'توكيل رسمي من المدعى عليه.', N'تم قبول التوكيل.', DATEADD(DAY, -16, GETUTCDATE()))
    ) AS V (CaseId, LawyerId, RequestType, Status, ClientNotes, ResponseNote, RespondedAt)
    WHERE V.CaseId IS NOT NULL
      AND V.LawyerId IS NOT NULL
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.DefenseRequests DR
          WHERE DR.CaseId = V.CaseId
            AND DR.LawyerId = V.LawyerId
            AND DR.RequestType = V.RequestType
      );

    -- 7. جلسات القضايا (CaseSessions)
    INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
    SELECT V.CaseId, V.SessionNumber, V.ScheduledAt, V.Notes, V.IsVerdictSession, V.IsCompleted
    FROM (VALUES
        (@C4,  1, DATEADD(DAY, -6,  GETUTCDATE()), N'الجلسة الأولى: سماع أقوال المدعي ومحامي الدفاع.', 0, 1),
        (@C4,  2, DATEADD(DAY,  3,  GETUTCDATE()), N'الجلسة الثانية: مناقشة الأدلة وجلسة النطق بالحكم.', 1, 0),
        (@C5,  1, DATEADD(DAY, -12, GETUTCDATE()), N'جلسة استماع أولية.', 0, 1),
        (@C5,  2, DATEADD(DAY, -2,  GETUTCDATE()), N'جلسة النطق بالحكم وإغلاق القضية.', 1, 1),
        (@C13, 1, DATEADD(DAY, -9,  GETUTCDATE()), N'الجلسة الأولى: استجواب الأطراف.', 0, 1),
        (@C13, 2, DATEADD(DAY,  4,  GETUTCDATE()), N'الجلسة الثانية: مرافعة ختامية.', 0, 0),
        (@C14, 1, DATEADD(DAY, -11, GETUTCDATE()), N'الجلسة الأولى: تبادل اللوائح.', 0, 1),
        (@C14, 2, DATEADD(DAY, -5,  GETUTCDATE()), N'الجلسة الثانية: مناقشة الدفوع.', 0, 1),
        (@C14, 3, DATEADD(DAY,  2,  GETUTCDATE()), N'الجلسة الثالثة: جلسة النطق بالحكم.', 1, 0),
        (@C15, 1, DATEADD(DAY,  5,  GETUTCDATE()), N'الجلسة الأولى: نظر الطعن الإداري.', 0, 0),
        (@C16, 1, DATEADD(DAY,  6,  GETUTCDATE()), N'الجلسة الأولى: سماع الأطراف.', 0, 0),
        (@C17, 1, DATEADD(DAY, -15, GETUTCDATE()), N'الجلسة الأولى: تعيين خبير.', 0, 1),
        (@C17, 2, DATEADD(DAY, -4,  GETUTCDATE()), N'الجلسة الثانية: النطق بالحكم وإغلاق القضية.', 1, 1),
        (@C18, 1, DATEADD(DAY, -1,  GETUTCDATE()), N'الجلسة الأولى والأخيرة: النطق بالحكم.', 1, 1),
        (@C21, 1, DATEADD(DAY,  4,  GETUTCDATE()), N'الجلسة الأولى: استعراض مستندات الاستملاك.', 0, 0),
        (@C22, 1, DATEADD(DAY, -10, GETUTCDATE()), N'الجلسة الأولى: سماع الأقوال ومناقشة التقرير المحاسبي.', 0, 1),
        (@C22, 2, DATEADD(DAY, -1,  GETUTCDATE()), N'الجلسة الثانية: النطق بالحكم وإغلاق القضية.', 1, 1)
    ) AS V (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
    WHERE V.CaseId IS NOT NULL
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.CaseSessions CS
          WHERE CS.CaseId = V.CaseId
            AND CS.SessionNumber = V.SessionNumber
      );

    -- 8. الإشعارات (Notifications)
    INSERT INTO dbo.Notifications (RecipientUserId, CaseId, Title, Message, [Type], IsRead)
    SELECT V.RecipientUserId, V.CaseId, V.Title, V.Message, V.[Type], V.IsRead
    FROM (VALUES
        (@L2,  @C3,  N'طلب انتداب دفاع جديد', N'تم انتدابك للدفاع عن المدعى عليه في القضية رقم CASE-2026-0003.', 1, 0),
        (@J3,  @C4,  N'قبول تمثيل الدفاع', N'قبل المحامي التوكيل عن المدعى عليه في القضية رقم CASE-2026-0004.', 2, 0),
        (@L7,  @C12, N'طلب انتداب جديد', N'تم إرسال طلب انتداب دفاع لك في القضية CASE-2026-0012.', 1, 0),
        (@J4,  @C14, N'رد على طلب الانتداب', N'تم قبول الانتداب من قِبل المحامي في القضية CASE-2026-0014.', 2, 1),
        (@J3,  @C11, N'طلب توكيل دفاع جديد', N'قدم محامٍ طلب توكيل عن المدعى عليه في القضية CASE-2026-0011.', 1, 0),
        (@L18, @C20, N'متابعة طلب توكيل', N'تم تسجيل طلب التوكيل المرتبط بالقضية CASE-2026-0020.', 1, 0),
        (@J5,  @C21, N'قبول انتداب محامٍ', N'قبل المحامي المعين مهمة الدفاع في القضية CASE-2026-0021.', 2, 1)
    ) AS V (RecipientUserId, CaseId, Title, Message, [Type], IsRead)
    WHERE V.CaseId IS NOT NULL
      AND V.RecipientUserId IS NOT NULL
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.Notifications N
          WHERE N.RecipientUserId = V.RecipientUserId
            AND N.CaseId = V.CaseId
            AND N.Title = V.Title
      );

    COMMIT TRANSACTION;
    PRINT 'CourtCaseDB tables and current seed data created cleanly without deleted records.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO