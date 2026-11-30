/*
    PROJECT: CourtCase-Management-System
    DATABASE: CourtCaseDB
    OWNER: Muhammad Ward - Database

    General, data-adaptive database validation tests (not tied to sample identities or fixed row counts).

    Purpose:
      - Validate the contracted schema and constraints.
      - Validate data integrity for every row currently stored.
      - Avoid assumptions about specific lawyer/judge names, codes,
        account counts, case counts, or individual password hash values.

    This script is READ-ONLY. It does not INSERT, UPDATE, DELETE,
    or otherwise modify application data.

    Run against CourtCaseDB after applying the schema and seed scripts.
*/

USE [CourtCaseDB];
GO
SET NOCOUNT ON;

IF DB_NAME() <> N'CourtCaseDB'
    THROW 52000, 'These tests must run against CourtCaseDB.', 1;

DECLARE @Results TABLE
(
    TestNo INT NOT NULL,
    TestName NVARCHAR(160) NOT NULL,
    TestStatus NVARCHAR(10) NOT NULL,
    Details NVARCHAR(600) NOT NULL
);

/*
  T01 - Required application tables
  Confirms that the five tables specified by the database contract exist
  in dbo. Additional tables are allowed and do not cause failure.
*/
INSERT INTO @Results
SELECT 1, N'Required application tables exist',
       CASE WHEN
       (
           SELECT COUNT(*)
           FROM sys.tables AS t
           INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
           WHERE s.name = N'dbo'
             AND t.name IN
             (
                 N'CrimeCategories', N'Lawyers', N'Judges',
                 N'Cases', N'CaseCommittee'
             )
       ) = 5 THEN N'PASS' ELSE N'FAIL' END,
       N'Checks for the five contracted dbo tables. Other tables are permitted.';

/*
  T02 - Required columns and column definitions
  Checks the required columns, SQL data types, byte lengths, NULL settings,
  and IDENTITY settings. Extra columns are permitted; required columns must
  match the contract.
*/
DECLARE @ExpectedColumns TABLE
(
    TableName SYSNAME NOT NULL,
    ColumnName SYSNAME NOT NULL,
    TypeName SYSNAME NOT NULL,
    MaxLength SMALLINT NOT NULL,
    IsNullable BIT NOT NULL,
    IsIdentity BIT NOT NULL,
    PRIMARY KEY (TableName, ColumnName)
);

INSERT INTO @ExpectedColumns
    (TableName, ColumnName, TypeName, MaxLength, IsNullable, IsIdentity)
VALUES
    (N'CrimeCategories', N'CategoryId',       N'int',       4, 0, 0),
    (N'CrimeCategories', N'CategoryName',     N'nvarchar', 200, 0, 0),

    (N'Lawyers', N'LawyerId',                 N'int',       4, 0, 1),
    (N'Lawyers', N'LawyerCode',               N'nvarchar', 100, 0, 0),
    (N'Lawyers', N'FullName',                 N'nvarchar', 300, 0, 0),
    (N'Lawyers', N'CountryCode',              N'nvarchar',  20, 0, 0),
    (N'Lawyers', N'PasswordHash',             N'nvarchar', 512, 0, 0),

    (N'Judges', N'JudgeId',                   N'int',       4, 0, 1),
    (N'Judges', N'JudgeCode',                 N'nvarchar', 100, 0, 0),
    (N'Judges', N'FullName',                  N'nvarchar', 300, 0, 0),
    (N'Judges', N'IsGeneralJudge',            N'bit',       1, 0, 0),
    (N'Judges', N'PasswordHash',              N'nvarchar', 512, 0, 0),

    (N'Cases', N'CaseId',                     N'int',       4, 0, 1),
    (N'Cases', N'CaseNumber',                 N'nvarchar', 100, 0, 0),
    (N'Cases', N'LawyerId',                   N'int',       4, 0, 0),
    (N'Cases', N'CategoryId',                 N'int',       4, 0, 0),
    (N'Cases', N'Title',                      N'nvarchar', 400, 0, 0),
    (N'Cases', N'Description',                N'nvarchar', -1, 0, 0),
    (N'Cases', N'Status',                     N'int',       4, 0, 0),
    (N'Cases', N'CreatedAt',                  N'datetime2', 8, 0, 0),
    (N'Cases', N'ApprovedAt',                 N'datetime2', 8, 1, 0),
    (N'Cases', N'ClosedAt',                   N'datetime2', 8, 1, 0),
    (N'Cases', N'FinalDecision',              N'nvarchar', -1, 1, 0),
    (N'Cases', N'ExportedFilePath',            N'nvarchar', 1000, 1, 0),

    (N'CaseCommittee', N'CaseId',             N'int',       4, 0, 0),
    (N'CaseCommittee', N'JudgeId',            N'int',       4, 0, 0),
    (N'CaseCommittee', N'AssignedAt',         N'datetime2', 8, 0, 0),
    (N'CaseCommittee', N'Notes',              N'nvarchar', -1, 1, 0);

