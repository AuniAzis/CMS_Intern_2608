using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using Syncfusion.Blazor;
using CMS_Business.Repository;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Data;
using CMSWeb_Server.Data;
using CMSWeb_Server.Service;
using CMSWeb_Server.Service.IService;
using CMSWeb_Server.Helper;
using CMS_Business.Services.TimetableGeneration;
using CMS_Business.Services;

// for Google Authentication
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using CMSWeb_Server.Areas.Identity;
using CMS_DataAccess; // to use ApplicationUser class

using Stripe;
using System.Security.Claims;
using CMSWeb_Server;
using Microsoft.AspNetCore.Identity.UI.Services;
using CMS_DataAccess.Dapper.DataDataAccess;
using CMS_Models;
using CMS_Common;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using QuestPDF.Infrastructure;


QuestPDF.Settings.License = LicenseType.Community;

// From original Tangy example:
// Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("NTQ2OTEyQDMxMzkyZTMzMmUzMEtudFBaUUtCOVBjV0JnMTRZV0tMZEYxMnAyN2R3RFJ3WVhHWVRGeFJGSk09");
// From janaka's personal account:
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1NBaF1cWmhIfEx1RHxQdld5ZFRHallYTnNWUj0eQnxTdENjX31fcnZRQWVeUEB+X0lfZg=="); // auni version 33.x.x.x
//Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MzMxODM1NkAzMjM1MmUzMDJlMzBXd1ZqejVUUE81RnJhYkRFMyszQUFNRVZ2OTZLWExUbTNOTC9ObWxOS3hVPQ=="); // auni version 25.2.7
//Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MjcxMDUxMEAzMjMzMmUzMDJlMzBLU1ZtcDczOEEwTkg1RG5tTThnWk8vY05LT0F6T2VRMFMwdld1bTRUTkFFPQ=="); // version 23.1.36
//Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MjY5OTkzM0AzMjMyMmUzMDJlMzBJMFZhcUNQU0VxOTA2a29oVnZyM1k5ek9UWkVicWFiZTdZZ1JEcndpaWFzPQ=="); // version 22.1.34
//Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("NzIyNzY2QDMyMzAyZTMyMmUzMFdsQ0N6M3h1a3BIVVpGUlhZS2FPU3BkVWgwdVZodGRIcXpuZmx2WmhsWTQ9"); // version 20.2.0.50
// Older license for 20.1.0.61 wasMDAxQDMyMzAyZTMxMmUzMFVrVURSbVcvS3VGOWVaNHhFNGRiMm9la0xPcWxPU3JjcXF6WFBua3QzcjQ9

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSyncfusionBlazor();
//builder.Services.AddSyncfusionBlazor(options => { options.IgnoreScriptIsolation = true; });
builder.Services.AddServerSideBlazor();

builder.Services.AddDbContextFactory<ApplicationDbContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")),ServiceLifetime.Transient);


// To solve the problem of UserManager concurrency issue,
// added this line as advised by https://stackoverflow.com/questions/64169025/using-identity-with-adddbcontextfactory-in-blazor
// builder.Services.AddScoped<ApplicationDbContext>(p => p.GetRequiredService<IDbContextFactory<ApplicationDbContext>>().CreateDbContext());

//builder.Services.AddPooledDbContextFactory<ApplicationDbContext>(opt =>
//    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser,IdentityRole>()
    .AddDefaultTokenProviders()
    .AddDefaultUI()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddSignalR(e =>
{
    // Must exceed the largest file size this app lets users upload via InputFile/OpenReadStream
    // (currently 5 MB, e.g. AbsentForm.razor) - Blazor Server streams file data over this same
    // SignalR connection, so a too-small limit here causes uploads to fail silently.
    e.MaximumReceiveMessageSize = 10 * 1024 * 1024;
    e.KeepAliveInterval = TimeSpan.FromSeconds(15);
    e.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
    e.HandshakeTimeout = TimeSpan.FromSeconds(30);
});

