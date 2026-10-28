using CMS_Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        // Student
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentAddress> StudentAddresses { get; set; }
        public DbSet<AttendanceLetter> AttendanceLetters { get; set; } // NEW
        public DbSet<StudentEmployment> StudentEmployments { get; set; } // NEW

        // Library
        public DbSet<LibItem> LibItems { get; set; }
        public DbSet<LibItemType> LibItemTypes { get; set; }
        public DbSet<LibBorrow> LibBorrows { get; set; }
        public DbSet<LibImageStorage> LibImageStorages { get; set; }
        public DbSet<LibStockTakeSession> LibStockTakeSessions { get; set; }
        public DbSet<LibStockTakeScan> LibStockTakeScans { get; set; }

        // Registry
        public DbSet<CreditTransfer> CreditTransfers { get; set; }
        public DbSet<EnrollmentClass> EnrollmentClasses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Intake> Intakes { get; set; }
        public DbSet<Programme> Programmes { get; set; }
        public DbSet<EducationLevel> EducationLevels { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<School> Schools { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<ClassCourse> ClassCourses { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<AttendanceSchedule> AttendanceSchedules { get; set; }
        public DbSet<AttendanceStudent> AttendanceStudents { get; set; }

        // Exam
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<AssessmentType> AssessmentTypes { get; set; }
        public DbSet<AssessmentResult> AssessmentResults { get; set; }
        public DbSet<GradeScheme> GradeSchemes { get; set; }
        public DbSet<GradeEntry> GradeEntries { get; set; }
        public DbSet<PloType> PloTypes { get; set; }
        public DbSet<PloCourse> PloCourses { get; set; }
        public DbSet<PloResult> PloResults { get; set; }
        public DbSet<CloCourse> CloCourses { get; set; }
        public DbSet<CloType> CloTypes { get; set; }
        public DbSet<PloProgramme> PloProgrammes { get; set; }
        public DbSet<FinalResult> FinalResults { get; set; }
        public DbSet<ResultSlipData> ResultSlipDatas { get; set; }

        public DbSet<ProgrammePlan> ProgrammePlans { get; set; }
        public DbSet<ExamSchedule> ExamSchedules { get; set; }
        public DbSet<ExamStudent> ExamStudents { get; set; }
        public DbSet<ProgrammeCondition> ProgrammeConditions { get; set; }
        public DbSet<EnrollmentCondition> EnrollmentConditions { get; set; }
        public DbSet<ProgrammeCustomField> ProgrammeCustomFields { get; set; }
        public DbSet<EnrollmentCustomFieldValue> EnrollmentCustomFieldValues { get; set; }
        public DbSet<VisitingFacultyAssignment> VisitingFacultyAssignments { get; set; }

        // Room
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomBooking> RoomBookings { get; set; }

        //Inventory
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<InventoryFileStorage> InventoryFileStorages { get; set; }
        public DbSet<InventoryRecord> InventoryRecords { get; set; }

        // CRM tables
        public DbSet<Guest> Guests { get; set; }
        public DbSet<CrmActivity> CrmActivities { get; set; }
        public DbSet<CrmEvent> CrmEvents { get; set; }
        public DbSet<CrmEventCategory> CrmEventCategories { get; set; }
        public DbSet<CrmIssue> CrmIssues { get; set; }
        public DbSet<CrmIssueFollowup> CrmIssueFollowups { get; set; }
        public DbSet<CrmIssueComment> CrmIssueComments { get; set; }
        public DbSet<CrmIssueWatcher> CrmIssueWatchers { get; set; }
        public DbSet<CrmLead> CrmLeads { get; set; }
        public DbSet<CrmLeadAddress> CrmLeadAddresses { get; set; }
        public DbSet<CrmSchool> CrmSchools { get; set; }

        // App UI tables
        public DbSet<Favorite> Favorites { get; set; }

        public DbSet<AppUser> AppUsers { get; set; }

        // Tickets
        public DbSet<TktTicket> TktTickets { get; set; }
        public DbSet<TktCategory> TktCategories { get; set; }
        public DbSet<TktTicketUpdate> TktTicketUpdates { get; set; }
        public DbSet<TktFileStorage> TktFileStorages { get; set; }
        public DbSet<TktUpdateFileStorage> TktUpdateFileStorages { get; set; }

        // SSI
        public DbSet<SSICategory> SSICategories { get; set; }
        public DbSet<SSIQuestion> SSIQuestions { get; set; }
        public DbSet<SSISurvey> SSISurveys { get; set; }
        public DbSet<SSISurveyQuestion> SSISurveyQuestions { get; set; }
        public DbSet<SSISurveyAnswer> SSISurveyAnswers { get; set; } // NEW
        public DbSet<SSISurveyStudent> SSISurveyStudents { get; set; } // NEW

        // Visitor
        public DbSet<VisitorEvent> VisitorEvents { get; set; }
        public DbSet<VisitorDetail> VisitorDetails { get; set; }

        // Accommodation
        public DbSet<StudentAccommodation> StudentAccommodations { get; set; }
        public DbSet<Accommodation> Accommodations { get; set; }
        public DbSet<AccommodationApplication> AccommodationApplications { get; set; }

        // Finance
        public DbSet<FinDocsCategory> FinDocsCategories { get; set; }
        public DbSet<FinDocsList> FinDocsLists { get; set; }
        public DbSet<TuitionFee> TuitionFees { get; set; } // Tuition fee by programme and starting semester
        public DbSet<TuitionFeeBreakdown> TuitionFeeBreakdowns { get; set; } // Default semester breakdown for tuition fees
        public DbSet<ScholarshipType> ScholarshipTypes { get; set; } // Scholarship types with discount
        public DbSet<StudentScholarship> StudentScholarships { get; set; } // Student scholarship assignments
        public DbSet<StudentSemesterFee> StudentSemesterFees { get; set; } // Per-student per-semester fee records
        public DbSet<StudentSemesterFeeInstallment> StudentSemesterFeeInstallments { get; set; } // Monthly installments under StudentSemesterFee
        public DbSet<StudentFinanceRecord> StudentFinanceRecords { get; set; } // One-time student-level finance record (Epicor, Sale Order)
        public DbSet<StudentFinanceSuspension> StudentFinanceSuspensions { get; set; }
        public DbSet<StudentSurveySuspension> StudentSurveySuspensions { get; set; }

        // Staff
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<StaffBlockedTime> StaffBlockedTimes { get; set; }

        // Vehicle
        public DbSet<VehicleDetail> VehicleDetails { get; set; }
        public DbSet<VehicleBooking> VehicleBookings { get; set; }

        // PublicHoliday
        public DbSet<PublicHoliday> PublicHolidays { get; set; }
        public DbSet<ClassTimetable> ClassTimetables { get; set; }

        // Admin
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<FileStorage> FileStorages { get; set; }
        public DbSet<DocumentTemplate> DocumentTemplates { get; set; }

        //TVET
        public DbSet<TVETStudent> TVETStudents { get; set; }
        public DbSet<TVETClass> TVETClasses { get; set; }
        public DbSet<TVETCompany> TVETCompanies { get; set; }
        public DbSet<TVETClassSchedule> TVETClassSchedules { get; set; }
        public DbSet<TVETClassAttendance> TVETClassAttendances { get; set; }
        public DbSet<TVETEnrollment> TVETEnrollments { get; set; }                     // one person (TVETStudents) : many enrollments, incl. SKM / DKM
        public DbSet<TVETStudentQualification> TVETStudentQualifications { get; set; }
        public DbSet<TVETStudentSibling> TVETStudentSiblings { get; set; }
        public DbSet<TVETStudentMerge> TVETStudentMerges { get; set; }                // audit of the 2026-10 move to one row per person

        // SKM DKM
        public DbSet<SKMClass> SKMClasses { get; set; }
        public DbSet<SKMClassStudent> SKMClassStudents { get; set; }                   // a class's students (one class per course)
        public DbSet<SKMLeaveApplication> SKMLeaveApplications { get; set; }
        public DbSet<SKMAttendanceSession> SKMAttendanceSessions { get; set; }
        public DbSet<SKMAttendance> SKMAttendances { get; set; }
        public DbSet<SKMWarningLetter> SKMWarningLetters { get; set; }
        public DbSet<SKMStudentCustomFieldValue> SKMStudentCustomFieldValues { get; set; }

        // DKM (a copy of the SKM module with its own tables, see DKMConstants)
        public DbSet<DKMClass> DKMClasses { get; set; }
        public DbSet<DKMClassStudent> DKMClassStudents { get; set; }
        public DbSet<DKMLeaveApplication> DKMLeaveApplications { get; set; }
        public DbSet<DKMAttendanceSession> DKMAttendanceSessions { get; set; }
        public DbSet<DKMAttendance> DKMAttendances { get; set; }
        public DbSet<DKMWarningLetter> DKMWarningLetters { get; set; }
        public DbSet<DKMStudentCustomFieldValue> DKMStudentCustomFieldValues { get; set; }

        // SKM and DKM share one programme list; each programme says which module it belongs to (SKMDKMConstants)
        public DbSet<SKMDKMProgramme> SKMDKMProgrammes { get; set; }
        public DbSet<SKMDKMProgrammeCustomField> SKMDKMProgrammeCustomFields { get; set; }
        public DbSet<SKMDKMCourse> SKMDKMCourses { get; set; }                         // a programme's courses (Course tab)
        public DbSet<SKMDKMProgrammeLetterThreshold> SKMDKMProgrammeLetterThresholds { get; set; }   // when a programme's attendance letters are due
        public DbSet<TVETCompanyBuddy> TVETCompanyBuddies { get; set; }                // a batch's buddies (Intake tab; batches are TVETCompanies)

        // Miscellaneous
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductPrice> ProductPrices { get; set; }
        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        // NEW: Combined class grouping
        public DbSet<CombinedClassGroup> CombinedClassGroups { get; set; }
        public DbSet<CombinedClassGroupClass> CombinedClassGroupClasses { get; set; }
        // Add DbSet<StudentExamResult>

        public DbSet<StudentGuardian> StudentGuardians { get; set; }
        public DbSet<StudentSibling> StudentSiblings { get; set; } // NEW: Student Siblings
        public DbSet<StudentAcademic> StudentAcademics { get; set; }
        public DbSet<ExamType> ExamTypes { get; set; }
        public DbSet<SecondarySubject> SecondarySubjects { get; set; }

        // Training
        public DbSet<TrainingApplication> TrainingApplications { get; set; }
        public DbSet<TrainingAttendance> TrainingAttendances { get; set; }
        public DbSet<TrainingCourse> TrainingCourses { get; set; }

        // Student Study Plan
        public DbSet<StudentStudyPlan> StudentStudyPlans { get; set; }

        // Semester Course Offered (HOP selection)
        public DbSet<SemesterCourseOffered> SemesterCourseOffereds { get; set; }

        // Student Course Selection (student picks course before class exists)
        public DbSet<StudentCourseSelection> StudentCourseSelections { get; set; }

        // Payment
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
        public DbSet<PaymentAllocation> PaymentAllocations { get; set; }
        public DbSet<PaymentType> PaymentTypes { get; set; }

        // Admin impersonation audit log
        public DbSet<ImpersonationLog> ImpersonationLogs { get; set; }

        // Student Club Module
        public DbSet<ELEClub> ELEClubs { get; set; }
        public DbSet<ELEClubMember> ELEClubMembers { get; set; }
        public DbSet<ELEClubEvent> ELEClubEvents { get; set; }
        public DbSet<ELEClubEventRegistration> ELEClubEventRegistrations { get; set; }
        public DbSet<ELEClubEventAttendance> ELEClubEventAttendances { get; set; }
        public DbSet<ELEClubPointTransaction> ELEClubPointTransactions { get; set; }
        public DbSet<ELEClubPointEligibleProgramme> ELEClubPointEligibleProgrammes { get; set; }

        // Points Rubric System
        public DbSet<ELERubricCategory> ELERubricCategories { get; set; }
        public DbSet<ELERubricGroup> ELERubricGroups { get; set; }
        public DbSet<ELERubricAxis> ELERubricAxes { get; set; }
        public DbSet<ELERubricAxisValue> ELERubricAxisValues { get; set; }
        public DbSet<ELERubricCell> ELERubricCells { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Course: self-referencing prerequisite (prevent cascade)
            builder.Entity<Course>()
                .HasOne(c => c.PrerequisiteCourse)
                .WithMany()
                .HasForeignKey(c => c.PrerequisiteCourseId)
                .OnDelete(DeleteBehavior.NoAction);

            // ProgrammePlan: prevent multiple cascade paths
            builder.Entity<ProgrammePlan>()
                .HasOne(p => p.Programme)
                .WithMany()
                .HasForeignKey(p => p.ProgrammeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ProgrammePlan>()
                .HasOne(p => p.Course)
                .WithMany()
                .HasForeignKey(p => p.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ProgrammePlan>()
                .HasOne(p => p.Intake)
                .WithMany()
                .HasForeignKey(p => p.IntakeId)
                .OnDelete(DeleteBehavior.NoAction);

            // SemesterCourseOffered: prevent multiple cascade paths
            builder.Entity<SemesterCourseOffered>()
                .HasOne(s => s.Programme)
                .WithMany()
                .HasForeignKey(s => s.ProgrammeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<SemesterCourseOffered>()
                .HasOne(s => s.Course)
                .WithMany()
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<SemesterCourseOffered>()
                .HasOne(s => s.Semester)
                .WithMany()
                .HasForeignKey(s => s.SemesterId)
                .OnDelete(DeleteBehavior.NoAction);

            // StudentCourseSelection: prevent multiple cascade paths
            builder.Entity<StudentCourseSelection>()
                .HasOne(s => s.Student)
                .WithMany()
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<StudentCourseSelection>()
                .HasOne(s => s.Enrollment)
                .WithMany()
                .HasForeignKey(s => s.EnrollmentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<StudentCourseSelection>()
                .HasOne(s => s.Course)
                .WithMany()
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<StudentCourseSelection>()
                .HasOne(s => s.Semester)
                .WithMany()
                .HasForeignKey(s => s.SemesterId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<StudentCourseSelection>()
                .HasOne(s => s.Programme)
                .WithMany()
                .HasForeignKey(s => s.ProgrammeId)
                .OnDelete(DeleteBehavior.NoAction);

            // ProgrammeCondition: prevent multiple cascade paths
            builder.Entity<ProgrammeCondition>()
                .HasOne(p => p.Programme)
                .WithMany()
                .HasForeignKey(p => p.ProgrammeId)
                .OnDelete(DeleteBehavior.NoAction);

            // ProgrammeCondition.DocumentTemplateId: SetNull on delete (DocumentTemplateRepository.Delete()
            // has no in-use guard, so falling back to the generic template beats an unhandled FK exception).
            builder.Entity<ProgrammeCondition>()
                .HasOne(p => p.DocumentTemplate)
                .WithMany()
                .HasForeignKey(p => p.DocumentTemplateId)
                .OnDelete(DeleteBehavior.SetNull);

            // Programme.DocumentTemplateId: same reasoning as ProgrammeCondition above.
            builder.Entity<Programme>()
                .HasOne(p => p.DocumentTemplate)
                .WithMany()
                .HasForeignKey(p => p.DocumentTemplateId)
                .OnDelete(DeleteBehavior.SetNull);

            // Programme.EducationLevelId: deleting an EducationLevel shouldn't cascade-delete Programmes.
            builder.Entity<Programme>()
                .HasOne(p => p.EducationLevel)
                .WithMany()
                .HasForeignKey(p => p.EducationLevelId)
                .OnDelete(DeleteBehavior.SetNull);

            // EnrollmentCondition: prevent multiple cascade paths
            builder.Entity<EnrollmentCondition>()
                .HasOne(e => e.Enrollment)
                .WithMany()
                .HasForeignKey(e => e.EnrollmentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<EnrollmentCondition>()
                .HasOne(e => e.ProgrammeCondition)
                .WithMany()
                .HasForeignKey(e => e.ProgrammeConditionId)
                .OnDelete(DeleteBehavior.NoAction);

            // StudentSibling.LinkedStudentId: NoAction to avoid a second cascade path into Students
            // (StudentSibling.StudentId already cascades from Student).
            builder.Entity<StudentSibling>()
                .HasOne(s => s.LinkedStudent)
                .WithMany()
                .HasForeignKey(s => s.LinkedStudentId)
                .OnDelete(DeleteBehavior.NoAction);

            // FinDocsList: NoAction to avoid multiple cascade paths from Student (Student ->
            // FinDocsList is Cascade; Student -> PaymentTransaction/StudentSemesterFee is also
            // Cascade, so SET NULL here would create a second cascading path to FinDocsList).
            // StudentSemesterFeeRepository.Delete() nulls the link explicitly before deleting.
            builder.Entity<FinDocsList>()
                .HasOne(f => f.StudentSemesterFee)
                .WithMany()
                .HasForeignKey(f => f.StudentSemesterFeeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<FinDocsList>()
                .HasOne(f => f.PaymentTransaction)
                .WithMany()
                .HasForeignKey(f => f.PaymentTransactionId)
                .OnDelete(DeleteBehavior.NoAction);

            // Student Club Module: cascade only on direct ownership edges (Club->ClubMember,
            // Club->ClubEvent, ClubEvent->Registration/Attendance, left as EF Core default).
            // Every FK to Student, and every FK on the append-only ELEClubPointTransaction
            // ledger, is NoAction so history/membership can't be silently wiped by a cascade
            // reaching the same table via more than one path (e.g. Club -> ClubEvent ->
            // ClubPointTransaction vs Club -> ClubPointTransaction).
            builder.Entity<ELEClub>()
                .HasOne(c => c.ProposedByStudent)
                .WithMany()
                .HasForeignKey(c => c.ProposedByStudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ELEClubMember>()
                .HasOne(m => m.Student)
                .WithMany()
                .HasForeignKey(m => m.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ELEClubMember>()
                .HasOne(m => m.DecidedByStudent)
                .WithMany()
                .HasForeignKey(m => m.DecidedByStudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ELEClubEvent>()
                .HasOne(e => e.CreatedByStudent)
                .WithMany()
                .HasForeignKey(e => e.CreatedByStudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ELEClubEventRegistration>()
                .HasOne(r => r.Student)
                .WithMany()
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ELEClubEventAttendance>()
                .HasOne(a => a.Student)
                .WithMany()
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ELEClubPointTransaction>()
                .HasOne(t => t.Student)
                .WithMany()
                .HasForeignKey(t => t.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ELEClubPointTransaction>()
                .HasOne(t => t.Club)
                .WithMany()
                .HasForeignKey(t => t.ClubId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ELEClubPointTransaction>()
                .HasOne(t => t.ClubEvent)
                .WithMany()
                .HasForeignKey(t => t.ClubEventId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ELEClubPointEligibleProgramme>()
                .HasOne(e => e.Programme)
                .WithMany()
                .HasForeignKey(e => e.ProgrammeId)
                .OnDelete(DeleteBehavior.NoAction);

            // Points Rubric System: ELERubricCell.GroupId is the sole cascade path (Group is
            // the real owner - deleting a group wipes its cells). RowAxisValueId/
            // ColumnAxisValueId are NoAction, both because they'd otherwise open a second
            // cascade path into Cells via Group -> Axis -> AxisValue -> Cell, and because an
            // axis value that's in use by scored cells shouldn't be silently deletable.
            builder.Entity<ELERubricCell>()
                .HasOne(c => c.RowAxisValue)
                .WithMany()
                .HasForeignKey(c => c.RowAxisValueId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ELERubricCell>()
                .HasOne(c => c.ColumnAxisValue)
                .WithMany()
                .HasForeignKey(c => c.ColumnAxisValueId)
                .OnDelete(DeleteBehavior.NoAction);

            // ELEClubEvent.RubricGroupId references config/reference data, not ownership.
            builder.Entity<ELEClubEvent>()
                .HasOne(e => e.RubricGroup)
                .WithMany()
                .HasForeignKey(e => e.RubricGroupId)
                .OnDelete(DeleteBehavior.NoAction);

            // ELEClubPointTransaction.RubricCellId: audit trace only, never cascades.
            builder.Entity<ELEClubPointTransaction>()
                .HasOne(t => t.RubricCell)
                .WithMany()
                .HasForeignKey(t => t.RubricCellId)
                .OnDelete(DeleteBehavior.NoAction);

            // TVET students: one TVETStudents row per person and one TVETEnrollments row per programme they take
            // (SKM / DKM included). Every FK is NoAction: people and enrollments are retired by status, never deleted
            // with their history.
            builder.Entity<TVETEnrollment>()
                .HasOne(e => e.TVETStudent)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.TVETStudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<TVETEnrollment>()
                .HasOne(e => e.SKMDKMProgramme)
                .WithMany()
                .HasForeignKey(e => e.SKMDKMProgrammeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<TVETEnrollment>()
                .HasOne<Programme>()
                .WithMany()
                .HasForeignKey(e => e.ProgrammeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<TVETEnrollment>()
                .HasOne<TVETCompany>()
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<TVETEnrollment>()
                .HasOne<SKMClass>()
                .WithMany()
                .HasForeignKey(e => e.SKMClassId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<TVETEnrollment>()
                .HasOne<DKMClass>()
                .WithMany()
                .HasForeignKey(e => e.DKMClassId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<TVETStudentQualification>()
                .HasOne<TVETStudent>()
                .WithMany()
                .HasForeignKey(q => q.TVETStudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<TVETStudentSibling>()
                .HasOne<TVETStudent>()
                .WithMany()
                .HasForeignKey(s => s.TVETStudentId)
                .OnDelete(DeleteBehavior.NoAction);

            // TVETClassAttendances.TVETStudentId (the person) has no FK: 502 old rows point at deleted students.
            builder.Entity<TVETClassAttendance>()
                .HasOne<TVETEnrollment>()
                .WithMany()
                .HasForeignKey(a => a.TVETEnrollmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // One Active enrollment per person. StudentEnrollmentRules.GraduateOtherActive keeps it that way; this index is
            // the backstop when two people save at the same moment.
            builder.Entity<TVETEnrollment>()
                .HasIndex(e => e.TVETStudentId, "IX_TVETEnrollments_TVETStudentId_Active")
                .IsUnique()
                .HasFilter("[Status] = N'Active'");

            // SKMStudentId / DKMStudentId in the SKM and DKM records hold the TVETEnrollments.Id of that student's SKM / DKM
            // enrollment (the names stayed when the SKMStudents / DKMStudents tables were folded into TVETStudents).
            builder.Entity<SKMAttendance>().HasOne<TVETEnrollment>().WithMany().HasForeignKey(a => a.SKMStudentId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<SKMLeaveApplication>().HasOne<TVETEnrollment>().WithMany().HasForeignKey(l => l.SKMStudentId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<SKMWarningLetter>().HasOne<TVETEnrollment>().WithMany().HasForeignKey(w => w.SKMStudentId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<SKMStudentCustomFieldValue>().HasOne<TVETEnrollment>().WithMany().HasForeignKey(v => v.SKMStudentId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<DKMAttendance>().HasOne<TVETEnrollment>().WithMany().HasForeignKey(a => a.DKMStudentId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<DKMLeaveApplication>().HasOne<TVETEnrollment>().WithMany().HasForeignKey(l => l.DKMStudentId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<DKMWarningLetter>().HasOne<TVETEnrollment>().WithMany().HasForeignKey(w => w.DKMStudentId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<DKMStudentCustomFieldValue>().HasOne<TVETEnrollment>().WithMany().HasForeignKey(v => v.DKMStudentId).OnDelete(DeleteBehavior.NoAction);

            // SKM DKM: SKMAttendanceSession -> SKMAttendance is the only cascade (a session owns its
            // rows; the repository only deletes a session nobody has marked yet). Every other FK is
            // NoAction: classes and students are retired by IsActive/Status rather than deleted, so a
            // delete must never silently wipe attendance or leave history, and NoAction also avoids a
            // second cascade path into SKMAttendances.
            // Since 2026-10 an SKM student is their SKM enrollment: SKMStudentId in the attendance, leave, letter and
            // custom-field-value tables holds TVETEnrollments.Id (the FKs above, next to TVETEnrollment).
            builder.Entity<SKMAttendance>()
                .HasOne<SKMAttendanceSession>()
                .WithMany(s => s.SKMAttendances)
                .HasForeignKey(a => a.SKMAttendanceSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<SKMAttendanceSession>()
                .HasOne<SKMClass>()
                .WithMany()
                .HasForeignKey(s => s.SKMClassId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<SKMLeaveApplication>()
                .HasOne<SKMClass>()
                .WithMany()
                .HasForeignKey(l => l.SKMClassId)
                .OnDelete(DeleteBehavior.NoAction);

            // SKMWarningLetter: a letter that was sent is history, so no FK may cascade a delete into it.
            builder.Entity<SKMWarningLetter>()
                .HasOne<SKMClass>()
                .WithMany()
                .HasForeignKey(w => w.SKMClassId)
                .OnDelete(DeleteBehavior.NoAction);

            // NoAction: a session that students have applied for leave against must never be deleted
            // (SKMAttendanceSessionRepository.Delete refuses it), so a delete can't wipe leave history.
            builder.Entity<SKMLeaveApplication>()
                .HasOne<SKMAttendanceSession>()
                .WithMany()
                .HasForeignKey(l => l.SKMAttendanceSessionId)
                .OnDelete(DeleteBehavior.NoAction);

            // A class's intake and course, and a class's students: NoAction, since classes, batches, courses and
            // enrollments are retired, never deleted.
            builder.Entity<SKMClass>().HasOne<TVETCompany>().WithMany().HasForeignKey(c => c.TVETCompanyId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<SKMClass>().HasOne<SKMDKMCourse>().WithMany().HasForeignKey(c => c.SKMDKMCourseId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<SKMClassStudent>().HasOne<SKMClass>().WithMany().HasForeignKey(s => s.SKMClassId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<SKMClassStudent>().HasOne<TVETEnrollment>().WithMany().HasForeignKey(s => s.SKMStudentId).OnDelete(DeleteBehavior.NoAction);

            // Batches (TVETCompanies with a programme) and the programmes' courses: NoAction, since programmes and batches
            // are retired, never deleted. A batch's buddies are the one cascade: they carry no history, and the TVET
            // Company tab can still delete a cohort that nobody is enrolled in.
            builder.Entity<TVETCompany>()
                .HasOne<SKMDKMProgramme>()
                .WithMany()
                .HasForeignKey(c => c.SKMDKMProgrammeId)
                .OnDelete(DeleteBehavior.NoAction);
            builder.Entity<TVETCompany>()
                .Property(c => c.IsActive)
                .HasDefaultValue(true);
            builder.Entity<TVETCompanyBuddy>()
                .HasOne<TVETCompany>()
                .WithMany()
                .HasForeignKey(b => b.TVETCompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<SKMDKMCourse>()
                .HasOne<SKMDKMProgramme>()
                .WithMany()
                .HasForeignKey(c => c.SKMDKMProgrammeId)
                .OnDelete(DeleteBehavior.NoAction);
            builder.Entity<SKMDKMProgrammeLetterThreshold>()
                .HasOne<SKMDKMProgramme>()
                .WithMany()
                .HasForeignKey(t => t.SKMDKMProgrammeId)
                .OnDelete(DeleteBehavior.NoAction);

            // Programme custom fields and the students' values: NoAction, since programmes and students are never deleted
            // and a field with values can't be (SKMDKMProgrammeRepository.DeleteField refuses it).
            builder.Entity<SKMDKMProgrammeCustomField>()
                .HasOne<SKMDKMProgramme>()
                .WithMany()
                .HasForeignKey(f => f.SKMDKMProgrammeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<SKMStudentCustomFieldValue>()
                .HasOne<SKMDKMProgrammeCustomField>()
                .WithMany()
                .HasForeignKey(v => v.SKMDKMProgrammeCustomFieldId)
                .OnDelete(DeleteBehavior.NoAction);

            // DKM: the same rules as SKM above. DKMAttendanceSession -> DKMAttendance is the only cascade; every other
            // FK is NoAction so a delete never wipes attendance, leave or letter history, and there is no second
            // cascade path into DKMAttendances.
            builder.Entity<DKMAttendance>()
                .HasOne<DKMAttendanceSession>()
                .WithMany(s => s.DKMAttendances)
                .HasForeignKey(a => a.DKMAttendanceSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<DKMAttendanceSession>()
                .HasOne<DKMClass>()
                .WithMany()
                .HasForeignKey(s => s.DKMClassId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<DKMLeaveApplication>()
                .HasOne<DKMClass>()
                .WithMany()
                .HasForeignKey(l => l.DKMClassId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<DKMWarningLetter>()
                .HasOne<DKMClass>()
                .WithMany()
                .HasForeignKey(w => w.DKMClassId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<DKMLeaveApplication>()
                .HasOne<DKMAttendanceSession>()
                .WithMany()
                .HasForeignKey(l => l.DKMAttendanceSessionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<DKMClass>().HasOne<TVETCompany>().WithMany().HasForeignKey(c => c.TVETCompanyId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<DKMClass>().HasOne<SKMDKMCourse>().WithMany().HasForeignKey(c => c.SKMDKMCourseId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<DKMClassStudent>().HasOne<DKMClass>().WithMany().HasForeignKey(s => s.DKMClassId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<DKMClassStudent>().HasOne<TVETEnrollment>().WithMany().HasForeignKey(s => s.DKMStudentId).OnDelete(DeleteBehavior.NoAction);

            builder.Entity<DKMStudentCustomFieldValue>()
                .HasOne<SKMDKMProgrammeCustomField>()
                .WithMany()
                .HasForeignKey(v => v.SKMDKMProgrammeCustomFieldId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
