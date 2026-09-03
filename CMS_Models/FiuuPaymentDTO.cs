namespace CMS_Models
{
    public class FiuuSettings
    {
        public string MerchantID { get; set; } = "";
        public string VerifyKey { get; set; } = "";
        public string SecretKey { get; set; } = "";
        public string PaymentUrl { get; set; } = "";
        public bool IsSandbox { get; set; } = true;
    }

    public class FiuuPaymentRequestDTO
    {
        public string OrderId { get; set; } = "";
        public decimal Amount { get; set; }
        public string BillName { get; set; } = "";
        public string BillEmail { get; set; } = "";
        public string BillPhone { get; set; } = "";
        public string BillDescription { get; set; } = "";
        public string ReturnUrl { get; set; } = "";
        public string CallbackUrl { get; set; } = "";
    }

    public class FiuuPaymentResponseDTO
    {
        // Fiuu callback/return parameters
        public string TranID { get; set; } = "";
        public string OrderId { get; set; } = "";
        public string Status { get; set; } = "";   // 00 = success, 11 = failed, 22 = pending
        public string Domain { get; set; } = "";
        public string Amount { get; set; } = "";
        public string Currency { get; set; } = "";
        public string Appcode { get; set; } = "";
        public string Paydate { get; set; } = "";
        public string Skey { get; set; } = "";
        public string Channel { get; set; } = "";
        public string ErrorCode { get; set; } = "";
        public string ErrorDesc { get; set; } = "";

        public bool IsSuccess => Status == "00";
        public bool IsPending => Status == "22";
        public bool IsFailed => Status == "11";
    }
}
