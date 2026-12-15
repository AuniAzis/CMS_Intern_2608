-- One programme table: the SKMDKMProgrammes rows move into Programmes (2026-11-11). The DATA step.
--
-- Order (run each step only with approval, app stopped):
--   1. dotnet ef database update AddProgrammeTypeAndTVETProgrammeLinks --project CMS_DataAccess --startup-project CMSWeb_Server
--      (adds Programmes.ProgrammeType / LevelFrom / LevelTo / LeaveQuota and a ProgrammeId column on TVETCompanies,
--      SKMDKMCourses, SKMDKMProgrammeCustomFields and SKMDKMProgrammeLetterThresholds; adds only)
--   2. this script: first with @Commit = 0 (dry run: shows what would change, then rolls everything back), then @Commit = 1
--   3. SKMDKM_MergeProgrammes_3_Schema.sql, after a backup (RemoveSKMDKMProgrammes, with a guard: drops SKMDKMProgrammes
--      and the SKMDKMProgrammeId columns)
-- Step 3 deletes what only this script copies, so never run it before this script has been committed.
--
-- Why: K-Youth was in both tables (Programmes "KY" and SKMDKMProgrammes "K-Youth"), and every SKM / DKM enrollment
-- pointed at two programmes: Programmes (SLDN or ADI 2026, the old names of SKM / DKM) and SKMDKMProgrammes (SKM II & III
-- or DKM). Afterwards every TVET programme is one Programmes row, and an enrollment, batch, CU, custom field and letter
-- threshold point at it by ProgrammeId.
--
-- What it does, all in one transaction (nothing is saved unless every step and check passes):
--   1. Each SKMDKMProgrammes row finds its Programmes row: one in the TVET school (Schools.Id 2) with the same name,
--      ignoring case and spaces around (K-Youth -> Programmes "KY"). A row with no match is added to Programmes in the
--      TVET school (SKM II & III, DKM), with the grade scheme of the other TVET programmes. Two matches stop the script.
--      The SKMDKMProgrammes row is saved first as JSON in TVETStudentMerges (Kind SKMDKMProgrammeMerged,
--      SourceId = SKMDKMProgrammes.Id, TargetId = Programmes.Id), which is also how a second run finds the match.
--   2. That Programmes row gets ProgrammeType (the old Module), LevelFrom, LevelTo and LeaveQuota. Its blank StudyDuration,
--      Description and Remark are filled. The name, code and Active of a row that already existed are kept.
--   3. ProgrammeId on TVETCompanies (batches), SKMDKMCourses (CUs), SKMDKMProgrammeCustomFields and
--      SKMDKMProgrammeLetterThresholds, from their SKMDKMProgrammeId.
--   4. Every SKM / DKM enrollment (SKMDKMProgrammeId set) gets that programme's Programmes row as its ProgrammeId,
--      instead of SLDN or ADI 2026. The old ProgrammeId is saved first in TVETStudentMerges (Kind
--      EnrollmentProgrammeMoved, SourceId = TVETEnrollments.Id).
--   5. The ADI 2026 programmes (Programmes named "ADI 2026") that no enrollment uses any more are retired (IsActive = 0).
--      Nothing is deleted; the TVET import still turns "ADI 2026" into SKM / DKM by cohort.
--   6. Checks, then COMMIT (@Commit = 1) or ROLLBACK.
-- The preview shows only ids, names of programmes and counts, never student data.
--
-- Re-running: safe. Each step only touches rows that still need it, so a second run changes nothing.
--
-- Run from the solution folder:
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -b -i "CMS_DataAccess\Migrations\Scripts\SKMDKM_MergeProgrammes_Data.sql"

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Commit bit = 0;   -- 0 = dry run (roll back at the end), 1 = save

IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE N'%[_]AddProgrammeTypeAndTVETProgrammeLinks')
    THROW 50001, 'Apply the AddProgrammeTypeAndTVETProgrammeLinks migration first.', 1;
IF EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE N'%[_]RemoveSKMDKMProgrammes')
    THROW 50002, 'RemoveSKMDKMProgrammes is already applied, so the programmes have already moved.', 1;

DECLARE @now datetime2 = DATEADD(HOUR, 8, SYSUTCDATETIME());
DECLARE @TVETSchool int = 2;          -- Schools.Id of the TVET school (SKMDKMConstants.ProgrammeSchoolId)
DECLARE @GradeScheme int = 2;         -- the grade scheme of the TVET programmes (SKMDKMConstants.ProgrammeGradeSchemeId)
IF NOT EXISTS (SELECT 1 FROM Schools WHERE Id = @TVETSchool)
    THROW 50003, 'Schools.Id 2 (the TVET school) is missing.', 1;

CREATE TABLE #Summary (Step int, What nvarchar(200), N int);

