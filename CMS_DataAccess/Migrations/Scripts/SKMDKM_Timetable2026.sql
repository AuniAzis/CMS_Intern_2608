-- Courses and classes from the 2026 SKM / DKM timetable ("SKM_DKM Timetable - Google Sheets", 2026-10-23).
--
-- What it changes (idempotent: anything already there is skipped):
--   1. Courses (SKMDKMCourses), code MC-091-<level>:2016-<unit>: SKM II & III level 2 C01-C05 and level 3 C01-C07,
--      DKM level 4 C01-C05, with the months the timetable gives.
--   2. The head instructors the timetable names clearly get the instructor role of their class's module (AspNetUserRoles):
--      SKMInstructor for Sarmila (B1), Azraie (B2), Asyraf (B3), Afeeqah (B4), Zalikha (B5); DKMInstructor for Firdaus
--      Hamzah (DKM B1) and Dasvindiren (DKM B3). An account that doesn't match exactly one user is skipped and listed.
--   3. Classes, named like their batches: the existing SKM ADI B2 / SKM ADI B5 / DKM ADI B3 become ADI SKM B2 / ADI SKM B5
--      / ADI DKM B3 (their students and attendance stay); new classes ADI SKM B1, B3, B4, B6, B7, B8 and ADI DKM B1, B2.
--      Each class's instructor is its head instructor above; B6, B7, B8 and DKM B2 (and any class whose head instructor
--      wasn't found) get the placeholder instructor dummy1_insructor until the registry picks someone.
-- Nothing is saved unless @Commit = 1.
--
-- Run after SKMDKM_ProgrammesAndBatches.sql (the programmes "SKM II & III" and "DKM"). From the solution folder:
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -b -i "CMS_DataAccess\Migrations\Scripts\SKMDKM_Timetable2026.sql"

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Commit bit = 0;   -- 0 = dry run (roll back at the end), 1 = save

IF OBJECT_ID(N'SKMDKMCourses') IS NULL
    THROW 50201, 'Apply the AddSKMDKMIntakesAndCourses migration first.', 1;

DECLARE @now datetime2 = DATEADD(HOUR, 8, SYSUTCDATETIME());
DECLARE @SKMProg int = (SELECT TOP 1 Id FROM SKMDKMProgrammes WHERE Module = N'SKM' ORDER BY Id);
DECLARE @DKMProg int = (SELECT TOP 1 Id FROM SKMDKMProgrammes WHERE Module = N'DKM' ORDER BY Id);
DECLARE @SKMName nvarchar(200) = (SELECT Name FROM SKMDKMProgrammes WHERE Id = @SKMProg);
DECLARE @DKMName nvarchar(200) = (SELECT Name FROM SKMDKMProgrammes WHERE Id = @DKMProg);
IF @SKMProg IS NULL OR @DKMProg IS NULL
    THROW 50202, 'The SKM or DKM programme is missing.', 1;

DECLARE @SKMRole nvarchar(450) = (SELECT Id FROM AspNetRoles WHERE Name = N'SKMInstructor');
DECLARE @DKMRole nvarchar(450) = (SELECT Id FROM AspNetRoles WHERE Name = N'DKMInstructor');
IF @SKMRole IS NULL OR @DKMRole IS NULL
    THROW 50203, 'The SKMInstructor or DKMInstructor role is missing (SKM_AddRoles.sql / DKM_AddRoles.sql).', 1;

-- The placeholder instructor
DECLARE @Placeholder uniqueidentifier = (SELECT TOP 1 CAST(Id AS uniqueidentifier) FROM AspNetUsers WHERE Email LIKE N'dummy1[_]insructor@%');
IF @Placeholder IS NULL
    THROW 50204, 'The placeholder instructor account dummy1_insructor was not found.', 1;

-- ----- What the timetable says -----
CREATE TABLE #Course (Module nvarchar(3), Lvl int, Unit nvarchar(10), Name nvarchar(200), Months int);
INSERT INTO #Course VALUES
    (N'SKM', 2, N'C01', N'Technical Drawing', 1),
    (N'SKM', 2, N'C02', N'Control Programming', 2),
    (N'SKM', 2, N'C03', N'Fabrication', 1),
    (N'SKM', 2, N'C04', N'Sub-Assembling - Electronic, Electrical, Mechanical, Pneumatic & Hydraulic', 3),
    (N'SKM', 2, N'C05', N'Servicing', 1),
    (N'SKM', 3, N'C01', N'CAD Drawing', 2),
    (N'SKM', 3, N'C02', N'Mechanical System Assembling', 1),
    (N'SKM', 3, N'C03', N'Electrical & Electronic System Assembling', 2),
    (N'SKM', 3, N'C04', N'Calibration', 1),
    (N'SKM', 3, N'C05', N'System Maintenance', 1),
    (N'SKM', 3, N'C06', N'Control Programming - PLC, Arduino', 2),
    (N'SKM', 3, N'C07', N'Support Supervision', 1),
    (N'DKM', 4, N'C01', N'Drawing', 2),
    (N'DKM', 4, N'C02', N'Integration', 3),
    (N'DKM', 4, N'C03', N'Installation & Commissioning', 3),
    (N'DKM', 4, N'C04', N'Maintenance', 2),
    (N'DKM', 4, N'C05', N'Project', 2);

