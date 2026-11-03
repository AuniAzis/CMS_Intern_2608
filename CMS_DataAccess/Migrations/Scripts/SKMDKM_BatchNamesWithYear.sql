-- Batch names with their year, for the SKM / DKM Batch tab (2026-10-28). Since then a batch is named after its
-- programme type, its number and its Year ("ADI SKM B1/26"), so each year's batches can start again at B1.
--
-- What it changes (idempotent: rows already changed are skipped; ambiguous ones are left alone):
--   1. Batches (TVETCompanies with a programme) still named the old way, exactly "<prefix><number>" ("ADI SKM B1",
--      "ADI DKM B2", "K-Youth B8"), get the last two digits of their Year: "ADI SKM B1/26" (TVETBatchRepository.BatchName).
--      A batch whose new name is already taken, or would be given to two batches, is left alone and listed.
--   2. The SKM / DKM classes of a renamed batch that are named after it ("ADI SKM B1", or
--      "ADI SKM B1 - MC-091-2:2016-C01 Technical Drawing") get the new batch name in front.
-- Students, classes, TVET classes and attendance point at a batch by id, so nothing else changes.
-- Each step shows the rows it will change first. Nothing is saved unless @Commit = 1.
--
-- Run last: after SKMDKM_ProgrammesAndBatches.sql and, when they are run, SKMDKM_Timetable2026.sql and
-- SKMDKM_ClassStudents_Backfill.sql (the backfill finds a class's batch by the batch's old name).
-- Run from the solution folder (-b stops at the first error):
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -b -i "CMS_DataAccess\Migrations\Scripts\SKMDKM_BatchNamesWithYear.sql"

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Commit bit = 0;   -- 0 = dry run (roll back at the end), 1 = save

IF COL_LENGTH(N'TVETCompanies', N'SKMDKMProgrammeId') IS NULL
    THROW 50101, 'Apply the AddSKMDKMIntakesAndCourses migration first.', 1;

DECLARE @now datetime2 = DATEADD(HOUR, 8, SYSUTCDATETIME());

CREATE TABLE #Summary (Step int, What nvarchar(200), Rows int);

-- The batches still named the old way, with their new names
CREATE TABLE #Batch (Id int PRIMARY KEY, CurrentName nvarchar(400), OldName nvarchar(400), NewName nvarchar(400), Skipped nvarchar(200) NULL);
INSERT INTO #Batch (Id, CurrentName, OldName, NewName)
SELECT c.Id, c.Name, n.OldName, n.OldName + N'/' + RIGHT(N'0' + CAST(c.Year % 100 AS nvarchar(2)), 2)
FROM TVETCompanies c
JOIN SKMDKMProgrammes p ON p.Id = c.SKMDKMProgrammeId
CROSS APPLY (SELECT CASE p.Module WHEN N'SKM' THEN N'ADI SKM B' WHEN N'DKM' THEN N'ADI DKM B' ELSE N'K-Youth B' END
                    + CAST(c.Batch AS nvarchar(10)) AS OldName) n
WHERE c.Batch IS NOT NULL
  AND c.Year BETWEEN 2000 AND 2100
  AND LTRIM(RTRIM(c.Name)) = n.OldName;

UPDATE b SET Skipped = N'the new name is already taken'
FROM #Batch b
WHERE EXISTS (SELECT 1 FROM TVETCompanies x WHERE x.Id <> b.Id AND LTRIM(RTRIM(x.Name)) = b.NewName);
UPDATE b SET Skipped = N'another batch would get the same name'
FROM #Batch b
WHERE b.Skipped IS NULL AND (SELECT COUNT(*) FROM #Batch y WHERE y.NewName = b.NewName) > 1;

-- The classes named after a batch that will be renamed
CREATE TABLE #Class (TableName sysname, Id int, CurrentName nvarchar(max), NewName nvarchar(max));
INSERT INTO #Class (TableName, Id, CurrentName, NewName)
SELECT N'SKMClasses', s.Id, s.Name, b.NewName + SUBSTRING(s.Name, LEN(b.OldName) + 1, 4000)
FROM SKMClasses s
JOIN #Batch b ON b.Id = s.TVETCompanyId AND b.Skipped IS NULL
WHERE s.Name = b.OldName OR s.Name LIKE b.OldName + N' - %'
UNION ALL
SELECT N'DKMClasses', d.Id, d.Name, b.NewName + SUBSTRING(d.Name, LEN(b.OldName) + 1, 4000)
FROM DKMClasses d
JOIN #Batch b ON b.Id = d.TVETCompanyId AND b.Skipped IS NULL
WHERE d.Name = b.OldName OR d.Name LIKE b.OldName + N' - %';

-- Preview: the rows each step will change, and the batches left alone
SELECT CASE WHEN Skipped IS NULL THEN 'Batch to rename' ELSE 'Batch left alone: ' + Skipped END AS Change,
       b.Id, b.CurrentName, b.NewName,
       (SELECT COUNT(*) FROM TVETEnrollments e WHERE e.CompanyId = b.Id) AS Enrollments
FROM #Batch b
ORDER BY b.NewName;
SELECT 'Class to rename' AS Change, TableName, Id, CurrentName, NewName FROM #Class ORDER BY TableName, Id;
SELECT 'Batch left alone: its name is not the old form' AS Change, c.Id, c.Name
FROM TVETCompanies c
WHERE c.SKMDKMProgrammeId IS NOT NULL
  AND c.Id NOT IN (SELECT Id FROM #Batch)
  AND c.Name NOT LIKE N'%/[0-9][0-9]';

BEGIN TRANSACTION;

------------------------------------------------------------------------------------------------------------------------
-- 1. Classes first, while their batches still have the old names
------------------------------------------------------------------------------------------------------------------------
UPDATE s SET s.Name = c.NewName
FROM SKMClasses s JOIN #Class c ON c.TableName = N'SKMClasses' AND c.Id = s.Id;
INSERT INTO #Summary SELECT 2, N'SKM classes renamed', @@ROWCOUNT;
UPDATE d SET d.Name = c.NewName
FROM DKMClasses d JOIN #Class c ON c.TableName = N'DKMClasses' AND c.Id = d.Id;
INSERT INTO #Summary SELECT 2, N'DKM classes renamed', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 2. Batches: <prefix><number> -> <prefix><number>/<yy>
------------------------------------------------------------------------------------------------------------------------
UPDATE c SET c.Name = b.NewName, c.UpdatedDate = @now
FROM TVETCompanies c JOIN #Batch b ON b.Id = c.Id
WHERE b.Skipped IS NULL;
INSERT INTO #Summary SELECT 1, N'Batches renamed with their year', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- Summary
------------------------------------------------------------------------------------------------------------------------
SELECT Step, What, Rows FROM #Summary ORDER BY Step, What;
SELECT c.Id, c.Name, c.Batch, c.Year, p.Name AS Programme FROM TVETCompanies c JOIN SKMDKMProgrammes p ON p.Id = c.SKMDKMProgrammeId ORDER BY c.Name;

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