BEGIN TRANSACTION;

------------------------------------------------------------------------------------------------------------------------
-- 1. Find or add each programme's Programmes row
------------------------------------------------------------------------------------------------------------------------
CREATE TABLE #Map (SKMDKMProgrammeId int PRIMARY KEY, ProgrammeId int NULL, Added bit NOT NULL DEFAULT 0);

INSERT INTO #Map (SKMDKMProgrammeId, ProgrammeId)
SELECT s.Id,
       (SELECT TOP 1 m.TargetId FROM TVETStudentMerges m WHERE m.Kind = N'SKMDKMProgrammeMerged' AND m.SourceId = s.Id ORDER BY m.Id DESC)
FROM SKMDKMProgrammes s;

IF EXISTS (SELECT 1 FROM #Map m JOIN SKMDKMProgrammes s ON s.Id = m.SKMDKMProgrammeId
           WHERE m.ProgrammeId IS NULL
             AND (SELECT COUNT(*) FROM Programmes p WHERE p.SchoolId = @TVETSchool AND UPPER(LTRIM(RTRIM(p.Name))) = UPPER(LTRIM(RTRIM(s.Name)))) > 1)
    THROW 50004, 'An SKM / DKM programme name matches two TVET programmes in Programmes. Nothing was changed.', 1;

UPDATE m SET m.ProgrammeId = p.Id
FROM #Map m
JOIN SKMDKMProgrammes s ON s.Id = m.SKMDKMProgrammeId
JOIN Programmes p ON p.SchoolId = @TVETSchool AND UPPER(LTRIM(RTRIM(p.Name))) = UPPER(LTRIM(RTRIM(s.Name)))
WHERE m.ProgrammeId IS NULL;

IF EXISTS (SELECT 1 FROM #Map m JOIN SKMDKMProgrammes s ON s.Id = m.SKMDKMProgrammeId JOIN Programmes p ON p.Id = m.ProgrammeId
           WHERE p.ProgrammeType IS NOT NULL AND p.ProgrammeType <> s.Module)
    THROW 50005, 'A matching Programmes row already has another programme type. Nothing was changed.', 1;

-- The programmes with no Programmes row yet are added, one at a time so each new id is known.
DECLARE @sid int, @newId int;
DECLARE add_cursor CURSOR LOCAL FAST_FORWARD FOR SELECT SKMDKMProgrammeId FROM #Map WHERE ProgrammeId IS NULL ORDER BY SKMDKMProgrammeId;
OPEN add_cursor;
FETCH NEXT FROM add_cursor INTO @sid;
WHILE @@FETCH_STATUS = 0
BEGIN
    INSERT INTO Programmes (Code, Name, Description, SchoolId, CreatedByUserId, CreatedDate, UpdatedDate, HOPId, GradeSchemeId,
                            UpdatedByUserId, IsActive, StudyDuration, DocumentTemplateId, Remark, EducationLevelId,
                            ProgrammeType, LevelFrom, LevelTo, LeaveQuota)
    SELECT LTRIM(RTRIM(s.Code)), LTRIM(RTRIM(s.Name)), s.Description, @TVETSchool, s.CreatedByUserId, s.CreatedDate, s.UpdatedDate, NULL, @GradeScheme,
           s.UpdatedByUserId, s.IsActive, s.StudyDuration, NULL, s.Remark, NULL,
           s.Module, s.LevelFrom, s.LevelTo, s.LeaveQuota
    FROM SKMDKMProgrammes s WHERE s.Id = @sid;
    SET @newId = SCOPE_IDENTITY();
    UPDATE #Map SET ProgrammeId = @newId, Added = 1 WHERE SKMDKMProgrammeId = @sid;
    FETCH NEXT FROM add_cursor INTO @sid;
END
CLOSE add_cursor;
DEALLOCATE add_cursor;

INSERT INTO TVETStudentMerges (Kind, SourceId, TargetId, OldValues, CreatedDate)
SELECT N'SKMDKMProgrammeMerged', m.SKMDKMProgrammeId, m.ProgrammeId,
       (SELECT s.* FROM SKMDKMProgrammes s WHERE s.Id = m.SKMDKMProgrammeId FOR JSON PATH, WITHOUT_ARRAY_WRAPPER), @now
FROM #Map m
WHERE NOT EXISTS (SELECT 1 FROM TVETStudentMerges x WHERE x.Kind = N'SKMDKMProgrammeMerged' AND x.SourceId = m.SKMDKMProgrammeId);
INSERT INTO #Summary SELECT 1, N'SKMDKMProgrammes rows saved in TVETStudentMerges', @@ROWCOUNT;
INSERT INTO #Summary SELECT 1, N'Programmes rows added (SKM / DKM programmes with no Programmes row)', COUNT(*) FROM #Map WHERE Added = 1;
INSERT INTO #Summary SELECT 1, N'SKMDKMProgrammes rows matched to an existing Programmes row', COUNT(*) FROM #Map WHERE Added = 0;

