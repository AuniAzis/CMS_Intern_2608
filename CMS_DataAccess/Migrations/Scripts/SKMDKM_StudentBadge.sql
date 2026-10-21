-- SKM and DKM modules: the student badge (access card) number, filled in by the bulk student import.
-- Adds one nullable column, StudentBadge, to SKMStudents and to DKMStudents.
--
-- GENERATED from the EF migration 20261015073406_AddSKMDKMStudentBadge with
--   dotnet ef migrations script 20261014082007_AddSKMDKMRegistrationForm 20261015073406_AddSKMDKMStudentBadge --idempotent
-- Do not edit the SQL below by hand; change the entities and add a new migration instead (CLAUDE.md section 1).
--
-- Additive and idempotent: the new column is nullable, so existing student rows stay valid and unchanged; every
-- step checks __EFMigrationsHistory first, so it is safe to re-run, and it records the migration there.
-- Running it has the same effect as: dotnet ef database update --project CMS_DataAccess --startup-project CMSWeb_Server
-- (Already applied to the local CMS-0-4 on 15 Oct 2026.)
--
-- Run from the solution folder (not from CMSWeb_Server):
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -i "CMS_DataAccess\Migrations\Scripts\SKMDKM_StudentBadge.sql"

SET QUOTED_IDENTIFIER ON;
GO
BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261015073406_AddSKMDKMStudentBadge')
BEGIN
    ALTER TABLE [SKMStudents] ADD [StudentBadge] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261015073406_AddSKMDKMStudentBadge')
BEGIN
    ALTER TABLE [DKMStudents] ADD [StudentBadge] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261015073406_AddSKMDKMStudentBadge')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261015073406_AddSKMDKMStudentBadge', N'6.0.8');
END;
GO

COMMIT;
GO