// Dapper class:
builder.Services.AddTransient<ISqlDataAccess, SqlDataAccess>();

builder.Services.AddScoped<ICategoryRepository,CategoryRepository>();
//builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductPriceRepository, ProductPriceRepository>();
builder.Services.AddScoped<IDbInitializer, DbInitializer>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentAddressRepository, StudentAddressRepository>();
builder.Services.AddScoped<IStudentGuardianRepository, StudentGuardianRepository>(); // NEW: Student Guardian/Emergency Contact
builder.Services.AddScoped<IStudentSiblingRepository, StudentSiblingRepository>(); // NEW: Student Sibling

builder.Services.AddScoped<ISchoolRepository, SchoolRepository>();
builder.Services.AddScoped<IEducationLevelRepository, EducationLevelRepository>();
builder.Services.AddScoped<IProgrammeRepository, ProgrammeRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<ISemesterRepository, SemesterRepository>();
builder.Services.AddScoped<IClassRepository, ClassRepository>();
builder.Services.AddScoped<IClassCourseRepository, ClassCourseRepository>();
builder.Services.AddScoped<IAssessmentRepository, AssessmentRepository>();
builder.Services.AddScoped<IAssessmentTypeRepository, AssessmentTypeRepository>();
builder.Services.AddScoped<IAssessmentResultRepository, AssessmentResultRepository>();
builder.Services.AddScoped<IFinalResultRepository, FinalResultRepository>();
builder.Services.AddScoped<IResultSlipDataRepository, ResultSlipDataRepository>();
builder.Services.AddScoped<IIntakeRepository, IntakeRepository>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddScoped<IEnrollmentClassRepository, EnrollmentClassRepository>();
builder.Services.AddScoped<IFileStorageRepository, FileStorageRepository>();

// CRM-related tables and repositories
builder.Services.AddScoped<ICrmActivityRepository, CrmActivityRepository>();
builder.Services.AddScoped<ICrmEventCategoryRepository, CrmEventCategoryRepository>();
builder.Services.AddScoped<ICrmEventRepository, CrmEventRepository>();
builder.Services.AddScoped<ICrmIssueRepository, CrmIssueRepository>();
builder.Services.AddScoped<ICrmIssueFollowupRepository, CrmIssueFollowupRepository>();
builder.Services.AddScoped<ICrmIssueWatcherRepository, CrmIssueWatcherRepository>();
builder.Services.AddScoped<ICrmLeadRepository, CrmLeadRepository>();
builder.Services.AddScoped<ICrmLeadAddressRepository, CrmLeadAddressRepository>();
builder.Services.AddScoped<ICrmSchoolRepository, CrmSchoolRepository>();

//Venue
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IRoomBookingRepository, RoomBookingRepository>();

//Attendance
builder.Services.AddScoped<IAttendanceScheduleRepository, AttendanceScheduleRepository>();
builder.Services.AddScoped<IAttendanceStudentRepository, AttendanceStudentRepository>();
builder.Services.AddScoped<IAttendanceLetterRepository, AttendanceLetterRepository>(); // NEW

//Tickets-related tables and repositories
builder.Services.AddScoped<ITktTicketRepository, TktTicketRepository>();
builder.Services.AddScoped<ITktCategoryRepository, TktCategoryRepository>();
builder.Services.AddScoped<ITktTicketUpdateRepository, TktTicketUpdateRepository>();
builder.Services.AddScoped<ITktReportRepository, TktReportRepository>();

//Accommodation
builder.Services.AddScoped<IAccommodationRepository, AccommodationRepository>();
builder.Services.AddScoped<IStudentAccommodationRepository, StudentAccommodationRepository>();
builder.Services.AddScoped<IAccommodationApplicationRepository, AccommodationApplicationRepository>();