------------------------------------------------------------------------------------------------------------------------
-- 2. The programme settings go onto the Programmes row
------------------------------------------------------------------------------------------------------------------------
UPDATE p SET
    p.ProgrammeType = s.Module,
    p.LevelFrom     = ISNULL(p.LevelFrom, s.LevelFrom),
    p.LevelTo       = ISNULL(p.LevelTo, s.LevelTo),
    p.LeaveQuota    = ISNULL(p.LeaveQuota, s.LeaveQuota),
    p.StudyDuration = ISNULL(p.StudyDuration, s.StudyDuration),
    p.Description   = ISNULL(NULLIF(LTRIM(RTRIM(p.Description)), N''), s.Description),
    p.Remark        = ISNULL(NULLIF(LTRIM(RTRIM(p.Remark)), N''), s.Remark)
FROM Programmes p
JOIN #Map m ON m.ProgrammeId = p.Id AND m.Added = 0
JOIN SKMDKMProgrammes s ON s.Id = m.SKMDKMProgrammeId
WHERE p.ProgrammeType IS NULL;
INSERT INTO #Summary SELECT 2, N'Existing Programmes rows given the programme type, levels and leave quota', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 3. Batches, CUs, custom fields and letter thresholds point at Programmes
------------------------------------------------------------------------------------------------------------------------
UPDATE c SET c.ProgrammeId = m.ProgrammeId
FROM TVETCompanies c JOIN #Map m ON m.SKMDKMProgrammeId = c.SKMDKMProgrammeId
WHERE c.ProgrammeId IS NULL OR c.ProgrammeId <> m.ProgrammeId;
INSERT INTO #Summary SELECT 3, N'Batches (TVETCompanies) given ProgrammeId', @@ROWCOUNT;

UPDATE c SET c.ProgrammeId = m.ProgrammeId
FROM SKMDKMCourses c JOIN #Map m ON m.SKMDKMProgrammeId = c.SKMDKMProgrammeId
WHERE c.ProgrammeId IS NULL OR c.ProgrammeId <> m.ProgrammeId;
INSERT INTO #Summary SELECT 3, N'CUs (SKMDKMCourses) given ProgrammeId', @@ROWCOUNT;

UPDATE f SET f.ProgrammeId = m.ProgrammeId
FROM SKMDKMProgrammeCustomFields f JOIN #Map m ON m.SKMDKMProgrammeId = f.SKMDKMProgrammeId
WHERE f.ProgrammeId IS NULL OR f.ProgrammeId <> m.ProgrammeId;
INSERT INTO #Summary SELECT 3, N'Programme custom fields given ProgrammeId', @@ROWCOUNT;

UPDATE t SET t.ProgrammeId = m.ProgrammeId
FROM SKMDKMProgrammeLetterThresholds t JOIN #Map m ON m.SKMDKMProgrammeId = t.SKMDKMProgrammeId
WHERE t.ProgrammeId IS NULL OR t.ProgrammeId <> m.ProgrammeId;
INSERT INTO #Summary SELECT 3, N'Letter thresholds given ProgrammeId', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 4. SKM / DKM enrollments: one programme
------------------------------------------------------------------------------------------------------------------------
INSERT INTO TVETStudentMerges (Kind, SourceId, TargetId, OldValues, CreatedDate)
SELECT N'EnrollmentProgrammeMoved', e.Id, e.Id,
       (SELECT e.ProgrammeId, e.SKMDKMProgrammeId FOR JSON PATH, WITHOUT_ARRAY_WRAPPER), @now
FROM TVETEnrollments e JOIN #Map m ON m.SKMDKMProgrammeId = e.SKMDKMProgrammeId
WHERE e.ProgrammeId IS NULL OR e.ProgrammeId <> m.ProgrammeId;
INSERT INTO #Summary SELECT 4, N'SKM / DKM enrollments: old ProgrammeId saved in TVETStudentMerges', @@ROWCOUNT;

UPDATE e SET e.ProgrammeId = m.ProgrammeId
FROM TVETEnrollments e JOIN #Map m ON m.SKMDKMProgrammeId = e.SKMDKMProgrammeId
WHERE e.ProgrammeId IS NULL OR e.ProgrammeId <> m.ProgrammeId;
INSERT INTO #Summary SELECT 4, N'SKM / DKM enrollments moved to their SKM / DKM Programmes row', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 5. Retire the ADI 2026 programmes nobody uses any more
------------------------------------------------------------------------------------------------------------------------
UPDATE p SET p.IsActive = 0, p.UpdatedDate = @now
FROM Programmes p
WHERE UPPER(LTRIM(RTRIM(p.Name))) = N'ADI 2026' AND p.IsActive = 1 AND p.ProgrammeType IS NULL
  AND NOT EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.ProgrammeId = p.Id);