-- Each class, its old name (when it exists already) and its head instructor's account (the part of the email before @)
CREATE TABLE #Class (Module nvarchar(3), Name nvarchar(200), OldName nvarchar(200) NULL, Account nvarchar(256) NULL,
                     UserId uniqueidentifier NULL, UserKey nvarchar(450) NULL, Matches int NOT NULL DEFAULT 0);
INSERT INTO #Class (Module, Name, OldName, Account) VALUES
    (N'SKM', N'ADI SKM B1', NULL,          N'sarmila.shaikh-a-rahim'),
    (N'SKM', N'ADI SKM B2', N'SKM ADI B2', N'mohammad-azraie.johari'),
    (N'SKM', N'ADI SKM B3', NULL,          N'muhammad-asyraf.mat-nawawi'),
    (N'SKM', N'ADI SKM B4', NULL,          N'nurul-afeeqah.ibrahim'),
    (N'SKM', N'ADI SKM B5', N'SKM ADI B5', N'nur-zalikha.mohmad-khalid'),
    (N'SKM', N'ADI SKM B6', NULL,          NULL),
    (N'SKM', N'ADI SKM B7', NULL,          NULL),
    (N'SKM', N'ADI SKM B8', NULL,          NULL),
    (N'DKM', N'ADI DKM B1', NULL,          N'muhamad-firdaus.hamzah'),
    (N'DKM', N'ADI DKM B2', NULL,          NULL),
    (N'DKM', N'ADI DKM B3', N'DKM ADI B3', N'dasvindiren.partiven');
UPDATE c SET c.Matches = (SELECT COUNT(*) FROM AspNetUsers u WHERE u.Email LIKE c.Account + N'@%'),
             c.UserKey = (SELECT TOP 1 u.Id FROM AspNetUsers u WHERE u.Email LIKE c.Account + N'@%')
FROM #Class c WHERE c.Account IS NOT NULL;
UPDATE #Class SET UserKey = NULL WHERE Matches <> 1;   -- skip anything ambiguous
UPDATE #Class SET UserId = CAST(UserKey AS uniqueidentifier) WHERE UserKey IS NOT NULL;   -- AspNetUsers.Id as stored, for the roles

-- ----- Preview -----
SELECT N'Course to add' AS Change, c.Module, c.Lvl AS Level,
       N'MC-091-' + CAST(c.Lvl AS nvarchar(2)) + N':2016-' + c.Unit AS Code, c.Name, c.Months
FROM #Course c
WHERE NOT EXISTS (SELECT 1 FROM SKMDKMCourses x WHERE x.Code = N'MC-091-' + CAST(c.Lvl AS nvarchar(2)) + N':2016-' + c.Unit);
SELECT CASE WHEN c.OldName IS NOT NULL THEN N'Class to rename' ELSE N'Class to add' END AS Change, c.Module, c.OldName, c.Name,
       ISNULL(c.Account, N'(placeholder)') AS Instructor,
       CASE WHEN c.Account IS NOT NULL AND c.Matches <> 1 THEN N'account not found once: placeholder' ELSE N'' END AS Note
FROM #Class c
WHERE (c.Module = N'SKM' AND NOT EXISTS (SELECT 1 FROM SKMClasses x WHERE x.Name = c.Name))
   OR (c.Module = N'DKM' AND NOT EXISTS (SELECT 1 FROM DKMClasses x WHERE x.Name = c.Name));
SELECT N'Role to give' AS Change, c.Account, CASE c.Module WHEN N'DKM' THEN N'DKMInstructor' ELSE N'SKMInstructor' END AS Role
FROM #Class c
WHERE c.UserId IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM AspNetUserRoles ur WHERE ur.UserId = c.UserKey
                  AND ur.RoleId = CASE c.Module WHEN N'DKM' THEN @DKMRole ELSE @SKMRole END);

CREATE TABLE #Summary (Step int, What nvarchar(200), Rows int);

BEGIN TRANSACTION;

------------------------------------------------------------------------------------------------------------------------
-- 1. Courses
------------------------------------------------------------------------------------------------------------------------
INSERT INTO SKMDKMCourses (SKMDKMProgrammeId, Level, UnitCode, Code, Name, DurationMonths, Description, IsActive,
                           CreatedDate, CreatedByUserId, UpdatedDate, UpdatedByUserId)
