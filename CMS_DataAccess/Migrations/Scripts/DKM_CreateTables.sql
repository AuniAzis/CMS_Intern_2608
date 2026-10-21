-- DKM module: create the six DKM tables (DKMClasses, DKMStudents, DKMAttendanceSessions, DKMAttendances,
-- DKMLeaveApplications, DKMWarningLetters) with their indexes and foreign keys.
--
-- GENERATED from the EF migration 20261014030043_AddDKMModule with
--   dotnet ef migrations script 20261008085058_AddSKMWarningLetter 20261014030043_AddDKMModule --idempotent
-- Do not edit the SQL below by hand; change the entities and add a new migration instead (CLAUDE.md section 1).
--
-- Additive and idempotent: every step checks __EFMigrationsHistory first, so it is safe to re-run, and it records
-- the migration there so EF knows the tables exist. It creates new tables only - no existing table or row is changed.
-- Running it has the same effect as: dotnet ef database update --project CMS_DataAccess --startup-project CMSWeb_Server
--
-- Run from the solution folder:
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -i "CMS_DataAccess\Migrations\Scripts\DKM_CreateTables.sql"

-- IX_DKMLeaveApplications_DKMStudentId_DKMAttendanceSessionId is a filtered index, which SQL Server only creates with
-- QUOTED_IDENTIFIER ON. SSMS turns it on by default; sqlcmd does not (unless run with -I), so set it here.
SET QUOTED_IDENTIFIER ON;
GO
BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE TABLE [DKMClasses] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Programme] nvarchar(max) NOT NULL,
        [InstructorId] uniqueidentifier NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_DKMClasses] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE TABLE [DKMAttendanceSessions] (
        [Id] int NOT NULL IDENTITY,
        [DKMClassId] int NOT NULL,
        [SessionDate] datetime2 NOT NULL,
        [Session] nvarchar(450) NOT NULL,
        [Topic] nvarchar(max) NULL,
        [Venue] nvarchar(max) NULL,
        [Remarks] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_DKMAttendanceSessions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DKMAttendanceSessions_DKMClasses_DKMClassId] FOREIGN KEY ([DKMClassId]) REFERENCES [DKMClasses] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE TABLE [DKMStudents] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [StudentNumber] nvarchar(max) NULL,
        [NRIC] nvarchar(max) NOT NULL,
        [DateOfBirth] datetime2 NULL,
        [Mobile] nvarchar(max) NOT NULL,
        [Gender] nvarchar(max) NULL,
        [Nationality] nvarchar(max) NULL,
        [Race] nvarchar(max) NULL,
        [Religion] nvarchar(max) NULL,
        [Address] nvarchar(max) NULL,
        [Postcode] nvarchar(max) NULL,
        [State] nvarchar(max) NULL,
        [PersonalEmail] nvarchar(max) NULL,
        [EduEmail] nvarchar(450) NOT NULL,
        [Programme] nvarchar(max) NOT NULL,
        [IntakeYear] int NULL,
        [IntakeMonth] nvarchar(max) NULL,
        [DKMClassId] int NULL,
        [Status] nvarchar(450) NOT NULL,
        [StatusRemarks] nvarchar(max) NULL,
        [LeaveQuota] float NOT NULL,
        [Company] nvarchar(max) NULL,
        [Position] nvarchar(max) NULL,
        [Department] nvarchar(max) NULL,
        [Sponsorship] nvarchar(max) NULL,
        [SponsorDetail] nvarchar(max) NULL,
        [EmergencyName] nvarchar(max) NULL,
        [EmergencyRelationship] nvarchar(max) NULL,
        [EmergencyMobile] nvarchar(max) NULL,
        [EmergencyEmail] nvarchar(max) NULL,
        [ApprovedByUserId] uniqueidentifier NULL,
        [ApprovedDate] datetime2 NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_DKMStudents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DKMStudents_DKMClasses_DKMClassId] FOREIGN KEY ([DKMClassId]) REFERENCES [DKMClasses] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE TABLE [DKMAttendances] (
        [Id] int NOT NULL IDENTITY,
        [DKMAttendanceSessionId] int NOT NULL,
        [DKMStudentId] int NOT NULL,
        [Status] nvarchar(max) NULL,
        [Remarks] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_DKMAttendances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DKMAttendances_DKMAttendanceSessions_DKMAttendanceSessionId] FOREIGN KEY ([DKMAttendanceSessionId]) REFERENCES [DKMAttendanceSessions] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_DKMAttendances_DKMStudents_DKMStudentId] FOREIGN KEY ([DKMStudentId]) REFERENCES [DKMStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE TABLE [DKMLeaveApplications] (
        [Id] int NOT NULL IDENTITY,
        [DKMStudentId] int NOT NULL,
        [DKMClassId] int NULL,
        [DKMAttendanceSessionId] int NULL,
        [LeaveDate] datetime2 NOT NULL,
        [Session] nvarchar(max) NOT NULL,
        [Days] float NOT NULL,
        [LeaveType] nvarchar(max) NOT NULL,
        [Reason] nvarchar(max) NULL,
        [MCFileName] nvarchar(max) NULL,
        [Status] nvarchar(450) NOT NULL,
        [DecisionRemarks] nvarchar(max) NULL,
        [DecidedByUserId] uniqueidentifier NULL,
        [DecidedDate] datetime2 NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_DKMLeaveApplications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DKMLeaveApplications_DKMAttendanceSessions_DKMAttendanceSessionId] FOREIGN KEY ([DKMAttendanceSessionId]) REFERENCES [DKMAttendanceSessions] ([Id]),
        CONSTRAINT [FK_DKMLeaveApplications_DKMClasses_DKMClassId] FOREIGN KEY ([DKMClassId]) REFERENCES [DKMClasses] ([Id]),
        CONSTRAINT [FK_DKMLeaveApplications_DKMStudents_DKMStudentId] FOREIGN KEY ([DKMStudentId]) REFERENCES [DKMStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE TABLE [DKMWarningLetters] (
        [Id] int NOT NULL IDENTITY,
        [DKMStudentId] int NOT NULL,
        [DKMClassId] int NULL,
        [LetterType] nvarchar(10) NOT NULL,
        [AbsenceDaysAtSend] float NOT NULL,
        [MeetingRemarks] nvarchar(max) NULL,
        [MeetingDate] datetime2 NULL,
        [MeetingVenue] nvarchar(200) NULL,
        [SentDate] datetime2 NOT NULL,
        [SentByUserId] uniqueidentifier NOT NULL,
        [StudentEmailSnapshot] nvarchar(200) NULL,
        [CcEmailSnapshot] nvarchar(500) NULL,
        CONSTRAINT [PK_DKMWarningLetters] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DKMWarningLetters_DKMClasses_DKMClassId] FOREIGN KEY ([DKMClassId]) REFERENCES [DKMClasses] ([Id]),
        CONSTRAINT [FK_DKMWarningLetters_DKMStudents_DKMStudentId] FOREIGN KEY ([DKMStudentId]) REFERENCES [DKMStudents] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE UNIQUE INDEX [IX_DKMAttendances_DKMAttendanceSessionId_DKMStudentId] ON [DKMAttendances] ([DKMAttendanceSessionId], [DKMStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE INDEX [IX_DKMAttendances_DKMStudentId] ON [DKMAttendances] ([DKMStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE UNIQUE INDEX [IX_DKMAttendanceSessions_DKMClassId_SessionDate_Session] ON [DKMAttendanceSessions] ([DKMClassId], [SessionDate], [Session]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE INDEX [IX_DKMClasses_InstructorId] ON [DKMClasses] ([InstructorId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE INDEX [IX_DKMLeaveApplications_DKMAttendanceSessionId] ON [DKMLeaveApplications] ([DKMAttendanceSessionId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE INDEX [IX_DKMLeaveApplications_DKMClassId] ON [DKMLeaveApplications] ([DKMClassId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE INDEX [IX_DKMLeaveApplications_DKMStudentId] ON [DKMLeaveApplications] ([DKMStudentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DKMLeaveApplications_DKMStudentId_DKMAttendanceSessionId] ON [DKMLeaveApplications] ([DKMStudentId], [DKMAttendanceSessionId]) WHERE [DKMAttendanceSessionId] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE INDEX [IX_DKMLeaveApplications_Status] ON [DKMLeaveApplications] ([Status]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE INDEX [IX_DKMStudents_DKMClassId] ON [DKMStudents] ([DKMClassId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE UNIQUE INDEX [IX_DKMStudents_EduEmail] ON [DKMStudents] ([EduEmail]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE INDEX [IX_DKMStudents_Status] ON [DKMStudents] ([Status]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE INDEX [IX_DKMWarningLetters_DKMClassId] ON [DKMWarningLetters] ([DKMClassId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    CREATE UNIQUE INDEX [IX_DKMWarningLetters_DKMStudentId_LetterType] ON [DKMWarningLetters] ([DKMStudentId], [LetterType]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261014030043_AddDKMModule')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261014030043_AddDKMModule', N'6.0.8');
END;
GO

COMMIT;
GO

