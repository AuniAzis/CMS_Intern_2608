using CMS_Business.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;

namespace CMS_Functions.Students
{
    public class StudentFunctions
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IFinDocsRepository _finDocsRepository;

        public StudentFunctions(IStudentRepository studentRepository, IFinDocsRepository finDocsRepository)
        {
            _studentRepository = studentRepository ?? throw new ArgumentNullException(nameof(studentRepository));
            _finDocsRepository = finDocsRepository ?? throw new ArgumentNullException(nameof(finDocsRepository));
        }

        [FunctionName("GetStudentDiploma")]
        public async Task<IActionResult> GetStudentListDiploma(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _studentRepository.GetStudentDiploma();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting student diploma list.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }

        [FunctionName("GetStudents")]
        public async Task<IActionResult> GetStudent(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _studentRepository.GetStudents();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting student list.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
        
        
        [FunctionName("GetStudent")]
        public async Task<IActionResult> GetStudentList(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _studentRepository.GetStudentIsActive();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting student list.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
