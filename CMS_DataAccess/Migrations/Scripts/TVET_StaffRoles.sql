-- SKM / DKM staff roles (2026-10-28): one hierarchy of three roles for the SKM / DKM pages replaces the SKM and DKM
-- staff roles. What each role may do is decided in one place, SKMDKMStaffAccess (CMSWeb_Server/Helper/SKMAccessHelper.cs):
--   TVETRegistry     everything: programmes, batches, CUs, classes, students, registration forms, the import, every leave
--                    decision and sending attendance letters; also the TVET pages (was SKMRegistry / DKMRegistry)
--   TVETCoordinator  every batch, CU and class, and the instructor pages for every class; also the TVET pages (new)
--   ADI_Instructor   the batches and classes assigned to them, and no TVET page (new; was SKMInstructor / DKMInstructor)
-- TVETInstructor stays the TVET module's own instructor and is not touched.
--
-- What it changes (idempotent: anything already done is skipped):
--   1. AspNetRoles: adds TVETRegistry, TVETCoordinator and ADI_Instructor where they are missing.
--   2. AspNetUserRoles: every user with SKMRegistry or DKMRegistry gets TVETRegistry, and every user with SKMInstructor or
--      DKMInstructor gets ADI_Instructor (each once, skipped when they already have it).
--   3. AspNetUserRoles and AspNetRoles: the SKMRegistry, DKMRegistry, SKMInstructor and DKMInstructor links are removed, then
--      the four roles, so they can't be given to anyone by mistake. The app no longer knows them.
-- SKMStudent, DKMStudent, the users and every other role stay as they are. A signed-in user keeps their old roles in their
-- login cookie until they sign out and in again.
-- Each step shows the rows it will change first. Nothing is saved unless @Commit = 1.
-- With @InstructorsOnly = 1 it does only the instructor part: ADI_Instructor is added if missing, SKMInstructor /
-- DKMInstructor users get it and those two roles go. The registry roles and TVETCoordinator wait for a run with 0.
--
-- Run it with the deploy that has the new roles: until it runs, the SKM / DKM staff can't open their pages. Run it after
-- TVET_RenameRoles.sql, which renames the SLDN roles to TVETRegistry / TVETInstructor and keeps their users; run before it,
-- this would add empty TVET roles beside the SLDN ones.
-- Run from the solution folder (-b stops at the first error):
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -b -i "CMS_DataAccess\Migrations\Scripts\TVET_StaffRoles.sql"

SET QUOTED_IDENTIFIER ON;   -- AspNetRoles has a filtered unique index (RoleNameIndex); sqlcmd doesn't turn this on by itself
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Commit bit = 0;            -- 0 = dry run (roll back at the end), 1 = save
DECLARE @InstructorsOnly bit = 0;   -- 1 = only SKMInstructor / DKMInstructor -> ADI_Instructor (see above)

CREATE TABLE #Summary (Step int, What nvarchar(200), Rows int);

-- Which old role becomes which new one
CREATE TABLE #Map (OldNormalized nvarchar(256) PRIMARY KEY, NewName nvarchar(256));
INSERT INTO #Map VALUES
    (N'SKMREGISTRY', N'TVETRegistry'),
    (N'DKMREGISTRY', N'TVETRegistry'),
    (N'SKMINSTRUCTOR', N'ADI_Instructor'),
    (N'DKMINSTRUCTOR', N'ADI_Instructor');
IF @InstructorsOnly = 1
    DELETE FROM #Map WHERE NewName <> N'ADI_Instructor';

-- The roles this run adds where missing
CREATE TABLE #NewRole (Name nvarchar(256) PRIMARY KEY);
INSERT INTO #NewRole VALUES (N'TVETRegistry'), (N'TVETCoordinator'), (N'ADI_Instructor');
IF @InstructorsOnly = 1
    DELETE FROM #NewRole WHERE Name <> N'ADI_Instructor';

