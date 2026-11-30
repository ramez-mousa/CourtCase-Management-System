
/*
    PROJECT: CourtCase-Management-System
    DATABASE: CourtCaseDB
    OWNER: Database - Muhammad Ward

    Source of truth: the supplied unified programming/API contract.
    This script creates only the five contracted tables.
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

        CONSTRAINT PK_Lawyers
            PRIMARY KEY (LawyerId),

        CONSTRAINT UQ_Lawyers_LawyerCode
            UNIQUE (LawyerCode)
    );
END;
GO

/* 3. Judges */

IF OBJECT_ID(N'dbo.Judges', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Judges
    (
        JudgeId        INT IDENTITY(1,1) NOT NULL,
        JudgeCode      NVARCHAR(50)      NOT NULL,
        FullName       NVARCHAR(150)     NOT NULL,
        IsGeneralJudge BIT               NOT NULL
            CONSTRAINT DF_Judges_IsGeneralJudge DEFAULT (0),
        PasswordHash   NVARCHAR(256)     NOT NULL,

        CONSTRAINT PK_Judges
            PRIMARY KEY (JudgeId),

        CONSTRAINT UQ_Judges_JudgeCode
            UNIQUE (JudgeCode)
    );
END;
GO

/* 4. Cases */

IF OBJECT_ID(N'dbo.Cases', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Cases
    (
        CaseId          INT IDENTITY(1,1) NOT NULL,
        CaseNumber      NVARCHAR(50)      NOT NULL,
        LawyerId        INT               NOT NULL,
        CategoryId      INT               NOT NULL,
        Title           NVARCHAR(200)     NOT NULL,
        Description     NVARCHAR(MAX)     NOT NULL,
        Status          INT               NOT NULL,

        CreatedAt       DATETIME2         NOT NULL
            CONSTRAINT DF_Cases_CreatedAt DEFAULT (GETUTCDATE()),

        ApprovedAt      DATETIME2         NULL,
        ClosedAt        DATETIME2         NULL,
        FinalDecision   NVARCHAR(MAX)     NULL,
        ExportedFilePath NVARCHAR(500)    NULL,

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
            CHECK (Status IN (1, 2, 3, 4))
    );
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

/* Verification */

SELECT name AS TableName
FROM sys.tables
WHERE name IN
(
    N'CrimeCategories',
    N'Lawyers',
    N'Judges',
    N'Cases',
    N'CaseCommittee'
)
ORDER BY
    CASE name
        WHEN N'CrimeCategories' THEN 1
        WHEN N'Lawyers' THEN 2
        WHEN N'Judges' THEN 3
        WHEN N'Cases' THEN 4
        WHEN N'CaseCommittee' THEN 5
    END;
GO
