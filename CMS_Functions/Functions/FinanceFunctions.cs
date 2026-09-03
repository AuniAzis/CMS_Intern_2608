using CMS_Business.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;

namespace CMS_Functions.Finance
{
    public class FinanceFunctions
    {
        private readonly IFinDocsRepository _finDocsRepository;

        public FinanceFunctions(IFinDocsRepository finDocsRepository)
        {
            _finDocsRepository = finDocsRepository ?? throw new ArgumentNullException(nameof(finDocsRepository));
        }

        [FunctionName("GetPaymentDueList")]
        public async Task<IActionResult> GetPaymentDueList(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var results = await _finDocsRepository.GetPaymentDueList3();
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
