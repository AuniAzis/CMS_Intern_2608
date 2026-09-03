using System;
using CMS_Business.Repository.IRepository;
using CMS_Models;
using CMSWeb_Server.Service.IService;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs.Extensions.Http;
using System.Collections.Generic;
using System.Diagnostics;

namespace CMS_Functions.Functions
{
    // FOR DATA RETRIEVAL TESTING ONLY
    public class TestRepoFunction
    {
        private readonly ITktTicketRepository _ticketRepository;
        private readonly ITktReportRepository _reportRepository;


        public TestRepoFunction(
            ITktTicketRepository ticketRepository
            , ITktReportRepository reportRepository
            )
           
        {
            _ticketRepository = ticketRepository ?? throw new ArgumentNullException(nameof(ticketRepository));
            _reportRepository = reportRepository ?? throw new ArgumentNullException(nameof(reportRepository));
        }

        [FunctionName("GetTicketCountByCategoryAll")]
        public async Task<IActionResult> Get(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _reportRepository.GetTicketCountByCategoryAll();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting open tickets.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }

        [FunctionName("GetTicketCountByResponseTimeAll")]
        public async Task<IActionResult> Get2(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _reportRepository.GetClosedTicketCountByResponseTimeAll();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting open tickets.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }

        [FunctionName("GetInProgressTicketCountByResponseTimeAll")]
        public async Task<IActionResult> Get3(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _reportRepository.GetInProgressTicketCountByResponseTimeAll();
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting open tickets.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }

    }

}
