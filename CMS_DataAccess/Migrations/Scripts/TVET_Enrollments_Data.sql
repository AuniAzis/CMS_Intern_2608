-- TVET student list: one row per person with enrollments (TVET + SKM + DKM). The DATA step of the 2026-10 restructure.
--
-- Order (run each step only with approval, app stopped):
--   1. dotnet ef database update AddTVETEnrollments   (or TVET_Enrollments_1_Schema.sql)
--   2. this script: first with @Commit = 0 (dry run: shows what would change, then rolls everything back), then @Commit = 1
--   3. TVET_Enrollments_3_Schema.sql, after a backup (RemoveSKMDKMStudentTables, with a guard: drops the old columns and tables)
-- Step 3 deletes data that only this script copies, so never run it before this script has been committed.
--
-- The programme ladder: K-Youth (level 1), then SKM (levels 2 and 3, taken as one programme), then DKM (level 4). A
-- student finishes one level before enrolling in the next. ADI (called SLDN before 2026) is the umbrella name of SKM and
-- DKM. Every old TVET row stays an enrollment of its own, so a student keeps the record of every level they took.
--
-- What it does, all in one transaction (nothing is saved unless every step and check passes):
--   1. One TVETEnrollments row per TVETStudents row (programme, cohort, student number, badge, status), never combined.
--      Statuses are spelled the stored way (ACTIVE -> Active). Rows labelled SLDN (or with no programme) that sit in a
--      K-Youth cohort are K-Youth rows mislabelled by the old import, and become K-Youth enrollments.
--   2. TVETClassAttendances.TVETEnrollmentId: the enrollment each attendance row was taken under.
--   3. Every ADI / SLDN enrollment is SKM, or DKM when its cohort is a DKM cohort ("DKM B1"...). The SLDN rows of people
--      who later joined a DKM cohort stay as their SKM enrollment. An @vitrox.edu.my address in the row's Emergency Email
--      (the import template's login column) becomes the enrollment's login email, once per address.
--   4. People are merged by IC number (ignoring dashes and spaces). IC numbers shared by rows with different names are
--      NOT merged; they are listed at the end for the registry to correct. The newest row survives, its blanks are
--      filled from the person's other rows, enrollments and attendance move to it, and the other rows are deleted.
--      Genders are stored as Male / Female.
--   5. Each SKMStudents / DKMStudents row joins its person (same IC, or same IC and name where the IC is shared), or a
--      new person is created. Their ADI enrollment of that module (or one with the same student number) becomes the
--      SKM / DKM enrollment, or a new one is created; their registration details are copied onto the person;
--      attendance, leave, letters and custom field values are pointed at the enrollment (the SKMStudentId / DKMStudentId
--      columns now hold TVETEnrollments.Id); qualifications and siblings are copied to the person.
--   6. Only one Active enrollment per person: the highest level stays Active (DKM over SKM over K-Youth), the newest
--      within a level, and the person's other Active enrollments become Graduated.
--   7. Checks, then COMMIT (@Commit = 1) or ROLLBACK.
-- Every merged-away row, replaced person, graduated enrollment and moved SKM / DKM student is saved as JSON in
-- TVETStudentMerges first. The preview shows only ids and counts.
--
-- Re-running: the script stops at once if TVETEnrollments already has rows.
--
-- Run from the solution folder:
--   sqlcmd -S localhost -d "CMS-0-4" -E -C -b -i "CMS_DataAccess\Migrations\Scripts\TVET_Enrollments_Data.sql"

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Commit bit = 0;   -- 0 = dry run (roll back at the end), 1 = save

IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE N'%[_]AddTVETEnrollments')
    THROW 50001, 'Apply the AddTVETEnrollments migration first.', 1;
IF EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE N'%[_]RemoveSKMDKMStudentTables')
    THROW 50002, 'RemoveSKMDKMStudentTables is already applied, so the data has already moved.', 1;
IF EXISTS (SELECT 1 FROM TVETEnrollments)
    THROW 50003, 'TVETEnrollments already has rows: this script has already run. Nothing was changed.', 1;

DECLARE @now datetime2 = DATEADD(HOUR, 8, SYSUTCDATETIME());
DECLARE @KY int   = (SELECT Id FROM Programmes WHERE LTRIM(RTRIM(Code)) = N'KY');
DECLARE @SLDN int = (SELECT Id FROM Programmes WHERE LTRIM(RTRIM(Code)) = N'SLDN (Mechatronics)');
DECLARE @ADI int  = (SELECT Id FROM Programmes WHERE LTRIM(RTRIM(Code)) = N'ADI');
-- The first SKM and DKM programme (seeded as "[SKM] CIA-Certificate..." / "[DKM] CIA-Diploma...", renamed "SKM II & III" / "DKM"
-- by SKMDKM_ProgrammesAndBatches.sql; found by module, so this script works before or after that rename)
DECLARE @SKMProg int = (SELECT TOP 1 Id FROM SKMDKMProgrammes WHERE Module = N'SKM' ORDER BY Id);
DECLARE @DKMProg int = (SELECT TOP 1 Id FROM SKMDKMProgrammes WHERE Module = N'DKM' ORDER BY Id);
IF @KY IS NULL OR @SLDN IS NULL OR @ADI IS NULL
    THROW 50004, 'The K-Youth (KY), SLDN (Mechatronics) or ADI programme was not found in Programmes.', 1;
IF @SKMProg IS NULL OR @DKMProg IS NULL
    THROW 50005, 'Run SKMDKM_SeedProgrammes.sql first: the SKM and DKM programmes are missing.', 1;

-- Counts that must be the same afterwards
DECLARE @AttendanceBefore int = (SELECT COUNT(*) FROM TVETClassAttendances);
DECLARE @SKMChildBefore int = (SELECT COUNT(*) FROM SKMAttendances) + (SELECT COUNT(*) FROM SKMLeaveApplications)
                            + (SELECT COUNT(*) FROM SKMWarningLetters) + (SELECT COUNT(*) FROM SKMStudentCustomFieldValues);
DECLARE @DKMChildBefore int = (SELECT COUNT(*) FROM DKMAttendances) + (SELECT COUNT(*) FROM DKMLeaveApplications)
                            + (SELECT COUNT(*) FROM DKMWarningLetters) + (SELECT COUNT(*) FROM DKMStudentCustomFieldValues);
-- K-Youth report rows (TVETClassScheduleRepository.GetAllReport) before: attendance of K-Youth cohorts' classes whose student row is Active
DECLARE @KYReportBefore int = (
    SELECT COUNT(*) FROM TVETClassAttendances a
    JOIN TVETClassSchedules s ON s.Id = a.TVETScheduleId
    JOIN TVETClasses c ON c.Id = s.ClassId
    JOIN TVETCompanies com ON com.Id = c.TVETCompanyId
    JOIN TVETStudents stu ON stu.Id = a.TVETStudentId
    WHERE com.Name LIKE N'%K-Youth%' AND UPPER(LTRIM(RTRIM(stu.Status))) = N'ACTIVE');

CREATE TABLE #Summary (Step int, What nvarchar(200), Rows int);

BEGIN TRANSACTION;

