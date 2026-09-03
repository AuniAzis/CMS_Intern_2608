using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IPaymentAllocationRepository
    {
        /// <summary>
        /// All line items belonging to a single PaymentTransaction.
        /// </summary>
        Task<IEnumerable<PaymentAllocationDTO>> GetAllByPaymentTransactionId(int paymentTransactionId);

        Task<IEnumerable<PaymentAllocationDTO>> GetByStudentId(int studentId);

        /// <summary>
        /// Replaces all line items for a PaymentTransaction with the given set (delete + re-insert,
        /// simpler than diffing - mirrors StudentSemesterFeeRepository's installment replace pattern).
        /// </summary>
        Task<IEnumerable<PaymentAllocationDTO>> ReplaceForTransaction(int paymentTransactionId, List<PaymentAllocationDTO> allocations);

        Task<int> DeleteByPaymentTransactionId(int paymentTransactionId);

        /// <summary>
        /// Sum of allocation amounts for a semester fee, counting only transactions with Status "Completed".
        /// </summary>
        Task<decimal> GetTotalPaidAmount(int studentSemesterFeeId);
    }
}
