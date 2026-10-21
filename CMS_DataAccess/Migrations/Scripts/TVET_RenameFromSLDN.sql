-- SLDN module renamed to TVET: rename the five SLDN tables and three SLDN-named columns.
--   SLDNStudents -> TVETStudents, SLDNClasses -> TVETClasses, SLDNCompanies -> TVETCompanies,
--   SLDNClassSchedules -> TVETClassSchedules, SLDNClassAttendances -> TVETClassAttendances;
--   TVETClasses.SLDNCompanyId -> TVETCompanyId; TVETClassAttendances.SLDNScheduleId / SLDNStudentId -> TVETScheduleId / TVETStudentId.
-- Every row is kept: tables and columns are renamed in place (sp_rename); the primary keys are dropped and added
-- again only to give them the new names. The SLDN tables have no foreign keys, views, procedures or triggers.
--
-- GENERATED from the EF migrations 20261019032533_RenameSLDNToTVETInCode (no database change; it records the C# rename)
-- and 20261019032656_RenameSLDNTablesToTVET with
--   dotnet ef migrations script 20261015073406_AddSKMDKMStudentBadge 20261019032656_RenameSLDNTablesToTVET --idempotent
-- Do not edit the SQL below by hand; change the entities and add a new migration instead (CLAUDE.md section 1).
--
-- Deploy it together with the code that uses the TVET names, and run TVET_RenameRoles.sql with it.
-- Idempotent: every step checks __EFMigrationsHistory first, so it is safe to re-run, and it records the migrations there.
-- Running it has the same effect as: dotnet ef database update --project CMS_DataAccess --startup-project CMSWeb_Server
--
-- Run from the solution folder (not from CMSWeb_Server):
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -i "CMS_DataAccess\Migrations\Scripts\TVET_RenameFromSLDN.sql"

SET QUOTED_IDENTIFIER ON;
GO
BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032533_RenameSLDNToTVETInCode')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019032533_RenameSLDNToTVETInCode', N'6.0.8');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    ALTER TABLE [SLDNStudents] DROP CONSTRAINT [PK_SLDNStudents];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    ALTER TABLE [SLDNCompanies] DROP CONSTRAINT [PK_SLDNCompanies];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    ALTER TABLE [SLDNClassSchedules] DROP CONSTRAINT [PK_SLDNClassSchedules];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    ALTER TABLE [SLDNClasses] DROP CONSTRAINT [PK_SLDNClasses];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    ALTER TABLE [SLDNClassAttendances] DROP CONSTRAINT [PK_SLDNClassAttendances];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    EXEC sp_rename N'[SLDNStudents]', N'TVETStudents';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    EXEC sp_rename N'[SLDNCompanies]', N'TVETCompanies';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    EXEC sp_rename N'[SLDNClassSchedules]', N'TVETClassSchedules';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    EXEC sp_rename N'[SLDNClasses]', N'TVETClasses';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    EXEC sp_rename N'[SLDNClassAttendances]', N'TVETClassAttendances';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    EXEC sp_rename N'[TVETClasses].[SLDNCompanyId]', N'TVETCompanyId', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    EXEC sp_rename N'[TVETClassAttendances].[SLDNStudentId]', N'TVETStudentId', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    EXEC sp_rename N'[TVETClassAttendances].[SLDNScheduleId]', N'TVETScheduleId', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    ALTER TABLE [TVETStudents] ADD CONSTRAINT [PK_TVETStudents] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    ALTER TABLE [TVETCompanies] ADD CONSTRAINT [PK_TVETCompanies] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    ALTER TABLE [TVETClassSchedules] ADD CONSTRAINT [PK_TVETClassSchedules] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    ALTER TABLE [TVETClasses] ADD CONSTRAINT [PK_TVETClasses] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    ALTER TABLE [TVETClassAttendances] ADD CONSTRAINT [PK_TVETClassAttendances] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261019032656_RenameSLDNTablesToTVET')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019032656_RenameSLDNTablesToTVET', N'6.0.8');
END;
GO

COMMIT;
GO