DECLARE @ColumnMismatches INT;

SELECT @ColumnMismatches = COUNT(*)
FROM @ExpectedColumns AS e
LEFT JOIN sys.schemas AS s
    ON s.name = N'dbo'
LEFT JOIN sys.tables AS t
    ON t.schema_id = s.schema_id
   AND t.name = e.TableName
LEFT JOIN sys.columns AS c
    ON c.object_id = t.object_id
   AND c.name = e.ColumnName
LEFT JOIN sys.types AS ty
    ON ty.user_type_id = c.user_type_id
WHERE c.column_id IS NULL
   OR ty.name <> e.TypeName
   OR c.max_length <> e.MaxLength
   OR c.is_nullable <> e.IsNullable
   OR c.is_identity <> e.IsIdentity;

INSERT INTO @Results
VALUES
(
    2,
    N'Required columns match the contract',
    CASE WHEN @ColumnMismatches = 0 THEN N'PASS' ELSE N'FAIL' END,
    CONCAT(@ColumnMismatches,
           N' required column definition(s) are missing or differ in type, length, nullability, or IDENTITY setting.')
);

/*
  T03 - Primary keys
  Verifies the required primary-key columns and their order for all five
  application tables. It does not depend on the generated constraint names.
*/
DECLARE @ExpectedPK TABLE
(
    TableName SYSNAME NOT NULL,
    KeyOrdinal INT NOT NULL,
    ColumnName SYSNAME NOT NULL,
    PRIMARY KEY (TableName, KeyOrdinal)
);

INSERT INTO @ExpectedPK (TableName, KeyOrdinal, ColumnName)
VALUES
    (N'CrimeCategories', 1, N'CategoryId'),
    (N'Lawyers', 1, N'LawyerId'),
    (N'Judges', 1, N'JudgeId'),
    (N'Cases', 1, N'CaseId'),
    (N'CaseCommittee', 1, N'CaseId'),
    (N'CaseCommittee', 2, N'JudgeId');

DECLARE @PKFailures INT;

SELECT @PKFailures = COUNT(*)
FROM (SELECT DISTINCT TableName FROM @ExpectedPK) AS et
WHERE NOT EXISTS
(
    SELECT 1
    FROM sys.tables AS t
    INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
    INNER JOIN sys.key_constraints AS kc
        ON kc.parent_object_id = t.object_id AND kc.type = N'PK'
    WHERE s.name = N'dbo'
      AND t.name = et.TableName
      AND
      (
          SELECT COUNT(*)
          FROM sys.index_columns AS ic
          WHERE ic.object_id = t.object_id
            AND ic.index_id = kc.unique_index_id
            AND ic.key_ordinal > 0
      ) =
      (
          SELECT COUNT(*) FROM @ExpectedPK AS ep
          WHERE ep.TableName = et.TableName
      )
      AND NOT EXISTS
      (
          SELECT 1
          FROM @ExpectedPK AS ep
          WHERE ep.TableName = et.TableName
            AND NOT EXISTS
            (
                SELECT 1
                FROM sys.index_columns AS ic
                INNER JOIN sys.columns AS c
                    ON c.object_id = ic.object_id
                   AND c.column_id = ic.column_id
                WHERE ic.object_id = t.object_id
                  AND ic.index_id = kc.unique_index_id
                  AND ic.key_ordinal = ep.KeyOrdinal
                  AND c.name = ep.ColumnName
            )
      )
);

INSERT INTO @Results
VALUES
(
    3,
    N'Primary keys match the required columns and order',
    CASE WHEN @PKFailures = 0 THEN N'PASS' ELSE N'FAIL' END,
    CONCAT(@PKFailures, N' table(s) have a missing or incorrectly defined primary key.')
);

