/*
    PROJECT: CourtCase-Management-System
    DATABASE: CourtCaseDB
    OWNER: Database - Muhammad Ward
    VERSION: v2.0 Constraints Script Only (Excluding Deleted Records)
*/

USE [CourtCaseDB];
GO

SET XACT_ABORT ON;
GO

/* ============================================================================
   1. قيود المفاتيح الأجنبية (FOREIGN KEY Constraints)
   ============================================================================ */

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = N'FK_Judges_CrimeCategories'
      AND parent_object_id = OBJECT_ID(N'dbo.Judges')
)
BEGIN
    ALTER TABLE dbo.Judges
        ADD CONSTRAINT FK_Judges_CrimeCategories
            FOREIGN KEY (SpecialtyCategoryId)
            REFERENCES dbo.CrimeCategories (CategoryId);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = N'FK_Cases_Lawyers'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT FK_Cases_Lawyers
            FOREIGN KEY (LawyerId)
            REFERENCES dbo.Lawyers (LawyerId);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = N'FK_Cases_CrimeCategories'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT FK_Cases_CrimeCategories
            FOREIGN KEY (CategoryId)
            REFERENCES dbo.CrimeCategories (CategoryId);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = N'FK_Cases_DefendantLawyer'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT FK_Cases_DefendantLawyer
            FOREIGN KEY (DefendantLawyerId)
            REFERENCES dbo.Lawyers (LawyerId);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = N'FK_CaseCommittee_Cases'
      AND parent_object_id = OBJECT_ID(N'dbo.CaseCommittee')
)
BEGIN
    ALTER TABLE dbo.CaseCommittee
        ADD CONSTRAINT FK_CaseCommittee_Cases
            FOREIGN KEY (CaseId)
            REFERENCES dbo.Cases (CaseId);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = N'FK_CaseCommittee_Judges'
      AND parent_object_id = OBJECT_ID(N'dbo.CaseCommittee')
)
BEGIN
    ALTER TABLE dbo.CaseCommittee
        ADD CONSTRAINT FK_CaseCommittee_Judges
            FOREIGN KEY (JudgeId)
            REFERENCES dbo.Judges (JudgeId);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = N'FK_DefenseRequests_Cases'
      AND parent_object_id = OBJECT_ID(N'dbo.DefenseRequests')
)
BEGIN
    ALTER TABLE dbo.DefenseRequests
        ADD CONSTRAINT FK_DefenseRequests_Cases
            FOREIGN KEY (CaseId)
            REFERENCES dbo.Cases (CaseId);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = N'FK_DefenseRequests_Lawyers'
      AND parent_object_id = OBJECT_ID(N'dbo.DefenseRequests')
)
BEGIN
    ALTER TABLE dbo.DefenseRequests
        ADD CONSTRAINT FK_DefenseRequests_Lawyers
            FOREIGN KEY (LawyerId)
            REFERENCES dbo.Lawyers (LawyerId);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = N'FK_CaseSessions_Cases'
      AND parent_object_id = OBJECT_ID(N'dbo.CaseSessions')
)
BEGIN
    ALTER TABLE dbo.CaseSessions
        ADD CONSTRAINT FK_CaseSessions_Cases
            FOREIGN KEY (CaseId)
            REFERENCES dbo.Cases (CaseId);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = N'FK_Notifications_Cases'
      AND parent_object_id = OBJECT_ID(N'dbo.Notifications')
)
BEGIN
    ALTER TABLE dbo.Notifications
        ADD CONSTRAINT FK_Notifications_Cases
            FOREIGN KEY (CaseId)
            REFERENCES dbo.Cases (CaseId);
END;
GO

/* ============================================================================
   2. قيود الفرادة (UNIQUE Constraints)
   ============================================================================ */

IF NOT EXISTS
(
    SELECT 1
    FROM sys.key_constraints
    WHERE name = N'UQ_Lawyers_LawyerCode'
      AND parent_object_id = OBJECT_ID(N'dbo.Lawyers')
)
BEGIN
    ALTER TABLE dbo.Lawyers
        ADD CONSTRAINT UQ_Lawyers_LawyerCode
            UNIQUE (LawyerCode);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.key_constraints
    WHERE name = N'UQ_Judges_JudgeCode'
      AND parent_object_id = OBJECT_ID(N'dbo.Judges')
)
BEGIN
    ALTER TABLE dbo.Judges
        ADD CONSTRAINT UQ_Judges_JudgeCode
            UNIQUE (JudgeCode);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.key_constraints
    WHERE name = N'UQ_Cases_CaseNumber'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT UQ_Cases_CaseNumber
            UNIQUE (CaseNumber);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.key_constraints
    WHERE name = N'UQ_CaseSessions_Case_SessionNumber'
      AND parent_object_id = OBJECT_ID(N'dbo.CaseSessions')
)
BEGIN
    ALTER TABLE dbo.CaseSessions
        ADD CONSTRAINT UQ_CaseSessions_Case_SessionNumber
            UNIQUE (CaseId, SessionNumber);
END;
GO

