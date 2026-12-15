-- Remove data stored twice (2026-11-12). The DATA step.
--
-- Order (run each step only with approval, app stopped):
--   1. dotnet ef database update AddClassProgrammeId --project CMS_DataAccess --startup-project CMSWeb_Server
--      (adds SKMClasses.ProgrammeId and DKMClasses.ProgrammeId, with their indexes and foreign keys; adds only)
--   2. this script: first with @Commit = 0 (dry run: shows what would change, then rolls everything back), then @Commit = 1
--   3. RemoveDuplicates_3_Schema.sql, after a backup (RemoveDuplicateColumns, with a guard)
-- Step 3 drops what this script copies, so never run it before this script has been committed.
--
-- Why: these were stored twice.
--   - SKMClasses.Programme / DKMClasses.Programme held the programme's NAME, although enrollments, batches and CUs point at
--     the programme by id. Afterwards a class points at it by ProgrammeId, and step 3 drops the name column.
--   - TVETEnrollments.SKMClassId / DKMClassId were a student's one class before classes were per course (2026-10-26).
--     SKMDKM_ClassStudents_Backfill.sql copied them into SKMClassStudents / DKMClassStudents and nothing writes them since.
--     Step 3 drops them.
--   Step 3 also drops these, which need no data step (its guard checks they are empty):
--   - SKMDKMProgrammeCustomFields: the same columns as ProgrammeCustomFields, and SKM / DKM custom fields are
--     ProgrammeCustomFields rows now (the values' column is renamed ProgrammeCustomFieldId).
--   - AppUsers: no code reads or writes it.
--   - Accommodations.CurrentCapacity: a stored count of free beds that pages added to and subtracted from, so it drifted
--     (it disagreed with the open stays in 13 of 25 rooms). Free beds are now counted from StudentAccommodations.
--
-- What it does, all in one transaction (nothing is saved unless every step and check passes):
--   1. Each SKM / DKM class without a ProgrammeId gets one of its module's programmes (Programmes.ProgrammeType SKM or DKM):
--      the one whose name matches the stored name (ignoring case and spaces around), else its batch's programme, else its
--      CU's programme. A class with none of these stops the script.
--   2. Each enrollment with an old SKMClassId / DKMClassId has both values saved as JSON in TVETStudentMerges (Kind
--      EnrollmentClassColumnDropped, SourceId = TVETEnrollments.Id). If that class's student list doesn't have the
--      enrollment yet, it is added, as SKMDKM_ClassStudents_Backfill.sql did.
--   3. Checks, then COMMIT (@Commit = 1) or ROLLBACK.
-- The preview shows only ids, class and programme names and counts, never student data.
--
-- Re-running: safe. Each step only touches rows that still need it, so a second run changes nothing.
--
-- Run from the solution folder:
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -b -i "CMS_DataAccess\Migrations\Scripts\RemoveDuplicates_Data.sql"

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Commit bit = 0;   -- 0 = dry run (roll back at the end), 1 = save

IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE N'%[_]AddClassProgrammeId')
    THROW 50001, 'Apply the AddClassProgrammeId migration first.', 1;
IF EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE N'%[_]RemoveDuplicateColumns')
    THROW 50002, 'RemoveDuplicateColumns is already applied, so there is nothing left to copy.', 1;

DECLARE @now datetime2 = DATEADD(HOUR, 8, SYSUTCDATETIME());

CREATE TABLE #Summary (Step int, What nvarchar(200), N int);

BEGIN TRANSACTION;

------------------------------------------------------------------------------------------------------------------------
-- 1. Each class's programme by id
------------------------------------------------------------------------------------------------------------------------
-- 1a. By the stored name (only one programme of the module can have it: names are unique)
UPDATE c SET c.ProgrammeId = (SELECT p.Id FROM Programmes p
                              WHERE p.ProgrammeType = N'SKM' AND UPPER(LTRIM(RTRIM(p.Name))) = UPPER(LTRIM(RTRIM(c.Programme))))
FROM SKMClasses c
WHERE c.ProgrammeId IS NULL
  AND (SELECT COUNT(*) FROM Programmes p
       WHERE p.ProgrammeType = N'SKM' AND UPPER(LTRIM(RTRIM(p.Name))) = UPPER(LTRIM(RTRIM(c.Programme)))) = 1;
INSERT INTO #Summary SELECT 1, N'SKM classes: programme found by name', @@ROWCOUNT;

UPDATE c SET c.ProgrammeId = (SELECT p.Id FROM Programmes p
                              WHERE p.ProgrammeType = N'DKM' AND UPPER(LTRIM(RTRIM(p.Name))) = UPPER(LTRIM(RTRIM(c.Programme))))
