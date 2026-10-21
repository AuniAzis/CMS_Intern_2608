-- SKM and DKM modules: the student registration form.
-- Adds the registration form's columns to SKMStudents (42) and DKMStudents (43, including the SKM L3 certificate),
-- and creates SKMStudentQualifications, SKMStudentSiblings, DKMStudentQualifications and DKMStudentSiblings.
--
-- GENERATED from the EF migration 20261014082007_AddSKMDKMRegistrationForm with
--   dotnet ef migrations script 20261014030043_AddDKMModule 20261014082007_AddSKMDKMRegistrationForm --idempotent
-- Do not edit the SQL below by hand; change the entities and add a new migration instead (CLAUDE.md section 1).
--
-- Additive and idempotent: every new column is nullable, so existing student rows stay valid and unchanged; every
-- step checks __EFMigrationsHistory first, so it is safe to re-run, and it records the migration there.
-- Running it has the same effect as: dotnet ef database update --project CMS_DataAccess --startup-project CMSWeb_Server
--
-- Run from the solution folder (not from CMSWeb_Server):
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -i "CMS_DataAccess\Migrations\Scripts\SKMDKM_RegistrationForm.sql"

SET QUOTED_IDENTIFIER ON;
GO
BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [ChineseReading] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [ChineseSpeaking] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [ChineseWriting] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [CounselledBy] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [CounselledDate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [Country] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [DeclarationDate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [EmergencyAddress] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [EmergencyCountry] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [EmergencyNRIC] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [EmergencyOccupation] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [EmergencyPostcode] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [EmergencyState] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [EmergencyTitle] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [EnglishReading] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [EnglishSpeaking] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [EnglishWriting] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [EnrolledBy] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [GuardianContact] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [GuardianNRIC] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [GuardianName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [HasHealthCondition] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [HealthConditionDetails] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [HealthDocumentFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [HomeNo] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [HouseholdIncome] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [ICCopyFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [MalayReading] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [MalaySpeaking] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [MalayWriting] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [MaritalStatus] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [OfficeRemarks] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [OtherDocumentDescription] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [OtherDocumentFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [PhotoFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [ReceiptDate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [ReceiptNo] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [RegistrationSubmittedDate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [ResultSheetFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [SchoolLeavingCertFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [SponsoredAmountPerMonth] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [SKMStudents] ADD [WantsFinancialAssistance] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [ChineseReading] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [ChineseSpeaking] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [ChineseWriting] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [CounselledBy] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [CounselledDate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [Country] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [DeclarationDate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [EmergencyAddress] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [EmergencyCountry] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [EmergencyNRIC] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [EmergencyOccupation] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [EmergencyPostcode] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [EmergencyState] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [EmergencyTitle] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [EnglishReading] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [EnglishSpeaking] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [EnglishWriting] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [EnrolledBy] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [GuardianContact] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [GuardianNRIC] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [GuardianName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [HasHealthCondition] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [HealthConditionDetails] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [HealthDocumentFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [HomeNo] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [HouseholdIncome] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [ICCopyFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [MalayReading] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [MalaySpeaking] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [MalayWriting] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [MaritalStatus] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [OfficeRemarks] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [OtherDocumentDescription] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [OtherDocumentFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [PhotoFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [ReceiptDate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [ReceiptNo] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [RegistrationSubmittedDate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [ResultSheetFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [SKML3CertFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [SchoolLeavingCertFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [SponsoredAmountPerMonth] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    ALTER TABLE [DKMStudents] ADD [WantsFinancialAssistance] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    CREATE TABLE [DKMStudentQualifications] (
        [Id] int NOT NULL IDENTITY,
        [DKMStudentId] int NOT NULL,
        [SchoolName] nvarchar(max) NOT NULL,
        [Exam] nvarchar(max) NULL,
        [Year] int NULL,
        CONSTRAINT [PK_DKMStudentQualifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DKMStudentQualifications_DKMStudents_DKMStudentId] FOREIGN KEY ([DKMStudentId]) REFERENCES [DKMStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    CREATE TABLE [DKMStudentSiblings] (
        [Id] int NOT NULL IDENTITY,
        [DKMStudentId] int NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Relationship] nvarchar(max) NULL,
        [Age] int NULL,
        [SchoolOrOccupation] nvarchar(max) NULL,
        [SchoolOrCompanyName] nvarchar(max) NULL,
        [MonthlyIncome] decimal(18,2) NULL,
        CONSTRAINT [PK_DKMStudentSiblings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DKMStudentSiblings_DKMStudents_DKMStudentId] FOREIGN KEY ([DKMStudentId]) REFERENCES [DKMStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    CREATE TABLE [SKMStudentQualifications] (
        [Id] int NOT NULL IDENTITY,
        [SKMStudentId] int NOT NULL,
        [SchoolName] nvarchar(max) NOT NULL,
        [Exam] nvarchar(max) NULL,
        [Year] int NULL,
        CONSTRAINT [PK_SKMStudentQualifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SKMStudentQualifications_SKMStudents_SKMStudentId] FOREIGN KEY ([SKMStudentId]) REFERENCES [SKMStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    CREATE TABLE [SKMStudentSiblings] (
        [Id] int NOT NULL IDENTITY,
        [SKMStudentId] int NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Relationship] nvarchar(max) NULL,
        [Age] int NULL,
        [SchoolOrOccupation] nvarchar(max) NULL,
        [SchoolOrCompanyName] nvarchar(max) NULL,
        [MonthlyIncome] decimal(18,2) NULL,
        CONSTRAINT [PK_SKMStudentSiblings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SKMStudentSiblings_SKMStudents_SKMStudentId] FOREIGN KEY ([SKMStudentId]) REFERENCES [SKMStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    CREATE INDEX [IX_DKMStudentQualifications_DKMStudentId] ON [DKMStudentQualifications] ([DKMStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    CREATE INDEX [IX_DKMStudentSiblings_DKMStudentId] ON [DKMStudentSiblings] ([DKMStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    CREATE INDEX [IX_SKMStudentQualifications_SKMStudentId] ON [SKMStudentQualifications] ([SKMStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    CREATE INDEX [IX_SKMStudentSiblings_SKMStudentId] ON [SKMStudentSiblings] ([SKMStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014082007_AddSKMDKMRegistrationForm')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261014082007_AddSKMDKMRegistrationForm', N'6.0.8');
END;
GO

COMMIT;
GO

