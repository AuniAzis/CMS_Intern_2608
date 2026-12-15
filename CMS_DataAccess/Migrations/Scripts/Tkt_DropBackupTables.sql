-- Drop the two old ticket backup tables (2026-11-12). DELETES DATA. Run only with approval, after a backup.
--
-- TktTickets_Backup2 (43 rows, tickets created 2023-01 to 2024-11) and TktTicketUpdates_Backup (80 rows) are copies
-- someone made by hand. They are not in the EF model and no code reads them. Every row's Id is still in the live table
-- (TktTickets / TktTicketUpdates). On 2026-11-12 the copies differed from the live rows only in:
--   - 2 tickets (42, 43): Status, IsClosed and UpdatedDate: the backup has them In Progress, from before they were closed;
--   - 1 ticket (36): WIPDate;
--   - 5 updates (12, 13, 14, 37, 67): CreatedDate and UpdatedDate (the live rows have the earlier, corrected dates).
-- That old state is all that is lost; the preview lists it by Id first. Nothing in the live tables changes.
--
-- First run with @Commit = 0 (dry run: shows the preview, drops nothing), then @Commit = 1.
-- Re-running: safe (a table that is already gone is skipped).
--
-- Run from the solution folder:
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -b -i "CMS_DataAccess\Migrations\Scripts\Tkt_DropBackupTables.sql"

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Commit bit = 0;   -- 0 = dry run (drops nothing), 1 = drop

-- Preview: the rows that differ from the live table (ids and columns only).
IF OBJECT_ID(N'dbo.TktTickets_Backup2', N'U') IS NOT NULL
BEGIN
    EXEC sp_executesql N'
        SELECT N''TktTickets_Backup2'' AS BackupTable, COUNT(*) AS BackupRows,
               SUM(CASE WHEN l.Id IS NULL THEN 1 ELSE 0 END) AS NotInLiveTable
        FROM dbo.TktTickets_Backup2 b LEFT JOIN dbo.TktTickets l ON l.Id = b.Id;
        SELECT b.Id, b.Status AS BackupStatus, l.Status AS LiveStatus, b.IsClosed AS BackupIsClosed, l.IsClosed AS LiveIsClosed,
               b.UpdatedDate AS BackupUpdatedDate, l.UpdatedDate AS LiveUpdatedDate
        FROM dbo.TktTickets_Backup2 b JOIN dbo.TktTickets l ON l.Id = b.Id
        WHERE NOT (b.Status = l.Status OR (b.Status IS NULL AND l.Status IS NULL))
           OR NOT (b.IsClosed = l.IsClosed OR (b.IsClosed IS NULL AND l.IsClosed IS NULL))
           OR NOT (b.UpdatedDate = l.UpdatedDate OR (b.UpdatedDate IS NULL AND l.UpdatedDate IS NULL))
           OR NOT (b.WIPDate = l.WIPDate OR (b.WIPDate IS NULL AND l.WIPDate IS NULL));';
END
ELSE
    SELECT N'TktTickets_Backup2 is already gone' AS Note;

IF OBJECT_ID(N'dbo.TktTicketUpdates_Backup', N'U') IS NOT NULL
BEGIN
    EXEC sp_executesql N'
        SELECT N''TktTicketUpdates_Backup'' AS BackupTable, COUNT(*) AS BackupRows,
               SUM(CASE WHEN l.Id IS NULL THEN 1 ELSE 0 END) AS NotInLiveTable
        FROM dbo.TktTicketUpdates_Backup b LEFT JOIN dbo.TktTicketUpdates l ON l.Id = b.Id;
        SELECT b.Id, b.CreatedDate AS BackupCreatedDate, l.CreatedDate AS LiveCreatedDate,
               b.UpdatedDate AS BackupUpdatedDate, l.UpdatedDate AS LiveUpdatedDate
        FROM dbo.TktTicketUpdates_Backup b JOIN dbo.TktTicketUpdates l ON l.Id = b.Id
        WHERE NOT (b.CreatedDate = l.CreatedDate OR (b.CreatedDate IS NULL AND l.CreatedDate IS NULL))
           OR NOT (b.UpdatedDate = l.UpdatedDate OR (b.UpdatedDate IS NULL AND l.UpdatedDate IS NULL));';
END
ELSE
    SELECT N'TktTicketUpdates_Backup is already gone' AS Note;

-- A backup row whose Id is missing from the live table would be a ticket that exists nowhere else: never drop that.
IF OBJECT_ID(N'dbo.TktTickets_Backup2', N'U') IS NOT NULL
   AND EXISTS (SELECT 1 FROM dbo.TktTickets_Backup2 b WHERE NOT EXISTS (SELECT 1 FROM dbo.TktTickets l WHERE l.Id = b.Id))
    THROW 50020, 'TktTickets_Backup2 has a ticket that is not in TktTickets. Nothing dropped.', 1;
IF OBJECT_ID(N'dbo.TktTicketUpdates_Backup', N'U') IS NOT NULL
   AND EXISTS (SELECT 1 FROM dbo.TktTicketUpdates_Backup b WHERE NOT EXISTS (SELECT 1 FROM dbo.TktTicketUpdates l WHERE l.Id = b.Id))
    THROW 50021, 'TktTicketUpdates_Backup has an update that is not in TktTicketUpdates. Nothing dropped.', 1;

IF @Commit = 1
BEGIN
    BEGIN TRANSACTION;
    DROP TABLE IF EXISTS dbo.TktTickets_Backup2;
    DROP TABLE IF EXISTS dbo.TktTicketUpdates_Backup;
    COMMIT TRANSACTION;
    SELECT N'DROPPED' AS Result;
END
ELSE
    SELECT N'DRY RUN: nothing dropped' AS Result;
