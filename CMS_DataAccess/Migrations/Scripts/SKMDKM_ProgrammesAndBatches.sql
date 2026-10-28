-- The three TVET programmes and the ADI batches, for the SKM / DKM Programme, Intake and Course tabs (2026-10-23).
--
-- What it changes (idempotent: rows already changed are skipped; ambiguous ones are left alone):
--   1. Programmes (SKMDKMProgrammes):
--      - "[SKM] CIA-Certificate in Industrial Automation" is renamed "SKM II & III", levels 2 to 3;
--      - "[DKM] CIA-Diploma in Industrial Automation" is renamed "DKM", level 4;
--      - the SKM / DKM classes that store the old names (SKMClasses.Programme, DKMClasses.Programme) get the new ones;
--      - a K-Youth programme (type K-Youth, code KY) is added if there is none.
--   2. Batches (TVETCompanies): the cohorts "ADI B<n>" become "ADI SKM B<n>" and "DKM B<n>" become "ADI DKM B<n>", with
--      their programme and batch number. Students, TVET classes and attendance point at the cohort by id, so they stay
--      linked. K-Youth cohorts and partner companies are not touched.
-- Each step shows the rows it will change first. Nothing is saved unless @Commit = 1.
--
-- Run after the migration AddSKMDKMIntakesAndCourses (it adds the columns used here), and after TVET_Enrollments_Data.sql.
-- Run from the solution folder (-b stops at the first error):
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -b -i "CMS_DataAccess\Migrations\Scripts\SKMDKM_ProgrammesAndBatches.sql"

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Commit bit = 0;   -- 0 = dry run (roll back at the end), 1 = save

IF COL_LENGTH(N'TVETCompanies', N'SKMDKMProgrammeId') IS NULL OR COL_LENGTH(N'SKMDKMProgrammes', N'LevelFrom') IS NULL
    THROW 50101, 'Apply the AddSKMDKMIntakesAndCourses migration first.', 1;

DECLARE @now datetime2 = DATEADD(HOUR, 8, SYSUTCDATETIME());
DECLARE @OldSKM nvarchar(200) = N'[SKM] CIA-Certificate in Industrial Automation';
DECLARE @OldDKM nvarchar(200) = N'[DKM] CIA-Diploma in Industrial Automation';
DECLARE @NewSKM nvarchar(200) = N'SKM II & III';
DECLARE @NewDKM nvarchar(200) = N'DKM';

CREATE TABLE #Summary (Step int, What nvarchar(200), Rows int);

-- Preview: the rows each step will change
SELECT 'Programme to rename' AS Change, Id, Module, Name AS CurrentName,
       CASE WHEN Name = @OldSKM THEN @NewSKM ELSE @NewDKM END AS NewName
FROM SKMDKMProgrammes
WHERE (Name = @OldSKM AND Module = N'SKM' AND NOT EXISTS (SELECT 1 FROM SKMDKMProgrammes x WHERE x.Name = @NewSKM))
   OR (Name = @OldDKM AND Module = N'DKM' AND NOT EXISTS (SELECT 1 FROM SKMDKMProgrammes x WHERE x.Name = @NewDKM));
SELECT 'Class programme name' AS Change, 'SKMClasses' AS TableName, Id, Name, Programme FROM SKMClasses WHERE Programme = @OldSKM
UNION ALL
SELECT 'Class programme name', 'DKMClasses', Id, Name, Programme FROM DKMClasses WHERE Programme = @OldDKM;
SELECT 'Cohort to rename' AS Change, c.Id, c.Name AS CurrentName,
       CASE WHEN c.Name LIKE N'ADI B%' THEN N'ADI SKM B' ELSE N'ADI DKM B' END + SUBSTRING(c.Name, CHARINDEX(N'B', c.Name) + 1, 10) AS NewName,
       (SELECT COUNT(*) FROM TVETEnrollments e WHERE e.CompanyId = c.Id) AS Enrollments
FROM TVETCompanies c
WHERE c.SKMDKMProgrammeId IS NULL
  AND (c.Name LIKE N'ADI B[0-9]%' OR c.Name LIKE N'DKM B[0-9]%')
  AND ISNUMERIC(SUBSTRING(c.Name, CHARINDEX(N'B', c.Name) + 1, 10)) = 1;

BEGIN TRANSACTION;

