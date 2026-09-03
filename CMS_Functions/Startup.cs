using System;
using Microsoft.Azure.Functions.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using CMS_Business.Repository;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Dapper.DataDataAccess;
using CMS_DataAccess.Data;
using CMSWeb_Server.Helper;
using CMSWeb_Server.Service.IService;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;

[assembly: FunctionsStartup(typeof(CMS_Functions.Startup))]

namespace CMS_Functions
{
    public class Startup : FunctionsStartup
    {
        public override void Configure(IFunctionsHostBuilder builder)
        {
            // Build configuration
            var configuration = BuildConfiguration();

            // Register IConfiguration
            builder.Services.AddSingleton<IConfiguration>(configuration);

            // Access IConfiguration for DbContext
            builder.Services.AddDbContextFactory<ApplicationDbContext>((serviceProvider, options) =>
            {
                var config = serviceProvider.GetRequiredService<IConfiguration>();
                var connectionString = config["SqlConnectionString"];
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException("Connection string 'SqlConnectionString' is not configured.");
                }
                options.UseSqlServer(connectionString);
            });

            // Register other services
            RegisterServices(builder);
        }

        // Build Project Config here
        private IConfiguration BuildConfiguration()
        {
            var configBuilder = new ConfigurationBuilder()
                .SetBasePath(Environment.CurrentDirectory)
                .AddEnvironmentVariables();

            // Only add local.settings.json and User Secrets in Development
            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
            {
                // Add User Secrets first to ensure they override local.settings.json
                configBuilder.AddUserSecrets<Startup>();

                // Then add local.settings.json
                configBuilder.AddJsonFile("local.settings.json", optional: true, reloadOnChange: true);
            }

            return configBuilder.Build();
        }

        // Register all services here
        private void RegisterServices(IFunctionsHostBuilder builder)
        {
            // Database / Dapper
            builder.Services.AddScoped<ISqlDataAccess, SqlDataAccess>();

            // AutoMapper
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            // Email
            builder.Services.AddSingleton<CMSWeb_Server.Service.EmailTestModeService>();
            builder.Services.AddScoped<IEmailSender, EmailSender>();
            builder.Services.AddScoped<IExtendedEmailSender, EmailSender>();

            // Core repositories already registered
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IFinDocsRepository, FinDocsRepository>();
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<ICrmLeadFunctionRepository, CrmLeadFunctionRepository>();
            builder.Services.AddScoped<ITktTicketRepository, TktTicketRepository>();
            builder.Services.AddScoped<IPublicHolidayRepository, PublicHolidayRepository>();
            builder.Services.AddScoped<ICrmLeadsReportRepository, CrmLeadsReportRepository>();

            // Added missing repositories required by WeeklyLecturerEmailFunction
            builder.Services.AddScoped<ISemesterRepository, SemesterRepository>();
            builder.Services.AddScoped<IClassRepository, ClassRepository>();
            builder.Services.AddScoped<IAttendanceStudentRepository, AttendanceStudentRepository>();
            builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
            
            // Added for ProbationLetterEmailFunction
            builder.Services.AddScoped<IResultSlipDataRepository, ResultSlipDataRepository>();
            builder.Services.AddScoped<IProgrammeRepository, ProgrammeRepository>();
            builder.Services.AddScoped<ISchoolRepository, SchoolRepository>();
        }
    }
}