/*
  T04 - Unique keys
  Confirms unique, unfiltered, single-column keys for LawyerCode, JudgeCode,
  and CaseNumber. The test does not assume any specific account values.
*/
DECLARE @ExpectedUnique TABLE
(
    TableName SYSNAME NOT NULL,
    ColumnName SYSNAME NOT NULL,
    PRIMARY KEY (TableName, ColumnName)
);

INSERT INTO @ExpectedUnique (TableName, ColumnName)
VALUES
    (N'Lawyers', N'LawyerCode'),
    (N'Judges', N'JudgeCode'),
    (N'Cases', N'CaseNumber');

DECLARE @UniqueFailures INT;

SELECT @UniqueFailures = COUNT(*)
FROM @ExpectedUnique AS eu
WHERE NOT EXISTS
(
    SELECT 1
    FROM sys.tables AS t
    INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
    INNER JOIN sys.indexes AS i
        ON i.object_id = t.object_id
       AND i.is_unique = 1
       AND i.is_primary_key = 0
       AND i.is_disabled = 0
       AND i.has_filter = 0
    INNER JOIN sys.index_columns AS ic
        ON ic.object_id = i.object_id
       AND ic.index_id = i.index_id
       AND ic.key_ordinal = 1
    INNER JOIN sys.columns AS c
        ON c.object_id = ic.object_id
       AND c.column_id = ic.column_id
    WHERE s.name = N'dbo'
      AND t.name = eu.TableName
      AND c.name = eu.ColumnName
      AND
      (
          SELECT COUNT(*)
          FROM sys.index_columns AS all_ic
          WHERE all_ic.object_id = i.object_id
            AND all_ic.index_id = i.index_id
            AND all_ic.key_ordinal > 0
      ) = 1
);

INSERT INTO @Results
VALUES
(
    4,
    N'Required unique keys exist',
    CASE WHEN @UniqueFailures = 0 THEN N'PASS' ELSE N'FAIL' END,
    CONCAT(@UniqueFailures, N' required unique key(s) are missing or incorrectly defined.')
);

/*
  T05 - Foreign keys
  Verifies the four required parent-child column mappings and confirms
  that each foreign key is enabled and trusted by SQL Server.
*/
DECLARE @ExpectedFK TABLE
(
    ExpectedFKId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ChildTable SYSNAME NOT NULL,
    ChildColumn SYSNAME NOT NULL,
    ParentTable SYSNAME NOT NULL,
    ParentColumn SYSNAME NOT NULL
);

INSERT INTO @ExpectedFK
    (ChildTable, ChildColumn, ParentTable, ParentColumn)
VALUES
    (N'Cases', N'LawyerId', N'Lawyers', N'LawyerId'),
    (N'Cases', N'CategoryId', N'CrimeCategories', N'CategoryId'),
    (N'CaseCommittee', N'CaseId', N'Cases', N'CaseId'),
    (N'CaseCommittee', N'JudgeId', N'Judges', N'JudgeId');

DECLARE @FKFailures INT;

SELECT @FKFailures = COUNT(*)
FROM @ExpectedFK AS e
WHERE NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys AS fk
    INNER JOIN sys.foreign_key_columns AS fkc
        ON fkc.constraint_object_id = fk.object_id
    INNER JOIN sys.tables AS child_table
        ON child_table.object_id = fk.parent_object_id
    INNER JOIN sys.schemas AS child_schema
        ON child_schema.schema_id = child_table.schema_id
    INNER JOIN sys.columns AS child_column
        ON child_column.object_id = fkc.parent_object_id
       AND child_column.column_id = fkc.parent_column_id
    INNER JOIN sys.tables AS parent_table
        ON parent_table.object_id = fk.referenced_object_id
    INNER JOIN sys.schemas AS parent_schema
        ON parent_schema.schema_id = parent_table.schema_id
    INNER JOIN sys.columns AS parent_column
        ON parent_column.object_id = fkc.referenced_object_id
       AND parent_column.column_id = fkc.referenced_column_id
    WHERE child_schema.name = N'dbo'
      AND child_table.name = e.ChildTable
      AND child_column.name = e.ChildColumn
      AND parent_schema.name = N'dbo'
      AND parent_table.name = e.ParentTable
      AND parent_column.name = e.ParentColumn
      AND fk.is_disabled = 0
      AND fk.is_not_trusted = 0
      AND fkc.constraint_column_id = 1
      AND (SELECT COUNT(*) FROM sys.foreign_key_columns AS x
           WHERE x.constraint_object_id = fk.object_id) = 1
);

