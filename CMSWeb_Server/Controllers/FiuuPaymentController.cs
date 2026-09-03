using CMS_Business.Repository.IRepository;
using CMS_Business.Services;
using CMS_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CMSWeb_Server.Controllers
{
    [Route("api/[controller]")]
    public class FiuuPaymentController : Controller
    {
        private readonly IFiuuPaymentService _fiuuService;
        private readonly IStudentSemesterFeeRepository _semesterFeeRepo;
        private readonly ILogger<FiuuPaymentController> _logger;

        public FiuuPaymentController(
            IFiuuPaymentService fiuuService,
            IStudentSemesterFeeRepository semesterFeeRepo,
            ILogger<FiuuPaymentController> logger)
        {
            _fiuuService = fiuuService;
            _semesterFeeRepo = semesterFeeRepo;
            _logger = logger;
        }

        /// <summary>
        /// Fiuu server-to-server callback (background notification).
        /// This is called by Fiuu's server regardless of whether the user returns to site.
        /// </summary>
        [HttpPost("callback")]
        public async Task<IActionResult> Callback(
            [FromForm] string tranID,
            [FromForm] string orderid,
            [FromForm] string status,
            [FromForm] string domain,
            [FromForm] string amount,
            [FromForm] string currency,
            [FromForm] string appcode,
            [FromForm] string paydate,
            [FromForm] string skey,
            [FromForm] string channel,
            [FromForm] string error_code,
            [FromForm] string error_desc)
        {
            var response = new FiuuPaymentResponseDTO
            {
                TranID = tranID ?? "",
                OrderId = orderid ?? "",
                Status = status ?? "",
                Domain = domain ?? "",
                Amount = amount ?? "",
                Currency = currency ?? "",
                Appcode = appcode ?? "",
                Paydate = paydate ?? "",
                Skey = skey ?? "",
                Channel = channel ?? "",
                ErrorCode = error_code ?? "",
                ErrorDesc = error_desc ?? ""
            };

            _logger.LogInformation("Fiuu Callback received: OrderId={OrderId}, Status={Status}, TranID={TranID}, Amount={Amount}",
                response.OrderId, response.Status, response.TranID, response.Amount);

            // Verify signature
            if (!_fiuuService.VerifyCallbackSignature(response))
            {
                _logger.LogWarning("Fiuu callback signature verification FAILED for OrderId={OrderId}", response.OrderId);
                return Ok("CBTOKEN:MPSTATOK"); // Acknowledge but do not process
            }

            // OrderId format: "SEMFEE-{semesterFeeId}"
            if (response.OrderId.StartsWith("SEMFEE-") &&
                int.TryParse(response.OrderId.Replace("SEMFEE-", ""), out int semesterFeeId))
            {
                if (response.IsSuccess)
                {
                    var fee = await _semesterFeeRepo.Get(semesterFeeId);
                    if (fee != null && fee.PaymentStatus != "Paid")
                    {
                        fee.PaymentStatus = "Paid";
                        fee.Remarks = string.IsNullOrWhiteSpace(fee.Remarks)
                            ? $"Fiuu Payment | TranID: {response.TranID} | Channel: {response.Channel} | Date: {response.Paydate}"
                            : $"{fee.Remarks} | Fiuu Payment | TranID: {response.TranID} | Channel: {response.Channel} | Date: {response.Paydate}";
                        await _semesterFeeRepo.Update(fee);
                        _logger.LogInformation("Semester fee {Id} marked as Paid via Fiuu callback", semesterFeeId);
                    }
                }
                else
                {
                    _logger.LogInformation("Fiuu payment not successful for OrderId={OrderId}, Status={Status}, Error={ErrorDesc}",
                        response.OrderId, response.Status, response.ErrorDesc);
                }
            }

            return Ok("CBTOKEN:MPSTATOK");
        }

        /// <summary>
        /// Fiuu return URL - user is redirected here after completing/cancelling payment.
        /// </summary>
        [HttpPost("return")]
        [HttpGet("return")]
        public IActionResult Return(
            [FromQuery] string tranID,
            [FromQuery] string orderid,
            [FromQuery] string status,
            [FromQuery] string amount,
            [FromQuery] string domain,
            [FromQuery] string currency,
            [FromQuery] string appcode,
            [FromQuery] string paydate,
            [FromQuery] string skey,
            [FromQuery] string channel,
            [FromQuery] string error_code,
            [FromQuery] string error_desc,
            // Also accept form values (Fiuu may POST)
            [FromForm] string tranID_form,
            [FromForm] string orderid_form,
            [FromForm] string status_form)
        {
            // Fiuu may send via GET or POST query params
            var effectiveStatus = status ?? status_form ?? "";
            var effectiveOrderId = orderid ?? orderid_form ?? "";
            var effectiveTranId = tranID ?? tranID_form ?? "";

            // Extract student fee ID from orderId
            var studentFeeId = 0;
            if (!string.IsNullOrEmpty(effectiveOrderId) && effectiveOrderId.StartsWith("SEMFEE-"))
            {
                int.TryParse(effectiveOrderId.Replace("SEMFEE-", ""), out studentFeeId);
            }

            if (effectiveStatus == "00")
            {
                return Redirect($"/student/mypaymentgateway/result?status=success&orderid={effectiveOrderId}&tranid={effectiveTranId}");
            }
            else if (effectiveStatus == "22")
            {
                return Redirect($"/student/mypaymentgateway/result?status=pending&orderid={effectiveOrderId}");
            }
            else
            {
                return Redirect($"/student/mypaymentgateway/result?status=failed&orderid={effectiveOrderId}&error={error_desc ?? error_code ?? ""}");
            }
        }
    }
}
