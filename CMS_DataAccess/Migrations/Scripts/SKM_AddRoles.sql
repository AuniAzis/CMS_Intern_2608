-- SKM module: add the three SKM roles to AspNetRoles. (The DKM roles are in DKM_AddRoles.sql.)
-- Additive and idempotent - only inserts a role that doesn't exist yet, safe to re-run.
-- Touches AspNetRoles only. No existing row is changed or deleted.
-- Role names must match CMS_DataAccess/SKMConstants.cs (Role_SKMRegistry, Role_SKMInstructor, Role_SKMStudent).
-- Ids are lowercase GUID strings, the same format ASP.NET Identity uses for the existing roles.
SET NOCOUNT ON;
-- AspNetRoles has a filtered unique index (RoleNameIndex), which rejects inserts unless QUOTED_IDENTIFIER
-- is ON. SSMS turns it on by default; sqlcmd does not (unless run with -I), so set it here.
SET QUOTED_IDENTIFIER ON;

PRINT 'Preview - SKM roles that already exist (0 rows on first run):';
SELECT Id, Name FROM AspNetRoles WHERE NormalizedName IN ('SKMREGISTRY', 'SKMINSTRUCTOR', 'SKMSTUDENT');

INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
SELECT LOWER(CONVERT(nvarchar(36), NEWID())), r.Name, UPPER(r.Name), LOWER(CONVERT(nvarchar(36), NEWID()))
FROM (VALUES ('SKMRegistry'), ('SKMInstructor'), ('SKMStudent')) AS r(Name)
WHERE NOT EXISTS (SELECT 1 FROM AspNetRoles x WHERE x.NormalizedName = UPPER(r.Name));

PRINT 'After - should list all three SKM roles:';
SELECT Id, Name FROM AspNetRoles WHERE NormalizedName IN ('SKMREGISTRY', 'SKMINSTRUCTOR', 'SKMSTUDENT');