FROM DKMClasses c
WHERE c.ProgrammeId IS NULL
  AND (SELECT COUNT(*) FROM Programmes p
       WHERE p.ProgrammeType = N'DKM' AND UPPER(LTRIM(RTRIM(p.Name))) = UPPER(LTRIM(RTRIM(c.Programme)))) = 1;
INSERT INTO #Summary SELECT 1, N'DKM classes: programme found by name', @@ROWCOUNT;

-- 1b. Else by the class's batch
UPDATE c SET c.ProgrammeId = b.ProgrammeId
FROM SKMClasses c JOIN TVETCompanies b ON b.Id = c.TVETCompanyId JOIN Programmes p ON p.Id = b.ProgrammeId
WHERE c.ProgrammeId IS NULL AND p.ProgrammeType = N'SKM';
INSERT INTO #Summary SELECT 1, N'SKM classes: programme found by batch', @@ROWCOUNT;

UPDATE c SET c.ProgrammeId = b.ProgrammeId
FROM DKMClasses c JOIN TVETCompanies b ON b.Id = c.TVETCompanyId JOIN Programmes p ON p.Id = b.ProgrammeId
WHERE c.ProgrammeId IS NULL AND p.ProgrammeType = N'DKM';
INSERT INTO #Summary SELECT 1, N'DKM classes: programme found by batch', @@ROWCOUNT;

-- 1c. Else by the class's CU
UPDATE c SET c.ProgrammeId = k.ProgrammeId
FROM SKMClasses c JOIN SKMDKMCourses k ON k.Id = c.SKMDKMCourseId JOIN Programmes p ON p.Id = k.ProgrammeId
WHERE c.ProgrammeId IS NULL AND p.ProgrammeType = N'SKM';
INSERT INTO #Summary SELECT 1, N'SKM classes: programme found by CU', @@ROWCOUNT;

UPDATE c SET c.ProgrammeId = k.ProgrammeId
FROM DKMClasses c JOIN SKMDKMCourses k ON k.Id = c.SKMDKMCourseId JOIN Programmes p ON p.Id = k.ProgrammeId
WHERE c.ProgrammeId IS NULL AND p.ProgrammeType = N'DKM';
INSERT INTO #Summary SELECT 1, N'DKM classes: programme found by CU', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 2. The enrollments' old one-class columns
------------------------------------------------------------------------------------------------------------------------
INSERT INTO TVETStudentMerges (Kind, SourceId, TargetId, OldValues, CreatedDate)
SELECT N'EnrollmentClassColumnDropped', e.Id, NULL,
       (SELECT e.SKMClassId AS SKMClassId, e.DKMClassId AS DKMClassId FOR JSON PATH, WITHOUT_ARRAY_WRAPPER), @now
FROM TVETEnrollments e
WHERE (e.SKMClassId IS NOT NULL OR e.DKMClassId IS NOT NULL)
  AND NOT EXISTS (SELECT 1 FROM TVETStudentMerges m WHERE m.Kind = N'EnrollmentClassColumnDropped' AND m.SourceId = e.Id);
INSERT INTO #Summary SELECT 2, N'Enrollments whose old class columns were saved in TVETStudentMerges', @@ROWCOUNT;

INSERT INTO SKMClassStudents (SKMClassId, SKMStudentId, CreatedDate, CreatedByUserId)
SELECT e.SKMClassId, e.Id, @now, COALESCE(e.UpdatedByUserId, e.CreatedByUserId, CAST('00000000-0000-0000-0000-000000000000' AS uniqueidentifier))
FROM TVETEnrollments e
WHERE e.SKMClassId IS NOT NULL
  AND EXISTS (SELECT 1 FROM SKMClasses c WHERE c.Id = e.SKMClassId)
  AND NOT EXISTS (SELECT 1 FROM SKMClassStudents cs WHERE cs.SKMClassId = e.SKMClassId AND cs.SKMStudentId = e.Id);
INSERT INTO #Summary SELECT 2, N'SKM class students added (not copied before)', @@ROWCOUNT;

INSERT INTO DKMClassStudents (DKMClassId, DKMStudentId, CreatedDate, CreatedByUserId)
SELECT e.DKMClassId, e.Id, @now, COALESCE(e.UpdatedByUserId, e.CreatedByUserId, CAST('00000000-0000-0000-0000-000000000000' AS uniqueidentifier))
FROM TVETEnrollments e
WHERE e.DKMClassId IS NOT NULL
  AND EXISTS (SELECT 1 FROM DKMClasses c WHERE c.Id = e.DKMClassId)
  AND NOT EXISTS (SELECT 1 FROM DKMClassStudents cs WHERE cs.DKMClassId = e.DKMClassId AND cs.DKMStudentId = e.Id);
