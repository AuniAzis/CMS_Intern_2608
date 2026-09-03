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
    public class PaymentTransactionRepository : IPaymentTransactionRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;

        public PaymentTransactionRepository(IDbContextFactory<ApplicationDbContext> context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PaymentTransactionDTO>> GetAll()
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.PaymentTransactions
                .Include(p => p.Student).ThenInclude(s => s.Enrollments)
                .Include(p => p.PaymentType)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
            var dtos = data.Select(MapToDTO).ToList();
            await AttachLineItemInfo(_db, dtos);
            return dtos;
        }

        public async Task<PaymentTransactionDTO> Get(int id)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.PaymentTransactions
                .Include(p => p.Student).ThenInclude(s => s.Enrollments)
                .Include(p => p.PaymentType)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (obj == null) return new PaymentTransactionDTO();
            var dto = MapToDTO(obj);
            await AttachLineItemInfo(_db, new List<PaymentTransactionDTO> { dto });
            return dto;
        }

        public async Task<IEnumerable<PaymentTransactionDTO>> GetByStudentId(int studentId)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.PaymentTransactions
                .Include(p => p.Student).ThenInclude(s => s.Enrollments)
                .Include(p => p.PaymentType)
                .Where(p => p.StudentId == studentId)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
            var dtos = data.Select(MapToDTO).ToList();
            await AttachLineItemInfo(_db, dtos);
            return dtos;
        }

        public async Task<PaymentTransactionDTO> Create(PaymentTransactionDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = new PaymentTransaction
            {
                StudentId = objDTO.StudentId,
                PaymentTypeId = objDTO.PaymentTypeId,
                PaymentMethod = objDTO.PaymentMethod,
                SaleOrderNo = objDTO.SaleOrderNo,
                InvoiceNumber = objDTO.InvoiceNumber,
                Amount = objDTO.Amount,
                PaymentDate = objDTO.PaymentDate,
                Status = objDTO.Status,
                Description = objDTO.Description,
                CreatedDate = DateTime.UtcNow.AddHours(8),
                CreatedByUserId = objDTO.CreatedByUserId
            };
            _db.PaymentTransactions.Add(obj);
            await _db.SaveChangesAsync();
            return await Get(obj.Id);
        }

        public async Task<PaymentTransactionDTO> Update(PaymentTransactionDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.PaymentTransactions.FirstOrDefaultAsync(p => p.Id == objDTO.Id);
            if (obj != null)
            {
                obj.StudentId = objDTO.StudentId;
                obj.PaymentTypeId = objDTO.PaymentTypeId;
                obj.PaymentMethod = objDTO.PaymentMethod;
                obj.SaleOrderNo = objDTO.SaleOrderNo;
                obj.InvoiceNumber = objDTO.InvoiceNumber;
                obj.Amount = objDTO.Amount;
                obj.PaymentDate = objDTO.PaymentDate;
                obj.Status = objDTO.Status;
                obj.Description = objDTO.Description;
                obj.UpdatedDate = DateTime.UtcNow.AddHours(8);
                obj.UpdatedByUserId = objDTO.UpdatedByUserId;
                _db.PaymentTransactions.Update(obj);
                await _db.SaveChangesAsync();
                return await Get(obj.Id);
            }
            return objDTO;
        }

        public async Task<int> Delete(int id)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.PaymentTransactions.FirstOrDefaultAsync(p => p.Id == id);
            if (obj != null)
            {
                _db.PaymentTransactions.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        /// <summary>
        /// Populates PaymentTypeName/InvoiceNumber (comma-joined across line items) and LineItemPaymentTypeIds
        /// for a batch of already-mapped DTOs, so list/filter views reflect multi-line-item records.
        /// Transactions with no line items yet (legacy records) fall back to the header PaymentType/InvoiceNumber.
        /// </summary>
        private async Task AttachLineItemInfo(ApplicationDbContext _db, List<PaymentTransactionDTO> dtos)
        {
            if (!dtos.Any()) return;

            var ids = dtos.Select(d => d.Id).ToList();
            var allocations = await _db.PaymentAllocations
                .Include(a => a.PaymentType)
                .Where(a => ids.Contains(a.PaymentTransactionId))
                .ToListAsync();

            foreach (var dto in dtos)
            {
                var lines = allocations.Where(a => a.PaymentTransactionId == dto.Id).ToList();
                if (lines.Any())
                {
                    dto.LineItemPaymentTypeIds = lines
                        .Where(a => a.PaymentTypeId.HasValue)
                        .Select(a => a.PaymentTypeId!.Value)
                        .Distinct()
                        .ToList();

                    var names = lines
                        .Select(a => a.PaymentType?.Name)
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .Distinct()
                        .ToList();
                    if (names.Any())
                    {
                        dto.PaymentTypeName = string.Join(", ", names);
                    }

                    var invoiceNumbers = lines
                        .Select(a => a.InvoiceNumber)
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .Distinct()
                        .ToList();
                    if (invoiceNumbers.Any())
                    {
                        dto.InvoiceNumber = string.Join(", ", invoiceNumbers);
                    }
                }
                else if (dto.PaymentTypeId.HasValue)
                {
                    dto.LineItemPaymentTypeIds = new List<int> { dto.PaymentTypeId.Value };
                }
            }
        }

        private PaymentTransactionDTO MapToDTO(PaymentTransaction obj)
        {
            // Student.StudentNumber is often blank until manually generated on the Student page;
            // the enrollment record holds the number actually assigned and shown elsewhere (e.g. Enrollment List).
            var studentNumber = obj.Student?.StudentNumber;
            var latestEnrollmentNumber = obj.Student?.Enrollments?
                .OrderByDescending(e => e.CreatedDate)
                .Select(e => e.StudentNumber)
                .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n));
            if (!string.IsNullOrWhiteSpace(latestEnrollmentNumber))
            {
                studentNumber = latestEnrollmentNumber;
            }

            return new PaymentTransactionDTO
            {
                Id = obj.Id,
                StudentId = obj.StudentId,
                StudentName = obj.Student?.FormalName,
                StudentNumber = studentNumber,
                PaymentTypeId = obj.PaymentTypeId,
                PaymentTypeName = obj.PaymentType?.Name,
                PaymentMethod = obj.PaymentMethod,
                SaleOrderNo = obj.SaleOrderNo,
                InvoiceNumber = obj.InvoiceNumber,
                Amount = obj.Amount,
                PaymentDate = obj.PaymentDate,
                Status = obj.Status,
                Description = obj.Description,
                CreatedDate = obj.CreatedDate,
                CreatedByUserId = obj.CreatedByUserId,
                UpdatedDate = obj.UpdatedDate,
                UpdatedByUserId = obj.UpdatedByUserId
            };
        }
    }
}