SELECT CASE c.Module WHEN N'DKM' THEN @DKMProg ELSE @SKMProg END, c.Lvl, c.Unit,
       N'MC-091-' + CAST(c.Lvl AS nvarchar(2)) + N':2016-' + c.Unit, c.Name, c.Months, NULL, 1, @now, NULL, @now, NULL
FROM #Course c
WHERE NOT EXISTS (SELECT 1 FROM SKMDKMCourses x WHERE x.Code = N'MC-091-' + CAST(c.Lvl AS nvarchar(2)) + N':2016-' + c.Unit);
INSERT INTO #Summary SELECT 1, N'Courses added', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 2. Instructor roles for the head instructors found
------------------------------------------------------------------------------------------------------------------------
INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT DISTINCT c.UserKey, CASE c.Module WHEN N'DKM' THEN @DKMRole ELSE @SKMRole END
FROM #Class c
WHERE c.UserKey IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM AspNetUserRoles ur WHERE ur.UserId = c.UserKey
                  AND ur.RoleId = CASE c.Module WHEN N'DKM' THEN @DKMRole ELSE @SKMRole END);
INSERT INTO #Summary SELECT 2, N'Instructor roles given', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 3. Classes: rename the existing ones, add the rest; each with its head instructor (else the placeholder)
------------------------------------------------------------------------------------------------------------------------
UPDATE s SET s.Name = c.Name, s.Programme = @SKMName, s.InstructorId = ISNULL(c.UserId, s.InstructorId), s.UpdatedDate = @now
FROM SKMClasses s JOIN #Class c ON c.Module = N'SKM' AND c.OldName = s.Name
WHERE NOT EXISTS (SELECT 1 FROM SKMClasses x WHERE x.Name = c.Name);
INSERT INTO #Summary SELECT 3, N'SKM classes renamed', @@ROWCOUNT;
UPDATE d SET d.Name = c.Name, d.Programme = @DKMName, d.InstructorId = ISNULL(c.UserId, d.InstructorId), d.UpdatedDate = @now
FROM DKMClasses d JOIN #Class c ON c.Module = N'DKM' AND c.OldName = d.Name
WHERE NOT EXISTS (SELECT 1 FROM DKMClasses x WHERE x.Name = c.Name);
INSERT INTO #Summary SELECT 3, N'DKM classes renamed', @@ROWCOUNT;

INSERT INTO SKMClasses (Name, Programme, InstructorId, IsActive, CreatedDate, CreatedByUserId, UpdatedDate)
SELECT c.Name, @SKMName, ISNULL(c.UserId, @Placeholder), 1, @now, '00000000-0000-0000-0000-000000000000', @now
FROM #Class c
WHERE c.Module = N'SKM' AND NOT EXISTS (SELECT 1 FROM SKMClasses x WHERE x.Name = c.Name)
  AND (c.OldName IS NULL OR NOT EXISTS (SELECT 1 FROM SKMClasses x WHERE x.Name = c.OldName));
INSERT INTO #Summary SELECT 3, N'SKM classes added', @@ROWCOUNT;
INSERT INTO DKMClasses (Name, Programme, InstructorId, IsActive, CreatedDate, CreatedByUserId, UpdatedDate)
SELECT c.Name, @DKMName, ISNULL(c.UserId, @Placeholder), 1, @now, '00000000-0000-0000-0000-000000000000', @now
FROM #Class c
WHERE c.Module = N'DKM' AND NOT EXISTS (SELECT 1 FROM DKMClasses x WHERE x.Name = c.Name)
  AND (c.OldName IS NULL OR NOT EXISTS (SELECT 1 FROM DKMClasses x WHERE x.Name = c.OldName));
INSERT INTO #Summary SELECT 3, N'DKM classes added', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- Summary
------------------------------------------------------------------------------------------------------------------------
SELECT Step, What, Rows FROM #Summary ORDER BY Step, What;
SELECT c.Account AS HeadInstructorNotFound FROM #Class c WHERE c.Account IS NOT NULL AND c.Matches <> 1;
SELECT N'SKM' AS Module, s.Id, s.Name, s.Programme, LEFT(u.Email, CHARINDEX(N'@', u.Email + N'@') - 1) AS Instructor
FROM SKMClasses s LEFT JOIN AspNetUsers u ON u.Id = CAST(s.InstructorId AS nvarchar(450))
UNION ALL
SELECT N'DKM', d.Id, d.Name, d.Programme, LEFT(u.Email, CHARINDEX(N'@', u.Email + N'@') - 1)
FROM DKMClasses d LEFT JOIN AspNetUsers u ON u.Id = CAST(d.InstructorId AS nvarchar(450))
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