/* ============================================================================
   3. قيود التحقق (CHECK Constraints)
   ============================================================================ */

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Lawyers_LawyerType'
      AND parent_object_id = OBJECT_ID(N'dbo.Lawyers')
)
BEGIN
    ALTER TABLE dbo.Lawyers
        ADD CONSTRAINT CK_Lawyers_LawyerType
            CHECK (LawyerType IN (1, 2));
END;
GO

IF EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Cases_Status'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        DROP CONSTRAINT CK_Cases_Status;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Cases_Status'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT CK_Cases_Status
            CHECK (Status IN (1, 2, 3, 4, 5));
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Cases_RepresentationSource'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT CK_Cases_RepresentationSource
            CHECK (RepresentationSource IS NULL OR RepresentationSource IN (1, 2));
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Cases_CurrentSessionCount'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT CK_Cases_CurrentSessionCount
            CHECK (CurrentSessionCount >= 0);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_DefenseRequests_RequestType'
      AND parent_object_id = OBJECT_ID(N'dbo.DefenseRequests')
)
BEGIN
    ALTER TABLE dbo.DefenseRequests
        ADD CONSTRAINT CK_DefenseRequests_RequestType
            CHECK (RequestType IN (1, 2));
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_DefenseRequests_Status'
      AND parent_object_id = OBJECT_ID(N'dbo.DefenseRequests')
)
BEGIN
    ALTER TABLE dbo.DefenseRequests
        ADD CONSTRAINT CK_DefenseRequests_Status
            CHECK (Status IN (1, 2, 3));
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_CaseSessions_SessionNumber'
      AND parent_object_id = OBJECT_ID(N'dbo.CaseSessions')
)
BEGIN
    ALTER TABLE dbo.CaseSessions
        ADD CONSTRAINT CK_CaseSessions_SessionNumber
            CHECK (SessionNumber >= 1);
END;
GO

/* ============================================================================
   4. قيود القيم الافتراضية (DEFAULT Constraints)
   ============================================================================ */

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Lawyers_CountryCode'
      AND parent_object_id = OBJECT_ID(N'dbo.Lawyers')
)
BEGIN
    ALTER TABLE dbo.Lawyers
        ADD CONSTRAINT DF_Lawyers_CountryCode
            DEFAULT (N'SY') FOR CountryCode;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Lawyers_LawyerType'
      AND parent_object_id = OBJECT_ID(N'dbo.Lawyers')
)
BEGIN
    ALTER TABLE dbo.Lawyers
        ADD CONSTRAINT DF_Lawyers_LawyerType
            DEFAULT (1) FOR LawyerType;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Lawyers_IsAvailable'
      AND parent_object_id = OBJECT_ID(N'dbo.Lawyers')
)
BEGIN
    ALTER TABLE dbo.Lawyers
        ADD CONSTRAINT DF_Lawyers_IsAvailable
            DEFAULT (1) FOR IsAvailable;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Judges_SpecialtyCategoryId'
      AND parent_object_id = OBJECT_ID(N'dbo.Judges')
)
BEGIN
    ALTER TABLE dbo.Judges
        ADD CONSTRAINT DF_Judges_SpecialtyCategoryId
            DEFAULT (1) FOR SpecialtyCategoryId;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Cases_Description'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT DF_Cases_Description
            DEFAULT (N'وصف تفصيلي للقضية قيد المتابعة القانونية.') FOR Description;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Cases_CreatedAt'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT DF_Cases_CreatedAt
            DEFAULT (GETUTCDATE()) FOR CreatedAt;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Cases_ApprovedAt'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT DF_Cases_ApprovedAt
            DEFAULT (GETUTCDATE()) FOR ApprovedAt;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Cases_ClosedAt'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT DF_Cases_ClosedAt
            DEFAULT (GETUTCDATE()) FOR ClosedAt;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Cases_FinalDecision'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT DF_Cases_FinalDecision
            DEFAULT (N'لم يُصدر قرار نهائي بعد.') FOR FinalDecision;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Cases_ExportedFilePath'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT DF_Cases_ExportedFilePath
            DEFAULT (N'exports/cases/default_case_export.pdf') FOR ExportedFilePath;
END;
GO

DECLARE @DefaultLawyerId INT =
(
    SELECT TOP (1) LawyerId
    FROM dbo.Lawyers
    ORDER BY LawyerId ASC
);

IF @DefaultLawyerId IS NOT NULL
   AND NOT EXISTS
   (
       SELECT 1
       FROM sys.default_constraints
       WHERE name = N'DF_Cases_DefendantLawyerId'
         AND parent_object_id = OBJECT_ID(N'dbo.Cases')
   )
