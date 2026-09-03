using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CMS_Functions.CrmLeadFunctions
{
    public class CrmLeadFunctions
    {
        private readonly ICrmLeadFunctionRepository _crmLeadFunctionRepository;

        public CrmLeadFunctions(ICrmLeadFunctionRepository crmLeadFunctionRepository)
        {
            _crmLeadFunctionRepository = crmLeadFunctionRepository ?? throw new ArgumentNullException(nameof(crmLeadFunctionRepository));
        }

        [FunctionName("GetESGStemLead")]
        public async Task<IActionResult> GetESGStemLead(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _crmLeadFunctionRepository.GetESGStemLead();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting ESG Stem Lead.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }

        [FunctionName("GetLeadGeneration")]
        public async Task<IActionResult> GetLeadGeneration(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _crmLeadFunctionRepository.GetLeadGeneration();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting Lead Generation.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }

        [FunctionName("GetSchoolTiers")]
        public async Task<IActionResult> GetSchoolTiers(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _crmLeadFunctionRepository.GetSchoolTiers();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting School Tiers.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }

        [FunctionName("GetEnquiryFormDetails")]
        public async Task<IActionResult> GetEnquiryFormDetails(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _crmLeadFunctionRepository.GetEnquiryFormDetails();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting Enquiry Form Details.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }

        [FunctionName("GetStudentDemographics")]
        public async Task<IActionResult> GetStudentDemographics(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _crmLeadFunctionRepository.GetStudentDemographics();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting Student Demographics.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