builder.Services.AddScoped<IVisitorEventRepository, VisitorEventRepository>();
builder.Services.AddScoped<IVisitorDetailRepository, VisitorDetailRepository>();

builder.Services.AddScoped<IFavoriteRepository, FavoriteRepository>(); // 

builder.Services.AddScoped<ICrmLeadsReportRepository, CrmLeadsReportRepository>(); // 
builder.Services.AddScoped<IAnnouncementRepository, AnnouncementRepository>(); 
builder.Services.AddScoped<IDocumentTemplateRepository, DocumentTemplateRepository>(); // Register IDocumentTemplateRepository service

//Finance
builder.Services.AddScoped<IFinDocsCategoryRepository, FinDocsCategoryRepository>();
builder.Services.AddScoped<IFinDocsRepository, FinDocsRepository>();
builder.Services.AddScoped<ITuitionFeeRepository, TuitionFeeRepository>(); // NEW: Tuition fee repository
builder.Services.AddScoped<ITuitionFeeBreakdownRepository, TuitionFeeBreakdownRepository>(); // Tuition fee semester breakdown
builder.Services.AddScoped<IScholarshipTypeRepository, ScholarshipTypeRepository>(); // NEW: Scholarship type repository
builder.Services.AddScoped<IStudentScholarshipRepository, StudentScholarshipRepository>(); // Student scholarship assignments
builder.Services.AddScoped<IStudentSemesterFeeRepository, StudentSemesterFeeRepository>(); // Per-student per-semester fee records
builder.Services.AddScoped<IStudentFinanceRecordRepository, StudentFinanceRecordRepository>(); // One-time student finance record
builder.Services.AddScoped<IStudentFinanceSuspensionRepository, StudentFinanceSuspensionRepository>(); // NEW: Student finance suspension records
builder.Services.AddScoped<IStudentSurveySuspensionRepository, StudentSurveySuspensionRepository>(); // NEW: Student SSI survey Moodle suspension records
builder.Services.AddScoped<IPaymentTransactionRepository, PaymentTransactionRepository>(); // Payment transaction records
builder.Services.AddScoped<IPaymentAllocationRepository, PaymentAllocationRepository>(); // Links a payment transaction to a specific semester fee

//Staff
builder.Services.AddScoped<IStaffRepository, StaffRepository>();
builder.Services.AddScoped<IStaffBlockedTimeRepository, StaffBlockedTimeRepository>();

//TVET
builder.Services.AddScoped<ITVETClassRepository, TVETClassRepository>();
builder.Services.AddScoped<ITVETStudentRepository, TVETStudentRepository>();
builder.Services.AddScoped<ITVETCompanyRepository, TVETCompanyRepository>();
builder.Services.AddScoped<ITVETClassScheduleRepository, TVETClassScheduleRepository>();
builder.Services.AddScoped<ITVETClassAttendanceRepository, TVETClassAttendanceRepository>();

//SKM DKM
builder.Services.AddScoped<ISKMClassRepository, SKMClassRepository>();
builder.Services.AddScoped<ISKMStudentRepository, SKMStudentRepository>();
builder.Services.AddScoped<ISKMLeaveApplicationRepository, SKMLeaveApplicationRepository>();
builder.Services.AddScoped<ISKMAttendanceSessionRepository, SKMAttendanceSessionRepository>();
builder.Services.AddScoped<ISKMAttendanceRepository, SKMAttendanceRepository>();
builder.Services.AddScoped<ISKMWarningLetterRepository, SKMWarningLetterRepository>();
builder.Services.AddScoped<ISKMWarningLetterPdfService, SKMWarningLetterPdfService>(); // R1/W1/W2/FW attendance letters

