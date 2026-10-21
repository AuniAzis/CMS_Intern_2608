-- SKM / DKM programme list (the Programme tab): replaces the class custom fields of 2026-10-20 with programme custom
-- fields. Drops the empty SKMClassCustomFields and DKMClassCustomFields tables, points SKMStudentCustomFieldValues /
-- DKMStudentCustomFieldValues (also empty) at the new fields by renaming their field column, and adds the
-- SKMDKMProgrammes and SKMDKMProgrammeCustomFields tables. No table it drops or renames has any rows.
--
-- GENERATED from the EF migration 20261021022156_AddSKMDKMProgrammes with
--   dotnet ef migrations script 20261020061857_AddSKMDKMClassCustomFields 20261021022156_AddSKMDKMProgrammes --idempotent
-- Do not edit the SQL below by hand; change the entities and add a new migration instead (CLAUDE.md section 1).
--
-- Idempotent: every step checks __EFMigrationsHistory first, so it is safe to re-run, and it records the migration.
-- Running it has the same effect as: dotnet ef database update --project CMS_DataAccess --startup-project CMSWeb_Server
-- Then run SKMDKM_SeedProgrammes.sql to add the two existing programmes to the new list.
-- (Both already applied to the local CMS-0-4 on 21 Oct 2026.)
--
-- Run from the solution folder (not from CMSWeb_Server):
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -i "CMS_DataAccess\Migrations\Scripts\SKMDKM_Programmes.sql"

SET QUOTED_IDENTIFIER ON;
GO
BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    ALTER TABLE [DKMStudentCustomFieldValues] DROP CONSTRAINT [FK_DKMStudentCustomFieldValues_DKMClassCustomFields_DKMClassCustomFieldId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    ALTER TABLE [SKMStudentCustomFieldValues] DROP CONSTRAINT [FK_SKMStudentCustomFieldValues_SKMClassCustomFields_SKMClassCustomFieldId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    DROP TABLE [DKMClassCustomFields];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    DROP TABLE [SKMClassCustomFields];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    EXEC sp_rename N'[SKMStudentCustomFieldValues].[SKMClassCustomFieldId]', N'SKMDKMProgrammeCustomFieldId', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    EXEC sp_rename N'[SKMStudentCustomFieldValues].[IX_SKMStudentCustomFieldValues_SKMStudentId_SKMClassCustomFieldId]', N'IX_SKMStudentCustomFieldValues_SKMStudentId_SKMDKMProgrammeCustomFieldId', N'INDEX';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    EXEC sp_rename N'[SKMStudentCustomFieldValues].[IX_SKMStudentCustomFieldValues_SKMClassCustomFieldId]', N'IX_SKMStudentCustomFieldValues_SKMDKMProgrammeCustomFieldId', N'INDEX';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    EXEC sp_rename N'[DKMStudentCustomFieldValues].[DKMClassCustomFieldId]', N'SKMDKMProgrammeCustomFieldId', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    EXEC sp_rename N'[DKMStudentCustomFieldValues].[IX_DKMStudentCustomFieldValues_DKMStudentId_DKMClassCustomFieldId]', N'IX_DKMStudentCustomFieldValues_DKMStudentId_SKMDKMProgrammeCustomFieldId', N'INDEX';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    EXEC sp_rename N'[DKMStudentCustomFieldValues].[IX_DKMStudentCustomFieldValues_DKMClassCustomFieldId]', N'IX_DKMStudentCustomFieldValues_SKMDKMProgrammeCustomFieldId', N'INDEX';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    CREATE TABLE [SKMDKMProgrammes] (
        [Id] int NOT NULL IDENTITY,
        [Module] nvarchar(max) NOT NULL,
        [Code] nvarchar(max) NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [Remark] nvarchar(max) NULL,
        [StudyDuration] decimal(4,1) NULL,
        [Description] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_SKMDKMProgrammes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    CREATE TABLE [SKMDKMProgrammeCustomFields] (
        [Id] int NOT NULL IDENTITY,
        [SKMDKMProgrammeId] int NOT NULL,
        [FieldName] nvarchar(max) NOT NULL,
        [FieldType] nvarchar(max) NOT NULL,
        [DisplayOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_SKMDKMProgrammeCustomFields] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SKMDKMProgrammeCustomFields_SKMDKMProgrammes_SKMDKMProgrammeId] FOREIGN KEY ([SKMDKMProgrammeId]) REFERENCES [SKMDKMProgrammes] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    CREATE INDEX [IX_SKMDKMProgrammeCustomFields_SKMDKMProgrammeId] ON [SKMDKMProgrammeCustomFields] ([SKMDKMProgrammeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    CREATE UNIQUE INDEX [IX_SKMDKMProgrammes_Name] ON [SKMDKMProgrammes] ([Name]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    ALTER TABLE [DKMStudentCustomFieldValues] ADD CONSTRAINT [FK_DKMStudentCustomFieldValues_SKMDKMProgrammeCustomFields_SKMDKMProgrammeCustomFieldId] FOREIGN KEY ([SKMDKMProgrammeCustomFieldId]) REFERENCES [SKMDKMProgrammeCustomFields] ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    ALTER TABLE [SKMStudentCustomFieldValues] ADD CONSTRAINT [FK_SKMStudentCustomFieldValues_SKMDKMProgrammeCustomFields_SKMDKMProgrammeCustomFieldId] FOREIGN KEY ([SKMDKMProgrammeCustomFieldId]) REFERENCES [SKMDKMProgrammeCustomFields] ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021022156_AddSKMDKMProgrammes')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021022156_AddSKMDKMProgrammes', N'6.0.8');
END;
GO

COMMIT;
GO

