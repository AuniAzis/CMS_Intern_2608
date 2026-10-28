-- TVET student list, step 1 of 3 of the 2026-10 restructure (one row per person with enrollments): the SCHEMA.
-- Adds TVETEnrollments, TVETStudentQualifications, TVETStudentSiblings, TVETStudentMerges, 37 nullable person columns on
-- TVETStudents and TVETClassAttendances.TVETEnrollmentId, and drops the 8 foreign keys from the SKM / DKM attendance,
-- leave, letter and custom-field-value tables to SKMStudents / DKMStudents (so step 2 can point them at enrollments).
-- Nothing is deleted and no row changes.
--
-- GENERATED from the EF migration 20261021100508_AddTVETEnrollments with
--   dotnet ef migrations script 20261021022156_AddSKMDKMProgrammes 20261021100508_AddTVETEnrollments --idempotent
-- Do not edit the SQL below by hand; change the entities and add a new migration instead (CLAUDE.md section 1).
-- Idempotent: every step checks __EFMigrationsHistory first. Same effect as:
--   dotnet ef database update AddTVETEnrollments --project CMS_DataAccess --startup-project CMSWeb_Server
-- Next: TVET_Enrollments_Data.sql (step 2), then TVET_Enrollments_3_Schema.sql (step 3).
--
-- Run from the solution folder:
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -i "CMS_DataAccess\Migrations\Scripts\TVET_Enrollments_1_Schema.sql"

