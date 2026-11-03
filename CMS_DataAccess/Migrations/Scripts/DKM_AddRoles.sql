-- DKM module: add the DKMStudent role to AspNetRoles.
-- SKM / DKM staff hold TVETRegistry, TVETCoordinator or ADI_Instructor since 2026-10-28 (TVET_StaffRoles.sql),
-- so this no longer adds DKMRegistry or DKMInstructor; TVET_StaffRoles.sql moves anyone who has them and removes them.
-- Additive and idempotent - only inserts a role that doesn't exist yet, safe to re-run.
-- (DKMStudent may already exist from the 2026-10-14 run of SKM_AddRoles.sql; it is then skipped.)
-- Touches AspNetRoles only. No existing row is changed or deleted.
-- Role names must match CMS_DataAccess/DKMConstants.cs (Role_DKMStudent).
-- Ids are lowercase GUID strings, the same format ASP.NET Identity uses for the existing roles.
--
-- Run from the solution folder:
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -i "CMS_DataAccess\Migrations\Scripts\DKM_AddRoles.sql"
SET NOCOUNT ON;
-- AspNetRoles has a filtered unique index (RoleNameIndex), which rejects inserts unless QUOTED_IDENTIFIER
-- is ON. SSMS turns it on by default; sqlcmd does not (unless run with -I), so set it here.
SET QUOTED_IDENTIFIER ON;

PRINT 'Preview - the DKM role if it already exists:';
SELECT Id, Name FROM AspNetRoles WHERE NormalizedName IN ('DKMSTUDENT');

INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
SELECT LOWER(CONVERT(nvarchar(36), NEWID())), r.Name, UPPER(r.Name), LOWER(CONVERT(nvarchar(36), NEWID()))
FROM (VALUES ('DKMStudent')) AS r(Name)
WHERE NOT EXISTS (SELECT 1 FROM AspNetRoles x WHERE x.NormalizedName = UPPER(r.Name));

PRINT 'After - should list DKMStudent:';
SELECT Id, Name FROM AspNetRoles WHERE NormalizedName IN ('DKMSTUDENT');