//DKM
builder.Services.AddScoped<IDKMClassRepository, DKMClassRepository>();
builder.Services.AddScoped<IDKMStudentRepository, DKMStudentRepository>();
builder.Services.AddScoped<IDKMLeaveApplicationRepository, DKMLeaveApplicationRepository>();
builder.Services.AddScoped<IDKMAttendanceSessionRepository, DKMAttendanceSessionRepository>();
builder.Services.AddScoped<IDKMAttendanceRepository, DKMAttendanceRepository>();
builder.Services.AddScoped<IDKMWarningLetterRepository, DKMWarningLetterRepository>();
builder.Services.AddScoped<IDKMWarningLetterPdfService, DKMWarningLetterPdfService>(); // R1/W1/W2/FW attendance letters
builder.Services.AddScoped<ISKMDKMProgrammeRepository, SKMDKMProgrammeRepository>(); // the shared SKM / DKM programme list and its custom fields
builder.Services.AddScoped<ITVETBatchRepository, TVETBatchRepository>();               // batches (intakes) of the TVET programmes: Intake tab
builder.Services.AddScoped<ISKMDKMCourseRepository, SKMDKMCourseRepository>();         // the programmes' courses: Course tab
builder.Services.AddScoped<ISKMDKMStudentService, SKMDKMStudentService>(); // the combined New Student form: the programme decides SKM or DKM
builder.Services.AddScoped<ISKMDKMClassService, SKMDKMClassService>();     // the combined New Class form: the programme decides SKM or DKM
builder.Services.AddScoped<ISKMDKMStudentRoleService, SKMDKMStudentRoleService>(); // sign-in gives a student their SKMStudent / DKMStudent role from their enrollment

//Inventory
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IInventoryFileStorageRepository, InventoryFileStorageRepository>();
builder.Services.AddScoped<IInventoryRecordRepository, InventoryRecordRepository>();

//Library
builder.Services.AddScoped<ILibItemRepository, LibItemRepository>();
builder.Services.AddScoped<ILibItemTypeRepository, LibItemTypeRepository>();
builder.Services.AddScoped<ILibBorrowRepository, LibBorrowRepository>();
builder.Services.AddScoped<ILibImageStorageRepository, LibImageStorageRepository>();
builder.Services.AddScoped<ILibStockTakeSessionRepository, LibStockTakeSessionRepository>();
builder.Services.AddScoped<ILibStockTakeScanRepository, LibStockTakeScanRepository>();
//builder.Services.AddScoped<StudentDataAdaptor>();
builder.Services.AddScoped<IFileUpload, FileUpload>();
builder.Services.AddScoped<IFileUploadRepository, FileUploadRepository>();
builder.Services.AddScoped<IGuestRepository, GuestRepository>();
builder.Services.AddScoped<ICreditTransferRepository, CreditTransferRepository>();
builder.Services.AddScoped<IGradeSchemeRepository, GradeSchemeRepository>();
builder.Services.AddScoped<IGradeEntryRepository, GradeEntryRepository>();
builder.Services.AddScoped<IPloTypeRepository, PloTypeRepository>();
builder.Services.AddScoped<IPloCourseRepository, PloCourseRepository>();
builder.Services.AddScoped<IPloResultRepository, PloResultRepository>();
builder.Services.AddScoped<IPloProgrammeRepository, PloProgrammeRepository>();
builder.Services.AddScoped<ICloCourseRepository, CloCourseRepository>();
builder.Services.AddScoped<ICloTypeRepository, CloTypeRepository>();
builder.Services.AddScoped<IVehicleDetailRepository, VehicleDetailRepository>();
builder.Services.AddScoped<IVehicleBookingRepository, VehicleBookingRepository>();
builder.Services.AddScoped<IPublicHolidayRepository, PublicHolidayRepository>();
builder.Services.AddScoped<IClassTimetableRepository, ClassTimetableRepository>();
builder.Services.AddScoped<IExamRepository, ExamRepository>();

builder.Services.AddScoped<IStudentAcademicRepository, StudentAcademicRepository>();
builder.Services.AddScoped<IExamTypeRepository, ExamTypeRepository>();
builder.Services.AddScoped<ISecondarySubjectRepository, SecondarySubjectRepository>();

