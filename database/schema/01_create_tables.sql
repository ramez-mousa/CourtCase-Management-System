/*
    PROJECT: CourtCase-Management-System
    DATABASE: CourtCaseDB
    OWNER: Database - Muhammad Ward
    VERSION: v2.0

    Source of truth: the supplied unified programming/API contract & v2.0 plan.
    Creates CourtCaseDB, all contracted tables (v1.0 + v2.0), and constraints.
    It does not drop or overwrite an existing database or table.
*/

USE [master];
GO

IF DB_ID(N'CourtCaseDB') IS NULL
BEGIN
    CREATE DATABASE [CourtCaseDB];
END;
GO

USE [CourtCaseDB];
GO

/* 1. CrimeCategories */

IF OBJECT_ID(N'dbo.CrimeCategories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CrimeCategories
    (
        CategoryId   INT           NOT NULL,
        CategoryName NVARCHAR(100) NOT NULL,

        CONSTRAINT PK_CrimeCategories
            PRIMARY KEY (CategoryId)
    );
END;
GO

/* 2. Lawyers */

IF OBJECT_ID(N'dbo.Lawyers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Lawyers
    (
        LawyerId     INT IDENTITY(1,1) NOT NULL,
        LawyerCode   NVARCHAR(50)      NOT NULL,
        FullName     NVARCHAR(150)     NOT NULL,
        CountryCode  NVARCHAR(10)      NOT NULL,
        PasswordHash NVARCHAR(256)     NOT NULL,
        LawyerType   INT               NOT NULL
            CONSTRAINT DF_Lawyers_LawyerType DEFAULT (1),
        IsAvailable  BIT               NOT NULL
            CONSTRAINT DF_Lawyers_IsAvailable DEFAULT (1),

        CONSTRAINT PK_Lawyers
            PRIMARY KEY (LawyerId),

        CONSTRAINT UQ_Lawyers_LawyerCode
            UNIQUE (LawyerCode)
    );
END;
GO

IF COL_LENGTH(N'dbo.Lawyers', N'LawyerType') IS NULL
BEGIN
    ALTER TABLE dbo.Lawyers
        ADD LawyerType INT NOT NULL
            CONSTRAINT DF_Lawyers_LawyerType DEFAULT (1);
END;
GO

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

IF COL_LENGTH(N'dbo.Lawyers', N'IsAvailable') IS NULL
BEGIN
    ALTER TABLE dbo.Lawyers
        ADD IsAvailable BIT NOT NULL
            CONSTRAINT DF_Lawyers_IsAvailable DEFAULT (1);
END;
GO

/* 3. Judges */

IF OBJECT_ID(N'dbo.Judges', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Judges
    (
        JudgeId             INT IDENTITY(1,1) NOT NULL,
        JudgeCode           NVARCHAR(50)      NOT NULL,
        FullName            NVARCHAR(150)     NOT NULL,
        IsGeneralJudge      BIT               NOT NULL
            CONSTRAINT DF_Judges_IsGeneralJudge DEFAULT (0),
        PasswordHash        NVARCHAR(256)     NOT NULL,
        SpecialtyCategoryId INT               NULL,

        CONSTRAINT PK_Judges
            PRIMARY KEY (JudgeId),

        CONSTRAINT UQ_Judges_JudgeCode
            UNIQUE (JudgeCode)
    );
END;
GO

IF COL_LENGTH(N'dbo.Judges', N'SpecialtyCategoryId') IS NULL
BEGIN
    ALTER TABLE dbo.Judges
        ADD SpecialtyCategoryId INT NULL;
END;
GO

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

/* 4. Cases */

IF OBJECT_ID(N'dbo.Cases', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Cases
    (
        CaseId               INT IDENTITY(1,1) NOT NULL,
        CaseNumber           NVARCHAR(50)      NOT NULL,
        LawyerId             INT               NOT NULL,
        CategoryId           INT               NOT NULL,
        Title                NVARCHAR(200)     NOT NULL,
        Description          NVARCHAR(MAX)     NOT NULL,
        Status               INT               NOT NULL,

        CreatedAt            DATETIME2         NOT NULL
            CONSTRAINT DF_Cases_CreatedAt DEFAULT (GETUTCDATE()),

        ApprovedAt           DATETIME2         NULL,
        ClosedAt             DATETIME2         NULL,
        FinalDecision        NVARCHAR(MAX)     NULL,
        ExportedFilePath     NVARCHAR(500)     NULL,
        DefendantLawyerId    INT               NULL,
        RepresentationSource INT               NULL,
        CurrentSessionCount  INT               NOT NULL
            CONSTRAINT DF_Cases_CurrentSessionCount DEFAULT (0),

        CONSTRAINT PK_Cases
            PRIMARY KEY (CaseId),

        CONSTRAINT UQ_Cases_CaseNumber
            UNIQUE (CaseNumber),

        CONSTRAINT FK_Cases_Lawyers
            FOREIGN KEY (LawyerId)
            REFERENCES dbo.Lawyers (LawyerId),

        CONSTRAINT FK_Cases_CrimeCategories
            FOREIGN KEY (CategoryId)
            REFERENCES dbo.CrimeCategories (CategoryId),

        CONSTRAINT CK_Cases_Status
            CHECK (Status IN (1, 2, 3, 4, 5))
    );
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

IF COL_LENGTH(N'dbo.Cases', N'DefendantLawyerId') IS NULL
BEGIN
    ALTER TABLE dbo.Cases
        ADD DefendantLawyerId INT NULL;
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

IF COL_LENGTH(N'dbo.Cases', N'RepresentationSource') IS NULL
BEGIN
    ALTER TABLE dbo.Cases
        ADD RepresentationSource INT NULL;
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

IF COL_LENGTH(N'dbo.Cases', N'CurrentSessionCount') IS NULL
BEGIN
    ALTER TABLE dbo.Cases
        ADD CurrentSessionCount INT NOT NULL
            CONSTRAINT DF_Cases_CurrentSessionCount DEFAULT (0);
END;
GO

/* 5. CaseCommittee */

IF OBJECT_ID(N'dbo.CaseCommittee', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CaseCommittee
    (
        CaseId     INT           NOT NULL,
        JudgeId    INT           NOT NULL,

        AssignedAt DATETIME2     NOT NULL
            CONSTRAINT DF_CaseCommittee_AssignedAt
            DEFAULT (GETUTCDATE()),

        Notes      NVARCHAR(MAX) NULL,

        CONSTRAINT PK_CaseCommittee
            PRIMARY KEY (CaseId, JudgeId),

        CONSTRAINT FK_CaseCommittee_Cases
            FOREIGN KEY (CaseId)
            REFERENCES dbo.Cases (CaseId),

        CONSTRAINT FK_CaseCommittee_Judges
            FOREIGN KEY (JudgeId)
            REFERENCES dbo.Judges (JudgeId)
    );
END;
GO

/* 6. DefenseRequests */

IF OBJECT_ID(N'dbo.DefenseRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DefenseRequests
    (
        Id           INT IDENTITY(1,1) NOT NULL,
        CaseId       INT               NOT NULL,
        LawyerId     INT               NOT NULL,
        RequestType  INT               NOT NULL,
        Status       INT               NOT NULL
            CONSTRAINT DF_DefenseRequests_Status DEFAULT (1),
        ClientNotes  NVARCHAR(MAX)     NULL,
        ResponseNote NVARCHAR(MAX)     NULL,
        CreatedAt    DATETIME2         NOT NULL
            CONSTRAINT DF_DefenseRequests_CreatedAt DEFAULT (GETUTCDATE()),
        RespondedAt  DATETIME2         NULL,

        CONSTRAINT PK_DefenseRequests
            PRIMARY KEY (Id),

        CONSTRAINT FK_DefenseRequests_Cases
            FOREIGN KEY (CaseId)
            REFERENCES dbo.Cases (CaseId),

        CONSTRAINT FK_DefenseRequests_Lawyers
            FOREIGN KEY (LawyerId)
            REFERENCES dbo.Lawyers (LawyerId),

        CONSTRAINT CK_DefenseRequests_RequestType
            CHECK (RequestType IN (1, 2)),

        CONSTRAINT CK_DefenseRequests_Status
            CHECK (Status IN (1, 2, 3))
    );
END;
GO

/* 7. CaseSessions */

IF OBJECT_ID(N'dbo.CaseSessions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CaseSessions
    (
        Id               INT IDENTITY(1,1) NOT NULL,
        CaseId           INT               NOT NULL,
        SessionNumber    INT               NOT NULL,
        ScheduledAt      DATETIME2         NOT NULL,
        Notes            NVARCHAR(MAX)     NULL,
        IsVerdictSession BIT               NOT NULL
            CONSTRAINT DF_CaseSessions_IsVerdictSession DEFAULT (0),
        IsCompleted      BIT               NOT NULL
            CONSTRAINT DF_CaseSessions_IsCompleted DEFAULT (0),

        CONSTRAINT PK_CaseSessions
            PRIMARY KEY (Id),

        CONSTRAINT UQ_CaseSessions_Case_SessionNumber
            UNIQUE (CaseId, SessionNumber),

        CONSTRAINT FK_CaseSessions_Cases
            FOREIGN KEY (CaseId)
            REFERENCES dbo.Cases (CaseId),

        CONSTRAINT CK_CaseSessions_SessionNumber
            CHECK (SessionNumber >= 1)
    );
END;
GO

/* 8. Notifications */

IF OBJECT_ID(N'dbo.Notifications', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notifications
    (
        Id              INT IDENTITY(1,1) NOT NULL,
        RecipientUserId INT               NOT NULL,
        CaseId          INT               NULL,
        Title           NVARCHAR(200)     NOT NULL,
        Message         NVARCHAR(MAX)     NOT NULL,
        [Type]          INT               NOT NULL,
        IsRead          BIT               NOT NULL
            CONSTRAINT DF_Notifications_IsRead DEFAULT (0),
        CreatedAt       DATETIME2         NOT NULL
            CONSTRAINT DF_Notifications_CreatedAt DEFAULT (GETUTCDATE()),

        CONSTRAINT PK_Notifications
            PRIMARY KEY (Id),

        CONSTRAINT FK_Notifications_Cases
            FOREIGN KEY (CaseId)
            REFERENCES dbo.Cases (CaseId)
    );
END;
GO

/* Verification */

SELECT name AS TableName
FROM sys.tables
WHERE name IN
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
ORDER BY
    CASE name
        WHEN N'CrimeCategories' THEN 1
        WHEN N'Lawyers' THEN 2
        WHEN N'Judges' THEN 3
        WHEN N'Cases' THEN 4
        WHEN N'CaseCommittee' THEN 5
        WHEN N'DefenseRequests' THEN 6
        WHEN N'CaseSessions' THEN 7
        WHEN N'Notifications' THEN 8
    END;
GO