INSERT INTO @Results
VALUES
(
    5,
    N'Foreign keys match the required relationships',
    CASE WHEN @FKFailures = 0 THEN N'PASS' ELSE N'FAIL' END,
    CONCAT(@FKFailures, N' required foreign-key relationship(s) are missing, disabled, untrusted, or incorrectly mapped.')
);

/*
  T06 - Case status CHECK constraint
  Confirms that an enabled and trusted CHECK constraint on dbo.Cases
  references Status and contains all four contract status values. The test
  does not depend on the constraint's generated/name label. T14 separately
  validates every stored case row against the allowed values.
*/
INSERT INTO @Results
SELECT 6, N'Case status CHECK constraint is enabled and trusted',
       CASE WHEN EXISTS
       (
           SELECT 1
           FROM sys.check_constraints AS cc
           INNER JOIN sys.tables AS t ON t.object_id = cc.parent_object_id
           INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
           WHERE s.name = N'dbo'
             AND t.name = N'Cases'
             AND cc.is_disabled = 0
             AND cc.is_not_trusted = 0
             AND cc.definition LIKE N'%Status%'
             AND cc.definition LIKE N'%1%'
             AND cc.definition LIKE N'%2%'
             AND cc.definition LIKE N'%3%'
             AND cc.definition LIKE N'%4%'
       ) THEN N'PASS' ELSE N'FAIL' END,
       N'Checks for a trusted Status CHECK constraint containing values 1, 2, 3, and 4, regardless of its name.';

/*
  T07 - ExportedFilePath definition
  Confirms the formally agreed NVARCHAR(500) NULL definition.
*/
INSERT INTO @Results
SELECT 7, N'ExportedFilePath has the contracted definition',
       CASE WHEN EXISTS
       (
           SELECT 1
           FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_SCHEMA = N'dbo'
             AND TABLE_NAME = N'Cases'
             AND COLUMN_NAME = N'ExportedFilePath'
             AND DATA_TYPE = N'nvarchar'
             AND CHARACTER_MAXIMUM_LENGTH = 500
             AND IS_NULLABLE = N'YES'
       ) THEN N'PASS' ELSE N'FAIL' END,
       N'Expected dbo.Cases.ExportedFilePath NVARCHAR(500) NULL.';

/*
  T08 - FinalDecision definition
  Confirms that FinalDecision is NVARCHAR(MAX) NULL.
*/
INSERT INTO @Results
SELECT 8, N'FinalDecision has the contracted definition',
       CASE WHEN EXISTS
       (
           SELECT 1
           FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_SCHEMA = N'dbo'
             AND TABLE_NAME = N'Cases'
             AND COLUMN_NAME = N'FinalDecision'
             AND DATA_TYPE = N'nvarchar'
             AND CHARACTER_MAXIMUM_LENGTH = -1
             AND IS_NULLABLE = N'YES'
       ) THEN N'PASS' ELSE N'FAIL' END,
       N'Expected dbo.Cases.FinalDecision NVARCHAR(MAX) NULL.';