------------------------------------------------------------------------------------------------------------------------
-- 1. One enrollment per TVET student row
------------------------------------------------------------------------------------------------------------------------
CREATE TABLE #Relabelled (Cohort nvarchar(400), Rows int);
INSERT INTO #Relabelled (Cohort, Rows)
SELECT c.Name, COUNT(*)
FROM TVETStudents t JOIN TVETCompanies c ON c.Id = t.CompanyId
WHERE c.Name LIKE N'%K-Youth%' AND (t.ProgrammeId = @SLDN OR NOT EXISTS (SELECT 1 FROM Programmes p WHERE p.Id = t.ProgrammeId))
GROUP BY c.Name;
INSERT INTO #Summary SELECT 1, N'TVET rows labelled SLDN or without a programme, in a K-Youth cohort (become K-Youth)', ISNULL(SUM(Rows), 0)
FROM #Relabelled;
INSERT INTO #Summary SELECT 1, N'TVET rows whose programme no longer exists (programme left empty)', COUNT(*)
FROM TVETStudents t LEFT JOIN TVETCompanies c ON c.Id = t.CompanyId
WHERE NOT EXISTS (SELECT 1 FROM Programmes p WHERE p.Id = t.ProgrammeId) AND ISNULL(c.Name, N'') NOT LIKE N'%K-Youth%';
INSERT INTO #Summary SELECT 1, N'TVET rows whose cohort no longer exists (cohort left empty)', COUNT(*)
FROM TVETStudents t WHERE NOT EXISTS (SELECT 1 FROM TVETCompanies c WHERE c.Id = t.CompanyId);
INSERT INTO #Summary SELECT 1, N'TVET rows whose status is respelled (e.g. ACTIVE -> Active)', COUNT(*)
FROM TVETStudents t WHERE LTRIM(RTRIM(t.Status)) COLLATE Latin1_General_CS_AS
      NOT IN (N'Active', N'Graduated', N'Withdraw', N'Terminate', N'Pending');

INSERT INTO TVETEnrollments (TVETStudentId, ProgrammeId, SKMDKMProgrammeId, StudentNumber, StudentBadge, CompanyId, Status,
                             LegacyTVETStudentId, CreatedDate, CreatedByUserId, UpdatedDate, UpdatedByUserId)
SELECT t.Id,
       CASE WHEN c.Name LIKE N'%K-Youth%' AND (p.Id IS NULL OR p.Id = @SLDN) THEN @KY ELSE p.Id END,
       NULL,
       NULLIF(LTRIM(RTRIM(t.StudentId)), N''),
       NULLIF(LTRIM(RTRIM(t.StudentBadge)), N''),
       c.Id,
       CASE UPPER(LTRIM(RTRIM(t.Status)))
            WHEN N'ACTIVE' THEN N'Active' WHEN N'GRADUATED' THEN N'Graduated' WHEN N'WITHDRAW' THEN N'Withdraw'
            WHEN N'TERMINATE' THEN N'Terminate' WHEN N'PENDING' THEN N'Pending' ELSE LTRIM(RTRIM(t.Status)) END,
       t.Id, t.CreatedDate, t.CreatedByUserId, t.UpdatedDate, t.UpdatedByUserId
FROM TVETStudents t
LEFT JOIN Programmes p ON p.Id = t.ProgrammeId
LEFT JOIN TVETCompanies c ON c.Id = t.CompanyId;
INSERT INTO #Summary SELECT 1, N'Enrollments created from TVET rows', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 2. The enrollment each attendance row was taken under (rows of deleted students stay empty)
------------------------------------------------------------------------------------------------------------------------
UPDATE a SET a.TVETEnrollmentId = e.Id
FROM TVETClassAttendances a JOIN TVETEnrollments e ON e.LegacyTVETStudentId = a.TVETStudentId;
INSERT INTO #Summary SELECT 2, N'Attendance rows linked to their enrollment', @@ROWCOUNT;
INSERT INTO #Summary SELECT 2, N'Attendance rows of deleted students (left as they are)', COUNT(*)
FROM TVETClassAttendances WHERE TVETEnrollmentId IS NULL;

------------------------------------------------------------------------------------------------------------------------
-- People: rows with the same IC number (ignoring dashes and spaces) are one person, unless their names differ
------------------------------------------------------------------------------------------------------------------------
CREATE TABLE #Person (RowId int PRIMARY KEY, NricKey nvarchar(400), NameKey nvarchar(400), GroupKey nvarchar(420) NULL,
                      SurvivorId int NULL, IsAmbiguous bit NOT NULL DEFAULT 0);
