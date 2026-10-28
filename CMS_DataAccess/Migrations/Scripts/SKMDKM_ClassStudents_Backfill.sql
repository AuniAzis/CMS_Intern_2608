-- SKM / DKM classes become one class per course (2026-10-26): a student's classes move from their one class
-- (TVETEnrollments.SKMClassId / DKMClassId) into SKMClassStudents / DKMClassStudents.
--
-- What it changes (idempotent: anything already there is skipped):
--   1. One SKMClassStudents row for each enrollment with an SKMClassId, and one DKMClassStudents row for each with a
--      DKMClassId. TVETEnrollments itself is not changed.
--   2. A class made before then gets the intake (batch) of the same name, e.g. class ADI SKM B1 -> batch ADI SKM B1, when
--      exactly one batch of that module has the name and the class has no intake yet. Others are skipped and listed.
-- Nothing is saved unless @Commit = 1.
--
-- Run after the AddSKMDKMCourseClasses migration. From the solution folder:
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -b -i "CMS_DataAccess\Migrations\Scripts\SKMDKM_ClassStudents_Backfill.sql"

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Commit bit = 0;   -- 0 = dry run (roll back at the end), 1 = save

IF OBJECT_ID(N'SKMClassStudents') IS NULL OR OBJECT_ID(N'DKMClassStudents') IS NULL
    THROW 50301, 'Apply the AddSKMDKMCourseClasses migration first.', 1;

DECLARE @now datetime2 = DATEADD(HOUR, 8, SYSUTCDATETIME());

------------------------------------------------------------------------------------------------------------------------
-- Preview: what would change
------------------------------------------------------------------------------------------------------------------------
SELECT N'SKM' AS Module,
       (SELECT COUNT(*) FROM TVETEnrollments e WHERE e.SKMClassId IS NOT NULL) AS StudentsWithAClass,
       (SELECT COUNT(*) FROM TVETEnrollments e WHERE e.SKMClassId IS NOT NULL
          AND NOT EXISTS (SELECT 1 FROM SKMClassStudents cs WHERE cs.SKMClassId = e.SKMClassId AND cs.SKMStudentId = e.Id)) AS RowsToAdd
UNION ALL
SELECT N'DKM',
       (SELECT COUNT(*) FROM TVETEnrollments e WHERE e.DKMClassId IS NOT NULL),
       (SELECT COUNT(*) FROM TVETEnrollments e WHERE e.DKMClassId IS NOT NULL
          AND NOT EXISTS (SELECT 1 FROM DKMClassStudents cs WHERE cs.DKMClassId = e.DKMClassId AND cs.DKMStudentId = e.Id));

-- Each class without an intake, with the batches of its module that have its name (Matches = 1 is set, others skipped)
SELECT N'SKM' AS Module, c.Id, c.Name,
       (SELECT COUNT(*) FROM TVETCompanies b JOIN SKMDKMProgrammes p ON p.Id = b.SKMDKMProgrammeId
        WHERE p.Module = N'SKM' AND LTRIM(RTRIM(b.Name)) = LTRIM(RTRIM(c.Name))) AS Matches
FROM SKMClasses c WHERE c.TVETCompanyId IS NULL
UNION ALL
SELECT N'DKM', c.Id, c.Name,
       (SELECT COUNT(*) FROM TVETCompanies b JOIN SKMDKMProgrammes p ON p.Id = b.SKMDKMProgrammeId
        WHERE p.Module = N'DKM' AND LTRIM(RTRIM(b.Name)) = LTRIM(RTRIM(c.Name)))
FROM DKMClasses c WHERE c.TVETCompanyId IS NULL
ORDER BY 1, 3;

BEGIN TRANSACTION;

CREATE TABLE #Summary (Step int, What nvarchar(200), Rows int);

------------------------------------------------------------------------------------------------------------------------
-- 1. Class students
------------------------------------------------------------------------------------------------------------------------
INSERT INTO SKMClassStudents (SKMClassId, SKMStudentId, CreatedDate, CreatedByUserId)
SELECT e.SKMClassId, e.Id, @now, ISNULL(e.UpdatedByUserId, e.CreatedByUserId)
FROM TVETEnrollments e
WHERE e.SKMClassId IS NOT NULL
  AND EXISTS (SELECT 1 FROM SKMClasses c WHERE c.Id = e.SKMClassId)
  AND NOT EXISTS (SELECT 1 FROM SKMClassStudents cs WHERE cs.SKMClassId = e.SKMClassId AND cs.SKMStudentId = e.Id);
INSERT INTO #Summary SELECT 1, N'SKM class students added', @@ROWCOUNT;

INSERT INTO DKMClassStudents (DKMClassId, DKMStudentId, CreatedDate, CreatedByUserId)
SELECT e.DKMClassId, e.Id, @now, ISNULL(e.UpdatedByUserId, e.CreatedByUserId)
FROM TVETEnrollments e
WHERE e.DKMClassId IS NOT NULL
  AND EXISTS (SELECT 1 FROM DKMClasses c WHERE c.Id = e.DKMClassId)
  AND NOT EXISTS (SELECT 1 FROM DKMClassStudents cs WHERE cs.DKMClassId = e.DKMClassId AND cs.DKMStudentId = e.Id);
INSERT INTO #Summary SELECT 1, N'DKM class students added', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 2. Intakes of the classes made before courses (only an exact, single match)
------------------------------------------------------------------------------------------------------------------------
UPDATE c SET c.TVETCompanyId = m.BatchId
FROM SKMClasses c
CROSS APPLY (SELECT MIN(b.Id) AS BatchId, COUNT(*) AS Matches
             FROM TVETCompanies b JOIN SKMDKMProgrammes p ON p.Id = b.SKMDKMProgrammeId
             WHERE p.Module = N'SKM' AND LTRIM(RTRIM(b.Name)) = LTRIM(RTRIM(c.Name))) m
WHERE c.TVETCompanyId IS NULL AND m.Matches = 1;
INSERT INTO #Summary SELECT 2, N'SKM classes given their intake', @@ROWCOUNT;

UPDATE c SET c.TVETCompanyId = m.BatchId
FROM DKMClasses c
CROSS APPLY (SELECT MIN(b.Id) AS BatchId, COUNT(*) AS Matches
             FROM TVETCompanies b JOIN SKMDKMProgrammes p ON p.Id = b.SKMDKMProgrammeId
             WHERE p.Module = N'DKM' AND LTRIM(RTRIM(b.Name)) = LTRIM(RTRIM(c.Name))) m
WHERE c.TVETCompanyId IS NULL AND m.Matches = 1;
INSERT INTO #Summary SELECT 2, N'DKM classes given their intake', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- Summary
------------------------------------------------------------------------------------------------------------------------
SELECT Step, What, Rows FROM #Summary ORDER BY Step, What;
SELECT N'SKM' AS Module, c.Id, c.Name, b.Name AS Intake,
       (SELECT COUNT(*) FROM SKMClassStudents cs WHERE cs.SKMClassId = c.Id) AS Students
FROM SKMClasses c LEFT JOIN TVETCompanies b ON b.Id = c.TVETCompanyId
UNION ALL
SELECT N'DKM', c.Id, c.Name, b.Name, (SELECT COUNT(*) FROM DKMClassStudents cs WHERE cs.DKMClassId = c.Id)
FROM DKMClasses c LEFT JOIN TVETCompanies b ON b.Id = c.TVETCompanyId
ORDER BY 1, 3;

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
