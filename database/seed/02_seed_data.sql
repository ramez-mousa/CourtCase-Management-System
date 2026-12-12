/*
    PROJECT: CourtCase-Management-System
    DATABASE: CourtCaseDB
    OWNER: Database - Muhammad Ward
    VERSION: v2.0

    Inserts the four fixed case categories.
    Inserts or updates 22 lawyers (11 CourtLawyer, 11 PrivateLawyer, mixed availability),
    14 judges (3 General Judges, 11 Committee Judges across all 4 specialties),
    18 cases across all 5 statuses, plus committees, defense requests, sessions,
    and notifications.

    Password hashing:
    SHA-256, UTF-8, lowercase hexadecimal.
*/

USE [CourtCaseDB];
GO

IF OBJECT_ID(N'dbo.CrimeCategories', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Lawyers', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Judges', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Cases', N'U') IS NULL
   OR OBJECT_ID(N'dbo.CaseCommittee', N'U') IS NULL
   OR OBJECT_ID(N'dbo.DefenseRequests', N'U') IS NULL
   OR OBJECT_ID(N'dbo.CaseSessions', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Notifications', N'U') IS NULL
BEGIN
    THROW 50001,
    'Run database/schema/01_create_tables.sql (v2.0) before this seed script.', 1;
END;
GO

SET XACT_ABORT ON;
GO

DECLARE @LawyerPasswordHash NVARCHAR(256) =
N'10027cfb20141cc4ad7b3f1af7c359b666f9ea7039d6c8ba214c3f8fb9053406';

DECLARE @GeneralJudgePasswordHash NVARCHAR(256) =
N'c6ce5ac628b24ed47961678136b412081650f136cfcf2a54368af6301cc81b26';

DECLARE @CommitteePasswordHash NVARCHAR(256) =
N'88f5a1b4eac228776d8edd9a3d40657ab6db0857abc8e3939aa5153dd5903add';

BEGIN TRY

    BEGIN TRANSACTION;

    /* ==========================================
       1. Crime Categories (1..4)
       ========================================== */

    IF NOT EXISTS (SELECT 1 FROM dbo.CrimeCategories WHERE CategoryId = 1)
        INSERT INTO dbo.CrimeCategories (CategoryId, CategoryName) VALUES (1, N'Felonies');

    IF NOT EXISTS (SELECT 1 FROM dbo.CrimeCategories WHERE CategoryId = 2)
        INSERT INTO dbo.CrimeCategories (CategoryId, CategoryName) VALUES (2, N'Misdemeanors');

    IF NOT EXISTS (SELECT 1 FROM dbo.CrimeCategories WHERE CategoryId = 3)
        INSERT INTO dbo.CrimeCategories (CategoryId, CategoryName) VALUES (3, N'CivilCommercial');

    IF NOT EXISTS (SELECT 1 FROM dbo.CrimeCategories WHERE CategoryId = 4)
        INSERT INTO dbo.CrimeCategories (CategoryId, CategoryName) VALUES (4, N'Administrative');

    /* ==========================================
       2. Lawyers (22 Lawyers: 11 Court, 11 Private)
       ========================================== */

    -- Helper upsert via temp table
    DECLARE @LawyersSeed TABLE
    (
        LawyerCode  NVARCHAR(50),
        FullName    NVARCHAR(150),
        CountryCode NVARCHAR(10),
        LawyerType  INT,
        IsAvailable BIT
    );

    INSERT INTO @LawyersSeed (LawyerCode, FullName, CountryCode, LawyerType, IsAvailable)
    VALUES
        (N'101-SY-LW', N'أحمد محمد العلي',         N'SY', 1, 1),
        (N'102-SY-LW', N'خالد محمود الحسن',       N'SY', 2, 1),
        (N'103-SY-LW', N'نور الدين خالد المصري',  N'SY', 1, 1),
        (N'104-SY-LW', N'ليلى عمر الشامي',         N'SY', 2, 1),
        (N'105-SY-LW', N'طارق حسام النجار',       N'SY', 1, 0),
        (N'106-SY-LW', N'سارة مازن الكيلاني',     N'SY', 2, 0),
        (N'107-SY-LW', N'رامي عدنان زين الدين',   N'SY', 1, 1),
        (N'108-SY-LW', N'دانية محمود القدسي',     N'SY', 2, 1),
        (N'109-SY-LW', N'هيثم سامي عواد',        N'SY', 1, 1),
        (N'110-SY-LW', N'رشا نبيل الخوري',        N'SY', 2, 1),
        (N'111-SY-LW', N'مجد وليد منصور',         N'SY', 1, 0),
        (N'112-SY-LW', N'نغم فادي سليمان',        N'SY', 2, 1),
        (N'113-SY-LW', N'بشار توفيق حمزة',       N'SY', 1, 1),
        (N'114-SY-LW', N'جنى حسين بركات',         N'SY', 2, 0),
        (N'115-SY-LW', N'كرم أنور شحادة',        N'SY', 1, 1),
        (N'116-SY-LW', N'لمى زياد غانم',         N'SY', 2, 1),
        (N'117-SY-LW', N'وائل حسن صباغ',         N'SY', 1, 1),
        (N'118-SY-LW', N'ميساء عمر ديب',          N'SY', 2, 1),
        (N'119-SY-LW', N'فراس محمود عثمان',       N'SY', 1, 0),
        (N'120-SY-LW', N'علا يوسف طه',            N'SY', 2, 1),
        (N'121-SY-LW', N'مؤيد خالد حمود',         N'SY', 1, 1),
        (N'122-SY-LW', N'يارا سمير رمضان',        N'SY', 2, 0);

    UPDATE L
    SET
        L.FullName     = S.FullName,
        L.CountryCode  = S.CountryCode,
        L.PasswordHash = @LawyerPasswordHash,
        L.LawyerType   = S.LawyerType,
        L.IsAvailable  = S.IsAvailable
    FROM dbo.Lawyers L
    INNER JOIN @LawyersSeed S
        ON L.LawyerCode = S.LawyerCode;

    INSERT INTO dbo.Lawyers (LawyerCode, FullName, CountryCode, PasswordHash, LawyerType, IsAvailable)
    SELECT
        S.LawyerCode,
        S.FullName,
        S.CountryCode,
        @LawyerPasswordHash,
        S.LawyerType,
        S.IsAvailable
    FROM @LawyersSeed S
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.Lawyers L WHERE L.LawyerCode = S.LawyerCode
    );

    /* ==========================================
       3. Judges (14 Judges: 3 General, 11 Committee)
       ========================================== */

    DECLARE @JudgesSeed TABLE
    (
        JudgeCode           NVARCHAR(50),
        FullName            NVARCHAR(150),
        IsGeneralJudge      BIT,
        SpecialtyCategoryId INT NULL
    );

    INSERT INTO @JudgesSeed (JudgeCode, FullName, IsGeneralJudge, SpecialtyCategoryId)
    VALUES
        (N'JDG-01', N'سامر ناصر الأحمد',      1, NULL),
        (N'JDG-02', N'فادي يوسف الخطيب',      0, 1),
        (N'JDG-03', N'مروان إبراهيم الدرويش',  0, 2),
        (N'JDG-04', N'رائد حسن الحسن',        0, 3),
        (N'JDG-05', N'مازن عدنان القاسم',      0, 4),
        (N'JDG-06', N'هالة سعيد العبدالله',    0, 2),
        (N'JDG-07', N'بسام فؤاد الحلبي',      0, 1),
        (N'JDG-08', N'حسان محمد السالم',       1, NULL),
        (N'JDG-09', N'منى إبراهيم الفهد',      1, NULL),
        (N'JDG-10', N'عمر يوسف العلي',        0, 3),
        (N'JDG-11', N'سمر أحمد درويش',        0, 4),
        (N'JDG-12', N'زياد كمال نصر',         0, 1),
        (N'JDG-13', N'رنا علي محمود',         0, 2),
        (N'JDG-14', N'نبيل جورج خوري',        0, 3);

    UPDATE J
    SET
        J.FullName            = S.FullName,
        J.IsGeneralJudge      = S.IsGeneralJudge,
        J.SpecialtyCategoryId = S.SpecialtyCategoryId,
        J.PasswordHash        = CASE
                                  WHEN S.IsGeneralJudge = 1 THEN @GeneralJudgePasswordHash
                                  ELSE @CommitteePasswordHash
                                END
    FROM dbo.Judges J
    INNER JOIN @JudgesSeed S
        ON J.JudgeCode = S.JudgeCode;

    INSERT INTO dbo.Judges (JudgeCode, FullName, IsGeneralJudge, PasswordHash, SpecialtyCategoryId)
    SELECT
        S.JudgeCode,
        S.FullName,
        S.IsGeneralJudge,
        CASE
            WHEN S.IsGeneralJudge = 1 THEN @GeneralJudgePasswordHash
            ELSE @CommitteePasswordHash
        END,
        S.SpecialtyCategoryId
    FROM @JudgesSeed S
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.Judges J WHERE J.JudgeCode = S.JudgeCode
    );

    /* ==========================================
       4. Cases (18 Cases Across Statuses 1..5)
       ========================================== */

    DECLARE @L1 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'101-SY-LW');
    DECLARE @L2 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'102-SY-LW');
    DECLARE @L3 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'103-SY-LW');
    DECLARE @L4 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'104-SY-LW');
    DECLARE @L7 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'107-SY-LW');
    DECLARE @L8 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'108-SY-LW');
    DECLARE @L9 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'109-SY-LW');
    DECLARE @L10 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'110-SY-LW');
    DECLARE @L12 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'112-SY-LW');
    DECLARE @L13 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'113-SY-LW');
    DECLARE @L15 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'115-SY-LW');
    DECLARE @L16 INT = (SELECT LawyerId FROM dbo.Lawyers WHERE LawyerCode = N'116-SY-LW');

    DECLARE @CasesSeed TABLE
    (
        CaseNumber           NVARCHAR(50),
        LawyerId             INT,
        CategoryId           INT,
        Title                NVARCHAR(200),
        Description          NVARCHAR(MAX),
        Status               INT,
        ApprovedAt           DATETIME2 NULL,
        ClosedAt             DATETIME2 NULL,
        FinalDecision        NVARCHAR(MAX) NULL,
        DefendantLawyerId    INT NULL,
        RepresentationSource INT NULL,
        CurrentSessionCount  INT
    );

    INSERT INTO @CasesSeed
    (
        CaseNumber, LawyerId, CategoryId, Title, Description, Status,
        ApprovedAt, ClosedAt, FinalDecision, DefendantLawyerId, RepresentationSource, CurrentSessionCount
    )
    VALUES
        (N'CASE-2026-0001', @L1,  3, N'نزاع عقد توريد معدات طبية',
         N'دعوى مطالبة بتنفيذ التزامات عقد توريد أجهزة ومستلزمات طبية وتأخر التسليم.',
         1, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0002', @L2,  2, N'جنحة اعتداء على أملاك عامة',
         N'ملف محال للمحكمة بخصوص إضرار بمرافق خدمة عامة والادعاء بالحق المدني.',
         2, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0003', @L1,  1, N'جناية تزوير وثائق رسمية',
         N'ملف جنائي معتمد من القاضي العام وبانتظار تثبيت محامي الدفاع عن المدعى عليه.',
         3, DATEADD(DAY, -4, GETUTCDATE()), NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0004', @L3,  2, N'جنحة إخلال بالالتزامات التعاقدية التجارية',
         N'قضية قيد النظر والجلسات أمام لجنة مختصة مع تعيين محامي دفاع.',
         4, DATEADD(DAY, -10, GETUTCDATE()), NULL, NULL, @L4, 1, 2),
        (N'CASE-2026-0005', @L2,  4, N'طعن بقرار إداري حول رخصة تشغيل',
         N'دعوى إدارية تم الفصل فيها نهائياً بعد استكمال الجلسات وجلسة النطق بالحكم.',
         5, DATEADD(DAY, -20, GETUTCDATE()), DATEADD(DAY, -2, GETUTCDATE()),
         N'قبول الطعن شكلاً وموضوعاً وإلغاء القرار الإداري المطعون فيه مع تضمين الجهة الإدارية الرسوم.',
         @L1, 2, 2),
        (N'CASE-2026-0006', @L7,  1, N'جناية احتيال مالي عابر للمحافظات',
         N'مسودة دعوى جنائية قيد استكمال المرفقات والمستندات قبل الإرسال.',
         1, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0007', @L8,  3, N'نزاع شراكة في شركة مقاولات',
         N'مسودة مطالبة بتصفية حصص الشركاء وتوزيع الأرباح التجارية.',
         1, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0008', @L9,  4, N'دعوى إبطال قرار نقل وظيفي',
         N'ملف إداري مرسل للمحكمة بانتظار اعتماد القاضي العام وتشكيل اللجنة.',
         2, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0009', @L10, 1, N'جناية اختلاس أموال عامة',
         N'ملف جنائي محال إلى المحكمة للنظر في وقائع الإخلال بالواجب الوظيفي.',
         2, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0010', @L3,  3, N'مطالبة مالية ناتجة عن شيكات مرتجعة',
         N'دعوى تجارية مرسلة للمحكمة لتحصيل قيمة سندات تجارية مستحقة.',
         2, NULL, NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0011', @L12, 2, N'جنحة إقلاق راحة عامة وتعدٍ لفظي',
         N'قضية معتمدة بانتظار قبول طلب التوكيل أو الانتداب لمحامي الدفاع.',
         3, DATEADD(DAY, -3, GETUTCDATE()), NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0012', @L13, 1, N'جناية سرقة موصوفة داخل منشأة',
         N'قضية جنائية معتمدة وبانتظار تثبيت محامي الدفاع عن المدعى عليه.',
         3, DATEADD(DAY, -5, GETUTCDATE()), NULL, NULL, NULL, NULL, 0),
        (N'CASE-2026-0013', @L15, 1, N'جناية تزوير سندات ملكية عقارية',
         N'قضية جنائية قيد الجلسات أمام اللجنة المختصة.',
         4, DATEADD(DAY, -12, GETUTCDATE()), NULL, NULL, @L16, 1, 2),
        (N'CASE-2026-0014', @L1,  3, N'نزاع عقد إيجار تجاري طويل الأمد',
         N'قضية مدنية تجارية قيد النظر مع جلسة قادمة مخصصة للنطق بالحكم.',
         4, DATEADD(DAY, -15, GETUTCDATE()), NULL, NULL, @L4, 2, 3),
        (N'CASE-2026-0015', @L7,  4, N'طعن بقرار فرض غرامة بلدية',
         N'دعوى إدارية قيد الجلسات ومناقشة دفوع الجهة الإدارية.',
         4, DATEADD(DAY, -8, GETUTCDATE()), NULL, NULL, @L10, 1, 1),
        (N'CASE-2026-0016', @L8,  2, N'جنحة تسبب بإيذاء غير مقصود',
         N'قضية جنح قيد المداولة وسماع الشهود.',
         4, DATEADD(DAY, -9, GETUTCDATE()), NULL, NULL, @L12, 2, 1),
        (N'CASE-2026-0017', @L9,  3, N'مطالبة بتعويض ضرر مادي في عقد نقل',
         N'قضية تجارية مغلقة بعد صدور الحكم النهائي.',
         5, DATEADD(DAY, -25, GETUTCDATE()), DATEADD(DAY, -4, GETUTCDATE()),
         N'إلزام المدعى عليه بدفع التعويض المقدر وفق تقرير الخبرة مع الفائدة القانونية.',
         @L16, 1, 2),
        (N'CASE-2026-0018', @L15, 2, N'جنحة مخالفة أنظمة البناء والترخيص',
         N'قضية جنح مغلقة نهائياً بعد جلسة النطق بالحكم.',
         5, DATEADD(DAY, -22, GETUTCDATE()), DATEADD(DAY, -1, GETUTCDATE()),
         N'إدانة المدعى عليه وتغريمه بالغرامة المقررة قانوناً وإلزامه بإزالة المخالفة.',
         @L10, 2, 1);

    INSERT INTO dbo.Cases
    (
        CaseNumber, LawyerId, CategoryId, Title, Description, Status,
        ApprovedAt, ClosedAt, FinalDecision, DefendantLawyerId, RepresentationSource, CurrentSessionCount
    )
    SELECT
        S.CaseNumber, S.LawyerId, S.CategoryId, S.Title, S.Description, S.Status,
        S.ApprovedAt, S.ClosedAt, S.FinalDecision, S.DefendantLawyerId, S.RepresentationSource, S.CurrentSessionCount
    FROM @CasesSeed S
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.Cases C WHERE C.CaseNumber = S.CaseNumber
    );

    /* ==========================================
       5. CaseCommittee, DefenseRequests, CaseSessions & Notifications
       ========================================== */

    DECLARE @J2 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-02');
    DECLARE @J3 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-03');
    DECLARE @J4 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-04');
    DECLARE @J5 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-05');
    DECLARE @J6 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-06');
    DECLARE @J7 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-07');
    DECLARE @J10 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-10');
    DECLARE @J11 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-11');
    DECLARE @J12 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-12');
    DECLARE @J13 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-13');
    DECLARE @J14 INT = (SELECT JudgeId FROM dbo.Judges WHERE JudgeCode = N'JDG-14');

    DECLARE @C3 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0003');
    DECLARE @C4 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0004');
    DECLARE @C5 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0005');
    DECLARE @C11 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0011');
    DECLARE @C12 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0012');
    DECLARE @C13 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0013');
    DECLARE @C14 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0014');
    DECLARE @C15 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0015');
    DECLARE @C16 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0016');
    DECLARE @C17 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0017');
    DECLARE @C18 INT = (SELECT CaseId FROM dbo.Cases WHERE CaseNumber = N'CASE-2026-0018');

    -- Committees
    IF @C4 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C4 AND JudgeId = @J3)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C4, @J3, N'تم الاطلاع على لائحة الدعوى وتحديد مواعيد المرافعة.');
    IF @C4 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C4 AND JudgeId = @J6)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C4, @J6, N'بانتظار تقديم المستندات الداعمة من الطرفين.');
    IF @C5 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C5 AND JudgeId = @J5)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C5, @J5, N'استكمال المداولة وإصدار الحكم النهائي.');

    IF @C13 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C13 AND JudgeId = @J2)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C13, @J2, N'مراجعة قيود السجل العقاري والوثائق المبرزة.');
    IF @C13 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C13 AND JudgeId = @J7)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C13, @J7, N'مطابقة التواقيع والأختام مع الخبرة الفنية.');
    IF @C13 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C13 AND JudgeId = @J12)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C13, @J12, N'استكمال سماع إفادات الشهود.');

    IF @C14 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C14 AND JudgeId = @J4)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C14, @J4, N'تدقيق بنود عقد الإيجار التجاري والدفعات.');
    IF @C14 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C14 AND JudgeId = @J10)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C14, @J10, N'تهيئة الملف لجلسة النطق بالحكم.');

    IF @C15 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C15 AND JudgeId = @J5)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C15, @J5, N'مراجعة القرار الإداري ومدى التزامه بالاختصاص.');
    IF @C15 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C15 AND JudgeId = @J11)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C15, @J11, N'دراسة مذكرة رد الجهة الإدارية.');

    IF @C16 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C16 AND JudgeId = @J13)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C16, @J13, N'استعراض التقرير الطبي الأولي.');

    IF @C17 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C17 AND JudgeId = @J14)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C17, @J14, N'اعتماد تقرير الخبير وصياغة منطوق الحكم.');

    IF @C18 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseCommittee WHERE CaseId = @C18 AND JudgeId = @J3)
        INSERT INTO dbo.CaseCommittee (CaseId, JudgeId, Notes) VALUES (@C18, @J3, N'إغلاق الملف بعد صدور الحكم النهائي.');

    -- Defense Requests
    IF @C3 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.DefenseRequests WHERE CaseId = @C3 AND LawyerId = @L2 AND RequestType = 2)
        INSERT INTO dbo.DefenseRequests (CaseId, LawyerId, RequestType, Status, ClientNotes)
        VALUES (@C3, @L2, 2, 1, N'انتداب محامٍ للدفاع عن المدعى عليه لعدم وجود محامٍ موكل.');

    IF @C4 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.DefenseRequests WHERE CaseId = @C4 AND LawyerId = @L4 AND RequestType = 1)
        INSERT INTO dbo.DefenseRequests (CaseId, LawyerId, RequestType, Status, ClientNotes, ResponseNote, RespondedAt)
        VALUES (@C4, @L4, 1, 2, N'توكيل من ذوي المدعى عليه.', N'تم قبول التوكيل والبدء بمتابعة الجلسات.', DATEADD(DAY, -8, GETUTCDATE()));

    IF @C11 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.DefenseRequests WHERE CaseId = @C11 AND LawyerId = @L4 AND RequestType = 1)
        INSERT INTO dbo.DefenseRequests (CaseId, LawyerId, RequestType, Status, ClientNotes)
        VALUES (@C11, @L4, 1, 1, N'توكيل من ذوي المدعى عليه لمتابعة الدعوى.');

    IF @C12 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.DefenseRequests WHERE CaseId = @C12 AND LawyerId = @L7 AND RequestType = 2)
        INSERT INTO dbo.DefenseRequests (CaseId, LawyerId, RequestType, Status, ClientNotes)
        VALUES (@C12, @L7, 2, 1, N'انتداب محامٍ من القاضي لضمان تمثيل الدفاع.');

    IF @C13 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.DefenseRequests WHERE CaseId = @C13 AND LawyerId = @L16 AND RequestType = 1)
        INSERT INTO dbo.DefenseRequests (CaseId, LawyerId, RequestType, Status, ClientNotes, ResponseNote, RespondedAt)
        VALUES (@C13, @L16, 1, 2, N'توكيل رسمي من المدعى عليه.', N'تم قبول التوكيل.', DATEADD(DAY, -10, GETUTCDATE()));

    IF @C14 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.DefenseRequests WHERE CaseId = @C14 AND LawyerId = @L2 AND RequestType = 2)
        INSERT INTO dbo.DefenseRequests (CaseId, LawyerId, RequestType, Status, ClientNotes, ResponseNote, RespondedAt)
        VALUES (@C14, @L2, 2, 3, N'طلب انتداب أولي.', N'اعتذار عن الانتداب لارتباط بمواعيد أخرى.', DATEADD(DAY, -14, GETUTCDATE()));

    IF @C14 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.DefenseRequests WHERE CaseId = @C14 AND LawyerId = @L4 AND RequestType = 2)
        INSERT INTO dbo.DefenseRequests (CaseId, LawyerId, RequestType, Status, ClientNotes, ResponseNote, RespondedAt)
        VALUES (@C14, @L4, 2, 2, N'انتداب بديل بعد الاعتذار.', N'تم قبول الانتداب.', DATEADD(DAY, -13, GETUTCDATE()));

    -- Sessions
    IF @C4 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C4 AND SessionNumber = 1)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C4, 1, DATEADD(DAY, -6, GETUTCDATE()), N'الجلسة الأولى: سماع أقوال المدعي ومحامي الدفاع.', 0, 1);

    IF @C4 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C4 AND SessionNumber = 2)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C4, 2, DATEADD(DAY, 3, GETUTCDATE()), N'الجلسة الثانية: مناقشة الأدلة وجلسة النطق بالحكم.', 1, 0);

    IF @C5 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C5 AND SessionNumber = 1)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C5, 1, DATEADD(DAY, -12, GETUTCDATE()), N'جلسة استماع أولية.', 0, 1);

    IF @C5 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C5 AND SessionNumber = 2)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C5, 2, DATEADD(DAY, -2, GETUTCDATE()), N'جلسة النطق بالحكم وإغلاق القضية.', 1, 1);

    IF @C13 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C13 AND SessionNumber = 1)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C13, 1, DATEADD(DAY, -9, GETUTCDATE()), N'الجلسة الأولى: استجواب الأطراف.', 0, 1);

    IF @C13 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C13 AND SessionNumber = 2)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C13, 2, DATEADD(DAY, 4, GETUTCDATE()), N'الجلسة الثانية: مرافعة ختامية.', 0, 0);

    IF @C14 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C14 AND SessionNumber = 1)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C14, 1, DATEADD(DAY, -11, GETUTCDATE()), N'الجلسة الأولى: تبادل اللوائح.', 0, 1);

    IF @C14 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C14 AND SessionNumber = 2)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C14, 2, DATEADD(DAY, -5, GETUTCDATE()), N'الجلسة الثانية: مناقشة الدفوع.', 0, 1);

    IF @C14 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C14 AND SessionNumber = 3)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C14, 3, DATEADD(DAY, 2, GETUTCDATE()), N'الجلسة الثالثة: جلسة النطق بالحكم.', 1, 0);

    IF @C15 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C15 AND SessionNumber = 1)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C15, 1, DATEADD(DAY, 5, GETUTCDATE()), N'الجلسة الأولى: نظر الطعن الإداري.', 0, 0);

    IF @C16 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C16 AND SessionNumber = 1)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C16, 1, DATEADD(DAY, 6, GETUTCDATE()), N'الجلسة الأولى: سماع الأطراف.', 0, 0);

    IF @C17 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C17 AND SessionNumber = 1)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C17, 1, DATEADD(DAY, -15, GETUTCDATE()), N'الجلسة الأولى: تعيين خبير.', 0, 1);

    IF @C17 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C17 AND SessionNumber = 2)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C17, 2, DATEADD(DAY, -4, GETUTCDATE()), N'الجلسة الثانية: النطق بالحكم وإغلاق القضية.', 1, 1);

    IF @C18 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CaseSessions WHERE CaseId = @C18 AND SessionNumber = 1)
        INSERT INTO dbo.CaseSessions (CaseId, SessionNumber, ScheduledAt, Notes, IsVerdictSession, IsCompleted)
        VALUES (@C18, 1, DATEADD(DAY, -1, GETUTCDATE()), N'الجلسة الأولى والأخيرة: النطق بالحكم.', 1, 1);

    -- Notifications
    IF @C3 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Notifications WHERE RecipientUserId = @L2 AND CaseId = @C3)
        INSERT INTO dbo.Notifications (RecipientUserId, CaseId, Title, Message, [Type], IsRead)
        VALUES (@L2, @C3, N'طلب انتداب دفاع جديد', N'تم انتدابك للدفاع عن المدعى عليه في القضية رقم CASE-2026-0003.', 1, 0);

    IF @C4 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Notifications WHERE RecipientUserId = @J3 AND CaseId = @C4)
        INSERT INTO dbo.Notifications (RecipientUserId, CaseId, Title, Message, [Type], IsRead)
        VALUES (@J3, @C4, N'قبول تمثيل الدفاع', N'قبل المحامي التوكيل عن المدعى عليه في القضية رقم CASE-2026-0004.', 2, 0);

    IF @C12 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Notifications WHERE RecipientUserId = @L7 AND CaseId = @C12)
        INSERT INTO dbo.Notifications (RecipientUserId, CaseId, Title, Message, [Type], IsRead)
        VALUES (@L7, @C12, N'طلب انتداب جديد', N'تم إرسال طلب انتداب دفاع لك في القضية CASE-2026-0012.', 1, 0);

    IF @C14 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Notifications WHERE RecipientUserId = @J4 AND CaseId = @C14 AND Title = N'رد على طلب الانتداب')
        INSERT INTO dbo.Notifications (RecipientUserId, CaseId, Title, Message, [Type], IsRead)
        VALUES (@J4, @C14, N'رد على طلب الانتداب', N'تم قبول الانتداب من قِبل المحامي في القضية CASE-2026-0014.', 2, 1);

    IF @C11 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Notifications WHERE RecipientUserId = @J3 AND CaseId = @C11)
        INSERT INTO dbo.Notifications (RecipientUserId, CaseId, Title, Message, [Type], IsRead)
        VALUES (@J3, @C11, N'طلب توكيل دفاع جديد', N'قدم محامٍ طلب توكيل عن المدعى عليه في القضية CASE-2026-0011.', 1, 0);

    COMMIT TRANSACTION;

    PRINT 'Seed data inserted or updated successfully.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
GO

/* ==========================================
   6. Verification
   ========================================== */

SELECT COUNT(*) AS CrimeCategoriesCount FROM dbo.CrimeCategories;
SELECT COUNT(*) AS LawyersCount FROM dbo.Lawyers;
SELECT COUNT(*) AS JudgesCount FROM dbo.Judges;
SELECT COUNT(*) AS GeneralJudgesCount FROM dbo.Judges WHERE IsGeneralJudge = 1;
SELECT COUNT(*) AS CasesCount FROM dbo.Cases;
SELECT COUNT(*) AS CaseCommitteeCount FROM dbo.CaseCommittee;
SELECT COUNT(*) AS DefenseRequestsCount FROM dbo.DefenseRequests;
SELECT COUNT(*) AS CaseSessionsCount FROM dbo.CaseSessions;
SELECT COUNT(*) AS NotificationsCount FROM dbo.Notifications;
GO