------------------------------------------------------------------------------------------------------------------------
-- 1. Programmes
------------------------------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM SKMDKMProgrammes WHERE Name = @NewSKM)
BEGIN
    UPDATE SKMClasses SET Programme = @NewSKM WHERE Programme = @OldSKM;
    INSERT INTO #Summary SELECT 1, N'SKM classes given the new programme name', @@ROWCOUNT;
    UPDATE SKMDKMProgrammes SET Name = @NewSKM, LevelFrom = 2, LevelTo = 3, UpdatedDate = @now WHERE Name = @OldSKM AND Module = N'SKM';
    INSERT INTO #Summary SELECT 1, N'SKM programme renamed SKM II & III (levels 2 to 3)', @@ROWCOUNT;
END
IF NOT EXISTS (SELECT 1 FROM SKMDKMProgrammes WHERE Name = @NewDKM)
BEGIN
    UPDATE DKMClasses SET Programme = @NewDKM WHERE Programme = @OldDKM;
    INSERT INTO #Summary SELECT 1, N'DKM classes given the new programme name', @@ROWCOUNT;
    UPDATE SKMDKMProgrammes SET Name = @NewDKM, LevelFrom = 4, LevelTo = 4, UpdatedDate = @now WHERE Name = @OldDKM AND Module = N'DKM';
    INSERT INTO #Summary SELECT 1, N'DKM programme renamed DKM (level 4)', @@ROWCOUNT;
END
IF NOT EXISTS (SELECT 1 FROM SKMDKMProgrammes WHERE Module = N'K-Youth')
   AND NOT EXISTS (SELECT 1 FROM SKMDKMProgrammes WHERE Name = N'K-Youth')
BEGIN
    INSERT INTO SKMDKMProgrammes (Module, Code, Name, IsActive, CreatedDate, CreatedByUserId)
    VALUES (N'K-Youth', N'KY', N'K-Youth', 1, @now, '00000000-0000-0000-0000-000000000000');
    INSERT INTO #Summary SELECT 1, N'K-Youth programme added', @@ROWCOUNT;
END

------------------------------------------------------------------------------------------------------------------------
-- 2. Batches: ADI B<n> -> ADI SKM B<n>, DKM B<n> -> ADI DKM B<n> (skipped when the new name is already taken)
------------------------------------------------------------------------------------------------------------------------
DECLARE @SKMProg int = (SELECT TOP 1 Id FROM SKMDKMProgrammes WHERE Module = N'SKM' ORDER BY Id);
DECLARE @DKMProg int = (SELECT TOP 1 Id FROM SKMDKMProgrammes WHERE Module = N'DKM' ORDER BY Id);

CREATE TABLE #Batch (Id int PRIMARY KEY, NewName nvarchar(400), ProgrammeId int, Number int);
INSERT INTO #Batch (Id, NewName, ProgrammeId, Number)
SELECT c.Id,
       CASE WHEN c.Name LIKE N'ADI B%' THEN N'ADI SKM B' ELSE N'ADI DKM B' END + CAST(n.Number AS nvarchar(10)),
       CASE WHEN c.Name LIKE N'ADI B%' THEN @SKMProg ELSE @DKMProg END,
       n.Number
FROM TVETCompanies c
CROSS APPLY (SELECT TRY_CAST(SUBSTRING(c.Name, CHARINDEX(N'B', c.Name) + 1, 10) AS int) AS Number) n
WHERE c.SKMDKMProgrammeId IS NULL
  AND (c.Name LIKE N'ADI B[0-9]%' OR c.Name LIKE N'DKM B[0-9]%')
  AND n.Number IS NOT NULL;
DELETE b FROM #Batch b WHERE EXISTS (SELECT 1 FROM TVETCompanies x WHERE x.Name = b.NewName AND x.Id <> b.Id);

UPDATE c SET c.Name = b.NewName, c.SKMDKMProgrammeId = b.ProgrammeId, c.Batch = b.Number, c.UpdatedDate = @now
FROM TVETCompanies c JOIN #Batch b ON b.Id = c.Id;
INSERT INTO #Summary SELECT 2, N'Cohorts renamed and linked to their programme as batches', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- Summary
------------------------------------------------------------------------------------------------------------------------
SELECT Step, What, Rows FROM #Summary ORDER BY Step, What;
SELECT p.Id, p.Module, p.Code, p.Name, p.LevelFrom, p.LevelTo, p.IsActive FROM SKMDKMProgrammes p ORDER BY p.Id;
SELECT c.Id, c.Name, c.Batch, p.Name AS Programme FROM TVETCompanies c JOIN SKMDKMProgrammes p ON p.Id = c.SKMDKMProgrammeId ORDER BY c.Name;

IF @Commit = 1
BEGIN
    COMMIT TRANSACTION;
    PRINT 'Committed.';
END
ELSE
BEGIN
    ROLLBACK TRANSACTION;
    PRINT 'Dry run: everything was rolled back. Set @Commit = 1 to save.';
END
