# SQL Script: SKM / DKM / TVET tables

This file lists the database tables added for the **SKM and DKM modules** and the **TVET single student list**, with the
SQL that creates each one. It covers that work only (branch `skm-dkm-tvet`, October 2026); the rest of CMS is not
included.

- **Status:** applied to the local copy of the database (`CMS-0-4`) only. **Not applied to production.** Section 6 logs
  every change made to a database since 2026-10-29, and what is still waiting to run.
- **Source:** the SQL below was generated from the EF Core model on 2026-10-28 (`dotnet ef dbcontext script` for the new
  tables, `dotnet ef migrations script` for the changes to existing tables). The tables that changed since were
  regenerated from the model on 2026-11-12. None of it was written by hand, so it matches the code.
- **Scope:** 21 new tables (23 were added, and 2 dropped again in November: sections 4.5 and 4.6), 5 existing tables renamed
  (SLDN → TVET), and columns added to or removed from 3 existing TVET tables and `Programmes` (section 4.5). Section 4.6
  also removes `Accommodations.CurrentCapacity` and the unused `AppUsers` table. They come from 20 EF migrations,
  `20261007041250_AddSKMDKMModule` to `20261112073739_RemoveDuplicateColumns`.
  Everything up to `20260901075242_AddStudentImageUrl` was already in CMS before this work.

## Contents

