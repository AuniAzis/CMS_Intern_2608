using System;

namespace CMS_Models
{
    /// <summary>
    /// One row per FinDocsList document, showing whether it is linked to a StudentSemesterFee
    /// and whether the two disagree on payment status. Read-only report, no persisted entity.
    /// </summary>
    public class FinanceReconciliationDTO
    {
        public int FinDocsListId { get; set; }
        public string? FileName { get; set; }
        public string? BillRefNo { get; set; }

        public int? StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }

        public int? SemesterId { get; set; }
        public string? SemesterName { get; set; }

        public string? FinDocsPaymentStatus { get; set; }

        public int? StudentSemesterFeeId { get; set; }
        public string? LinkedFeeStatus { get; set; }

        public bool IsLinked { get; set; }
        public bool IsMismatched { get; set; }
    }
}