/*
  T09 - Default constraints
  Verifies the required defaults on IsGeneralJudge, CreatedAt, and AssignedAt.
  The check normalizes brackets, spaces, and parentheses before comparing values.
*/
DECLARE @DefaultFailures INT = 0;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints AS dc
    INNER JOIN sys.tables AS t ON t.object_id = dc.parent_object_id
    INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
    INNER JOIN sys.columns AS c
        ON c.object_id = dc.parent_object_id
       AND c.column_id = dc.parent_column_id
    WHERE s.name = N'dbo' AND t.name = N'Judges'
      AND c.name = N'IsGeneralJudge'
      AND LOWER(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(dc.definition, N' ', N''), N'(', N''), N')', N''), N'[', N''), N']', N'')) = N'0'
)
    SET @DefaultFailures += 1;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints AS dc
    INNER JOIN sys.tables AS t ON t.object_id = dc.parent_object_id
    INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
    INNER JOIN sys.columns AS c
        ON c.object_id = dc.parent_object_id
       AND c.column_id = dc.parent_column_id
    WHERE s.name = N'dbo' AND t.name = N'Cases'
      AND c.name = N'CreatedAt'
      AND LOWER(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(dc.definition, N' ', N''), N'(', N''), N')', N''), N'[', N''), N']', N'')) = N'getutcdate'
)
    SET @DefaultFailures += 1;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints AS dc
    INNER JOIN sys.tables AS t ON t.object_id = dc.parent_object_id
    INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
    INNER JOIN sys.columns AS c
        ON c.object_id = dc.parent_object_id
       AND c.column_id = dc.parent_column_id
    WHERE s.name = N'dbo' AND t.name = N'CaseCommittee'
      AND c.name = N'AssignedAt'
      AND LOWER(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(dc.definition, N' ', N''), N'(', N''), N')', N''), N'[', N''), N']', N'')) = N'getutcdate'
)
    SET @DefaultFailures += 1;

INSERT INTO @Results
VALUES
(
    9,
    N'Required default constraints exist',
    CASE WHEN @DefaultFailures = 0 THEN N'PASS' ELSE N'FAIL' END,
    CONCAT(@DefaultFailures, N' required default constraint(s) are missing or have an unexpected expression.')
);

/*
  T10 - Fixed case categories
  This is intentionally reference-data-specific, not account-data-specific:
  the contract requires exactly these four fixed category IDs and names.
*/
DECLARE @ExpectedCategories TABLE
(
    CategoryId INT NOT NULL PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
);

INSERT INTO @ExpectedCategories (CategoryId, CategoryName)
VALUES
    (1, N'Felonies'),
    (2, N'Misdemeanors'),
    (3, N'CivilCommercial'),
    (4, N'Administrative');

INSERT INTO @Results
SELECT 10, N'Fixed case categories match the contract',
       CASE WHEN (SELECT COUNT(*) FROM dbo.CrimeCategories) = 4
              AND NOT EXISTS
              (
                  SELECT CategoryId, CategoryName FROM @ExpectedCategories
                  EXCEPT
                  SELECT CategoryId, CategoryName FROM dbo.CrimeCategories
              )
              AND NOT EXISTS
              (
                  SELECT CategoryId, CategoryName FROM dbo.CrimeCategories
                  EXCEPT
                  SELECT CategoryId, CategoryName FROM @ExpectedCategories
              )
            THEN N'PASS' ELSE N'FAIL' END,
       N'Exactly four fixed reference categories are required by the project contract.';

/*
  T11 - Lawyer-row quality
  Validates every lawyer currently stored. It does not assume a fixed number,
  code, or name; zero rows are allowed before seed data is loaded.
*/
INSERT INTO @Results
SELECT 11, N'Existing lawyer records contain required nonblank values',
       CASE WHEN NOT EXISTS
       (
           SELECT 1 FROM dbo.Lawyers
           WHERE NULLIF(LTRIM(RTRIM(LawyerCode)), N'') IS NULL
              OR NULLIF(LTRIM(RTRIM(FullName)), N'') IS NULL
              OR NULLIF(LTRIM(RTRIM(CountryCode)), N'') IS NULL
              OR NULLIF(LTRIM(RTRIM(PasswordHash)), N'') IS NULL
       ) THEN N'PASS' ELSE N'FAIL' END,
       N'Checks all existing lawyer rows without relying on account counts or specific identities.';

/*
  T12 - Judge-row quality and role distribution
  Validates all current judge records. If judge rows exist, exactly one must
  be designated as the general judge; the number of committee judges is not fixed.
*/
INSERT INTO @Results
SELECT 12, N'Existing judge records are valid and have one general judge',
       CASE WHEN NOT EXISTS
       (
           SELECT 1 FROM dbo.Judges
           WHERE NULLIF(LTRIM(RTRIM(JudgeCode)), N'') IS NULL
              OR NULLIF(LTRIM(RTRIM(FullName)), N'') IS NULL
              OR NULLIF(LTRIM(RTRIM(PasswordHash)), N'') IS NULL
       )
       AND
       (
           NOT EXISTS (SELECT 1 FROM dbo.Judges)
           OR (SELECT COUNT(*) FROM dbo.Judges WHERE IsGeneralJudge = 1) = 1
       )
       THEN N'PASS' ELSE N'FAIL' END,
       N'Validates every judge row; when judges are present, the project must have exactly one general judge.';