-- Preview: the roles and how many users hold each
SELECT 'Role now' AS Preview, r.Name, COUNT(ur.UserId) AS Users
FROM AspNetRoles r LEFT JOIN AspNetUserRoles ur ON ur.RoleId = r.Id
WHERE r.NormalizedName IN (N'SKMREGISTRY', N'DKMREGISTRY', N'SKMINSTRUCTOR', N'DKMINSTRUCTOR',
                           N'TVETREGISTRY', N'TVETCOORDINATOR', N'ADI_INSTRUCTOR', N'TVETINSTRUCTOR')
GROUP BY r.Name
ORDER BY r.Name;
SELECT 'Role to add' AS Preview, n.Name
FROM #NewRole n
WHERE NOT EXISTS (SELECT 1 FROM AspNetRoles x WHERE x.NormalizedName = UPPER(n.Name));
SELECT 'Users to give the new role' AS Preview, m.NewName AS Role, COUNT(DISTINCT ur.UserId) AS Users
FROM AspNetUserRoles ur
JOIN AspNetRoles r ON r.Id = ur.RoleId
JOIN #Map m ON m.OldNormalized = r.NormalizedName
WHERE NOT EXISTS (SELECT 1 FROM AspNetUserRoles x JOIN AspNetRoles xr ON xr.Id = x.RoleId
                  WHERE x.UserId = ur.UserId AND xr.NormalizedName = UPPER(m.NewName))
GROUP BY m.NewName;

BEGIN TRANSACTION;

------------------------------------------------------------------------------------------------------------------------
-- 1. The three roles
------------------------------------------------------------------------------------------------------------------------
INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
SELECT LOWER(CONVERT(nvarchar(36), NEWID())), n.Name, UPPER(n.Name), LOWER(CONVERT(nvarchar(36), NEWID()))
FROM #NewRole n
WHERE NOT EXISTS (SELECT 1 FROM AspNetRoles x WHERE x.NormalizedName = UPPER(n.Name));
INSERT INTO #Summary SELECT 1, N'Roles added', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 2. SKM / DKM registry -> TVETRegistry, SKM / DKM instructor -> ADI_Instructor
------------------------------------------------------------------------------------------------------------------------
INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT DISTINCT ur.UserId, nr.Id
FROM AspNetUserRoles ur
JOIN AspNetRoles r ON r.Id = ur.RoleId
JOIN #Map m ON m.OldNormalized = r.NormalizedName
JOIN AspNetRoles nr ON nr.NormalizedName = UPPER(m.NewName)
WHERE NOT EXISTS (SELECT 1 FROM AspNetUserRoles x WHERE x.UserId = ur.UserId AND x.RoleId = nr.Id);
INSERT INTO #Summary SELECT 2, N'Users given a TVET role', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 3. The old staff roles go (every holder now has the new role)
------------------------------------------------------------------------------------------------------------------------
DELETE ur
FROM AspNetUserRoles ur
JOIN AspNetRoles r ON r.Id = ur.RoleId
JOIN #Map m ON m.OldNormalized = r.NormalizedName;
INSERT INTO #Summary SELECT 3, N'Old SKM / DKM staff role links removed', @@ROWCOUNT;
DELETE r
FROM AspNetRoles r
JOIN #Map m ON m.OldNormalized = r.NormalizedName;
INSERT INTO #Summary SELECT 3, N'Old SKM / DKM staff roles removed', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- Summary
------------------------------------------------------------------------------------------------------------------------
SELECT Step, What, Rows FROM #Summary ORDER BY Step, What;
SELECT 'Role after' AS Result, r.Name, COUNT(ur.UserId) AS Users
FROM AspNetRoles r LEFT JOIN AspNetUserRoles ur ON ur.RoleId = r.Id
WHERE r.NormalizedName IN (N'SKMREGISTRY', N'DKMREGISTRY', N'SKMINSTRUCTOR', N'DKMINSTRUCTOR',
                           N'TVETREGISTRY', N'TVETCOORDINATOR', N'ADI_INSTRUCTOR', N'TVETINSTRUCTOR', N'SKMSTUDENT', N'DKMSTUDENT')
GROUP BY r.Name
ORDER BY r.Name;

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
