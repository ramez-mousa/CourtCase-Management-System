
/*
    PROJECT: CourtCase-Management-System
    DATABASE: CourtCaseDB
    OWNER: Database - Muhammad Ward

    Inserts the four fixed case categories.
    Inserts or updates two lawyers.
    Inserts or updates one general judge and three committee judges.

    Password hashing:
    SHA-256, UTF-8, lowercase hexadecimal.
*/

USE [CourtCaseDB];
GO

IF OBJECT_ID(N'dbo.CrimeCategories', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Lawyers', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Judges', N'U') IS NULL
BEGIN
    THROW 50001,
    'Run database/schema/01_create_tables.sql before this seed script.', 1;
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
       1. Crime Categories
       ========================================== */

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.CrimeCategories
        WHERE CategoryId = 1
    )
    BEGIN
        INSERT INTO dbo.CrimeCategories
            (CategoryId, CategoryName)
        VALUES
            (1, N'Felonies');
    END;

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.CrimeCategories
        WHERE CategoryId = 2
    )
    BEGIN
        INSERT INTO dbo.CrimeCategories
            (CategoryId, CategoryName)
        VALUES
            (2, N'Misdemeanors');
    END;

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.CrimeCategories
        WHERE CategoryId = 3
    )
    BEGIN
        INSERT INTO dbo.CrimeCategories
            (CategoryId, CategoryName)
        VALUES
            (3, N'CivilCommercial');
    END;

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.CrimeCategories
        WHERE CategoryId = 4
    )
    BEGIN
        INSERT INTO dbo.CrimeCategories
            (CategoryId, CategoryName)
        VALUES
            (4, N'Administrative');
    END;


    /* ==========================================
       2. Lawyers
       ========================================== */

    -- Lawyer 1

    IF EXISTS
    (
        SELECT 1 FROM dbo.Lawyers
        WHERE LawyerCode = N'101-SY-LW'
    )
    BEGIN
        UPDATE dbo.Lawyers
        SET
            FullName = N'أحمد محمد العلي',
            CountryCode = N'SY',
            PasswordHash = @LawyerPasswordHash
        WHERE LawyerCode = N'101-SY-LW';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Lawyers
        (
            LawyerCode,
            FullName,
            CountryCode,
            PasswordHash
        )
        VALUES
        (
            N'101-SY-LW',
            N'أحمد محمد العلي',
            N'SY',
            @LawyerPasswordHash
        );
    END;


    -- Lawyer 2

    IF EXISTS
    (
        SELECT 1 FROM dbo.Lawyers
        WHERE LawyerCode = N'102-SY-LW'
    )
    BEGIN
        UPDATE dbo.Lawyers
        SET
            FullName = N'خالد محمود الحسن',
            CountryCode = N'SY',
            PasswordHash = @LawyerPasswordHash
        WHERE LawyerCode = N'102-SY-LW';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Lawyers
        (
            LawyerCode,
            FullName,
            CountryCode,
            PasswordHash
        )
        VALUES
        (
            N'102-SY-LW',
            N'خالد محمود الحسن',
            N'SY',
            @LawyerPasswordHash
        );
    END;


    /* ==========================================
       3. Judges
       ========================================== */

    -- General Judge

    IF EXISTS
    (
        SELECT 1 FROM dbo.Judges
        WHERE JudgeCode = N'JDG-01'
    )
    BEGIN
        UPDATE dbo.Judges
        SET
            FullName = N'سامر ناصر الأحمد',
            IsGeneralJudge = 1,
            PasswordHash = @GeneralJudgePasswordHash
        WHERE JudgeCode = N'JDG-01';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Judges
        (
            JudgeCode,
            FullName,
            IsGeneralJudge,
            PasswordHash
        )
        VALUES
        (
            N'JDG-01',
            N'سامر ناصر الأحمد',
            1,
            @GeneralJudgePasswordHash
        );
    END;


    -- Committee Judge 1

    IF EXISTS
    (
        SELECT 1 FROM dbo.Judges
        WHERE JudgeCode = N'JDG-02'
    )
    BEGIN
        UPDATE dbo.Judges
        SET
            FullName = N'فادي يوسف الخطيب',
            IsGeneralJudge = 0,
            PasswordHash = @CommitteePasswordHash
        WHERE JudgeCode = N'JDG-02';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Judges
        (
            JudgeCode,
            FullName,
            IsGeneralJudge,
            PasswordHash
        )
        VALUES
        (
            N'JDG-02',
            N'فادي يوسف الخطيب',
            0,
            @CommitteePasswordHash
        );
    END;


    -- Committee Judge 2

    IF EXISTS
    (
        SELECT 1 FROM dbo.Judges
        WHERE JudgeCode = N'JDG-03'
    )
    BEGIN
        UPDATE dbo.Judges
        SET
            FullName = N'مروان إبراهيم الدرويش',
            IsGeneralJudge = 0,
            PasswordHash = @CommitteePasswordHash
        WHERE JudgeCode = N'JDG-03';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Judges
        (
            JudgeCode,
            FullName,
            IsGeneralJudge,
            PasswordHash
        )
        VALUES
        (
            N'JDG-03',
            N'مروان إبراهيم الدرويش',
            0,
            @CommitteePasswordHash
        );
    END;


    -- Committee Judge 3

    IF EXISTS
    (
        SELECT 1 FROM dbo.Judges
        WHERE JudgeCode = N'JDG-04'
    )
    BEGIN
        UPDATE dbo.Judges
        SET
            FullName = N'رائد حسن الحسن',
            IsGeneralJudge = 0,
            PasswordHash = @CommitteePasswordHash
        WHERE JudgeCode = N'JDG-04';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Judges
        (
            JudgeCode,
            FullName,
            IsGeneralJudge,
            PasswordHash
        )
        VALUES
        (
            N'JDG-04',
            N'رائد حسن الحسن',
            0,
            @CommitteePasswordHash
        );
    END;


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
   4. Verification
   ========================================== */

SELECT
    CategoryId,
    CategoryName
FROM dbo.CrimeCategories
ORDER BY CategoryId;


SELECT
    LawyerId,
    LawyerCode,
    FullName,
    CountryCode,
    LEN(PasswordHash) AS HashLength
FROM dbo.Lawyers
ORDER BY LawyerId;


SELECT
    JudgeId,
    JudgeCode,
    FullName,
    IsGeneralJudge,
    LEN(PasswordHash) AS HashLength
FROM dbo.Judges
ORDER BY JudgeId;
GO