1. [How to apply to production](#1-how-to-apply-to-production)
2. [The new tables at a glance](#2-the-new-tables-at-a-glance)
3. [New tables: SQL](#3-new-tables-sql)
4. [Existing tables changed by this work](#4-existing-tables-changed-by-this-work)
5. [Data and setup scripts](#5-data-and-setup-scripts)
6. [Change log](#6-change-log)

---

## 1. How to apply to production

> **Do not run the CREATE TABLE statements in section 3 on production by hand.** They show each table as it ends up,
> for review. The migrations do more than create tables: they rename the SLDN tables and, together with a data script,
> move every TVET student into the new enrollment table before the old columns are dropped. Skipping that step loses
> the students' programme, cohort, student ID, badge and status.

Each step below needs approval and a backup, with the app stopped. Run every data script with `@Commit = 0` first (a dry
run that shows what would change and then rolls back), review the output, then run it with `@Commit = 1`. The
`dotnet ef migrations script` commands only write a `.sql` file; they don't connect to the database. Run them from the
solution folder.

| Step | What | How |
|---|---|---|
| 1 | Migrations up to the programme list | `dotnet ef migrations script 20260901075242_AddStudentImageUrl 20261021022156_AddSKMDKMProgrammes --idempotent --project CMS_DataAccess --startup-project CMSWeb_Server -o deploy_1.sql`, then run `deploy_1.sql` |
| 2 | Roles | `SKM_AddRoles.sql`, `DKM_AddRoles.sql`, `TVET_RenameRoles.sql` (SLDN roles → TVET), then `TVET_StaffRoles.sql` (adds `TVETCoordinator` and `ADI_Instructor`; SKM / DKM registry → `TVETRegistry`, SKM / DKM instructor → `ADI_Instructor`, and removes the four old staff roles; `TVETInstructor` is not touched). Deploy them together with the code, in this order |
| 3 | The first SKM and DKM programmes | `SKMDKM_SeedProgrammes.sql` (the data step below needs them) |
| 4 | Enrollment tables | `TVET_Enrollments_1_Schema.sql` (the `AddTVETEnrollments` migration) |
| 5 | Move the students into enrollments | `TVET_Enrollments_Data.sql`, dry run first |
| 6 | Drop the old student columns | `TVET_Enrollments_3_Schema.sql` (the `RemoveSKMDKMStudentTables` migration, with a guard that stops if any student has no enrollment). **Deletes data:** fresh backup first |
| 7 | The remaining migrations | `dotnet ef migrations script 20261021105831_RemoveSKMDKMStudentTables 20261027024620_AddSKMDKMWarningLetterPdf --idempotent --project CMS_DataAccess --startup-project CMSWeb_Server -o deploy_2.sql`, then run `deploy_2.sql` |
| 8 | Programmes and batches | `SKMDKM_ProgrammesAndBatches.sql` |
| 9 | Optional data | `SKMDKM_Timetable2026.sql`, `SKMDKM_ClassStudents_Backfill.sql`, `SKMDKM_LeaveQuota_FollowProgramme.sql` (section 5) |
| 10 | Batch names with their year | `SKMDKM_BatchNamesWithYear.sql`. The class backfill in step 9 finds a class's batch by the batch's old name, so run this after step 9 |
| 11 | The programme columns (2026-11-11, section 4.5) | `dotnet ef migrations script <the last migration applied> 20261112004040_AddProgrammeTypeAndTVETProgrammeLinks --idempotent --project CMS_DataAccess --startup-project CMSWeb_Server -o deploy_3.sql`, then run `deploy_3.sql`. It covers every migration up to this one that isn't applied yet |
| 12 | Move the programmes into `Programmes` | `SKMDKM_MergeProgrammes_Data.sql`, dry run first |
| 13 | Drop `SKMDKMProgrammes` | `SKMDKM_MergeProgrammes_3_Schema.sql` (the `RemoveSKMDKMProgrammes` migration, with a guard that stops if step 12 hasn't run). **Deletes data:** fresh backup first |
| 14 | The class programme columns (2026-11-12, section 4.6) | `dotnet ef migrations script 20261112012307_RemoveSKMDKMProgrammes 20261112072720_AddClassProgrammeId --idempotent --project CMS_DataAccess --startup-project CMSWeb_Server -o deploy_4.sql`, then run `deploy_4.sql` |
| 15 | Copy what step 16 drops | `RemoveDuplicates_Data.sql`, dry run first |
| 16 | Drop the duplicated columns and tables | `RemoveDuplicates_3_Schema.sql` (the `RemoveDuplicateColumns` migration, with a guard that stops if step 15 hasn't run or a table it drops has rows). **Deletes data:** fresh backup first |
| 17 | Optional: the old ticket backups | `Tkt_DropBackupTables.sql`, dry run first. Not part of this work's migrations: the two tables were made by hand before 2025. **Deletes data:** fresh backup first |

All the scripts are in `CMS_DataAccess/Migrations/Scripts/`, and each one starts with a comment saying what it changes and
when to run it. Every step is idempotent: it checks `__EFMigrationsHistory` or the existing rows first, so running it
twice does nothing the second time.

---

## 2. The new tables at a glance

`SKMStudentId` and `DKMStudentId` in the SKM and DKM tables hold a `TVETEnrollments.Id` (the student's SKM or DKM
enrollment), not a row of a student table.

| # | Table | Area | What it holds | Added by migration |
|---|---|---|---|---|
| 1 | `SKMDKMProgrammes` | Shared | **Dropped on 2026-11-11.** It held the TVET programmes (K-Youth, SKM II & III, DKM); they are `Programmes` rows now (section 4.5) | `20261021022156_AddSKMDKMProgrammes` |
| 2 | `SKMDKMProgrammeCustomFields` | Shared | **Dropped on 2026-11-12.** It held the extra fields an SKM or DKM programme collects; they are `ProgrammeCustomFields` rows now (section 4.6) | `20261021022156_AddSKMDKMProgrammes` |
| 3 | `SKMDKMProgrammeLetterThresholds` | Shared | The absence days at which each attendance letter is due, per programme | `20261026064531_AddSKMDKMProgrammePolicy` |
| 4 | `SKMDKMCourses` | Shared | The competency units (CUs) of each programme, e.g. `MC-091-2:2016-C01` | `20261023005456_AddSKMDKMIntakesAndCourses` |
| 5 | `TVETCompanyBuddies` | TVET | Up to 2 buddy instructors who help a batch's head instructor | `20261023005456_AddSKMDKMIntakesAndCourses` |
| 6 | `SKMClasses` | SKM | An SKM class: one CU taught to one batch, with its instructor and second instructor | `20261007041250_AddSKMDKMModule` |
| 7 | `DKMClasses` | DKM | The same for DKM | `20261014030043_AddDKMModule` |
| 8 | `TVETEnrollments` | TVET | One row per programme a person takes (TVET, K-Youth, SKM or DKM): programme, batch, student ID, badge, status, login email and registration details | `20261021100508_AddTVETEnrollments` |
| 9 | `TVETStudentQualifications` | TVET | A person's academic qualifications, from the registration form | `20261021100508_AddTVETEnrollments` |
| 10 | `TVETStudentSiblings` | TVET | A person's siblings, from the registration form | `20261021100508_AddTVETEnrollments` |
| 11 | `TVETStudentMerges` | TVET | Audit trail of the October 2026 move to one row per person. Written once by `TVET_Enrollments_Data.sql`; the app never reads it | `20261021100508_AddTVETEnrollments` |
| 12 | `SKMClassStudents` | SKM | Which students are in which SKM class | `20261026015309_AddSKMDKMCourseClasses` |
| 13 | `SKMAttendanceSessions` | SKM | One dated Morning or Afternoon session of a class: the timetable entry and the attendance register | `20261007041250_AddSKMDKMModule` |
| 14 | `SKMAttendances` | SKM | One student's attendance (Present, Late or Absent) for one session | `20261007041250_AddSKMDKMModule` |
| 15 | `SKMLeaveApplications` | SKM | Leave applied for a class session, with the supporting document and the decision | `20261007041250_AddSKMDKMModule` |
| 16 | `SKMWarningLetters` | SKM | Attendance letters sent (R1, W1, W2, FW), with the stored PDF | `20261008085058_AddSKMWarningLetter` |
| 17 | `SKMStudentCustomFieldValues` | SKM | A student's value for each custom field of their programme | `20261020061857_AddSKMDKMClassCustomFields` |
| 18 | `DKMClassStudents` | DKM | Which students are in which DKM class | `20261026015309_AddSKMDKMCourseClasses` |
| 19 | `DKMAttendanceSessions` | DKM | The same as `SKMAttendanceSessions`, for DKM | `20261014030043_AddDKMModule` |
| 20 | `DKMAttendances` | DKM | The same as `SKMAttendances`, for DKM | `20261014030043_AddDKMModule` |
| 21 | `DKMLeaveApplications` | DKM | The same as `SKMLeaveApplications`, for DKM | `20261014030043_AddDKMModule` |
| 22 | `DKMWarningLetters` | DKM | DKM attendance letters (W1, W2, FW), with the stored PDF | `20261014030043_AddDKMModule` |
| 23 | `DKMStudentCustomFieldValues` | DKM | The same as `SKMStudentCustomFieldValues`, for DKM | `20261020061857_AddSKMDKMClassCustomFields` |

Some tables were created during the work and later removed again, so they don't exist in the final schema:
`SKMStudents`, `DKMStudents`, `SKMStudentQualifications`, `SKMStudentSiblings`, `DKMStudentQualifications`,
`DKMStudentSiblings`, `SKMClassCustomFields` and `DKMClassCustomFields`.

---

## 3. New tables: SQL

The tables are listed in an order where every table comes after the tables it references. Several of them also reference
existing tables: `TVETCompanies` (the batches), `TVETStudents` (the people) and `Programmes`. Only three foreign keys
cascade deletes. A session's attendance rows go with the session, but the app only deletes a session while nothing in it
is marked. A batch's buddies go with the batch. Everything else is retired, not deleted, once it has history.

### Shared programme list

#### 1. SKMDKMProgrammes

> **Removed by the 2026-11-11 merge (section 4.5).** The TVET programmes now live in `Programmes`, and this table is
> dropped by `SKMDKM_MergeProgrammes_3_Schema.sql`. The `SKMDKMProgrammeId` columns of tables 2–4, `TVETCompanies` and
> `TVETEnrollments` are replaced by `ProgrammeId`. The SQL below is what the table looked like before.

The TVET programmes, set up on the SKM / DKM Programme page. `Module` is the programme type: `K-Youth`, `SKM` or `DKM`.

```sql
CREATE TABLE [SKMDKMProgrammes] (
    [Id] int NOT NULL IDENTITY,
    [Module] nvarchar(max) NOT NULL,
    [Code] nvarchar(max) NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [Remark] nvarchar(max) NULL,
    [StudyDuration] decimal(4,1) NULL,
    [Description] nvarchar(max) NULL,
    [LevelFrom] int NULL,
    [LevelTo] int NULL,
    [LeaveQuota] float NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedByUserId] uniqueidentifier NOT NULL,
    [UpdatedDate] datetime2 NULL,
    [UpdatedByUserId] uniqueidentifier NULL,
    CONSTRAINT [PK_SKMDKMProgrammes] PRIMARY KEY ([Id])
);

CREATE UNIQUE INDEX [IX_SKMDKMProgrammes_Name] ON [SKMDKMProgrammes] ([Name]);
```

#### 2. SKMDKMProgrammeCustomFields

> **Removed on 2026-11-12 (section 4.6).** SKM / DKM custom fields are `ProgrammeCustomFields` rows, like a CMS programme's,
> and this table is dropped by `RemoveDuplicates_3_Schema.sql`. The values' column `SKMDKMProgrammeCustomFieldId` (tables 17
> and 23) is renamed `ProgrammeCustomFieldId`. The SQL below is what the table looked like before.

Extra fields an SKM or DKM programme collects for each student, like a CMS programme's custom enrollment fields.

```sql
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

CREATE INDEX [IX_SKMDKMProgrammeCustomFields_SKMDKMProgrammeId] ON [SKMDKMProgrammeCustomFields] ([SKMDKMProgrammeId]);
```

#### 3. SKMDKMProgrammeLetterThresholds

> **Changed on 2026-11-11 (section 4.5):** `SKMDKMProgrammeId` became `ProgrammeId`, a foreign key to `Programmes`.

The absence days at which one attendance letter type is due for one programme. A letter type without a row uses the
module's default.

```sql
CREATE TABLE [SKMDKMProgrammeLetterThresholds] (
    [Id] int NOT NULL IDENTITY,
    [ProgrammeId] int NOT NULL,
    [LetterType] nvarchar(10) NOT NULL,
    [Days] float NOT NULL,
    CONSTRAINT [PK_SKMDKMProgrammeLetterThresholds] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SKMDKMProgrammeLetterThresholds_Programmes_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [Programmes] ([Id])
);

CREATE UNIQUE INDEX [IX_SKMDKMProgrammeLetterThresholds_ProgrammeId_LetterType] ON [SKMDKMProgrammeLetterThresholds] ([ProgrammeId], [LetterType]);
```

#### 4. SKMDKMCourses

> **Changed on 2026-11-11 (section 4.5):** `SKMDKMProgrammeId` became `ProgrammeId`, a foreign key to `Programmes`.

The competency units (CUs) of each programme. The pages say "CU"; the table keeps the name Course.

```sql
CREATE TABLE [SKMDKMCourses] (
    [Id] int NOT NULL IDENTITY,
    [ProgrammeId] int NOT NULL,
    [Level] int NULL,
    [UnitCode] nvarchar(10) NULL,
    [Code] nvarchar(50) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [DurationMonths] int NULL,
    [Description] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedByUserId] uniqueidentifier NULL,
    [UpdatedDate] datetime2 NULL,
    [UpdatedByUserId] uniqueidentifier NULL,
    CONSTRAINT [PK_SKMDKMCourses] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SKMDKMCourses_Programmes_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [Programmes] ([Id])
);

CREATE UNIQUE INDEX [IX_SKMDKMCourses_Code] ON [SKMDKMCourses] ([Code]);
CREATE INDEX [IX_SKMDKMCourses_ProgrammeId] ON [SKMDKMCourses] ([ProgrammeId]);
```

### Batches

#### 5. TVETCompanyBuddies

The buddy instructors of a batch (a `TVETCompanies` row), at most 2 per batch.

```sql
CREATE TABLE [TVETCompanyBuddies] (
    [Id] int NOT NULL IDENTITY,
    [TVETCompanyId] int NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedByUserId] uniqueidentifier NULL,
    CONSTRAINT [PK_TVETCompanyBuddies] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TVETCompanyBuddies_TVETCompanies_TVETCompanyId] FOREIGN KEY ([TVETCompanyId]) REFERENCES [TVETCompanies] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [IX_TVETCompanyBuddies_TVETCompanyId_UserId] ON [TVETCompanyBuddies] ([TVETCompanyId], [UserId]);
```

### Classes

#### 6. SKMClasses

> **Changed on 2026-11-12 (section 4.6):** the `Programme` (name) column is replaced by a required `ProgrammeId` (foreign key
> to `Programmes`). The same goes for `DKMClasses`.

An SKM class: one competency unit taught to the students of one batch.

```sql
CREATE TABLE [SKMClasses] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [ProgrammeId] int NOT NULL,
    [InstructorId] uniqueidentifier NOT NULL,
    [SecondInstructorId] uniqueidentifier NULL,
    [TVETCompanyId] int NULL,
    [SKMDKMCourseId] int NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedByUserId] uniqueidentifier NOT NULL,
    [UpdatedDate] datetime2 NULL,
    [UpdatedByUserId] uniqueidentifier NULL,
    CONSTRAINT [PK_SKMClasses] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SKMClasses_Programmes_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [Programmes] ([Id]),
    CONSTRAINT [FK_SKMClasses_SKMDKMCourses_SKMDKMCourseId] FOREIGN KEY ([SKMDKMCourseId]) REFERENCES [SKMDKMCourses] ([Id]),
    CONSTRAINT [FK_SKMClasses_TVETCompanies_TVETCompanyId] FOREIGN KEY ([TVETCompanyId]) REFERENCES [TVETCompanies] ([Id])
);

CREATE INDEX [IX_SKMClasses_InstructorId] ON [SKMClasses] ([InstructorId]);
CREATE INDEX [IX_SKMClasses_ProgrammeId] ON [SKMClasses] ([ProgrammeId]);
CREATE INDEX [IX_SKMClasses_SKMDKMCourseId] ON [SKMClasses] ([SKMDKMCourseId]);
CREATE INDEX [IX_SKMClasses_TVETCompanyId] ON [SKMClasses] ([TVETCompanyId]);
```

#### 7. DKMClasses

> **Changed on 2026-11-12 (section 4.6):** the `Programme` (name) column is replaced by a required `ProgrammeId` (foreign key
> to `Programmes`).

```sql
CREATE TABLE [DKMClasses] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [ProgrammeId] int NOT NULL,
    [InstructorId] uniqueidentifier NOT NULL,
    [SecondInstructorId] uniqueidentifier NULL,
    [TVETCompanyId] int NULL,
    [SKMDKMCourseId] int NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedByUserId] uniqueidentifier NOT NULL,
    [UpdatedDate] datetime2 NULL,
    [UpdatedByUserId] uniqueidentifier NULL,
    CONSTRAINT [PK_DKMClasses] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DKMClasses_Programmes_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [Programmes] ([Id]),
    CONSTRAINT [FK_DKMClasses_SKMDKMCourses_SKMDKMCourseId] FOREIGN KEY ([SKMDKMCourseId]) REFERENCES [SKMDKMCourses] ([Id]),
    CONSTRAINT [FK_DKMClasses_TVETCompanies_TVETCompanyId] FOREIGN KEY ([TVETCompanyId]) REFERENCES [TVETCompanies] ([Id])
);

CREATE INDEX [IX_DKMClasses_InstructorId] ON [DKMClasses] ([InstructorId]);
CREATE INDEX [IX_DKMClasses_ProgrammeId] ON [DKMClasses] ([ProgrammeId]);
CREATE INDEX [IX_DKMClasses_SKMDKMCourseId] ON [DKMClasses] ([SKMDKMCourseId]);
CREATE INDEX [IX_DKMClasses_TVETCompanyId] ON [DKMClasses] ([TVETCompanyId]);
```

### TVET student list

#### 8. TVETEnrollments

> **Changed:** `SKMDKMProgrammeId` was dropped on 2026-11-11, so `ProgrammeId` is an enrollment's only programme (section
> 4.5). `SKMClassId` and `DKMClassId` were dropped on 2026-11-12 (section 4.6).

One row per programme a person takes. The person's own details stay on `TVETStudents`. The filtered unique index
`IX_TVETEnrollments_TVETStudentId_Active` allows only one Active enrollment per person.

```sql
CREATE TABLE [TVETEnrollments] (
    [Id] int NOT NULL IDENTITY,
    [TVETStudentId] int NOT NULL,
    [ProgrammeId] int NULL,
    [StudentNumber] nvarchar(50) NULL,
    [StudentBadge] nvarchar(max) NULL,
    [CompanyId] int NULL,
    [Status] nvarchar(50) NOT NULL,
    [StatusRemarks] nvarchar(max) NULL,
    [EduEmail] nvarchar(256) NULL,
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
    CONSTRAINT [FK_TVETEnrollments_Programmes_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [Programmes] ([Id]),
    CONSTRAINT [FK_TVETEnrollments_TVETCompanies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [TVETCompanies] ([Id]),
    CONSTRAINT [FK_TVETEnrollments_TVETStudents_TVETStudentId] FOREIGN KEY ([TVETStudentId]) REFERENCES [TVETStudents] ([Id])
);

CREATE INDEX [IX_TVETEnrollments_CompanyId] ON [TVETEnrollments] ([CompanyId]);
CREATE UNIQUE INDEX [IX_TVETEnrollments_EduEmail] ON [TVETEnrollments] ([EduEmail]) WHERE [EduEmail] IS NOT NULL;
CREATE INDEX [IX_TVETEnrollments_LegacyDKMStudentId] ON [TVETEnrollments] ([LegacyDKMStudentId]);
CREATE INDEX [IX_TVETEnrollments_LegacySKMStudentId] ON [TVETEnrollments] ([LegacySKMStudentId]);
CREATE INDEX [IX_TVETEnrollments_LegacyTVETStudentId] ON [TVETEnrollments] ([LegacyTVETStudentId]);
CREATE INDEX [IX_TVETEnrollments_ProgrammeId] ON [TVETEnrollments] ([ProgrammeId]);
CREATE INDEX [IX_TVETEnrollments_StudentNumber] ON [TVETEnrollments] ([StudentNumber]);
CREATE INDEX [IX_TVETEnrollments_TVETStudentId] ON [TVETEnrollments] ([TVETStudentId]);
CREATE UNIQUE INDEX [IX_TVETEnrollments_TVETStudentId_Active] ON [TVETEnrollments] ([TVETStudentId]) WHERE [Status] = N'Active';
```

#### 9. TVETStudentQualifications

```sql
CREATE TABLE [TVETStudentQualifications] (
    [Id] int NOT NULL IDENTITY,
    [TVETStudentId] int NOT NULL,
    [SchoolName] nvarchar(max) NOT NULL,
    [Exam] nvarchar(max) NULL,
    [Year] int NULL,
    CONSTRAINT [PK_TVETStudentQualifications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TVETStudentQualifications_TVETStudents_TVETStudentId] FOREIGN KEY ([TVETStudentId]) REFERENCES [TVETStudents] ([Id])
);

CREATE INDEX [IX_TVETStudentQualifications_TVETStudentId] ON [TVETStudentQualifications] ([TVETStudentId]);
```

#### 10. TVETStudentSiblings

```sql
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

CREATE INDEX [IX_TVETStudentSiblings_TVETStudentId] ON [TVETStudentSiblings] ([TVETStudentId]);
```

#### 11. TVETStudentMerges

```sql
CREATE TABLE [TVETStudentMerges] (
    [Id] int NOT NULL IDENTITY,
    [Kind] nvarchar(50) NOT NULL,
    [SourceId] int NULL,
    [TargetId] int NULL,
    [OldValues] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_TVETStudentMerges] PRIMARY KEY ([Id])
);

CREATE INDEX [IX_TVETStudentMerges_Kind_SourceId] ON [TVETStudentMerges] ([Kind], [SourceId]);
```

### SKM module

#### 12. SKMClassStudents

One row per class per student. A student who leaves a class loses this row only; their attendance and leave stay.

```sql
CREATE TABLE [SKMClassStudents] (
    [Id] int NOT NULL IDENTITY,
    [SKMClassId] int NOT NULL,
    [SKMStudentId] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedByUserId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_SKMClassStudents] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SKMClassStudents_SKMClasses_SKMClassId] FOREIGN KEY ([SKMClassId]) REFERENCES [SKMClasses] ([Id]),
    CONSTRAINT [FK_SKMClassStudents_TVETEnrollments_SKMStudentId] FOREIGN KEY ([SKMStudentId]) REFERENCES [TVETEnrollments] ([Id])
);

CREATE UNIQUE INDEX [IX_SKMClassStudents_SKMClassId_SKMStudentId] ON [SKMClassStudents] ([SKMClassId], [SKMStudentId]);
CREATE INDEX [IX_SKMClassStudents_SKMStudentId] ON [SKMClassStudents] ([SKMStudentId]);
```

#### 13. SKMAttendanceSessions

```sql
CREATE TABLE [SKMAttendanceSessions] (
    [Id] int NOT NULL IDENTITY,
    [SKMClassId] int NOT NULL,
    [SessionDate] datetime2 NOT NULL,
    [Session] nvarchar(450) NOT NULL,
    [Topic] nvarchar(max) NULL,
    [Venue] nvarchar(max) NULL,
    [Remarks] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedByUserId] uniqueidentifier NOT NULL,
    [UpdatedDate] datetime2 NULL,
    [UpdatedByUserId] uniqueidentifier NULL,
    CONSTRAINT [PK_SKMAttendanceSessions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SKMAttendanceSessions_SKMClasses_SKMClassId] FOREIGN KEY ([SKMClassId]) REFERENCES [SKMClasses] ([Id])
);

CREATE UNIQUE INDEX [IX_SKMAttendanceSessions_SKMClassId_SessionDate_Session] ON [SKMAttendanceSessions] ([SKMClassId], [SessionDate], [Session]);
```

#### 14. SKMAttendances

```sql
CREATE TABLE [SKMAttendances] (
    [Id] int NOT NULL IDENTITY,
    [SKMAttendanceSessionId] int NOT NULL,
    [SKMStudentId] int NOT NULL,
    [Status] nvarchar(max) NULL,
    [Remarks] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedByUserId] uniqueidentifier NOT NULL,
    [UpdatedDate] datetime2 NULL,
    [UpdatedByUserId] uniqueidentifier NULL,
    CONSTRAINT [PK_SKMAttendances] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SKMAttendances_SKMAttendanceSessions_SKMAttendanceSessionId] FOREIGN KEY ([SKMAttendanceSessionId]) REFERENCES [SKMAttendanceSessions] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_SKMAttendances_TVETEnrollments_SKMStudentId] FOREIGN KEY ([SKMStudentId]) REFERENCES [TVETEnrollments] ([Id])
);

CREATE UNIQUE INDEX [IX_SKMAttendances_SKMAttendanceSessionId_SKMStudentId] ON [SKMAttendances] ([SKMAttendanceSessionId], [SKMStudentId]);
CREATE INDEX [IX_SKMAttendances_SKMStudentId] ON [SKMAttendances] ([SKMStudentId]);
```

#### 15. SKMLeaveApplications

```sql
CREATE TABLE [SKMLeaveApplications] (
    [Id] int NOT NULL IDENTITY,
    [SKMStudentId] int NOT NULL,
    [SKMClassId] int NULL,
    [SKMAttendanceSessionId] int NULL,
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
    CONSTRAINT [PK_SKMLeaveApplications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SKMLeaveApplications_SKMAttendanceSessions_SKMAttendanceSessionId] FOREIGN KEY ([SKMAttendanceSessionId]) REFERENCES [SKMAttendanceSessions] ([Id]),
    CONSTRAINT [FK_SKMLeaveApplications_SKMClasses_SKMClassId] FOREIGN KEY ([SKMClassId]) REFERENCES [SKMClasses] ([Id]),
    CONSTRAINT [FK_SKMLeaveApplications_TVETEnrollments_SKMStudentId] FOREIGN KEY ([SKMStudentId]) REFERENCES [TVETEnrollments] ([Id])
);

CREATE INDEX [IX_SKMLeaveApplications_SKMAttendanceSessionId] ON [SKMLeaveApplications] ([SKMAttendanceSessionId]);
CREATE INDEX [IX_SKMLeaveApplications_SKMClassId] ON [SKMLeaveApplications] ([SKMClassId]);
CREATE INDEX [IX_SKMLeaveApplications_SKMStudentId] ON [SKMLeaveApplications] ([SKMStudentId]);
CREATE UNIQUE INDEX [IX_SKMLeaveApplications_SKMStudentId_SKMAttendanceSessionId] ON [SKMLeaveApplications] ([SKMStudentId], [SKMAttendanceSessionId]) WHERE [SKMAttendanceSessionId] IS NOT NULL;
CREATE INDEX [IX_SKMLeaveApplications_Status] ON [SKMLeaveApplications] ([Status]);
```

#### 16. SKMWarningLetters

`PdfFileName` is the blob name of the letter PDF that was emailed (letters sent from 27 October 2026).

```sql
CREATE TABLE [SKMWarningLetters] (
    [Id] int NOT NULL IDENTITY,
    [SKMStudentId] int NOT NULL,
    [SKMClassId] int NULL,
    [LetterType] nvarchar(10) NOT NULL,
    [AbsenceDaysAtSend] float NOT NULL,
    [MeetingRemarks] nvarchar(max) NULL,
    [MeetingDate] datetime2 NULL,
    [MeetingVenue] nvarchar(200) NULL,
    [SentDate] datetime2 NOT NULL,
    [SentByUserId] uniqueidentifier NOT NULL,
    [StudentEmailSnapshot] nvarchar(200) NULL,
    [CcEmailSnapshot] nvarchar(500) NULL,
    [PdfFileName] nvarchar(300) NULL,
    CONSTRAINT [PK_SKMWarningLetters] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SKMWarningLetters_SKMClasses_SKMClassId] FOREIGN KEY ([SKMClassId]) REFERENCES [SKMClasses] ([Id]),
    CONSTRAINT [FK_SKMWarningLetters_TVETEnrollments_SKMStudentId] FOREIGN KEY ([SKMStudentId]) REFERENCES [TVETEnrollments] ([Id])
);

CREATE INDEX [IX_SKMWarningLetters_SKMClassId] ON [SKMWarningLetters] ([SKMClassId]);
CREATE UNIQUE INDEX [IX_SKMWarningLetters_SKMStudentId_LetterType] ON [SKMWarningLetters] ([SKMStudentId], [LetterType]);
```

#### 17. SKMStudentCustomFieldValues

> **Changed on 2026-11-12 (section 4.6):** `SKMDKMProgrammeCustomFieldId` became `ProgrammeCustomFieldId`, a foreign key to
> `ProgrammeCustomFields`.

Stored as text whatever the field's type: a date as `yyyy-MM-dd`, a number in the invariant culture.

```sql
CREATE TABLE [SKMStudentCustomFieldValues] (
    [Id] int NOT NULL IDENTITY,
    [SKMStudentId] int NOT NULL,
    [ProgrammeCustomFieldId] int NOT NULL,
    [Value] nvarchar(max) NULL,
    [UpdatedDate] datetime2 NULL,
    [UpdatedByUserId] uniqueidentifier NULL,
    CONSTRAINT [PK_SKMStudentCustomFieldValues] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SKMStudentCustomFieldValues_ProgrammeCustomFields_ProgrammeCustomFieldId] FOREIGN KEY ([ProgrammeCustomFieldId]) REFERENCES [ProgrammeCustomFields] ([Id]),
    CONSTRAINT [FK_SKMStudentCustomFieldValues_TVETEnrollments_SKMStudentId] FOREIGN KEY ([SKMStudentId]) REFERENCES [TVETEnrollments] ([Id])
);

CREATE INDEX [IX_SKMStudentCustomFieldValues_ProgrammeCustomFieldId] ON [SKMStudentCustomFieldValues] ([ProgrammeCustomFieldId]);
CREATE UNIQUE INDEX [IX_SKMStudentCustomFieldValues_SKMStudentId_ProgrammeCustomFieldId] ON [SKMStudentCustomFieldValues] ([SKMStudentId], [ProgrammeCustomFieldId]);
```

### DKM module

The DKM tables are copies of the SKM tables with `SKM` renamed to `DKM`.

#### 18. DKMClassStudents

```sql
CREATE TABLE [DKMClassStudents] (
    [Id] int NOT NULL IDENTITY,
    [DKMClassId] int NOT NULL,
    [DKMStudentId] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedByUserId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_DKMClassStudents] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DKMClassStudents_DKMClasses_DKMClassId] FOREIGN KEY ([DKMClassId]) REFERENCES [DKMClasses] ([Id]),
    CONSTRAINT [FK_DKMClassStudents_TVETEnrollments_DKMStudentId] FOREIGN KEY ([DKMStudentId]) REFERENCES [TVETEnrollments] ([Id])
);

CREATE UNIQUE INDEX [IX_DKMClassStudents_DKMClassId_DKMStudentId] ON [DKMClassStudents] ([DKMClassId], [DKMStudentId]);
CREATE INDEX [IX_DKMClassStudents_DKMStudentId] ON [DKMClassStudents] ([DKMStudentId]);
```

#### 19. DKMAttendanceSessions

```sql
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

CREATE UNIQUE INDEX [IX_DKMAttendanceSessions_DKMClassId_SessionDate_Session] ON [DKMAttendanceSessions] ([DKMClassId], [SessionDate], [Session]);
```

#### 20. DKMAttendances

```sql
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
    CONSTRAINT [FK_DKMAttendances_TVETEnrollments_DKMStudentId] FOREIGN KEY ([DKMStudentId]) REFERENCES [TVETEnrollments] ([Id])
);

CREATE UNIQUE INDEX [IX_DKMAttendances_DKMAttendanceSessionId_DKMStudentId] ON [DKMAttendances] ([DKMAttendanceSessionId], [DKMStudentId]);
CREATE INDEX [IX_DKMAttendances_DKMStudentId] ON [DKMAttendances] ([DKMStudentId]);
```

#### 21. DKMLeaveApplications

```sql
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
    CONSTRAINT [FK_DKMLeaveApplications_TVETEnrollments_DKMStudentId] FOREIGN KEY ([DKMStudentId]) REFERENCES [TVETEnrollments] ([Id])
);

CREATE INDEX [IX_DKMLeaveApplications_DKMAttendanceSessionId] ON [DKMLeaveApplications] ([DKMAttendanceSessionId]);
CREATE INDEX [IX_DKMLeaveApplications_DKMClassId] ON [DKMLeaveApplications] ([DKMClassId]);
CREATE INDEX [IX_DKMLeaveApplications_DKMStudentId] ON [DKMLeaveApplications] ([DKMStudentId]);
CREATE UNIQUE INDEX [IX_DKMLeaveApplications_DKMStudentId_DKMAttendanceSessionId] ON [DKMLeaveApplications] ([DKMStudentId], [DKMAttendanceSessionId]) WHERE [DKMAttendanceSessionId] IS NOT NULL;
CREATE INDEX [IX_DKMLeaveApplications_Status] ON [DKMLeaveApplications] ([Status]);
```

#### 22. DKMWarningLetters

```sql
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
    [PdfFileName] nvarchar(300) NULL,
    CONSTRAINT [PK_DKMWarningLetters] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DKMWarningLetters_DKMClasses_DKMClassId] FOREIGN KEY ([DKMClassId]) REFERENCES [DKMClasses] ([Id]),
    CONSTRAINT [FK_DKMWarningLetters_TVETEnrollments_DKMStudentId] FOREIGN KEY ([DKMStudentId]) REFERENCES [TVETEnrollments] ([Id])
);

CREATE INDEX [IX_DKMWarningLetters_DKMClassId] ON [DKMWarningLetters] ([DKMClassId]);
CREATE UNIQUE INDEX [IX_DKMWarningLetters_DKMStudentId_LetterType] ON [DKMWarningLetters] ([DKMStudentId], [LetterType]);
```

#### 23. DKMStudentCustomFieldValues

> **Changed on 2026-11-12 (section 4.6):** `SKMDKMProgrammeCustomFieldId` became `ProgrammeCustomFieldId`, a foreign key to
> `ProgrammeCustomFields`.

```sql
CREATE TABLE [DKMStudentCustomFieldValues] (
    [Id] int NOT NULL IDENTITY,
    [DKMStudentId] int NOT NULL,
    [ProgrammeCustomFieldId] int NOT NULL,
    [Value] nvarchar(max) NULL,
    [UpdatedDate] datetime2 NULL,
    [UpdatedByUserId] uniqueidentifier NULL,
    CONSTRAINT [PK_DKMStudentCustomFieldValues] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DKMStudentCustomFieldValues_ProgrammeCustomFields_ProgrammeCustomFieldId] FOREIGN KEY ([ProgrammeCustomFieldId]) REFERENCES [ProgrammeCustomFields] ([Id]),
    CONSTRAINT [FK_DKMStudentCustomFieldValues_TVETEnrollments_DKMStudentId] FOREIGN KEY ([DKMStudentId]) REFERENCES [TVETEnrollments] ([Id])
);

CREATE UNIQUE INDEX [IX_DKMStudentCustomFieldValues_DKMStudentId_ProgrammeCustomFieldId] ON [DKMStudentCustomFieldValues] ([DKMStudentId], [ProgrammeCustomFieldId]);
CREATE INDEX [IX_DKMStudentCustomFieldValues_ProgrammeCustomFieldId] ON [DKMStudentCustomFieldValues] ([ProgrammeCustomFieldId]);
```

---

## 4. Existing tables changed by this work

These tables were already in CMS before this work; they are listed so the full set of changes is in one place. The
statements are copied from the generated migration SQL.

### 4.1 SLDN tables renamed to TVET

Migration `20261019032656_RenameSLDNTablesToTVET`. Every row is kept: the tables and columns are renamed in place. (The
migration also drops and re-adds each primary key, only to give it the new name.)

```sql
EXEC sp_rename N'[SLDNStudents]', N'TVETStudents';
EXEC sp_rename N'[SLDNCompanies]', N'TVETCompanies';
EXEC sp_rename N'[SLDNClassSchedules]', N'TVETClassSchedules';
EXEC sp_rename N'[SLDNClasses]', N'TVETClasses';
EXEC sp_rename N'[SLDNClassAttendances]', N'TVETClassAttendances';
EXEC sp_rename N'[TVETClasses].[SLDNCompanyId]', N'TVETCompanyId', N'COLUMN';
EXEC sp_rename N'[TVETClassAttendances].[SLDNStudentId]', N'TVETStudentId', N'COLUMN';
EXEC sp_rename N'[TVETClassAttendances].[SLDNScheduleId]', N'TVETScheduleId', N'COLUMN';
```

### 4.2 TVETStudents: person details added, enrollment columns moved out

Migration `20261021100508_AddTVETEnrollments` adds 37 nullable columns for the registration form's personal sections:

```sql
ALTER TABLE [TVETStudents] ADD [ChineseReading] int NULL;
ALTER TABLE [TVETStudents] ADD [ChineseSpeaking] int NULL;
ALTER TABLE [TVETStudents] ADD [ChineseWriting] int NULL;
ALTER TABLE [TVETStudents] ADD [Country] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [DateOfBirth] datetime2 NULL;
ALTER TABLE [TVETStudents] ADD [EmergencyAddress] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [EmergencyCountry] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [EmergencyNRIC] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [EmergencyOccupation] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [EmergencyPostcode] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [EmergencyState] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [EmergencyTitle] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [EnglishReading] int NULL;
ALTER TABLE [TVETStudents] ADD [EnglishSpeaking] int NULL;
ALTER TABLE [TVETStudents] ADD [EnglishWriting] int NULL;
ALTER TABLE [TVETStudents] ADD [GuardianContact] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [GuardianNRIC] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [GuardianName] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [HasHealthCondition] bit NULL;
ALTER TABLE [TVETStudents] ADD [HealthConditionDetails] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [HealthDocumentFileName] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [HomeNo] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [HouseholdIncome] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [ICCopyFileName] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [MalayReading] int NULL;
ALTER TABLE [TVETStudents] ADD [MalaySpeaking] int NULL;
ALTER TABLE [TVETStudents] ADD [MalayWriting] int NULL;
ALTER TABLE [TVETStudents] ADD [MaritalStatus] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [Nationality] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [OtherDocumentDescription] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [OtherDocumentFileName] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [PhotoFileName] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [Postcode] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [ResultSheetFileName] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [SKML3CertFileName] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [SchoolLeavingCertFileName] nvarchar(max) NULL;
ALTER TABLE [TVETStudents] ADD [State] nvarchar(max) NULL;
```

Migration `20261021105831_RemoveSKMDKMStudentTables` then drops the 5 columns that moved to `TVETEnrollments`
(`StudentId` became `StudentNumber`). **Run `TVET_Enrollments_Data.sql` before this,** or these values are lost. The
generated script also drops each column's default constraint first.

```sql
ALTER TABLE [TVETStudents] DROP COLUMN [CompanyId];
ALTER TABLE [TVETStudents] DROP COLUMN [ProgrammeId];
ALTER TABLE [TVETStudents] DROP COLUMN [Status];
ALTER TABLE [TVETStudents] DROP COLUMN [StudentBadge];
ALTER TABLE [TVETStudents] DROP COLUMN [StudentId];
```

### 4.3 TVETCompanies: batch details

Migration `20261023005456_AddSKMDKMIntakesAndCourses`. A `TVETCompanies` row with an `SKMDKMProgrammeId` is an SKM / DKM
/ K-Youth batch.

> **Changed on 2026-11-11 (section 4.5):** `SKMDKMProgrammeId` became `ProgrammeId`, a foreign key to `Programmes`. A batch
> is now a row whose `ProgrammeId` is a TVET programme. The SQL below is what this migration did at the time.

```sql
ALTER TABLE [TVETCompanies] ADD [EndDate] datetime2 NULL;
ALTER TABLE [TVETCompanies] ADD [HeadInstructorId] uniqueidentifier NULL;
ALTER TABLE [TVETCompanies] ADD [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit);
ALTER TABLE [TVETCompanies] ADD [OrientationDate] datetime2 NULL;
ALTER TABLE [TVETCompanies] ADD [SKMDKMProgrammeId] int NULL;
ALTER TABLE [TVETCompanies] ADD [StartDate] datetime2 NULL;

CREATE INDEX [IX_TVETCompanies_SKMDKMProgrammeId] ON [TVETCompanies] ([SKMDKMProgrammeId]);
ALTER TABLE [TVETCompanies] ADD CONSTRAINT [FK_TVETCompanies_SKMDKMProgrammes_SKMDKMProgrammeId] FOREIGN KEY ([SKMDKMProgrammeId]) REFERENCES [SKMDKMProgrammes] ([Id]);
```

### 4.4 TVETClassAttendances: the enrollment of each attendance row

Migration `20261021100508_AddTVETEnrollments`. `TVETStudentId` stays the person; `TVETEnrollmentId` is the enrollment
the attendance was taken under.

```sql
ALTER TABLE [TVETClassAttendances] ADD [TVETEnrollmentId] int NULL;

CREATE INDEX [IX_TVETClassAttendances_TVETEnrollmentId] ON [TVETClassAttendances] ([TVETEnrollmentId]);
ALTER TABLE [TVETClassAttendances] ADD CONSTRAINT [FK_TVETClassAttendances_TVETEnrollments_TVETEnrollmentId] FOREIGN KEY ([TVETEnrollmentId]) REFERENCES [TVETEnrollments] ([Id]);
```

### 4.5 Programmes: the TVET programmes move in (2026-11-11)

**Why.** The same programmes were stored in two tables:
- K-Youth was both `Programmes` #13 and `SKMDKMProgrammes` #4.
- Every SKM / DKM enrollment pointed at two programmes: SLDN or ADI 2026 in `Programmes`, and SKM II & III or DKM in
  `SKMDKMProgrammes`.

Now every programme is one `Programmes` row. The TVET ones have a `ProgrammeType`.

Three steps, each with approval and the app stopped:
1. **Migration `20261112004040_AddProgrammeTypeAndTVETProgrammeLinks`** (adds only):
   ```sql
   ALTER TABLE [Programmes] ADD [ProgrammeType] nvarchar(20) NULL;   -- K-Youth, SKM, DKM; NULL for CMS programmes
   ALTER TABLE [Programmes] ADD [LevelFrom] int NULL;
   ALTER TABLE [Programmes] ADD [LevelTo] int NULL;
   ALTER TABLE [Programmes] ADD [LeaveQuota] float NULL;
   -- and on each of TVETCompanies, SKMDKMCourses, SKMDKMProgrammeCustomFields, SKMDKMProgrammeLetterThresholds:
   ALTER TABLE [TVETCompanies] ADD [ProgrammeId] int NULL;
   CREATE INDEX [IX_TVETCompanies_ProgrammeId] ON [TVETCompanies] ([ProgrammeId]);
   ALTER TABLE [TVETCompanies] ADD CONSTRAINT [FK_TVETCompanies_Programmes_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [Programmes] ([Id]);
   ```
2. **`SKMDKM_MergeProgrammes_Data.sql`** moves the data:
   - Each `SKMDKMProgrammes` row matches a TVET-school `Programmes` row by name, or is added: K-Youth matches #13, while SKM
     II & III and DKM are added.
   - The type, levels and leave quota go onto that row.
   - `ProgrammeId` is filled on the four tables.
   - The SKM / DKM enrollments' `ProgrammeId` moves from SLDN / ADI 2026 to their SKM / DKM programme.
   - The two unused ADI 2026 rows are retired.
   - Every old row is saved as JSON in `TVETStudentMerges`.
3. **`SKMDKM_MergeProgrammes_3_Schema.sql`** (migration `20261112012307_RemoveSKMDKMProgrammes`, with a guard). **Deletes
   data:**
   - drops `SKMDKMProgrammes` and the 5 `SKMDKMProgrammeId` columns;
   - makes `ProgrammeId` required on `SKMDKMCourses`, `SKMDKMProgrammeCustomFields` and `SKMDKMProgrammeLetterThresholds`;
   - makes the letter thresholds unique per `(ProgrammeId, LetterType)`.

### 4.6 Data stored twice, removed (2026-11-12)

**Why.** A check of the whole database found these stored twice, or a stored count that drifted:

| What | Before | After |
|---|---|---|
| A class's programme | `SKMClasses.Programme` / `DKMClasses.Programme` held the programme's **name**, so a programme couldn't be renamed once a class took it | `ProgrammeId` (required, foreign key to `Programmes`). A programme can now be renamed |
| A student's one class | `TVETEnrollments.SKMClassId` / `DKMClassId`, not written since classes became per course on 2026-10-26 | Only `SKMClassStudents` / `DKMClassStudents` |
| SKM / DKM custom fields | `SKMDKMProgrammeCustomFields`, the same columns as `ProgrammeCustomFields` (empty) | `ProgrammeCustomFields` rows, like a CMS programme's. The values' column is renamed `ProgrammeCustomFieldId` |
| `AppUsers` | An empty table that no code reads or writes | Dropped |
| A room's free beds | `Accommodations.CurrentCapacity`, added to and subtracted from by the pages. It disagreed with the open stays in 13 of 25 rooms | Counted from `StudentAccommodations` (stays with no check-out date) each time |

Three steps, each with approval and the app stopped:
1. **Migration `20261112072720_AddClassProgrammeId`** (adds only):
   ```sql
   ALTER TABLE [SKMClasses] ADD [ProgrammeId] int NULL;
   CREATE INDEX [IX_SKMClasses_ProgrammeId] ON [SKMClasses] ([ProgrammeId]);
   ALTER TABLE [SKMClasses] ADD CONSTRAINT [FK_SKMClasses_Programmes_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [Programmes] ([Id]);
   -- and the same on DKMClasses
   ```
2. **`RemoveDuplicates_Data.sql`**:
   - gives each class the programme of its module with the stored name (else its batch's, else its CU's);
   - saves each enrollment's old class columns as JSON in `TVETStudentMerges` (Kind `EnrollmentClassColumnDropped`);
   - adds the enrollment to that class's student list if the backfill missed it.
3. **`RemoveDuplicates_3_Schema.sql`** (migration `20261112073739_RemoveDuplicateColumns`, with a guard). **Deletes data:**
   - drops the 5 columns and 2 tables in the table above;
   - renames the custom field values' column;
   - makes the classes' `ProgrammeId` required.

The guard stops it when step 2 hasn't run, or `SKMDKMProgrammeCustomFields`, its value tables or `AppUsers` have rows.

`Tkt_DropBackupTables.sql` drops `TktTickets_Backup2` and `TktTicketUpdates_Backup` separately. They are copies of the
ticket tables made by hand, not in the EF model. They differ from the live rows only in 3 tickets' old status or WIP date
and 5 updates' old dates.

---

## 5. Data and setup scripts

All in `CMS_DataAccess/Migrations/Scripts/`. Read each script's header comment before running it.

**Needed for production** (section 1 gives the order):

| Script | What it does |
|---|---|
| `SKM_AddRoles.sql` | Adds the role `SKMStudent` (SKM staff hold the TVET roles) |
| `DKM_AddRoles.sql` | Adds the role `DKMStudent` (DKM staff hold the TVET roles) |
| `TVET_RenameRoles.sql` | Renames the roles `SLDNRegistry` and `SLDNInstructor` to `TVETRegistry` and `TVETInstructor`; users keep their roles |
| `TVET_StaffRoles.sql` | Adds `TVETCoordinator` and `ADI_Instructor`, gives every `SKMRegistry` / `DKMRegistry` user `TVETRegistry` and every `SKMInstructor` / `DKMInstructor` user `ADI_Instructor` (the SKM / DKM instructor, who sees no TVET page), then removes those four roles. Run it after `TVET_RenameRoles.sql` |
| `SKMDKM_SeedProgrammes.sql` | Adds the first SKM and DKM programme to `SKMDKMProgrammes` |
| `TVET_Enrollments_1_Schema.sql` | The `AddTVETEnrollments` migration as SQL (step 1 of 3) |
| `TVET_Enrollments_Data.sql` | Moves every TVET student into one person row plus enrollments and fills `TVETStudentMerges` (step 2 of 3) |
| `TVET_Enrollments_3_Schema.sql` | The `RemoveSKMDKMStudentTables` migration with a guard (step 3 of 3). **Deletes data:** back up first |
| `SKMDKM_ProgrammesAndBatches.sql` | Renames the two programmes to "SKM II & III" and "DKM" with their levels, and adds a K-Youth programme. Renames the cohorts "ADI B<n>" to "ADI SKM B<n>" and "DKM B<n>" to "ADI DKM B<n>", each with its programme and batch number |
| `SKMDKM_BatchNamesWithYear.sql` | Adds the year to every batch still named the old way ("ADI SKM B1" becomes "ADI SKM B1/26", from its `Year`), and to the SKM / DKM classes named after those batches. Run it after the optional class backfill |
| `SKMDKM_MergeProgrammes_Data.sql` | Moves the TVET programmes from `SKMDKMProgrammes` into `Programmes` and points batches, CUs, custom fields, letter thresholds and SKM / DKM enrollments at them. Saves the old rows in `TVETStudentMerges` (step 2 of 3, section 4.5) |
| `SKMDKM_MergeProgrammes_3_Schema.sql` | The `RemoveSKMDKMProgrammes` migration with a guard (step 3 of 3). **Deletes data:** back up first |
| `RemoveDuplicates_Data.sql` | Gives each SKM / DKM class its `ProgrammeId` from the programme name it stored, and saves the enrollments' old one-class columns in `TVETStudentMerges` (step 2 of 3, section 4.6) |
| `RemoveDuplicates_3_Schema.sql` | The `RemoveDuplicateColumns` migration with a guard (step 3 of 3). **Deletes data:** back up first |
| `Tkt_DropBackupTables.sql` | Drops the two hand-made ticket backup tables, after showing what differs from the live rows. **Deletes data:** back up first |

**Optional:**

| Script | What it does |
|---|---|
| `SKMDKM_Timetable2026.sql` | Adds the 2026 timetable's competency units and classes, and gives the named head instructors the `ADI_Instructor` role |
| `SKMDKM_ClassStudents_Backfill.sql` | Copies each student's single class from before 26 October 2026 into `SKMClassStudents` / `DKMClassStudents` |
| `SKMDKM_LeaveQuota_FollowProgramme.sql` | Clears a student's stored leave quota when it equals their programme's, so they follow the programme's quota |

**Copies of single migrations** (not needed when you deploy with the generated scripts in section 1, because they contain
the same SQL): `DKM_CreateTables.sql`, `SKMDKM_RegistrationForm.sql`, `SKMDKM_StudentBadge.sql`,
`SKMDKM_ClassCustomFields.sql`, `SKMDKM_Programmes.sql`, `TVET_RenameFromSLDN.sql`.

---

## 6. Change log

Every change made to a database for this work, newest first: when (Malaysia time), which database, what changed and how
many rows. Each run was a dry run (`@Commit = 0`) first, then the real run. Changes that users make through the app's
pages are not listed. Changes before 2026-10-29 were not logged one by one; the Status line at the top covers them.

### Still to run

| Script | Database | Why it is waiting |
|---|---|---|
| `SKMDKM_BatchNamesWithYear.sql` | Local | Waiting for approval. 2 of the 7 batches are still named without their year (e.g. "ADI SKM B1" instead of "ADI SKM B1/26") |
| `Tkt_DropBackupTables.sql` | Local | Kept for now at the user's request (2026-11-12). Its dry run (read-only) on 2026-11-12 showed 43 + 80 backup rows, all still in the live tables; only 3 tickets' old status or WIP date and 5 updates' old dates differ |

### Done

| When | Database | What changed | How | Rows changed |
|---|---|---|---|---|
| 2026-11-12 15:55 | Local (`CMS-0-4`) | Dropped `SKMClasses.Programme`, `DKMClasses.Programme`, `TVETEnrollments.SKMClassId` / `DKMClassId` (with their foreign keys and indexes), `Accommodations.CurrentCapacity`, and the empty tables `AppUsers` and `SKMDKMProgrammeCustomFields`. Renamed the custom field values' column to `ProgrammeCustomFieldId`, now pointing at `ProgrammeCustomFields`. The classes' `ProgrammeId` is now required. The guard found nothing missing | `RemoveDuplicates_3_Schema.sql` (migration `RemoveDuplicateColumns`), after the backup below | No rows in the remaining tables changed: 5 columns and 2 empty tables dropped (the 4 class names and 2 enrollments' class ids are kept as described in the next row; the 25 stored free-bed counts were dropped, 13 of them wrong) |
| 2026-11-12 15:55 | Local (`CMS-0-4`) | Gave the 4 SKM / DKM classes their `ProgrammeId` from the programme name they stored (SKM classes 1 and 15 → SKM II & III #19, DKM classes 1 and 7 → DKM #20; it agreed with each class's batch and CU where it had one). Saved the 2 enrollments' old class columns. Both were already in their class's student list | `RemoveDuplicates_Data.sql` with `@Commit = 1`, after a dry run at 15:54 that showed the same | `SKMClasses`: 2. `DKMClasses`: 2. `TVETStudentMerges`: 2 added (`EnrollmentClassColumnDropped`). `SKMClassStudents` / `DKMClassStudents`: none |
| 2026-11-12 15:53 | Local (`CMS-0-4`) | Added `SKMClasses.ProgrammeId` and `DKMClasses.ProgrammeId` (empty), with indexes and foreign keys to `Programmes` | `dotnet ef database update AddClassProgrammeId` (adds only), with the app stopped | None: 2 columns, 2 indexes and 2 foreign keys added |
| 2026-11-12 15:51 | Local (`CMS-0-4`) | Copy-only backup of the whole database before removing the duplicates, verified with `RESTORE VERIFYONLY` | `BACKUP DATABASE ... WITH COPY_ONLY, CHECKSUM` to `C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\Backup\CMS-0-4_before_remove_duplicates_20261112.bak` | None |
| 2026-11-12 09:44 | Local (`CMS-0-4`) | Dropped `SKMDKMProgrammes` and the `SKMDKMProgrammeId` columns of `TVETEnrollments`, `TVETCompanies`, `SKMDKMCourses`, `SKMDKMProgrammeCustomFields` and `SKMDKMProgrammeLetterThresholds`. `ProgrammeId` is now required on the last three, and the letter thresholds are unique per `(ProgrammeId, LetterType)`. The guard found nothing missing | `SKMDKM_MergeProgrammes_3_Schema.sql` (migration `RemoveSKMDKMProgrammes`), after the backup below | `SKMDKMProgrammes`: 3 rows dropped with the table (kept as JSON in `TVETStudentMerges`). 5 columns, 5 foreign keys and 5 indexes dropped |
| 2026-11-12 09:44 | Local (`CMS-0-4`) | Moved the TVET programmes into `Programmes`: added SKM II & III (#19) and DKM (#20), and gave K-Youth (#13) its type and levels. Linked the batches and CUs, moved the SKM / DKM enrollments from SLDN / ADI 2026 to their SKM / DKM programme, and retired ADI 2026 #14 and #15 | `SKMDKM_MergeProgrammes_Data.sql` with `@Commit = 1` | `Programmes`: 2 added, 3 changed (#13 type and levels, #14 and #15 retired). `TVETCompanies`: 7. `SKMDKMCourses`: 17. `TVETEnrollments`: 176 (`ProgrammeId`). `TVETStudentMerges`: 179 added (3 `SKMDKMProgrammeMerged`, 176 `EnrollmentProgrammeMoved`) |
| 2026-11-12 09:43 | Local (`CMS-0-4`) | Copy-only backup of the whole database before the merge, verified with `RESTORE VERIFYONLY` | `BACKUP DATABASE ... WITH COPY_ONLY, CHECKSUM` to `C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\Backup\CMS-0-4_before_programme_merge_20261112.bak` | None |
| 2026-11-12 09:10 | Local (`CMS-0-4`) | Dry run of the programme merge. Nothing was saved: it showed 2 programmes to add (SKM II & III, DKM), K-Youth matching `Programmes` #13, 7 batches and 17 CUs to link, 176 SKM / DKM enrollments to move (from SLDN 72, ADI 2026 104), and the 2 ADI 2026 rows to retire | `SKMDKM_MergeProgrammes_Data.sql` with `@Commit = 0` | None (rolled back) |
| 2026-11-12 09:09 | Local (`CMS-0-4`) | Added `Programmes.ProgrammeType`, `LevelFrom`, `LevelTo` and `LeaveQuota`, and a `ProgrammeId` column (index and foreign key to `Programmes`) on `TVETCompanies`, `SKMDKMCourses`, `SKMDKMProgrammeCustomFields` and `SKMDKMProgrammeLetterThresholds`. All new columns are empty | `dotnet ef database update AddProgrammeTypeAndTVETProgrammeLinks` (adds only) | None: 8 columns, 4 indexes and 4 foreign keys added |
| 2026-11-04 15:38 | Local only | Deleted the test student `skm_dummy.student@vitrox.edu.my`'s SKM registration (enrollment 2203, person 1171, created the same day) so the registration could be done again. The login account and its `SKMStudent` role were kept | A one-off script, kept out of the repo on purpose: it hard-deletes a student, so it must never run on production. Production doesn't need it | `TVETEnrollments`: 1 deleted. `TVETStudents`: 1 deleted. `TVETStudentQualifications`: 3 deleted. `TVETStudentSiblings`: 2 deleted |
| 2026-10-29 10:03 | Local (`CMS-0-4`) | The SKM / DKM registry user now holds `TVETRegistry`. Added the `TVETCoordinator` role and removed the `SKMRegistry` and `DKMRegistry` roles | `TVET_StaffRoles.sql` with `@InstructorsOnly = 0` | `AspNetRoles`: 1 added, 2 deleted. `AspNetUserRoles`: 1 added, 2 deleted |
| 2026-10-29 09:53 | Local only | Corrected the run below: the SKM / DKM instructors now hold `ADI_Instructor` instead of `TVETInstructor`, and `TVETInstructor` has no users again, as before that run | A one-off script, kept out of the repo on purpose: on production `TVETInstructor` holds the real TVET instructors, so it must never run there | `AspNetRoles`: 1 added (`ADI_Instructor`). `AspNetUserRoles`: 13 added, 13 deleted (the 12 from the run below plus 1 given `TVETInstructor` by hand in between) |
| 2026-10-29 09:35 | Local (`CMS-0-4`) | The SKM / DKM instructors were given `TVETInstructor`, and the `SKMInstructor` and `DKMInstructor` roles removed. Superseded by the 09:53 correction | An earlier version of `TVET_StaffRoles.sql`, with `@InstructorsOnly = 1` | `AspNetRoles`: 2 deleted. `AspNetUserRoles`: 12 added, 13 deleted (one user held both old roles) |

The 09:35 and 09:53 runs only corrected the local database. Production needs just the current `TVET_StaffRoles.sql`
(section 1, step 2), which gives the SKM / DKM instructors `ADI_Instructor` directly.

After these runs the local database has these staff roles: `TVETRegistry` 4 users, `ADI_Instructor` 13, `TVETCoordinator` 0
(1 was given it afterwards in the app), `TVETInstructor` 0. `SKMRegistry`, `DKMRegistry`, `SKMInstructor` and
`DKMInstructor` no longer exist.