INSERT INTO #Person (RowId, NricKey, NameKey)
SELECT Id, UPPER(REPLACE(REPLACE(NRIC, N'-', N''), N' ', N'')),
       UPPER(REPLACE(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(Name)), N' ', N''), N'.', N''), N'''', N''), N'@', N''))
FROM TVETStudents;
UPDATE p SET p.IsAmbiguous = 1
FROM #Person p JOIN (SELECT NricKey FROM #Person GROUP BY NricKey HAVING COUNT(DISTINCT NameKey) > 1) x ON x.NricKey = p.NricKey;
UPDATE #Person SET GroupKey = CASE WHEN IsAmbiguous = 1 THEN N'ROW:' + CAST(RowId AS nvarchar(20)) ELSE N'IC:' + NricKey END;
WITH r AS (
    SELECT p.RowId, p.GroupKey, ROW_NUMBER() OVER (PARTITION BY p.GroupKey ORDER BY t.CreatedDate DESC, t.Id DESC) AS rn
    FROM #Person p JOIN TVETStudents t ON t.Id = p.RowId)
UPDATE p SET p.SurvivorId = r.RowId FROM #Person p JOIN r ON r.GroupKey = p.GroupKey AND r.rn = 1;

------------------------------------------------------------------------------------------------------------------------
-- 3. ADI (SLDN before 2026) is SKM and DKM: each ADI / SLDN enrollment is SKM, or DKM in a DKM cohort. Nothing is
--    combined: an SLDN row of someone who later joined a DKM cohort stays as their earlier SKM enrollment.
------------------------------------------------------------------------------------------------------------------------
UPDATE e SET e.SKMDKMProgrammeId = CASE WHEN ISNULL(c.Name, N'') LIKE N'DKM%' OR ISNULL(c.Name, N'') LIKE N'ADI DKM%' THEN @DKMProg ELSE @SKMProg END
FROM TVETEnrollments e LEFT JOIN TVETCompanies c ON c.Id = e.CompanyId
WHERE e.ProgrammeId IN (@SLDN, @ADI);
INSERT INTO #Summary SELECT 3, N'ADI / SLDN enrollments that are SKM (ADI B and partner-company cohorts)', COUNT(*)
FROM TVETEnrollments WHERE SKMDKMProgrammeId = @SKMProg;
INSERT INTO #Summary SELECT 3, N'ADI / SLDN enrollments that are DKM (DKM cohorts)', COUNT(*)
FROM TVETEnrollments WHERE SKMDKMProgrammeId = @DKMProg;

-- Login email: each @vitrox.edu.my address once (the newest row's), and none an SKM / DKM student already has
WITH cand AS (
    SELECT e.Id, LOWER(LTRIM(RTRIM(t.EmergencyEmail))) AS Email,
           ROW_NUMBER() OVER (PARTITION BY LOWER(LTRIM(RTRIM(t.EmergencyEmail))) ORDER BY e.CreatedDate DESC, e.Id DESC) AS rn
    FROM TVETEnrollments e JOIN TVETStudents t ON t.Id = e.LegacyTVETStudentId
    WHERE e.SKMDKMProgrammeId IS NOT NULL
      AND LTRIM(RTRIM(t.EmergencyEmail)) LIKE N'%@vitrox.edu.my'
      AND NOT EXISTS (SELECT 1 FROM SKMStudents s WHERE LOWER(LTRIM(RTRIM(s.EduEmail))) = LOWER(LTRIM(RTRIM(t.EmergencyEmail))))
      AND NOT EXISTS (SELECT 1 FROM DKMStudents s WHERE LOWER(LTRIM(RTRIM(s.EduEmail))) = LOWER(LTRIM(RTRIM(t.EmergencyEmail)))))
UPDATE e SET e.EduEmail = c.Email
FROM TVETEnrollments e JOIN cand c ON c.Id = e.Id
WHERE c.rn = 1;
INSERT INTO #Summary SELECT 3, N'SKM / DKM enrollments given a login email from Emergency Email', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 4. Merge people
------------------------------------------------------------------------------------------------------------------------
UPDATE TVETStudents SET Gender = CASE UPPER(LTRIM(RTRIM(Gender)))
        WHEN N'M' THEN N'Male' WHEN N'MALE' THEN N'Male' WHEN N'F' THEN N'Female' WHEN N'FEMALE' THEN N'Female' ELSE Gender END
WHERE Gender IS NOT NULL;
INSERT INTO #Summary SELECT 4, N'People rows with Gender respelled (M / F -> Male / Female)', @@ROWCOUNT;

INSERT INTO TVETStudentMerges (Kind, SourceId, TargetId, OldValues, CreatedDate)
SELECT N'PersonMerged', p.RowId, p.SurvivorId,
       (SELECT t.* FROM TVETStudents t WHERE t.Id = p.RowId FOR JSON PATH, WITHOUT_ARRAY_WRAPPER), @now
FROM #Person p WHERE p.RowId <> p.SurvivorId;
INSERT INTO #Summary SELECT 4, N'People who had more than one row (merged into one)', COUNT(DISTINCT SurvivorId)
FROM #Person WHERE RowId <> SurvivorId;
INSERT INTO #Summary SELECT 4, N'Rows merged into another row of the same person (then deleted)', COUNT(*)
FROM #Person WHERE RowId <> SurvivorId;

-- The surviving row keeps its own values; a blank is filled from the person's newest other row that has one.
UPDATE s SET
    s.Mobile = CASE WHEN NULLIF(LTRIM(RTRIM(s.Mobile)), N'') IS NULL THEN ISNULL((SELECT TOP 1 o.Mobile FROM #Person p JOIN TVETStudents o ON o.Id = p.RowId WHERE p.SurvivorId = s.Id AND p.RowId <> s.Id AND NULLIF(LTRIM(RTRIM(o.Mobile)), N'') IS NOT NULL ORDER BY o.CreatedDate DESC, o.Id DESC), s.Mobile) ELSE s.Mobile END,
    s.PersonalEmail = ISNULL(NULLIF(LTRIM(RTRIM(s.PersonalEmail)), N''), (SELECT TOP 1 o.PersonalEmail FROM #Person p JOIN TVETStudents o ON o.Id = p.RowId WHERE p.SurvivorId = s.Id AND p.RowId <> s.Id AND NULLIF(LTRIM(RTRIM(o.PersonalEmail)), N'') IS NOT NULL ORDER BY o.CreatedDate DESC, o.Id DESC)),
    s.Gender = ISNULL(NULLIF(LTRIM(RTRIM(s.Gender)), N''), (SELECT TOP 1 o.Gender FROM #Person p JOIN TVETStudents o ON o.Id = p.RowId WHERE p.SurvivorId = s.Id AND p.RowId <> s.Id AND NULLIF(LTRIM(RTRIM(o.Gender)), N'') IS NOT NULL ORDER BY o.CreatedDate DESC, o.Id DESC)),
    s.Race = ISNULL(NULLIF(LTRIM(RTRIM(s.Race)), N''), (SELECT TOP 1 o.Race FROM #Person p JOIN TVETStudents o ON o.Id = p.RowId WHERE p.SurvivorId = s.Id AND p.RowId <> s.Id AND NULLIF(LTRIM(RTRIM(o.Race)), N'') IS NOT NULL ORDER BY o.CreatedDate DESC, o.Id DESC)),
    s.Religion = ISNULL(NULLIF(LTRIM(RTRIM(s.Religion)), N''), (SELECT TOP 1 o.Religion FROM #Person p JOIN TVETStudents o ON o.Id = p.RowId WHERE p.SurvivorId = s.Id AND p.RowId <> s.Id AND NULLIF(LTRIM(RTRIM(o.Religion)), N'') IS NOT NULL ORDER BY o.CreatedDate DESC, o.Id DESC)),
    s.Address = ISNULL(NULLIF(LTRIM(RTRIM(s.Address)), N''), (SELECT TOP 1 o.Address FROM #Person p JOIN TVETStudents o ON o.Id = p.RowId WHERE p.SurvivorId = s.Id AND p.RowId <> s.Id AND NULLIF(LTRIM(RTRIM(o.Address)), N'') IS NOT NULL ORDER BY o.CreatedDate DESC, o.Id DESC)),
    s.EmergencyName = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyName)), N''), (SELECT TOP 1 o.EmergencyName FROM #Person p JOIN TVETStudents o ON o.Id = p.RowId WHERE p.SurvivorId = s.Id AND p.RowId <> s.Id AND NULLIF(LTRIM(RTRIM(o.EmergencyName)), N'') IS NOT NULL ORDER BY o.CreatedDate DESC, o.Id DESC)),
    s.EmergencyRelationship = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyRelationship)), N''), (SELECT TOP 1 o.EmergencyRelationship FROM #Person p JOIN TVETStudents o ON o.Id = p.RowId WHERE p.SurvivorId = s.Id AND p.RowId <> s.Id AND NULLIF(LTRIM(RTRIM(o.EmergencyRelationship)), N'') IS NOT NULL ORDER BY o.CreatedDate DESC, o.Id DESC)),
    s.EmergencyMobile = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyMobile)), N''), (SELECT TOP 1 o.EmergencyMobile FROM #Person p JOIN TVETStudents o ON o.Id = p.RowId WHERE p.SurvivorId = s.Id AND p.RowId <> s.Id AND NULLIF(LTRIM(RTRIM(o.EmergencyMobile)), N'') IS NOT NULL ORDER BY o.CreatedDate DESC, o.Id DESC)),
    s.EmergencyEmail = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyEmail)), N''), (SELECT TOP 1 o.EmergencyEmail FROM #Person p JOIN TVETStudents o ON o.Id = p.RowId WHERE p.SurvivorId = s.Id AND p.RowId <> s.Id AND NULLIF(LTRIM(RTRIM(o.EmergencyEmail)), N'') IS NOT NULL ORDER BY o.CreatedDate DESC, o.Id DESC))
FROM TVETStudents s
WHERE s.Id IN (SELECT SurvivorId FROM #Person WHERE RowId <> SurvivorId);

UPDATE e SET e.TVETStudentId = p.SurvivorId
FROM TVETEnrollments e JOIN #Person p ON p.RowId = e.TVETStudentId WHERE p.RowId <> p.SurvivorId;
INSERT INTO #Summary SELECT 4, N'Enrollments moved to the merged person', @@ROWCOUNT;
UPDATE a SET a.TVETStudentId = p.SurvivorId
FROM TVETClassAttendances a JOIN #Person p ON p.RowId = a.TVETStudentId WHERE p.RowId <> p.SurvivorId;
INSERT INTO #Summary SELECT 4, N'Attendance rows moved to the merged person', @@ROWCOUNT;
DELETE t FROM TVETStudents t JOIN #Person p ON p.RowId = t.Id WHERE p.RowId <> p.SurvivorId;

------------------------------------------------------------------------------------------------------------------------
-- 5. SKM and DKM students
------------------------------------------------------------------------------------------------------------------------
CREATE TABLE #Move (Module nvarchar(3) NOT NULL, StudentId int NOT NULL, NricKey nvarchar(400), NameKey nvarchar(400),
                    StudentNumber nvarchar(400) NULL,
                    PersonId int NULL, IsNewPerson bit NOT NULL DEFAULT 0, EnrollmentId int NULL, IsNewEnrollment bit NOT NULL DEFAULT 0,
                    PRIMARY KEY (Module, StudentId));
INSERT INTO #Move (Module, StudentId, NricKey, NameKey, StudentNumber)
SELECT N'SKM', Id, UPPER(REPLACE(REPLACE(NRIC, N'-', N''), N' ', N'')),
       UPPER(REPLACE(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(Name)), N' ', N''), N'.', N''), N'''', N''), N'@', N'')),
       NULLIF(LTRIM(RTRIM(StudentNumber)), N'')
