using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using CMS_Models;
using CMS_DataAccess.Data;
using Microsoft.EntityFrameworkCore;

namespace CMS_Functions
{
    public static class GetStudent
    {
        [FunctionName("GetStudentList")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log,
            ExecutionContext context)
        {
            try
            {
                // Set up services and configuration
                var serviceProvider = new ServiceCollection()
                    .AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(Environment.GetEnvironmentVariable("SqlConnectionString")))
                    .BuildServiceProvider();

                // Obtain an instance of the DbContext
                using (var scope = serviceProvider.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    // Perform SQL operations here using LINQ query
                    var result = from s in dbContext.Students
                                 join p in dbContext.Programmes on s.ProgrammeId equals p.Id
                                 where s.IsActive
                                 select new 
                                 {
                                     FormalName = s.FormalName,
                                     Gender = s.Gender,
                                     Mobile = s.Mobile,
                                     StudentNumber = s.StudentNumber,
                                     ProgrammeName = p.Name
                                 };

                    // If you want to materialize the LINQ query and convert it to a list
                    var results = result.ToList();

                    // You can return the results or process them as needed
                    return new OkObjectResult(results);
                }
            }
            catch (Exception ex)
            {
                log.LogError($"An error occurred: {ex.Message}");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
