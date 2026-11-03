-- SKM module: add the SKMStudent role to AspNetRoles. (The DKM one is in DKM_AddRoles.sql.)
-- SKM / DKM staff hold TVETRegistry, TVETCoordinator or ADI_Instructor since 2026-10-28 (TVET_StaffRoles.sql),
-- so this no longer adds SKMRegistry or SKMInstructor; TVET_StaffRoles.sql moves anyone who has them and removes them.
-- Additive and idempotent - only inserts a role that doesn't exist yet, safe to re-run.
-- Touches AspNetRoles only. No existing row is changed or deleted.
-- Role names must match CMS_DataAccess/SKMConstants.cs (Role_SKMStudent).
-- Ids are lowercase GUID strings, the same format ASP.NET Identity uses for the existing roles.
SET NOCOUNT ON;
-- AspNetRoles has a filtered unique index (RoleNameIndex), which rejects inserts unless QUOTED_IDENTIFIER
-- is ON. SSMS turns it on by default; sqlcmd does not (unless run with -I), so set it here.
SET QUOTED_IDENTIFIER ON;

PRINT 'Preview - the SKM role if it already exists (0 rows on first run):';
SELECT Id, Name FROM AspNetRoles WHERE NormalizedName IN ('SKMSTUDENT');

INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
SELECT LOWER(CONVERT(nvarchar(36), NEWID())), r.Name, UPPER(r.Name), LOWER(CONVERT(nvarchar(36), NEWID()))
FROM (VALUES ('SKMStudent')) AS r(Name)
WHERE NOT EXISTS (SELECT 1 FROM AspNetRoles x WHERE x.NormalizedName = UPPER(r.Name));

PRINT 'After - should list SKMStudent:';
SELECT Id, Name FROM AspNetRoles WHERE NormalizedName IN ('SKMSTUDENT');
