using CMS_Models;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace CMS_Business.Services
{
    public interface IFiuuPaymentService
    {
        /// <summary>
        /// Builds the Fiuu payment form data (key-value pairs) for a redirect POST.
        /// </summary>
        Dictionary<string, string> BuildPaymentFormData(FiuuPaymentRequestDTO request);

        /// <summary>
        /// Gets the Fiuu payment endpoint URL.
        /// </summary>
        string GetPaymentUrl();

        /// <summary>
        /// Verifies the Fiuu callback signature (skey) to ensure the response is authentic.
        /// </summary>
        bool VerifyCallbackSignature(FiuuPaymentResponseDTO response);
    }

    public class FiuuPaymentService : IFiuuPaymentService
    {
        private readonly FiuuSettings _settings;

        public FiuuPaymentService(IOptions<FiuuSettings> settings)
        {
            _settings = settings.Value;
        }

        public string GetPaymentUrl()
        {
            return _settings.PaymentUrl;
        }

        public Dictionary<string, string> BuildPaymentFormData(FiuuPaymentRequestDTO request)
        {
            var amount = request.Amount.ToString("F2");

            // Fiuu vcode = md5( amount + MerchantID + orderid + VerifyKey )
            var vcode = GenerateMD5($"{amount}{_settings.MerchantID}{request.OrderId}{_settings.VerifyKey}");

            var formData = new Dictionary<string, string>
            {
                { "merchant_id", _settings.MerchantID },
                { "amount", amount },
                { "orderid", request.OrderId },
                { "bill_name", request.BillName },
                { "bill_email", request.BillEmail },
                { "bill_mobile", request.BillPhone },
                { "bill_desc", request.BillDescription },
                { "country", "MY" },
                { "currency", "MYR" },
                { "vcode", vcode },
                { "returnurl", request.ReturnUrl },
                { "callbackurl", request.CallbackUrl },
            };

            return formData;
        }

        public bool VerifyCallbackSignature(FiuuPaymentResponseDTO response)
        {
            // For status "00" (success):
            //   skey = md5( TranID + OrderId + Status + Domain + Amount + Currency + appcode + SecretKey )
            // For other statuses:
            //   skey = md5( TranID + OrderId + Status + Domain + Amount + Currency + SecretKey )

            string raw;
            if (response.IsSuccess)
            {
                raw = $"{response.TranID}{response.OrderId}{response.Status}{response.Domain}{response.Amount}{response.Currency}{response.Appcode}{_settings.SecretKey}";
            }
            else
            {
                raw = $"{response.TranID}{response.OrderId}{response.Status}{response.Domain}{response.Amount}{response.Currency}{_settings.SecretKey}";
            }

            var computedSkey = GenerateMD5(raw);
            return string.Equals(computedSkey, response.Skey, StringComparison.OrdinalIgnoreCase);
        }

        private static string GenerateMD5(string input)
        {
            using var md5 = MD5.Create();
            var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
            var sb = new StringBuilder();
            foreach (var b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
}
