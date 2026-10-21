-- SLDN module renamed to TVET: rename the two SLDN roles in AspNetRoles.
--   SLDNRegistry   -> TVETRegistry
--   SLDNInstructor -> TVETInstructor
-- The code (page [Authorize] attributes, NavMenu, UserRepository.GetAllInstructor) uses the TVET names, so run this
-- together with the deploy that contains the rename. Users keep their roles: AspNetUserRoles links by RoleId, which
-- doesn't change. A signed-in user keeps the old role name in their login cookie until they sign out and in again.
--
-- Idempotent and safe to re-run. For each role:
--   - the SLDN role exists and the TVET one doesn't: it is renamed (Name, NormalizedName, ConcurrencyStamp);
--   - neither exists: the TVET role is added, so the TVET pages have a role to grant;
--   - the TVET role already exists: nothing is changed (an SLDN role left beside it is reported, to merge by hand).
-- Touches AspNetRoles only. No row is deleted.
--
-- Run from the solution folder (not from CMSWeb_Server):
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -i "CMS_DataAccess\Migrations\Scripts\TVET_RenameRoles.sql"
SET NOCOUNT ON;
-- AspNetRoles has a filtered unique index (RoleNameIndex), which rejects changes unless QUOTED_IDENTIFIER is ON.
-- SSMS turns it on by default; sqlcmd does not (unless run with -I), so set it here.
SET QUOTED_IDENTIFIER ON;

PRINT 'Preview - SLDN / TVET roles and how many users hold each:';
SELECT r.Id, r.Name, COUNT(ur.UserId) AS Users
FROM AspNetRoles r LEFT JOIN AspNetUserRoles ur ON ur.RoleId = r.Id
WHERE r.NormalizedName IN ('SLDNREGISTRY', 'SLDNINSTRUCTOR', 'TVETREGISTRY', 'TVETINSTRUCTOR')
GROUP BY r.Id, r.Name;

BEGIN TRANSACTION;

UPDATE r SET Name = m.NewName, NormalizedName = UPPER(m.NewName), ConcurrencyStamp = LOWER(CONVERT(nvarchar(36), NEWID()))
FROM AspNetRoles r
JOIN (VALUES ('SLDNREGISTRY', 'TVETRegistry'), ('SLDNINSTRUCTOR', 'TVETInstructor')) AS m(OldNormalized, NewName)
  ON r.NormalizedName = m.OldNormalized
WHERE NOT EXISTS (SELECT 1 FROM AspNetRoles x WHERE x.NormalizedName = UPPER(m.NewName));

INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
SELECT LOWER(CONVERT(nvarchar(36), NEWID())), m.NewName, UPPER(m.NewName), LOWER(CONVERT(nvarchar(36), NEWID()))
FROM (VALUES ('TVETRegistry'), ('TVETInstructor')) AS m(NewName)
WHERE NOT EXISTS (SELECT 1 FROM AspNetRoles x WHERE x.NormalizedName = UPPER(m.NewName));

COMMIT;

PRINT 'After - should list TVETRegistry and TVETInstructor, and no SLDN role:';
SELECT r.Id, r.Name, COUNT(ur.UserId) AS Users
FROM AspNetRoles r LEFT JOIN AspNetUserRoles ur ON ur.RoleId = r.Id
WHERE r.NormalizedName IN ('SLDNREGISTRY', 'SLDNINSTRUCTOR', 'TVETREGISTRY', 'TVETINSTRUCTOR')
GROUP BY r.Id, r.Name;
