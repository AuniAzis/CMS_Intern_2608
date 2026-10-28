-- Leave quotas become per programme (2026-10-26): a student with no quota of their own (TVETEnrollments.LeaveQuota NULL)
-- follows their programme's (SKMDKMProgrammes.LeaveQuota, or else the default of 9 days).
--
-- What it changes (idempotent: a quota already NULL is skipped):
--   SKM / DKM enrollments whose stored quota equals what their programme gives now get NULL, so they follow the programme
--   when its quota is changed on the Programme page. Their quota today does not change. A quota that differs from the
--   programme's is the student's own and is kept.
-- Nothing is saved unless @Commit = 1.
--
-- Run after the AddSKMDKMProgrammePolicy migration. From the solution folder:
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -b -i "CMS_DataAccess\Migrations\Scripts\SKMDKM_LeaveQuota_FollowProgramme.sql"

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Commit bit = 0;   -- 0 = dry run (roll back at the end), 1 = save
DECLARE @DefaultLeaveQuota float = 9;   -- SKMConstants.DefaultLeaveQuota = DKMConstants.DefaultLeaveQuota

IF COL_LENGTH(N'SKMDKMProgrammes', N'LeaveQuota') IS NULL
    THROW 50401, 'Apply the AddSKMDKMProgrammePolicy migration first.', 1;

-- Preview: stored quotas per programme, and which would follow the programme
SELECT p.Module, p.Name, COALESCE(p.LeaveQuota, @DefaultLeaveQuota) AS ProgrammeQuota, e.LeaveQuota AS StoredQuota,
       CASE WHEN e.LeaveQuota = COALESCE(p.LeaveQuota, @DefaultLeaveQuota) THEN 'follow the programme' ELSE 'keep (own quota)' END AS Becomes,
       COUNT(*) AS Students
FROM TVETEnrollments e
JOIN SKMDKMProgrammes p ON p.Id = e.SKMDKMProgrammeId
WHERE p.Module IN (N'SKM', N'DKM') AND e.LeaveQuota IS NOT NULL
GROUP BY p.Module, p.Name, p.LeaveQuota, e.LeaveQuota
ORDER BY p.Module, p.Name, e.LeaveQuota;

BEGIN TRANSACTION;

UPDATE e SET e.LeaveQuota = NULL
FROM TVETEnrollments e
JOIN SKMDKMProgrammes p ON p.Id = e.SKMDKMProgrammeId
WHERE p.Module IN (N'SKM', N'DKM')
  AND e.LeaveQuota IS NOT NULL
  AND e.LeaveQuota = COALESCE(p.LeaveQuota, @DefaultLeaveQuota);
SELECT @@ROWCOUNT AS StudentsNowFollowingTheirProgramme;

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