INSERT INTO #Summary SELECT 2, N'DKM class students added (not copied before)', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 3. Checks (any failure rolls everything back)
------------------------------------------------------------------------------------------------------------------------
IF EXISTS (SELECT 1 FROM SKMClasses WHERE ProgrammeId IS NULL) OR EXISTS (SELECT 1 FROM DKMClasses WHERE ProgrammeId IS NULL)
    THROW 50010, 'Check failed: a class has no programme (no matching name, batch or CU). Rolled back.', 1;
IF EXISTS (SELECT 1 FROM SKMClasses c JOIN Programmes p ON p.Id = c.ProgrammeId WHERE p.ProgrammeType <> N'SKM')
   OR EXISTS (SELECT 1 FROM DKMClasses c JOIN Programmes p ON p.Id = c.ProgrammeId WHERE p.ProgrammeType <> N'DKM')
    THROW 50011, 'Check failed: a class points at another module''s programme. Rolled back.', 1;
IF EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.SKMClassId IS NOT NULL AND EXISTS (SELECT 1 FROM SKMClasses c WHERE c.Id = e.SKMClassId)
               AND NOT EXISTS (SELECT 1 FROM SKMClassStudents cs WHERE cs.SKMClassId = e.SKMClassId AND cs.SKMStudentId = e.Id))
   OR EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.DKMClassId IS NOT NULL AND EXISTS (SELECT 1 FROM DKMClasses c WHERE c.Id = e.DKMClassId)
               AND NOT EXISTS (SELECT 1 FROM DKMClassStudents cs WHERE cs.DKMClassId = e.DKMClassId AND cs.DKMStudentId = e.Id))
    THROW 50012, 'Check failed: an enrollment''s old class is not in that class''s student list. Rolled back.', 1;
IF EXISTS (SELECT 1 FROM TVETEnrollments e WHERE (e.SKMClassId IS NOT NULL OR e.DKMClassId IS NOT NULL)
           AND NOT EXISTS (SELECT 1 FROM TVETStudentMerges m WHERE m.Kind = N'EnrollmentClassColumnDropped' AND m.SourceId = e.Id))
    THROW 50013, 'Check failed: an enrollment''s old class columns were not saved. Rolled back.', 1;

------------------------------------------------------------------------------------------------------------------------
-- Preview
------------------------------------------------------------------------------------------------------------------------
SELECT Step, What, N FROM #Summary ORDER BY Step, What;

-- Every class with the name it stored, the programme it now points at, and its batch's and CU's programme (they should agree).
SELECT N'SKM' AS Module, c.Id AS ClassId, c.Programme AS StoredName, c.ProgrammeId, p.Name AS ProgrammeName,
       b.ProgrammeId AS BatchProgrammeId, k.ProgrammeId AS CUProgrammeId
FROM SKMClasses c LEFT JOIN Programmes p ON p.Id = c.ProgrammeId
     LEFT JOIN TVETCompanies b ON b.Id = c.TVETCompanyId LEFT JOIN SKMDKMCourses k ON k.Id = c.SKMDKMCourseId
UNION ALL
SELECT N'DKM', c.Id, c.Programme, c.ProgrammeId, p.Name, b.ProgrammeId, k.ProgrammeId
FROM DKMClasses c LEFT JOIN Programmes p ON p.Id = c.ProgrammeId
     LEFT JOIN TVETCompanies b ON b.Id = c.TVETCompanyId LEFT JOIN SKMDKMCourses k ON k.Id = c.SKMDKMCourseId
ORDER BY Module, ClassId;

-- What step 3 drops without a data step (all should be 0, except the free-bed counts it no longer stores)
SELECT N'SKMDKMProgrammeCustomFields rows' AS What, COUNT(*) AS N FROM SKMDKMProgrammeCustomFields
UNION ALL SELECT N'SKMStudentCustomFieldValues rows', COUNT(*) FROM SKMStudentCustomFieldValues
UNION ALL SELECT N'DKMStudentCustomFieldValues rows', COUNT(*) FROM DKMStudentCustomFieldValues
UNION ALL SELECT N'AppUsers rows', COUNT(*) FROM AppUsers
UNION ALL SELECT N'Rooms whose stored free beds differ from the open stays', COUNT(*) FROM Accommodations a
          WHERE a.CurrentCapacity <> a.RoomCapacity - (SELECT COUNT(*) FROM StudentAccommodations s WHERE s.AccommodationId = a.Id AND s.CheckOutDate IS NULL);

IF @Commit = 1
BEGIN
    COMMIT TRANSACTION;
    SELECT N'COMMITTED' AS Result;
END
ELSE
BEGIN
    ROLLBACK TRANSACTION;
    SELECT N'DRY RUN: rolled back, nothing changed' AS Result;
END