INSERT INTO #Summary SELECT 5, N'ADI 2026 programmes retired (IsActive = 0)', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 6. Checks
------------------------------------------------------------------------------------------------------------------------
IF EXISTS (SELECT 1 FROM #Map WHERE ProgrammeId IS NULL)
    THROW 50010, 'Check failed: an SKMDKMProgrammes row has no Programmes row. Rolled back.', 1;
IF EXISTS (SELECT 1 FROM TVETCompanies c LEFT JOIN #Map m ON m.SKMDKMProgrammeId = c.SKMDKMProgrammeId
           WHERE c.SKMDKMProgrammeId IS NOT NULL AND (m.ProgrammeId IS NULL OR c.ProgrammeId IS NULL OR c.ProgrammeId <> m.ProgrammeId))
    THROW 50011, 'Check failed: a batch has no matching ProgrammeId. Rolled back.', 1;
IF EXISTS (SELECT 1 FROM SKMDKMCourses c LEFT JOIN #Map m ON m.SKMDKMProgrammeId = c.SKMDKMProgrammeId
           WHERE m.ProgrammeId IS NULL OR c.ProgrammeId IS NULL OR c.ProgrammeId <> m.ProgrammeId)
    THROW 50012, 'Check failed: a CU has no matching ProgrammeId. Rolled back.', 1;
IF EXISTS (SELECT 1 FROM SKMDKMProgrammeCustomFields f LEFT JOIN #Map m ON m.SKMDKMProgrammeId = f.SKMDKMProgrammeId
           WHERE m.ProgrammeId IS NULL OR f.ProgrammeId IS NULL OR f.ProgrammeId <> m.ProgrammeId)
    THROW 50013, 'Check failed: a custom field has no matching ProgrammeId. Rolled back.', 1;
IF EXISTS (SELECT 1 FROM SKMDKMProgrammeLetterThresholds t LEFT JOIN #Map m ON m.SKMDKMProgrammeId = t.SKMDKMProgrammeId
           WHERE m.ProgrammeId IS NULL OR t.ProgrammeId IS NULL OR t.ProgrammeId <> m.ProgrammeId)
    THROW 50014, 'Check failed: a letter threshold has no matching ProgrammeId. Rolled back.', 1;
IF EXISTS (SELECT 1 FROM TVETEnrollments e LEFT JOIN #Map m ON m.SKMDKMProgrammeId = e.SKMDKMProgrammeId
           WHERE e.SKMDKMProgrammeId IS NOT NULL AND (m.ProgrammeId IS NULL OR e.ProgrammeId IS NULL OR e.ProgrammeId <> m.ProgrammeId))
    THROW 50015, 'Check failed: an SKM / DKM enrollment still points at another programme. Rolled back.', 1;
IF EXISTS (SELECT 1 FROM Programmes WHERE ProgrammeType IS NOT NULL GROUP BY UPPER(LTRIM(RTRIM(Name))) HAVING COUNT(*) > 1)
    THROW 50016, 'Check failed: two TVET programmes share a name. Rolled back.', 1;
IF (SELECT COUNT(*) FROM Programmes WHERE ProgrammeType IS NOT NULL) <> (SELECT COUNT(*) FROM SKMDKMProgrammes)
    THROW 50017, 'Check failed: the number of TVET programmes in Programmes differs from SKMDKMProgrammes. Rolled back.', 1;

------------------------------------------------------------------------------------------------------------------------
-- Preview
------------------------------------------------------------------------------------------------------------------------
SELECT Step, What, N FROM #Summary ORDER BY Step, What;

SELECT m.SKMDKMProgrammeId, s.Name AS SKMDKMName, m.ProgrammeId, p.Code, p.Name AS ProgrammesName, p.ProgrammeType,
       p.LevelFrom, p.LevelTo, p.LeaveQuota, p.IsActive, CASE WHEN m.Added = 1 THEN N'added' ELSE N'existing' END AS Row
FROM #Map m JOIN SKMDKMProgrammes s ON s.Id = m.SKMDKMProgrammeId JOIN Programmes p ON p.Id = m.ProgrammeId
ORDER BY m.SKMDKMProgrammeId;

SELECT p.Id, p.Code, p.Name, p.ProgrammeType, p.IsActive, (SELECT COUNT(*) FROM TVETEnrollments e WHERE e.ProgrammeId = p.Id) AS Enrollments
FROM Programmes p WHERE p.SchoolId = @TVETSchool OR UPPER(LTRIM(RTRIM(p.Name))) = N'ADI 2026'
ORDER BY p.Id;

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
