using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class PaymentAllocationRepository : IPaymentAllocationRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;

        public PaymentAllocationRepository(IDbContextFactory<ApplicationDbContext> context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PaymentAllocationDTO>> GetAllByPaymentTransactionId(int paymentTransactionId)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.PaymentAllocations
                .Include(a => a.PaymentType)
                .Where(a => a.PaymentTransactionId == paymentTransactionId)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        public async Task<IEnumerable<PaymentAllocationDTO>> GetByStudentId(int studentId)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.PaymentAllocations
                .Include(a => a.PaymentType)
                .Where(a => a.PaymentTransaction.StudentId == studentId)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        public async Task<IEnumerable<PaymentAllocationDTO>> ReplaceForTransaction(int paymentTransactionId, List<PaymentAllocationDTO> allocations)
        {
            using var _db = _context.CreateDbContext();

            var existing = await _db.PaymentAllocations
                .Where(a => a.PaymentTransactionId == paymentTransactionId)
                .ToListAsync();
            if (existing.Any())
            {
                _db.PaymentAllocations.RemoveRange(existing);
                await _db.SaveChangesAsync();
            }

            var newRows = allocations.Select(dto => new PaymentAllocation
            {
                PaymentTransactionId = paymentTransactionId,
                PaymentTypeId = dto.PaymentTypeId,
                StudentSemesterFeeId = dto.StudentSemesterFeeId,
                StudentSemesterFeeInstallmentId = dto.StudentSemesterFeeInstallmentId,
                ItemDescription = dto.ItemDescription,
                InvoiceNumber = dto.InvoiceNumber,
                SaleOrderNo = dto.SaleOrderNo,
                Amount = dto.Amount,
                CreatedDate = DateTime.UtcNow.AddHours(8),
                CreatedByUserId = dto.CreatedByUserId
            }).ToList();

            if (newRows.Any())
            {
                _db.PaymentAllocations.AddRange(newRows);
                await _db.SaveChangesAsync();
            }

            return await GetAllByPaymentTransactionId(paymentTransactionId);
        }

        public async Task<int> DeleteByPaymentTransactionId(int paymentTransactionId)
        {
            using var _db = _context.CreateDbContext();
            var existing = await _db.PaymentAllocations
                .Where(a => a.PaymentTransactionId == paymentTransactionId)
                .ToListAsync();
            if (existing.Any())
            {
                _db.PaymentAllocations.RemoveRange(existing);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<decimal> GetTotalPaidAmount(int studentSemesterFeeId)
        {
            using var _db = _context.CreateDbContext();
            return await _db.PaymentAllocations
                .Where(a => a.StudentSemesterFeeId == studentSemesterFeeId && a.PaymentTransaction.Status == "Completed")
                .SumAsync(a => a.Amount);
        }

        private PaymentAllocationDTO MapToDTO(PaymentAllocation obj)
        {
            return new PaymentAllocationDTO
            {
                Id = obj.Id,
                PaymentTransactionId = obj.PaymentTransactionId,
                PaymentTypeId = obj.PaymentTypeId,
                PaymentTypeName = obj.PaymentType?.Name,
                StudentSemesterFeeId = obj.StudentSemesterFeeId,
                StudentSemesterFeeInstallmentId = obj.StudentSemesterFeeInstallmentId,
                ItemDescription = obj.ItemDescription,
                InvoiceNumber = obj.InvoiceNumber,
                SaleOrderNo = obj.SaleOrderNo,
                Amount = obj.Amount,
                CreatedDate = obj.CreatedDate,
                CreatedByUserId = obj.CreatedByUserId,
                UpdatedDate = obj.UpdatedDate,
                UpdatedByUserId = obj.UpdatedByUserId
            };
        }
    }
}