FROM SKMStudents
UNION ALL
SELECT N'DKM', Id, UPPER(REPLACE(REPLACE(NRIC, N'-', N''), N' ', N'')),
       UPPER(REPLACE(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(Name)), N' ', N''), N'.', N''), N'''', N''), N'@', N'')),
       NULLIF(LTRIM(RTRIM(StudentNumber)), N'')
FROM DKMStudents;

-- Same IC; where the IC is shared by people with different names, same IC and same name.
UPDATE m SET m.PersonId = COALESCE(
    (SELECT TOP 1 p.SurvivorId FROM #Person p WHERE p.IsAmbiguous = 0 AND p.NricKey = m.NricKey),
    (SELECT TOP 1 p.RowId FROM #Person p WHERE p.IsAmbiguous = 1 AND p.NricKey = m.NricKey AND p.NameKey = m.NameKey))
FROM #Move m;
INSERT INTO #Summary SELECT 5, N'SKM / DKM students matched to a TVET person', COUNT(*) FROM #Move WHERE PersonId IS NOT NULL;

-- New people for the rest (the old TVETStudents columns that the next migration drops get placeholder values)
CREATE TABLE #NewPerson (Module nvarchar(3), StudentId int, PersonId int);
MERGE TVETStudents AS t
USING (SELECT N'SKM' AS Module, s.Id, s.Name, s.NRIC, s.Mobile, s.StudentNumber, s.Status, s.CreatedDate, s.CreatedByUserId
       FROM SKMStudents s JOIN #Move m ON m.Module = N'SKM' AND m.StudentId = s.Id WHERE m.PersonId IS NULL
       UNION ALL
       SELECT N'DKM', s.Id, s.Name, s.NRIC, s.Mobile, s.StudentNumber, s.Status, s.CreatedDate, s.CreatedByUserId
       FROM DKMStudents s JOIN #Move m ON m.Module = N'DKM' AND m.StudentId = s.Id WHERE m.PersonId IS NULL) AS src
ON 1 = 0
WHEN NOT MATCHED THEN
    INSERT (Name, StudentId, NRIC, Mobile, ProgrammeId, Status, CompanyId, CreatedDate, CreatedByUserId, UpdatedDate)
    VALUES (src.Name, ISNULL(src.StudentNumber, N''), src.NRIC, src.Mobile, @ADI, src.Status, 0, src.CreatedDate, src.CreatedByUserId, @now)
OUTPUT src.Module, src.Id, inserted.Id INTO #NewPerson (Module, StudentId, PersonId);
UPDATE m SET m.PersonId = n.PersonId, m.IsNewPerson = 1
FROM #Move m JOIN #NewPerson n ON n.Module = m.Module AND n.StudentId = m.StudentId;
INSERT INTO #Summary SELECT 5, N'SKM / DKM students added as a new TVET person', COUNT(*) FROM #Move WHERE IsNewPerson = 1;

-- Keep the person's values that the registration details replace
INSERT INTO TVETStudentMerges (Kind, SourceId, TargetId, OldValues, CreatedDate)
SELECT N'PersonUpdatedFrom' + m.Module, m.StudentId, m.PersonId,
       (SELECT t.* FROM TVETStudents t WHERE t.Id = m.PersonId FOR JSON PATH, WITHOUT_ARRAY_WRAPPER), @now
FROM #Move m WHERE m.IsNewPerson = 0;

-- The SKM / DKM registration details win over the TVET ones; a blank never overwrites a value.
UPDATE t SET
    t.Name = ISNULL(NULLIF(LTRIM(RTRIM(s.Name)), N''), t.Name),
    t.Mobile = ISNULL(NULLIF(LTRIM(RTRIM(s.Mobile)), N''), t.Mobile),
    t.PersonalEmail = ISNULL(NULLIF(LTRIM(RTRIM(s.PersonalEmail)), N''), t.PersonalEmail),
    t.Gender = ISNULL(NULLIF(LTRIM(RTRIM(s.Gender)), N''), t.Gender),
    t.Race = ISNULL(NULLIF(LTRIM(RTRIM(s.Race)), N''), t.Race),
    t.Religion = ISNULL(NULLIF(LTRIM(RTRIM(s.Religion)), N''), t.Religion),
    t.Address = ISNULL(NULLIF(LTRIM(RTRIM(s.Address)), N''), t.Address),
    t.EmergencyName = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyName)), N''), t.EmergencyName),
    t.EmergencyRelationship = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyRelationship)), N''), t.EmergencyRelationship),
    t.EmergencyMobile = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyMobile)), N''), t.EmergencyMobile),
    t.EmergencyEmail = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyEmail)), N''), t.EmergencyEmail),
    t.DateOfBirth = ISNULL(s.DateOfBirth, t.DateOfBirth), t.Nationality = ISNULL(s.Nationality, t.Nationality),
    t.Postcode = ISNULL(s.Postcode, t.Postcode), t.State = ISNULL(s.State, t.State), t.HomeNo = ISNULL(s.HomeNo, t.HomeNo),
    t.Country = ISNULL(s.Country, t.Country), t.MaritalStatus = ISNULL(s.MaritalStatus, t.MaritalStatus),
    t.EnglishSpeaking = ISNULL(s.EnglishSpeaking, t.EnglishSpeaking), t.EnglishWriting = ISNULL(s.EnglishWriting, t.EnglishWriting),
    t.EnglishReading = ISNULL(s.EnglishReading, t.EnglishReading), t.MalaySpeaking = ISNULL(s.MalaySpeaking, t.MalaySpeaking),
    t.MalayWriting = ISNULL(s.MalayWriting, t.MalayWriting), t.MalayReading = ISNULL(s.MalayReading, t.MalayReading),
    t.ChineseSpeaking = ISNULL(s.ChineseSpeaking, t.ChineseSpeaking), t.ChineseWriting = ISNULL(s.ChineseWriting, t.ChineseWriting),
    t.ChineseReading = ISNULL(s.ChineseReading, t.ChineseReading),
    t.EmergencyTitle = ISNULL(s.EmergencyTitle, t.EmergencyTitle), t.EmergencyNRIC = ISNULL(s.EmergencyNRIC, t.EmergencyNRIC),
    t.EmergencyOccupation = ISNULL(s.EmergencyOccupation, t.EmergencyOccupation), t.EmergencyAddress = ISNULL(s.EmergencyAddress, t.EmergencyAddress),
    t.EmergencyPostcode = ISNULL(s.EmergencyPostcode, t.EmergencyPostcode), t.EmergencyState = ISNULL(s.EmergencyState, t.EmergencyState),
    t.EmergencyCountry = ISNULL(s.EmergencyCountry, t.EmergencyCountry), t.HouseholdIncome = ISNULL(s.HouseholdIncome, t.HouseholdIncome),
    t.HasHealthCondition = ISNULL(s.HasHealthCondition, t.HasHealthCondition), t.HealthConditionDetails = ISNULL(s.HealthConditionDetails, t.HealthConditionDetails),
    t.HealthDocumentFileName = ISNULL(s.HealthDocumentFileName, t.HealthDocumentFileName),
    t.PhotoFileName = ISNULL(s.PhotoFileName, t.PhotoFileName), t.ICCopyFileName = ISNULL(s.ICCopyFileName, t.ICCopyFileName),
    t.ResultSheetFileName = ISNULL(s.ResultSheetFileName, t.ResultSheetFileName), t.SchoolLeavingCertFileName = ISNULL(s.SchoolLeavingCertFileName, t.SchoolLeavingCertFileName),
    t.OtherDocumentFileName = ISNULL(s.OtherDocumentFileName, t.OtherDocumentFileName), t.OtherDocumentDescription = ISNULL(s.OtherDocumentDescription, t.OtherDocumentDescription),
    t.GuardianName = ISNULL(s.GuardianName, t.GuardianName), t.GuardianNRIC = ISNULL(s.GuardianNRIC, t.GuardianNRIC),
    t.GuardianContact = ISNULL(s.GuardianContact, t.GuardianContact),
    t.UpdatedDate = @now
FROM TVETStudents t JOIN #Move m ON m.PersonId = t.Id AND m.Module = N'SKM' JOIN SKMStudents s ON s.Id = m.StudentId;

UPDATE t SET
    t.Name = ISNULL(NULLIF(LTRIM(RTRIM(s.Name)), N''), t.Name),
    t.Mobile = ISNULL(NULLIF(LTRIM(RTRIM(s.Mobile)), N''), t.Mobile),
    t.PersonalEmail = ISNULL(NULLIF(LTRIM(RTRIM(s.PersonalEmail)), N''), t.PersonalEmail),
    t.Gender = ISNULL(NULLIF(LTRIM(RTRIM(s.Gender)), N''), t.Gender),
    t.Race = ISNULL(NULLIF(LTRIM(RTRIM(s.Race)), N''), t.Race),
    t.Religion = ISNULL(NULLIF(LTRIM(RTRIM(s.Religion)), N''), t.Religion),
    t.Address = ISNULL(NULLIF(LTRIM(RTRIM(s.Address)), N''), t.Address),
    t.EmergencyName = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyName)), N''), t.EmergencyName),
    t.EmergencyRelationship = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyRelationship)), N''), t.EmergencyRelationship),
    t.EmergencyMobile = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyMobile)), N''), t.EmergencyMobile),
    t.EmergencyEmail = ISNULL(NULLIF(LTRIM(RTRIM(s.EmergencyEmail)), N''), t.EmergencyEmail),
    t.DateOfBirth = ISNULL(s.DateOfBirth, t.DateOfBirth), t.Nationality = ISNULL(s.Nationality, t.Nationality),
    t.Postcode = ISNULL(s.Postcode, t.Postcode), t.State = ISNULL(s.State, t.State), t.HomeNo = ISNULL(s.HomeNo, t.HomeNo),
    t.Country = ISNULL(s.Country, t.Country), t.MaritalStatus = ISNULL(s.MaritalStatus, t.MaritalStatus),
    t.EnglishSpeaking = ISNULL(s.EnglishSpeaking, t.EnglishSpeaking), t.EnglishWriting = ISNULL(s.EnglishWriting, t.EnglishWriting),
    t.EnglishReading = ISNULL(s.EnglishReading, t.EnglishReading), t.MalaySpeaking = ISNULL(s.MalaySpeaking, t.MalaySpeaking),
    t.MalayWriting = ISNULL(s.MalayWriting, t.MalayWriting), t.MalayReading = ISNULL(s.MalayReading, t.MalayReading),
    t.ChineseSpeaking = ISNULL(s.ChineseSpeaking, t.ChineseSpeaking), t.ChineseWriting = ISNULL(s.ChineseWriting, t.ChineseWriting),
    t.ChineseReading = ISNULL(s.ChineseReading, t.ChineseReading),
    t.EmergencyTitle = ISNULL(s.EmergencyTitle, t.EmergencyTitle), t.EmergencyNRIC = ISNULL(s.EmergencyNRIC, t.EmergencyNRIC),
    t.EmergencyOccupation = ISNULL(s.EmergencyOccupation, t.EmergencyOccupation), t.EmergencyAddress = ISNULL(s.EmergencyAddress, t.EmergencyAddress),
    t.EmergencyPostcode = ISNULL(s.EmergencyPostcode, t.EmergencyPostcode), t.EmergencyState = ISNULL(s.EmergencyState, t.EmergencyState),
    t.EmergencyCountry = ISNULL(s.EmergencyCountry, t.EmergencyCountry), t.HouseholdIncome = ISNULL(s.HouseholdIncome, t.HouseholdIncome),
    t.HasHealthCondition = ISNULL(s.HasHealthCondition, t.HasHealthCondition), t.HealthConditionDetails = ISNULL(s.HealthConditionDetails, t.HealthConditionDetails),
    t.HealthDocumentFileName = ISNULL(s.HealthDocumentFileName, t.HealthDocumentFileName),
    t.PhotoFileName = ISNULL(s.PhotoFileName, t.PhotoFileName), t.ICCopyFileName = ISNULL(s.ICCopyFileName, t.ICCopyFileName),
    t.ResultSheetFileName = ISNULL(s.ResultSheetFileName, t.ResultSheetFileName), t.SchoolLeavingCertFileName = ISNULL(s.SchoolLeavingCertFileName, t.SchoolLeavingCertFileName),
    t.SKML3CertFileName = ISNULL(s.SKML3CertFileName, t.SKML3CertFileName),
    t.OtherDocumentFileName = ISNULL(s.OtherDocumentFileName, t.OtherDocumentFileName), t.OtherDocumentDescription = ISNULL(s.OtherDocumentDescription, t.OtherDocumentDescription),
    t.GuardianName = ISNULL(s.GuardianName, t.GuardianName), t.GuardianNRIC = ISNULL(s.GuardianNRIC, t.GuardianNRIC),
    t.GuardianContact = ISNULL(s.GuardianContact, t.GuardianContact),
    t.UpdatedDate = @now
FROM TVETStudents t JOIN #Move m ON m.PersonId = t.Id AND m.Module = N'DKM' JOIN DKMStudents s ON s.Id = m.StudentId;

-- Their enrollment: the person's enrollment of that module that is the same one, i.e. their ADI row or a row with the
-- same student number (that first, then the newest), or else a new one. An older SLDN enrollment with another student
-- number is an earlier enrollment and stays as it is.
UPDATE m SET m.EnrollmentId = (
    SELECT TOP 1 e.Id FROM TVETEnrollments e
    WHERE e.TVETStudentId = m.PersonId AND e.LegacySKMStudentId IS NULL AND e.LegacyDKMStudentId IS NULL
      AND e.SKMDKMProgrammeId = CASE m.Module WHEN N'DKM' THEN @DKMProg ELSE @SKMProg END
      AND (e.ProgrammeId = @ADI OR e.StudentNumber = m.StudentNumber)
    ORDER BY CASE WHEN e.StudentNumber = m.StudentNumber THEN 0 ELSE 1 END, e.CreatedDate DESC, e.Id DESC)
FROM #Move m;
INSERT INTO #Summary SELECT 5, N'SKM / DKM students joined to their existing ADI enrollment', COUNT(*) FROM #Move WHERE EnrollmentId IS NOT NULL;

CREATE TABLE #NewEnrollment (Module nvarchar(3), StudentId int, EnrollmentId int);
MERGE TVETEnrollments AS e
USING (SELECT m.Module, m.StudentId, m.PersonId FROM #Move m WHERE m.EnrollmentId IS NULL) AS src
ON 1 = 0
WHEN NOT MATCHED THEN
    INSERT (TVETStudentId, ProgrammeId, Status, CreatedDate, CreatedByUserId, UpdatedDate)
    VALUES (src.PersonId, @ADI, N'Pending', @now, '00000000-0000-0000-0000-000000000000', @now)
OUTPUT src.Module, src.StudentId, inserted.Id INTO #NewEnrollment (Module, StudentId, EnrollmentId);
UPDATE m SET m.EnrollmentId = n.EnrollmentId, m.IsNewEnrollment = 1
FROM #Move m JOIN #NewEnrollment n ON n.Module = m.Module AND n.StudentId = m.StudentId;
INSERT INTO #Summary SELECT 5, N'SKM / DKM students given a new enrollment', COUNT(*) FROM #Move WHERE IsNewEnrollment = 1;

IF EXISTS (SELECT EnrollmentId FROM #Move GROUP BY EnrollmentId HAVING COUNT(*) > 1)
    THROW 50010, 'Two SKM / DKM students would share one enrollment. Nothing was changed.', 1;

-- A full copy of each SKM / DKM student row, before the next migration drops the tables
INSERT INTO TVETStudentMerges (Kind, SourceId, TargetId, OldValues, CreatedDate)
SELECT N'SKMStudentMoved', m.StudentId, m.EnrollmentId,
       (SELECT s.* FROM SKMStudents s WHERE s.Id = m.StudentId FOR JSON PATH, WITHOUT_ARRAY_WRAPPER), @now
FROM #Move m WHERE m.Module = N'SKM'
UNION ALL
SELECT N'DKMStudentMoved', m.StudentId, m.EnrollmentId,
       (SELECT s.* FROM DKMStudents s WHERE s.Id = m.StudentId FOR JSON PATH, WITHOUT_ARRAY_WRAPPER), @now
FROM #Move m WHERE m.Module = N'DKM';

-- The SKM / DKM details of the enrollment (the SKM / DKM values win; a blank keeps the TVET value)
UPDATE e SET
    e.SKMDKMProgrammeId = pr.Id, e.ProgrammeId = ISNULL(e.ProgrammeId, @ADI),
    e.StudentNumber = ISNULL(NULLIF(LTRIM(RTRIM(s.StudentNumber)), N''), e.StudentNumber),
    e.StudentBadge = ISNULL(NULLIF(LTRIM(RTRIM(s.StudentBadge)), N''), e.StudentBadge),
    e.Status = s.Status, e.StatusRemarks = s.StatusRemarks, e.EduEmail = LOWER(LTRIM(RTRIM(s.EduEmail))),
    e.SKMClassId = s.SKMClassId, e.LeaveQuota = s.LeaveQuota, e.IntakeYear = s.IntakeYear, e.IntakeMonth = s.IntakeMonth,
    e.Company = s.Company, e.Position = s.Position, e.Department = s.Department, e.Sponsorship = s.Sponsorship,
    e.SponsorDetail = s.SponsorDetail, e.SponsoredAmountPerMonth = s.SponsoredAmountPerMonth,
    e.WantsFinancialAssistance = s.WantsFinancialAssistance, e.RegistrationSubmittedDate = s.RegistrationSubmittedDate,
    e.DeclarationDate = s.DeclarationDate, e.CounselledBy = s.CounselledBy, e.CounselledDate = s.CounselledDate,
    e.OfficeRemarks = s.OfficeRemarks, e.EnrolledBy = s.EnrolledBy, e.ReceiptNo = s.ReceiptNo, e.ReceiptDate = s.ReceiptDate,
    e.ApprovedByUserId = s.ApprovedByUserId, e.ApprovedDate = s.ApprovedDate,
    e.CreatedDate = CASE WHEN m.IsNewEnrollment = 1 THEN s.CreatedDate ELSE e.CreatedDate END,
    e.CreatedByUserId = CASE WHEN m.IsNewEnrollment = 1 THEN s.CreatedByUserId ELSE e.CreatedByUserId END,
    e.LegacySKMStudentId = s.Id, e.UpdatedDate = @now
FROM TVETEnrollments e JOIN #Move m ON m.EnrollmentId = e.Id AND m.Module = N'SKM'
JOIN SKMStudents s ON s.Id = m.StudentId
CROSS APPLY (SELECT TOP 1 p.Id FROM SKMDKMProgrammes p WHERE p.Module = N'SKM'
             ORDER BY CASE WHEN p.Name = s.Programme THEN 0 ELSE 1 END, p.Id) pr;   -- its programme by name, else the first SKM one (renamed)

UPDATE e SET
    e.SKMDKMProgrammeId = pr.Id, e.ProgrammeId = ISNULL(e.ProgrammeId, @ADI),
    e.StudentNumber = ISNULL(NULLIF(LTRIM(RTRIM(s.StudentNumber)), N''), e.StudentNumber),
    e.StudentBadge = ISNULL(NULLIF(LTRIM(RTRIM(s.StudentBadge)), N''), e.StudentBadge),
    e.Status = s.Status, e.StatusRemarks = s.StatusRemarks, e.EduEmail = LOWER(LTRIM(RTRIM(s.EduEmail))),
    e.DKMClassId = s.DKMClassId, e.LeaveQuota = s.LeaveQuota, e.IntakeYear = s.IntakeYear, e.IntakeMonth = s.IntakeMonth,
    e.Company = s.Company, e.Position = s.Position, e.Department = s.Department, e.Sponsorship = s.Sponsorship,
    e.SponsorDetail = s.SponsorDetail, e.SponsoredAmountPerMonth = s.SponsoredAmountPerMonth,
    e.WantsFinancialAssistance = s.WantsFinancialAssistance, e.RegistrationSubmittedDate = s.RegistrationSubmittedDate,
    e.DeclarationDate = s.DeclarationDate, e.CounselledBy = s.CounselledBy, e.CounselledDate = s.CounselledDate,
    e.OfficeRemarks = s.OfficeRemarks, e.EnrolledBy = s.EnrolledBy, e.ReceiptNo = s.ReceiptNo, e.ReceiptDate = s.ReceiptDate,
    e.ApprovedByUserId = s.ApprovedByUserId, e.ApprovedDate = s.ApprovedDate,
    e.CreatedDate = CASE WHEN m.IsNewEnrollment = 1 THEN s.CreatedDate ELSE e.CreatedDate END,
    e.CreatedByUserId = CASE WHEN m.IsNewEnrollment = 1 THEN s.CreatedByUserId ELSE e.CreatedByUserId END,
    e.LegacyDKMStudentId = s.Id, e.UpdatedDate = @now
FROM TVETEnrollments e JOIN #Move m ON m.EnrollmentId = e.Id AND m.Module = N'DKM'
JOIN DKMStudents s ON s.Id = m.StudentId
CROSS APPLY (SELECT TOP 1 p.Id FROM SKMDKMProgrammes p WHERE p.Module = N'DKM'
             ORDER BY CASE WHEN p.Name = s.Programme THEN 0 ELSE 1 END, p.Id) pr;   -- its programme by name, else the first DKM one (renamed)

-- Their records now point at the enrollment (SKMStudentId / DKMStudentId hold TVETEnrollments.Id from here on)
UPDATE x SET x.SKMStudentId = m.EnrollmentId FROM SKMAttendances x JOIN #Move m ON m.Module = N'SKM' AND m.StudentId = x.SKMStudentId;
INSERT INTO #Summary SELECT 5, N'SKM attendance rows pointed at the enrollment', @@ROWCOUNT;
UPDATE x SET x.SKMStudentId = m.EnrollmentId FROM SKMLeaveApplications x JOIN #Move m ON m.Module = N'SKM' AND m.StudentId = x.SKMStudentId;
INSERT INTO #Summary SELECT 5, N'SKM leave applications pointed at the enrollment', @@ROWCOUNT;
UPDATE x SET x.SKMStudentId = m.EnrollmentId FROM SKMWarningLetters x JOIN #Move m ON m.Module = N'SKM' AND m.StudentId = x.SKMStudentId;
INSERT INTO #Summary SELECT 5, N'SKM attendance letters pointed at the enrollment', @@ROWCOUNT;
UPDATE x SET x.SKMStudentId = m.EnrollmentId FROM SKMStudentCustomFieldValues x JOIN #Move m ON m.Module = N'SKM' AND m.StudentId = x.SKMStudentId;
INSERT INTO #Summary SELECT 5, N'SKM custom field values pointed at the enrollment', @@ROWCOUNT;
UPDATE x SET x.DKMStudentId = m.EnrollmentId FROM DKMAttendances x JOIN #Move m ON m.Module = N'DKM' AND m.StudentId = x.DKMStudentId;
INSERT INTO #Summary SELECT 5, N'DKM attendance rows pointed at the enrollment', @@ROWCOUNT;
UPDATE x SET x.DKMStudentId = m.EnrollmentId FROM DKMLeaveApplications x JOIN #Move m ON m.Module = N'DKM' AND m.StudentId = x.DKMStudentId;
INSERT INTO #Summary SELECT 5, N'DKM leave applications pointed at the enrollment', @@ROWCOUNT;
UPDATE x SET x.DKMStudentId = m.EnrollmentId FROM DKMWarningLetters x JOIN #Move m ON m.Module = N'DKM' AND m.StudentId = x.DKMStudentId;
INSERT INTO #Summary SELECT 5, N'DKM attendance letters pointed at the enrollment', @@ROWCOUNT;
UPDATE x SET x.DKMStudentId = m.EnrollmentId FROM DKMStudentCustomFieldValues x JOIN #Move m ON m.Module = N'DKM' AND m.StudentId = x.DKMStudentId;
INSERT INTO #Summary SELECT 5, N'DKM custom field values pointed at the enrollment', @@ROWCOUNT;

-- Qualifications and siblings belong to the person
INSERT INTO TVETStudentQualifications (TVETStudentId, SchoolName, Exam, Year)
SELECT m.PersonId, q.SchoolName, q.Exam, q.Year FROM SKMStudentQualifications q JOIN #Move m ON m.Module = N'SKM' AND m.StudentId = q.SKMStudentId
UNION ALL
SELECT m.PersonId, q.SchoolName, q.Exam, q.Year FROM DKMStudentQualifications q JOIN #Move m ON m.Module = N'DKM' AND m.StudentId = q.DKMStudentId;
INSERT INTO #Summary SELECT 5, N'Qualifications copied to the person', @@ROWCOUNT;
INSERT INTO TVETStudentSiblings (TVETStudentId, Name, Relationship, Age, SchoolOrOccupation, SchoolOrCompanyName, MonthlyIncome)
SELECT m.PersonId, s.Name, s.Relationship, s.Age, s.SchoolOrOccupation, s.SchoolOrCompanyName, s.MonthlyIncome
FROM SKMStudentSiblings s JOIN #Move m ON m.Module = N'SKM' AND m.StudentId = s.SKMStudentId
UNION ALL
SELECT m.PersonId, s.Name, s.Relationship, s.Age, s.SchoolOrOccupation, s.SchoolOrCompanyName, s.MonthlyIncome
FROM DKMStudentSiblings s JOIN #Move m ON m.Module = N'DKM' AND m.StudentId = s.DKMStudentId;
INSERT INTO #Summary SELECT 5, N'Siblings copied to the person', @@ROWCOUNT;

------------------------------------------------------------------------------------------------------------------------
-- 6. Only one Active enrollment per person: the highest level stays Active (DKM over SKM over K-Youth), the newest within
--    a level. The others become Graduated: a student finishes a level before enrolling in the next one.
------------------------------------------------------------------------------------------------------------------------
CREATE TABLE #Level (EnrollmentId int PRIMARY KEY, Lvl int NOT NULL, LvlName nvarchar(20) NOT NULL);
INSERT INTO #Level (EnrollmentId, Lvl, LvlName)
SELECT e.Id,
       CASE WHEN pr.Module = N'DKM' THEN 3 WHEN pr.Module = N'SKM' THEN 2 WHEN e.ProgrammeId = @KY THEN 1 ELSE 0 END,
       CASE WHEN pr.Module = N'DKM' THEN N'DKM' WHEN pr.Module = N'SKM' THEN N'SKM' WHEN e.ProgrammeId = @KY THEN N'K-Youth' ELSE N'Other' END
FROM TVETEnrollments e LEFT JOIN SKMDKMProgrammes pr ON pr.Id = e.SKMDKMProgrammeId;

CREATE TABLE #Graduated (EnrollmentId int PRIMARY KEY, Reason nvarchar(100));
WITH r AS (
    SELECT e.Id, l.Lvl,
           ROW_NUMBER() OVER (PARTITION BY e.TVETStudentId ORDER BY l.Lvl DESC, e.CreatedDate DESC, e.Id DESC) AS rn,
           MAX(l.Lvl) OVER (PARTITION BY e.TVETStudentId) AS TopLvl
    FROM TVETEnrollments e JOIN #Level l ON l.EnrollmentId = e.Id
    WHERE e.Status = N'Active')
UPDATE e SET e.Status = N'Graduated', e.UpdatedDate = @now
OUTPUT inserted.Id,
       CASE WHEN r.Lvl < r.TopLvl THEN N'Lower level than the person''s Active enrollment' ELSE N'Older of two Active enrollments of the same level' END
INTO #Graduated (EnrollmentId, Reason)
FROM TVETEnrollments e JOIN r ON r.Id = e.Id WHERE r.rn > 1;
INSERT INTO #Summary SELECT 6, N'Enrollments graduated: a lower level than the person''s Active one (K-Youth before SKM, SKM before DKM)', COUNT(*)
FROM #Graduated WHERE Reason LIKE N'Lower%';
INSERT INTO #Summary SELECT 6, N'Enrollments graduated: the older of two Active enrollments of the same level', COUNT(*)
FROM #Graduated WHERE Reason LIKE N'Older%';

INSERT INTO TVETStudentMerges (Kind, SourceId, TargetId, OldValues, CreatedDate)
SELECT N'StatusGraduated', g.EnrollmentId, g.EnrollmentId,
       (SELECT N'Active' AS Status, g.Reason AS Reason FOR JSON PATH, WITHOUT_ARRAY_WRAPPER), @now
FROM #Graduated g;

------------------------------------------------------------------------------------------------------------------------
-- 7. Checks
------------------------------------------------------------------------------------------------------------------------
IF EXISTS (SELECT 1 FROM TVETStudents t WHERE NOT EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.TVETStudentId = t.Id))
    THROW 50020, 'Check failed: a TVET person has no enrollment. Nothing was changed.', 1;
IF EXISTS (SELECT TVETStudentId FROM TVETEnrollments WHERE Status = N'Active' GROUP BY TVETStudentId HAVING COUNT(*) > 1)
    THROW 50021, 'Check failed: a person still has two Active enrollments. Nothing was changed.', 1;
IF (SELECT COUNT(*) FROM TVETClassAttendances) <> @AttendanceBefore
    THROW 50022, 'Check failed: the number of TVET attendance rows changed. Nothing was changed.', 1;
IF (SELECT COUNT(*) FROM SKMAttendances) + (SELECT COUNT(*) FROM SKMLeaveApplications)
 + (SELECT COUNT(*) FROM SKMWarningLetters) + (SELECT COUNT(*) FROM SKMStudentCustomFieldValues) <> @SKMChildBefore
 OR (SELECT COUNT(*) FROM DKMAttendances) + (SELECT COUNT(*) FROM DKMLeaveApplications)
 + (SELECT COUNT(*) FROM DKMWarningLetters) + (SELECT COUNT(*) FROM DKMStudentCustomFieldValues) <> @DKMChildBefore
    THROW 50023, 'Check failed: the number of SKM / DKM records changed. Nothing was changed.', 1;
IF EXISTS (SELECT 1 FROM SKMAttendances x WHERE NOT EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.Id = x.SKMStudentId AND e.LegacySKMStudentId IS NOT NULL))
 OR EXISTS (SELECT 1 FROM SKMLeaveApplications x WHERE NOT EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.Id = x.SKMStudentId AND e.LegacySKMStudentId IS NOT NULL))
 OR EXISTS (SELECT 1 FROM SKMWarningLetters x WHERE NOT EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.Id = x.SKMStudentId AND e.LegacySKMStudentId IS NOT NULL))
 OR EXISTS (SELECT 1 FROM SKMStudentCustomFieldValues x WHERE NOT EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.Id = x.SKMStudentId AND e.LegacySKMStudentId IS NOT NULL))
 OR EXISTS (SELECT 1 FROM DKMAttendances x WHERE NOT EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.Id = x.DKMStudentId AND e.LegacyDKMStudentId IS NOT NULL))
 OR EXISTS (SELECT 1 FROM DKMLeaveApplications x WHERE NOT EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.Id = x.DKMStudentId AND e.LegacyDKMStudentId IS NOT NULL))
 OR EXISTS (SELECT 1 FROM DKMWarningLetters x WHERE NOT EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.Id = x.DKMStudentId AND e.LegacyDKMStudentId IS NOT NULL))
 OR EXISTS (SELECT 1 FROM DKMStudentCustomFieldValues x WHERE NOT EXISTS (SELECT 1 FROM TVETEnrollments e WHERE e.Id = x.DKMStudentId AND e.LegacyDKMStudentId IS NOT NULL))
    THROW 50024, 'Check failed: an SKM / DKM record does not point at its enrollment. Nothing was changed.', 1;

DECLARE @KYReportAfter int = (
    SELECT COUNT(*) FROM TVETClassAttendances a
    JOIN TVETClassSchedules s ON s.Id = a.TVETScheduleId
    JOIN TVETClasses c ON c.Id = s.ClassId
    JOIN TVETCompanies com ON com.Id = c.TVETCompanyId
    JOIN TVETEnrollments e ON e.Id = a.TVETEnrollmentId
    WHERE com.Name LIKE N'%K-Youth%' AND e.Status IN (N'Active', N'Graduated'));

INSERT INTO #Summary SELECT 7, N'TVET people now', COUNT(*) FROM TVETStudents;
INSERT INTO #Summary SELECT 7, N'Enrollments now', COUNT(*) FROM TVETEnrollments;
INSERT INTO #Summary SELECT 7, N'  of which K-Youth', COUNT(*) FROM #Level WHERE LvlName = N'K-Youth';
INSERT INTO #Summary SELECT 7, N'  of which SKM', COUNT(*) FROM TVETEnrollments WHERE SKMDKMProgrammeId = @SKMProg;
INSERT INTO #Summary SELECT 7, N'  of which DKM', COUNT(*) FROM TVETEnrollments WHERE SKMDKMProgrammeId = @DKMProg;
INSERT INTO #Summary SELECT 7, N'  of which another programme', COUNT(*)
FROM TVETEnrollments e WHERE e.SKMDKMProgrammeId IS NULL AND ISNULL(e.ProgrammeId, -1) <> @KY;
INSERT INTO #Summary SELECT 7, N'  of which Active', COUNT(*) FROM TVETEnrollments WHERE Status = N'Active';
INSERT INTO #Summary SELECT 7, N'People with more than one enrollment', COUNT(*) FROM (SELECT TVETStudentId FROM TVETEnrollments GROUP BY TVETStudentId HAVING COUNT(*) > 1) x;
INSERT INTO #Summary SELECT 7, N'K-Youth report attendance rows before (student row Active)', @KYReportBefore;
INSERT INTO #Summary SELECT 7, N'K-Youth report attendance rows after (enrollment Active or Graduated)', @KYReportAfter;
INSERT INTO #Summary SELECT 7, N'IC numbers shared by differently named people (not merged, for the registry to fix)', COUNT(DISTINCT NricKey) FROM #Person WHERE IsAmbiguous = 1;

SELECT Step, What, Rows FROM #Summary ORDER BY Step, What;

-- For the registry: the TVET student ids sharing an IC number with a differently named person (last 4 IC digits only)
SELECT RIGHT(p.NricKey, 4) AS ICLast4, STRING_AGG(CAST(p.RowId AS nvarchar(20)), N', ') AS TVETStudentIds
FROM #Person p WHERE p.IsAmbiguous = 1 GROUP BY p.NricKey ORDER BY 1;

-- For review: the rows relabelled from SLDN to K-Youth, by cohort
SELECT Cohort, Rows AS RowsRelabelledToKYouth FROM #Relabelled ORDER BY Cohort;

-- For review: each person's programmes, lowest level first (K-Youth > SKM > DKM), and which one is now current
-- (Active, else the latest).
WITH perPerson AS (
    SELECT e.TVETStudentId,
           STRING_AGG(l.LvlName, N' > ') WITHIN GROUP (ORDER BY l.Lvl, e.CreatedDate, e.Id) AS Programmes,
           (SELECT TOP 1 l2.LvlName FROM TVETEnrollments e2 JOIN #Level l2 ON l2.EnrollmentId = e2.Id
            WHERE e2.TVETStudentId = e.TVETStudentId
            ORDER BY CASE WHEN e2.Status = N'Active' THEN 0 ELSE 1 END, e2.Id DESC) AS CurrentProgramme
    FROM TVETEnrollments e JOIN #Level l ON l.EnrollmentId = e.Id
    GROUP BY e.TVETStudentId)
SELECT Programmes AS ProgrammesTaken, CurrentProgramme, COUNT(*) AS People
FROM perPerson GROUP BY Programmes, CurrentProgramme ORDER BY COUNT(*) DESC;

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
