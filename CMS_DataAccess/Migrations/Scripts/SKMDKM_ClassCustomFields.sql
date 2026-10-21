-- SKM and DKM modules: custom fields on a class and each student's values for them (like a programme's custom
-- enrollment fields). Adds four new tables: SKMClassCustomFields, SKMStudentCustomFieldValues, DKMClassCustomFields
-- and DKMStudentCustomFieldValues, with their indexes and foreign keys (no cascading deletes).
--
-- GENERATED from the EF migration 20261020061857_AddSKMDKMClassCustomFields with
--   dotnet ef migrations script 20261019032656_RenameSLDNTablesToTVET 20261020061857_AddSKMDKMClassCustomFields --idempotent
-- Do not edit the SQL below by hand; change the entities and add a new migration instead (CLAUDE.md section 1).
--
-- Additive and idempotent: it only creates new, empty tables, so no existing row changes; every step checks
-- __EFMigrationsHistory first, so it is safe to re-run, and it records the migration there.
-- Running it has the same effect as: dotnet ef database update --project CMS_DataAccess --startup-project CMSWeb_Server
-- (Already applied to the local CMS-0-4 on 20 Oct 2026. Its class custom-field tables are dropped again by
-- 20261021022156_AddSKMDKMProgrammes / SKMDKM_Programmes.sql, which moves custom fields to programmes.)
--
-- Run from the solution folder (not from CMSWeb_Server):
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -i "CMS_DataAccess\Migrations\Scripts\SKMDKM_ClassCustomFields.sql"

SET QUOTED_IDENTIFIER ON;
GO
BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261020061857_AddSKMDKMClassCustomFields')
BEGIN
    CREATE TABLE [DKMClassCustomFields] (
        [Id] int NOT NULL IDENTITY,
        [DKMClassId] int NOT NULL,
        [FieldName] nvarchar(max) NOT NULL,
        [FieldType] nvarchar(max) NOT NULL,
        [DisplayOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_DKMClassCustomFields] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DKMClassCustomFields_DKMClasses_DKMClassId] FOREIGN KEY ([DKMClassId]) REFERENCES [DKMClasses] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261020061857_AddSKMDKMClassCustomFields')
BEGIN
    CREATE TABLE [SKMClassCustomFields] (
        [Id] int NOT NULL IDENTITY,
        [SKMClassId] int NOT NULL,
        [FieldName] nvarchar(max) NOT NULL,
        [FieldType] nvarchar(max) NOT NULL,
        [DisplayOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_SKMClassCustomFields] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SKMClassCustomFields_SKMClasses_SKMClassId] FOREIGN KEY ([SKMClassId]) REFERENCES [SKMClasses] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261020061857_AddSKMDKMClassCustomFields')
BEGIN
    CREATE TABLE [DKMStudentCustomFieldValues] (
        [Id] int NOT NULL IDENTITY,
        [DKMStudentId] int NOT NULL,
        [DKMClassCustomFieldId] int NOT NULL,
        [Value] nvarchar(max) NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_DKMStudentCustomFieldValues] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DKMStudentCustomFieldValues_DKMClassCustomFields_DKMClassCustomFieldId] FOREIGN KEY ([DKMClassCustomFieldId]) REFERENCES [DKMClassCustomFields] ([Id]),
        CONSTRAINT [FK_DKMStudentCustomFieldValues_DKMStudents_DKMStudentId] FOREIGN KEY ([DKMStudentId]) REFERENCES [DKMStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261020061857_AddSKMDKMClassCustomFields')
BEGIN
    CREATE TABLE [SKMStudentCustomFieldValues] (
        [Id] int NOT NULL IDENTITY,
        [SKMStudentId] int NOT NULL,
        [SKMClassCustomFieldId] int NOT NULL,
        [Value] nvarchar(max) NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_SKMStudentCustomFieldValues] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SKMStudentCustomFieldValues_SKMClassCustomFields_SKMClassCustomFieldId] FOREIGN KEY ([SKMClassCustomFieldId]) REFERENCES [SKMClassCustomFields] ([Id]),
        CONSTRAINT [FK_SKMStudentCustomFieldValues_SKMStudents_SKMStudentId] FOREIGN KEY ([SKMStudentId]) REFERENCES [SKMStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261020061857_AddSKMDKMClassCustomFields')
BEGIN
    CREATE INDEX [IX_DKMClassCustomFields_DKMClassId] ON [DKMClassCustomFields] ([DKMClassId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261020061857_AddSKMDKMClassCustomFields')
BEGIN
    CREATE INDEX [IX_DKMStudentCustomFieldValues_DKMClassCustomFieldId] ON [DKMStudentCustomFieldValues] ([DKMClassCustomFieldId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261020061857_AddSKMDKMClassCustomFields')
BEGIN
    CREATE UNIQUE INDEX [IX_DKMStudentCustomFieldValues_DKMStudentId_DKMClassCustomFieldId] ON [DKMStudentCustomFieldValues] ([DKMStudentId], [DKMClassCustomFieldId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261020061857_AddSKMDKMClassCustomFields')
BEGIN
    CREATE INDEX [IX_SKMClassCustomFields_SKMClassId] ON [SKMClassCustomFields] ([SKMClassId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261020061857_AddSKMDKMClassCustomFields')
BEGIN
    CREATE INDEX [IX_SKMStudentCustomFieldValues_SKMClassCustomFieldId] ON [SKMStudentCustomFieldValues] ([SKMClassCustomFieldId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261020061857_AddSKMDKMClassCustomFields')
BEGIN
    CREATE UNIQUE INDEX [IX_SKMStudentCustomFieldValues_SKMStudentId_SKMClassCustomFieldId] ON [SKMStudentCustomFieldValues] ([SKMStudentId], [SKMClassCustomFieldId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261020061857_AddSKMDKMClassCustomFields')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020061857_AddSKMDKMClassCustomFields', N'6.0.8');
END;
GO

COMMIT;
GO