//SSI
builder.Services.AddScoped<ISSISurveyAnswerRepository, SSISurveyAnswerRepository>();
builder.Services.AddScoped<ISSISurveyStudentRepository, SSISurveyStudentRepository>();
builder.Services.AddScoped<ISSISurveyRepository, SSISurveyRepository>();
builder.Services.AddScoped<ISSISurveyQuestionRepository, SSISurveyQuestionRepository>();
builder.Services.AddScoped<ISSICategoryRepository, SSICategoryRepository>();
builder.Services.AddScoped<ISSIQuestionRepository, SSIQuestionRepository>();

// Student Employment
builder.Services.AddScoped<IStudentEmploymentRepository, StudentEmploymentRepository>();

// Training
builder.Services.AddScoped<ITrainingApplicationRepository, TrainingApplicationRepository>();
builder.Services.AddScoped<ITrainingAttendanceRepository, TrainingAttendanceRepository>();
builder.Services.AddScoped<ITrainingCourseRepository, TrainingCourseRepository>();

// Student Study Plan
builder.Services.AddScoped<IStudentStudyPlanRepository, StudentStudyPlanRepository>();

// Programme Plan
builder.Services.AddScoped<IProgrammePlanRepository, ProgrammePlanRepository>();

// Programme Condition / Enrollment Condition
builder.Services.AddScoped<IProgrammeConditionRepository, ProgrammeConditionRepository>();
builder.Services.AddScoped<IEnrollmentConditionRepository, EnrollmentConditionRepository>();

// Programme Custom Field / Enrollment Custom Field Value
builder.Services.AddScoped<IProgrammeCustomFieldRepository, ProgrammeCustomFieldRepository>();
builder.Services.AddScoped<IEnrollmentCustomFieldValueRepository, EnrollmentCustomFieldValueRepository>();

// Student Club Module
builder.Services.AddScoped<IELEClubRepository, ELEClubRepository>();
builder.Services.AddScoped<IELEClubMemberRepository, ELEClubMemberRepository>();
builder.Services.AddScoped<IELEClubEventRepository, ELEClubEventRepository>();
builder.Services.AddScoped<IELEClubEventRegistrationRepository, ELEClubEventRegistrationRepository>();
builder.Services.AddScoped<IELEClubEventAttendanceRepository, ELEClubEventAttendanceRepository>();
builder.Services.AddScoped<IELEClubPointTransactionRepository, ELEClubPointTransactionRepository>();
builder.Services.AddScoped<IELEClubPointEligibleProgrammeRepository, ELEClubPointEligibleProgrammeRepository>();
builder.Services.AddScoped<IELERubricRepository, ELERubricRepository>();

// Visiting Faculty Assignment
builder.Services.AddScoped<IVisitingFacultyAssignmentRepository, VisitingFacultyAssignmentRepository>();

// Google Workspace integration (Docs/Drive API) - used by OfferLetterService to render PDFs on
// Google's own servers instead of Syncfusion, avoiding a font-embedding bug that occurs when
// Syncfusion runs on Azure App Service for Linux. Read as flat, non-nested keys (not a "GoogleWorkspace"
// section) so the Azure App Service Application Settings names never need an underscore/colon
// separator at all - some environments' portal validation has been flaky about accepting those.
builder.Services.Configure<GoogleWorkspaceSettings>(options =>
{
    options.ClientId = builder.Configuration["GoogleWorkspaceClientId"] ?? "";
    options.ClientSecret = builder.Configuration["GoogleWorkspaceClientSecret"] ?? "";
    options.RefreshToken = builder.Configuration["GoogleWorkspaceRefreshToken"] ?? "";
});
builder.Services.AddScoped<IGoogleWorkspaceService, GoogleWorkspaceService>();
builder.Services.AddScoped<IOfferLetterService, OfferLetterService>();
builder.Services.AddScoped<IAttendanceLetterPdfService, AttendanceLetterPdfService>();
builder.Services.AddScoped<IFinalCertificatePdfService, FinalCertificatePdfService>();
builder.Services.AddScoped<ICompletionLetterPdfService, CompletionLetterPdfService>();
builder.Services.AddScoped<IDeanPresidentCertificatePdfService, DeanPresidentCertificatePdfService>();

