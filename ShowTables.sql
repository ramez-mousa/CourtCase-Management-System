/*
    PROJECT: CourtCase-Management-System
    DATABASE: CourtCaseDB
    OWNER: Database - Muhammad Ward
    VERSION: v2.0

    Displays table list, row counts, and detailed contents of all 8 tables.
*/

USE [CourtCaseDB];
GO

/* 1. Summary of All Tables & Row Counts */
SELECT
    t.name AS TableName,
    SUM(p.rows) AS TotalRows
FROM sys.tables t
INNER JOIN sys.partitions p
    ON t.object_id = p.object_id
WHERE t.name IN
(
    N'CrimeCategories',
    N'Lawyers',
    N'Judges',
    N'Cases',
    N'CaseCommittee',
    N'DefenseRequests',
    N'CaseSessions',
    N'Notifications'
)
  AND p.index_id IN (0, 1)
GROUP BY t.name
ORDER BY
    CASE t.name
        WHEN N'CrimeCategories' THEN 1
        WHEN N'Lawyers'         THEN 2
        WHEN N'Judges'          THEN 3
        WHEN N'Cases'           THEN 4
        WHEN N'CaseCommittee'   THEN 5
        WHEN N'DefenseRequests' THEN 6
        WHEN N'CaseSessions'    THEN 7
        WHEN N'Notifications'   THEN 8
    END;
GO

/* 2. CrimeCategories */
SELECT
    CategoryId,
    CategoryName
FROM dbo.CrimeCategories
ORDER BY CategoryId;
GO

/* 3. Lawyers */
SELECT
    LawyerId,
    LawyerCode,
    FullName,
    CountryCode,
    LawyerType,
    IsAvailable
FROM dbo.Lawyers
ORDER BY LawyerId;
GO

/* 4. Judges */
SELECT
    JudgeId,
    JudgeCode,
    FullName,
    IsGeneralJudge,
    SpecialtyCategoryId
FROM dbo.Judges
ORDER BY JudgeId;
GO

/* 5. Cases */
SELECT
    CaseId,
    CaseNumber,
    LawyerId,
    CategoryId,
    Title,
    Status,
    DefendantLawyerId,
    RepresentationSource,
    CurrentSessionCount,
    CreatedAt,
    ApprovedAt,
    ClosedAt
FROM dbo.Cases
ORDER BY CaseId;
GO

/* 6. CaseCommittee */
SELECT
    CaseId,
    JudgeId,
    AssignedAt,
    Notes
FROM dbo.CaseCommittee
ORDER BY CaseId, JudgeId;
GO

/* 7. DefenseRequests */
SELECT
    Id,
    CaseId,
    LawyerId,
    RequestType,
    Status,
    ClientNotes,
    ResponseNote,
    CreatedAt,
    RespondedAt
FROM dbo.DefenseRequests
ORDER BY Id;
GO

/* 8. CaseSessions */
SELECT
    Id,
    CaseId,
    SessionNumber,
    ScheduledAt,
    IsVerdictSession,
    IsCompleted,
    Notes
FROM dbo.CaseSessions
ORDER BY CaseId, SessionNumber;
GO

/* 9. Notifications */
SELECT
    Id,
    RecipientUserId,
    CaseId,
    Title,
    [Type],
    IsRead,
    CreatedAt,
    Message
FROM dbo.Notifications
ORDER BY Id;
GO