/*
  T13 - SHA-256 hash format
  Checks every stored lawyer and judge hash for exactly 64 lowercase hex
  characters. It deliberately does not compare against fixed demo passwords
  or fixed hash literals. Authentication correctness must be integration-tested
  by the Backend using its actual hashing implementation.
*/
INSERT INTO @Results
SELECT 13, N'All existing password hashes have SHA-256 hex format',
       CASE WHEN NOT EXISTS
       (
           SELECT 1 FROM dbo.Lawyers
           WHERE PasswordHash IS NULL
              OR LEN(PasswordHash) <> 64
              OR DATALENGTH(PasswordHash) <> 128
              OR PasswordHash COLLATE Latin1_General_100_BIN2 LIKE N'%[^0-9a-f]%'
       )
       AND NOT EXISTS
       (
           SELECT 1 FROM dbo.Judges
           WHERE PasswordHash IS NULL
              OR LEN(PasswordHash) <> 64
              OR DATALENGTH(PasswordHash) <> 128
              OR PasswordHash COLLATE Latin1_General_100_BIN2 LIKE N'%[^0-9a-f]%'
       )
       THEN N'PASS' ELSE N'FAIL' END,
       N'Validates the format of every stored hash; does not hard-code any account count or password/hash value.';

/*
  T14 - Existing case data integrity
  Checks every current case for an allowed status and valid LawyerId and
  CategoryId references. Empty Cases tables are valid before case creation.
*/
INSERT INTO @Results
SELECT 14, N'Existing cases have valid statuses and parent references',
       CASE WHEN NOT EXISTS
       (
           SELECT 1
           FROM dbo.Cases AS c
           LEFT JOIN dbo.Lawyers AS l ON l.LawyerId = c.LawyerId
           LEFT JOIN dbo.CrimeCategories AS cat ON cat.CategoryId = c.CategoryId
           WHERE c.Status IS NULL
              OR c.Status NOT IN (1, 2, 3, 4)
              OR c.LawyerId IS NULL
              OR l.LawyerId IS NULL
              OR c.CategoryId IS NULL
              OR cat.CategoryId IS NULL
       ) THEN N'PASS' ELSE N'FAIL' END,
       N'Validates all existing cases; does not require a fixed number of case records.';

/*
  T15 - Existing committee data integrity
  Checks every assignment references an existing case and judge and that
  no duplicate (CaseId, JudgeId) pair exists. Empty committee tables are valid.
*/
INSERT INTO @Results
SELECT 15, N'Existing committee assignments have valid unique references',
       CASE WHEN NOT EXISTS
       (
           SELECT 1
           FROM dbo.CaseCommittee AS cc
           LEFT JOIN dbo.Cases AS c ON c.CaseId = cc.CaseId
           LEFT JOIN dbo.Judges AS j ON j.JudgeId = cc.JudgeId
           WHERE cc.CaseId IS NULL
              OR cc.JudgeId IS NULL
              OR c.CaseId IS NULL
              OR j.JudgeId IS NULL
       )
       AND NOT EXISTS
       (
           SELECT CaseId, JudgeId
           FROM dbo.CaseCommittee
           GROUP BY CaseId, JudgeId
           HAVING COUNT(*) > 1
       )
       THEN N'PASS' ELSE N'FAIL' END,
       N'Validates all existing committee assignments without assuming a fixed number of cases or assignments.';

/* Final report: one row per validation check. */
SELECT TestNo, TestName, TestStatus, Details
FROM @Results
ORDER BY TestNo;

/* Return a clear SQL error only when one or more checks fail. */
DECLARE @FailedTests INT =
(
    SELECT COUNT(*) FROM @Results WHERE TestStatus = N'FAIL'
);

IF @FailedTests > 0
BEGIN
    DECLARE @FailureMessage NVARCHAR(2048) =
        CONCAT(N'Database validation completed with ', @FailedTests,
               N' failed test(s). Review the results above.');
    THROW 52001, @FailureMessage, 1;
END;

PRINT 'All 15 general database validation tests passed.';
GO
