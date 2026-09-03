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

        //SLDN
        public DbSet<SLDNStudent> SLDNStudents { get; set; }
        public DbSet<SLDNClass> SLDNClasses { get; set; }
        public DbSet<SLDNCompany> SLDNCompanies { get; set; }
        public DbSet<SLDNClassSchedule> SLDNClassSchedules { get; set; }
        public DbSet<SLDNClassAttendance> SLDNClassAttendances { get; set; }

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
        }
    }
}