BEGIN
    DECLARE @SqlDefLaw NVARCHAR(MAX) =
        N'ALTER TABLE dbo.Cases ADD CONSTRAINT DF_Cases_DefendantLawyerId DEFAULT (' +
        CAST(@DefaultLawyerId AS NVARCHAR(20)) +
        N') FOR DefendantLawyerId;';
    EXEC sys.sp_executesql @SqlDefLaw;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Cases_RepresentationSource'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT DF_Cases_RepresentationSource
            DEFAULT (2) FOR RepresentationSource;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Cases_CurrentSessionCount'
      AND parent_object_id = OBJECT_ID(N'dbo.Cases')
)
BEGIN
    ALTER TABLE dbo.Cases
        ADD CONSTRAINT DF_Cases_CurrentSessionCount
            DEFAULT (0) FOR CurrentSessionCount;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_CaseCommittee_Notes'
      AND parent_object_id = OBJECT_ID(N'dbo.CaseCommittee')
)
BEGIN
    ALTER TABLE dbo.CaseCommittee
        ADD CONSTRAINT DF_CaseCommittee_Notes
            DEFAULT (N'ملاحظات لجنة النظر قيد التدوين.') FOR Notes;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_DefenseRequests_Status'
      AND parent_object_id = OBJECT_ID(N'dbo.DefenseRequests')
)
BEGIN
    ALTER TABLE dbo.DefenseRequests
        ADD CONSTRAINT DF_DefenseRequests_Status
            DEFAULT (1) FOR Status;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_DefenseRequests_ClientNotes'
      AND parent_object_id = OBJECT_ID(N'dbo.DefenseRequests')
)
BEGIN
    ALTER TABLE dbo.DefenseRequests
        ADD CONSTRAINT DF_DefenseRequests_ClientNotes
            DEFAULT (N'طلب تمثيل دفاع مقدم وفق الإجراءات.') FOR ClientNotes;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_DefenseRequests_ResponseNote'
      AND parent_object_id = OBJECT_ID(N'dbo.DefenseRequests')
)
BEGIN
    ALTER TABLE dbo.DefenseRequests
        ADD CONSTRAINT DF_DefenseRequests_ResponseNote
            DEFAULT (N'بانتظار مراجعة الرد وتحديث الحالة.') FOR ResponseNote;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_DefenseRequests_CreatedAt'
      AND parent_object_id = OBJECT_ID(N'dbo.DefenseRequests')
)
BEGIN
    ALTER TABLE dbo.DefenseRequests
        ADD CONSTRAINT DF_DefenseRequests_CreatedAt
            DEFAULT (GETUTCDATE()) FOR CreatedAt;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_DefenseRequests_RespondedAt'
      AND parent_object_id = OBJECT_ID(N'dbo.DefenseRequests')
)
BEGIN
    ALTER TABLE dbo.DefenseRequests
        ADD CONSTRAINT DF_DefenseRequests_RespondedAt
            DEFAULT (GETUTCDATE()) FOR RespondedAt;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_CaseSessions_Notes'
      AND parent_object_id = OBJECT_ID(N'dbo.CaseSessions')
)
BEGIN
    ALTER TABLE dbo.CaseSessions
        ADD CONSTRAINT DF_CaseSessions_Notes
            DEFAULT (N'محضر الجلسة قيد التوثيق.') FOR Notes;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_CaseSessions_IsVerdictSession'
      AND parent_object_id = OBJECT_ID(N'dbo.CaseSessions')
)
BEGIN
    ALTER TABLE dbo.CaseSessions
        ADD CONSTRAINT DF_CaseSessions_IsVerdictSession
            DEFAULT (0) FOR IsVerdictSession;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_CaseSessions_IsCompleted'
      AND parent_object_id = OBJECT_ID(N'dbo.CaseSessions')
)
BEGIN
    ALTER TABLE dbo.CaseSessions
        ADD CONSTRAINT DF_CaseSessions_IsCompleted
            DEFAULT (0) FOR IsCompleted;
END;
GO

DECLARE @DefaultCaseId INT =
(
    SELECT TOP (1) CaseId
    FROM dbo.Cases
    ORDER BY CaseId ASC
);

IF @DefaultCaseId IS NOT NULL
   AND NOT EXISTS
   (
       SELECT 1
       FROM sys.default_constraints
       WHERE name = N'DF_Notifications_CaseId'
         AND parent_object_id = OBJECT_ID(N'dbo.Notifications')
   )
BEGIN
    DECLARE @SqlDefCase NVARCHAR(MAX) =
        N'ALTER TABLE dbo.Notifications ADD CONSTRAINT DF_Notifications_CaseId DEFAULT (' +
        CAST(@DefaultCaseId AS NVARCHAR(20)) +
        N') FOR CaseId;';
    EXEC sys.sp_executesql @SqlDefCase;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Notifications_IsRead'
      AND parent_object_id = OBJECT_ID(N'dbo.Notifications')
)
BEGIN
    ALTER TABLE dbo.Notifications
        ADD CONSTRAINT DF_Notifications_IsRead
            DEFAULT (0) FOR IsRead;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE name = N'DF_Notifications_CreatedAt'
      AND parent_object_id = OBJECT_ID(N'dbo.Notifications')
)
BEGIN
    ALTER TABLE dbo.Notifications
        ADD CONSTRAINT DF_Notifications_CreatedAt
            DEFAULT (GETUTCDATE()) FOR CreatedAt;
END;
GO

PRINT 'All constraints for CourtCaseDB applied cleanly.';
GO