SET QUOTED_IDENTIFIER ON;
GO
BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [DKMAttendances] DROP CONSTRAINT [FK_DKMAttendances_DKMStudents_DKMStudentId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [DKMLeaveApplications] DROP CONSTRAINT [FK_DKMLeaveApplications_DKMStudents_DKMStudentId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [DKMStudentCustomFieldValues] DROP CONSTRAINT [FK_DKMStudentCustomFieldValues_DKMStudents_DKMStudentId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [DKMWarningLetters] DROP CONSTRAINT [FK_DKMWarningLetters_DKMStudents_DKMStudentId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [SKMAttendances] DROP CONSTRAINT [FK_SKMAttendances_SKMStudents_SKMStudentId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [SKMLeaveApplications] DROP CONSTRAINT [FK_SKMLeaveApplications_SKMStudents_SKMStudentId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [SKMStudentCustomFieldValues] DROP CONSTRAINT [FK_SKMStudentCustomFieldValues_SKMStudents_SKMStudentId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [SKMWarningLetters] DROP CONSTRAINT [FK_SKMWarningLetters_SKMStudents_SKMStudentId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [ChineseReading] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [ChineseSpeaking] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [ChineseWriting] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [Country] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [DateOfBirth] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [EmergencyAddress] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [EmergencyCountry] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [EmergencyNRIC] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [EmergencyOccupation] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [EmergencyPostcode] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [EmergencyState] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [EmergencyTitle] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [EnglishReading] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [EnglishSpeaking] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [EnglishWriting] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [GuardianContact] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [GuardianNRIC] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [GuardianName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [HasHealthCondition] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [HealthConditionDetails] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [HealthDocumentFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [HomeNo] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [HouseholdIncome] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [ICCopyFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [MalayReading] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [MalaySpeaking] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [MalayWriting] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [MaritalStatus] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [Nationality] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [OtherDocumentDescription] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [OtherDocumentFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [PhotoFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [Postcode] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [ResultSheetFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [SKML3CertFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [SchoolLeavingCertFileName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETStudents] ADD [State] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETClassAttendances] ADD [TVETEnrollmentId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE TABLE [TVETEnrollments] (
        [Id] int NOT NULL IDENTITY,
        [TVETStudentId] int NOT NULL,
        [ProgrammeId] int NULL,
        [SKMDKMProgrammeId] int NULL,
        [StudentNumber] nvarchar(50) NULL,
        [StudentBadge] nvarchar(max) NULL,
        [CompanyId] int NULL,
        [Status] nvarchar(50) NOT NULL,
        [StatusRemarks] nvarchar(max) NULL,
        [EduEmail] nvarchar(256) NULL,
        [SKMClassId] int NULL,
        [DKMClassId] int NULL,
        [LeaveQuota] float NULL,
        [IntakeYear] int NULL,
        [IntakeMonth] nvarchar(max) NULL,
        [Company] nvarchar(max) NULL,
        [Position] nvarchar(max) NULL,
        [Department] nvarchar(max) NULL,
        [Sponsorship] nvarchar(max) NULL,
        [SponsorDetail] nvarchar(max) NULL,
        [SponsoredAmountPerMonth] decimal(18,2) NULL,
        [WantsFinancialAssistance] bit NULL,
        [RegistrationSubmittedDate] datetime2 NULL,
        [DeclarationDate] datetime2 NULL,
        [RegistrationData] nvarchar(max) NULL,
        [CounselledBy] nvarchar(max) NULL,
        [CounselledDate] datetime2 NULL,
        [OfficeRemarks] nvarchar(max) NULL,
        [EnrolledBy] nvarchar(max) NULL,
        [ReceiptNo] nvarchar(max) NULL,
        [ReceiptDate] datetime2 NULL,
        [ApprovedByUserId] uniqueidentifier NULL,
        [ApprovedDate] datetime2 NULL,
        [LegacyTVETStudentId] int NULL,
        [LegacySKMStudentId] int NULL,
        [LegacyDKMStudentId] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_TVETEnrollments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TVETEnrollments_DKMClasses_DKMClassId] FOREIGN KEY ([DKMClassId]) REFERENCES [DKMClasses] ([Id]),
        CONSTRAINT [FK_TVETEnrollments_Programmes_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [Programmes] ([Id]),
        CONSTRAINT [FK_TVETEnrollments_SKMClasses_SKMClassId] FOREIGN KEY ([SKMClassId]) REFERENCES [SKMClasses] ([Id]),
        CONSTRAINT [FK_TVETEnrollments_SKMDKMProgrammes_SKMDKMProgrammeId] FOREIGN KEY ([SKMDKMProgrammeId]) REFERENCES [SKMDKMProgrammes] ([Id]),
        CONSTRAINT [FK_TVETEnrollments_TVETCompanies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [TVETCompanies] ([Id]),
        CONSTRAINT [FK_TVETEnrollments_TVETStudents_TVETStudentId] FOREIGN KEY ([TVETStudentId]) REFERENCES [TVETStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE TABLE [TVETStudentMerges] (
        [Id] int NOT NULL IDENTITY,
        [Kind] nvarchar(50) NOT NULL,
        [SourceId] int NULL,
        [TargetId] int NULL,
        [OldValues] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_TVETStudentMerges] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE TABLE [TVETStudentQualifications] (
        [Id] int NOT NULL IDENTITY,
        [TVETStudentId] int NOT NULL,
        [SchoolName] nvarchar(max) NOT NULL,
        [Exam] nvarchar(max) NULL,
        [Year] int NULL,
        CONSTRAINT [PK_TVETStudentQualifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TVETStudentQualifications_TVETStudents_TVETStudentId] FOREIGN KEY ([TVETStudentId]) REFERENCES [TVETStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE TABLE [TVETStudentSiblings] (
        [Id] int NOT NULL IDENTITY,
        [TVETStudentId] int NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Relationship] nvarchar(max) NULL,
        [Age] int NULL,
        [SchoolOrOccupation] nvarchar(max) NULL,
        [SchoolOrCompanyName] nvarchar(max) NULL,
        [MonthlyIncome] decimal(18,2) NULL,
        CONSTRAINT [PK_TVETStudentSiblings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TVETStudentSiblings_TVETStudents_TVETStudentId] FOREIGN KEY ([TVETStudentId]) REFERENCES [TVETStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETClassAttendances_TVETEnrollmentId] ON [TVETClassAttendances] ([TVETEnrollmentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETEnrollments_CompanyId] ON [TVETEnrollments] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETEnrollments_DKMClassId] ON [TVETEnrollments] ([DKMClassId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_TVETEnrollments_EduEmail] ON [TVETEnrollments] ([EduEmail]) WHERE [EduEmail] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETEnrollments_LegacyDKMStudentId] ON [TVETEnrollments] ([LegacyDKMStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETEnrollments_LegacySKMStudentId] ON [TVETEnrollments] ([LegacySKMStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETEnrollments_LegacyTVETStudentId] ON [TVETEnrollments] ([LegacyTVETStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETEnrollments_ProgrammeId] ON [TVETEnrollments] ([ProgrammeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETEnrollments_SKMClassId] ON [TVETEnrollments] ([SKMClassId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETEnrollments_SKMDKMProgrammeId] ON [TVETEnrollments] ([SKMDKMProgrammeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETEnrollments_StudentNumber] ON [TVETEnrollments] ([StudentNumber]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETEnrollments_TVETStudentId] ON [TVETEnrollments] ([TVETStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETStudentMerges_Kind_SourceId] ON [TVETStudentMerges] ([Kind], [SourceId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETStudentQualifications_TVETStudentId] ON [TVETStudentQualifications] ([TVETStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    CREATE INDEX [IX_TVETStudentSiblings_TVETStudentId] ON [TVETStudentSiblings] ([TVETStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    ALTER TABLE [TVETClassAttendances] ADD CONSTRAINT [FK_TVETClassAttendances_TVETEnrollments_TVETEnrollmentId] FOREIGN KEY ([TVETEnrollmentId]) REFERENCES [TVETEnrollments] ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261021100508_AddTVETEnrollments')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021100508_AddTVETEnrollments', N'6.0.8');
END;
GO

COMMIT;
GO