// Semester Course Offered
builder.Services.AddScoped<ISemesterCourseOfferedRepository, SemesterCourseOfferedRepository>();

// Student Course Selection
builder.Services.AddScoped<IStudentCourseSelectionRepository, StudentCourseSelectionRepository>();

builder.Services.AddScoped<IPaymentTypeRepository, PaymentTypeRepository>();

// NEW combined class grouping repository
builder.Services.AddScoped<ICombinedClassGroupRepository, CombinedClassGroupRepository>();
// builder.Services.AddScoped<CMSWeb_Server.Pages.Student.StudentList.CustomAdaptor>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<IExtendedEmailSender, EmailSender>();

builder.Services.AddScoped<IUserRepository, UserRepository>(); // custom service
builder.Services.AddScoped<IImpersonationLogRepository, ImpersonationLogRepository>();

//builder.Services.AddScoped<TokenProvider>(); // 

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddSingleton<AppStateService>();
builder.Services.AddSingleton<EmailTestModeService>();

//builder.Services.ConfigureApplicationCookie(ops => { 
//    ops.ExpireTimeSpan = TimeSpan.FromMinutes(3);
//    ops.SlidingExpiration = true;
//});

builder.Services.Configure<CookieAuthenticationOptions>(ops => { 
    ops.ExpireTimeSpan = TimeSpan.FromHours(1);
    //ops.SlidingExpiration = true;
});

// Configure password strength policy
builder.Services.Configure<IdentityOptions>(options =>
{
    // Default Password settings.
    options.Password.RequireDigit = false; //default = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = false; // default: true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
});

// From djibus sample
builder.Services.AddScoped<AuthenticationStateProvider, RevalidatingIdentityAuthenticationStateProvider<ApplicationUser>>();

// Google Authentication:
// Testing chee-kong.low@vitrox.edu.my SxBxxxxx0$
builder.Services.AddAuthentication()
    .AddGoogle(googleOptions =>
    {
        googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"];
        googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];

        googleOptions.Scope.Add("profile");
        googleOptions.Events.OnCreatingTicket = context =>
        {
            string picuri = context.User.GetProperty("picture").GetString();
            context.Identity.AddClaim(new Claim("picture", picuri));
            return Task.CompletedTask;
        };
    });

//builder.Services.Configure<FormOptions>(options =>
//{
//    options.MultipartBodyLengthLimit = 2097152; // 2 MB limit
//});

// Register timetable generator (must be before builder.Build())
builder.Services.AddScoped<ITimetableGeneratorService, TimetableGeneratorService>();

builder.Services.AddScoped<IGpaCgpaRecalculationService, GpaCgpaRecalculationService>();

// Moodle Integration Service
builder.Services.AddHttpClient<IMoodleService, MoodleService>();

// Fiuu Payment Gateway
builder.Services.Configure<FiuuSettings>(builder.Configuration.GetSection("Fiuu"));
builder.Services.AddScoped<IFiuuPaymentService, FiuuPaymentService>();

// Add controllers for API endpoints (e.g., Fiuu payment callback)
builder.Services.AddControllers();

var app = builder.Build();

// StripeConfiguration.ApiKey=builder.Configuration.GetSection("Stripe")["ApiKey"];
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

if (builder.Configuration.GetSection("SystemSettings")["SeedDatabase"] == "TRUE")
{
    SeedDatabase();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");


app.Run();

app.UseSession();

void SeedDatabase()
{
    using (var scope = app.Services.CreateScope())
    {
        var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
        dbInitializer.Initialize();
    }
}

