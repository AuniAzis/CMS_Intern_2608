using AutoMapper;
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
    public class StudentSemesterFeeRepository : IStudentSemesterFeeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IStudentFinanceRecordRepository _studentFinanceRecordRepository;

        public StudentSemesterFeeRepository(IDbContextFactory<ApplicationDbContext> context, IStudentFinanceRecordRepository studentFinanceRecordRepository)
        {
            _context = context;
            _studentFinanceRecordRepository = studentFinanceRecordRepository;
        }

        public async Task<StudentSemesterFeeDTO> Create(StudentSemesterFeeDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = new StudentSemesterFee
            {
                StudentId = objDTO.StudentId,
                SemesterId = objDTO.SemesterId,
                TuitionFee = objDTO.TuitionFee,
                MiscFee = objDTO.MiscFee,
                MedicalCheckupReimbursement = objDTO.MedicalCheckupReimbursement,
                PaymentStatus = objDTO.PaymentStatus,
                Remarks = objDTO.Remarks,
                InvoiceNumber = objDTO.InvoiceNumber,
                PaymentTypeId = objDTO.PaymentTypeId,
                InstallmentOption = objDTO.InstallmentOption,
                InvoiceAmount = objDTO.InvoiceAmount,
                OutstandingBalance = objDTO.OutstandingBalance,
                IsDueAlready = objDTO.IsDueAlready,
                SemesterEndDate = objDTO.SemesterEndDate,
                InstallmentMonths = objDTO.InstallmentMonths,
                CreatedDate = DateTime.UtcNow.AddHours(8),
                CreatedByUserId = objDTO.CreatedByUserId
            };
            var added = _db.StudentSemesterFees.Add(obj);
            await _db.SaveChangesAsync();

            // Save installments (if any) for the newly created semester fee
            if (objDTO.Installments != null && objDTO.Installments.Any())
            {
                foreach (var inst in objDTO.Installments)
                {
                    _db.StudentSemesterFeeInstallments.Add(new StudentSemesterFeeInstallment
                    {
                        StudentSemesterFeeId = added.Entity.Id,
                        MonthNumber = inst.MonthNumber,
                        InstallmentAmount = inst.InstallmentAmount,
                        OutstandingBalance = inst.OutstandingBalance,
                        DueDate = inst.DueDate,
                        PaidDate = inst.PaidDate,
                        PaymentStatus = string.IsNullOrWhiteSpace(inst.PaymentStatus) ? "Pending" : inst.PaymentStatus,
                        Remarks = inst.Remarks,
                        CreatedDate = DateTime.UtcNow.AddHours(8),
                        CreatedByUserId = objDTO.CreatedByUserId
                    });
                }
                await _db.SaveChangesAsync();
            }

            await _studentFinanceRecordRepository.RecalculateTotalPayable(obj.StudentId);
            return await Get(added.Entity.Id);
        }

        public async Task<StudentSemesterFeeDTO> Update(StudentSemesterFeeDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.StudentSemesterFees.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (obj != null)
            {
                obj.TuitionFee = objDTO.TuitionFee;
                obj.MiscFee = objDTO.MiscFee;
                obj.MedicalCheckupReimbursement = objDTO.MedicalCheckupReimbursement;
                obj.PaymentStatus = objDTO.PaymentStatus;
                obj.Remarks = objDTO.Remarks;
                obj.InvoiceNumber = objDTO.InvoiceNumber;
                obj.PaymentTypeId = objDTO.PaymentTypeId;
                obj.InstallmentOption = objDTO.InstallmentOption;
                obj.InvoiceAmount = objDTO.InvoiceAmount;
                obj.OutstandingBalance = objDTO.OutstandingBalance;
                obj.IsDueAlready = objDTO.IsDueAlready;
                obj.SemesterEndDate = objDTO.SemesterEndDate;
                obj.InstallmentMonths = objDTO.InstallmentMonths;
                obj.UpdatedDate = DateTime.UtcNow.AddHours(8);
                obj.UpdatedByUserId = objDTO.UpdatedByUserId;
                _db.StudentSemesterFees.Update(obj);
                await _db.SaveChangesAsync();

                // Replace installments wholesale (simpler than diffing)
                var existingInstallments = await _db.StudentSemesterFeeInstallments
                    .Where(i => i.StudentSemesterFeeId == obj.Id)
                    .ToListAsync();
                if (existingInstallments.Any())
                {
                    _db.StudentSemesterFeeInstallments.RemoveRange(existingInstallments);
                    await _db.SaveChangesAsync();
                }

                if (objDTO.Installments != null && objDTO.Installments.Any())
                {
                    foreach (var inst in objDTO.Installments)
                    {
                        _db.StudentSemesterFeeInstallments.Add(new StudentSemesterFeeInstallment
                        {
                            StudentSemesterFeeId = obj.Id,
                            MonthNumber = inst.MonthNumber,
                            InstallmentAmount = inst.InstallmentAmount,
                            OutstandingBalance = inst.OutstandingBalance,
                            DueDate = inst.DueDate,
                            PaidDate = inst.PaidDate,
                            PaymentStatus = string.IsNullOrWhiteSpace(inst.PaymentStatus) ? "Pending" : inst.PaymentStatus,
                            Remarks = inst.Remarks,
                            CreatedDate = DateTime.UtcNow.AddHours(8),
                            CreatedByUserId = objDTO.UpdatedByUserId
                        });
                    }
                    await _db.SaveChangesAsync();
                }

                await _studentFinanceRecordRepository.RecalculateTotalPayable(obj.StudentId);
                return await Get(obj.Id);
            }
            return objDTO;
        }

        public async Task<int> Delete(int id)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.StudentSemesterFees.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                // Delete child installments first
                var installments = await _db.StudentSemesterFeeInstallments
                    .Where(i => i.StudentSemesterFeeId == id)
                    .ToListAsync();
                if (installments.Any())
                {
                    _db.StudentSemesterFeeInstallments.RemoveRange(installments);
                }

                // Unlink any attached documents (FK is NoAction, so this must happen explicitly
                // or the delete below would fail with a foreign key violation)
                var linkedDocs = await _db.FinDocsLists
                    .Where(f => f.StudentSemesterFeeId == id)
                    .ToListAsync();
                foreach (var doc in linkedDocs)
                {
                    doc.StudentSemesterFeeId = null;
                }

                _db.StudentSemesterFees.Remove(obj);
                var result = await _db.SaveChangesAsync();
                await _studentFinanceRecordRepository.RecalculateTotalPayable(obj.StudentId);
                return result;
            }
            return 0;
        }

        public async Task<StudentSemesterFeeDTO> Get(int id)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.StudentSemesterFees
                .Include(s => s.Student)
                .Include(s => s.Semester)
                .Include(s => s.PaymentType)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (obj == null) return new StudentSemesterFeeDTO();
            var installments = await _db.StudentSemesterFeeInstallments
                .Where(i => i.StudentSemesterFeeId == id)
                .OrderBy(i => i.MonthNumber)
                .ToListAsync();
            var amountPaidMap = await GetAmountPaidMap(_db, new List<int> { id });
            return MapToDTO(obj, installments, amountPaidMap.GetValueOrDefault(obj.Id));
        }

        public async Task<IEnumerable<StudentSemesterFeeDTO>> GetAll()
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.StudentSemesterFees
                .Include(s => s.Student)
                .Include(s => s.Semester)
                .Include(s => s.PaymentType)
                .OrderBy(s => s.Student.FormalName)
                .ThenBy(s => s.Semester.StartDate)
                .ToListAsync();
            var ids = data.Select(d => d.Id).ToList();
            var allInstallments = await _db.StudentSemesterFeeInstallments
                .Where(i => ids.Contains(i.StudentSemesterFeeId))
                .OrderBy(i => i.MonthNumber)
                .ToListAsync();
            var amountPaidMap = await GetAmountPaidMap(_db, ids);
            return data.Select(d => MapToDTO(d, allInstallments.Where(i => i.StudentSemesterFeeId == d.Id).ToList(), amountPaidMap.GetValueOrDefault(d.Id)));
        }

        public async Task<IEnumerable<StudentSemesterFeeDTO>> GetByStudentId(int studentId)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.StudentSemesterFees
                .Include(s => s.Student)
                .Include(s => s.Semester)
                .Include(s => s.PaymentType)
                .Where(s => s.StudentId == studentId)
                .OrderBy(s => s.Semester.StartDate)
                .ToListAsync();
            var ids = data.Select(d => d.Id).ToList();
            var allInstallments = await _db.StudentSemesterFeeInstallments
                .Where(i => ids.Contains(i.StudentSemesterFeeId))
                .OrderBy(i => i.MonthNumber)
                .ToListAsync();
            var amountPaidMap = await GetAmountPaidMap(_db, ids);
            return data.Select(d => MapToDTO(d, allInstallments.Where(i => i.StudentSemesterFeeId == d.Id).ToList(), amountPaidMap.GetValueOrDefault(d.Id)));
        }

        public async Task<StudentSemesterFeeDTO> GetByStudentAndSemester(int studentId, int semesterId)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.StudentSemesterFees
                .Include(s => s.Student)
                .Include(s => s.Semester)
                .Include(s => s.PaymentType)
                .FirstOrDefaultAsync(s => s.StudentId == studentId && s.SemesterId == semesterId);
            if (obj == null) return new StudentSemesterFeeDTO();
            var installments = await _db.StudentSemesterFeeInstallments
                .Where(i => i.StudentSemesterFeeId == obj.Id)
                .OrderBy(i => i.MonthNumber)
                .ToListAsync();
            var amountPaidMap = await GetAmountPaidMap(_db, new List<int> { obj.Id });
            return MapToDTO(obj, installments, amountPaidMap.GetValueOrDefault(obj.Id));
        }

        /// <summary>
        /// Sum of Completed payment allocation amounts per semester fee, for the given ids.
        /// </summary>
        private async Task<Dictionary<int, decimal>> GetAmountPaidMap(ApplicationDbContext _db, List<int> semesterFeeIds)
        {
            if (!semesterFeeIds.Any()) return new Dictionary<int, decimal>();
            return await _db.PaymentAllocations
                .Where(a => a.StudentSemesterFeeId.HasValue
                    && semesterFeeIds.Contains(a.StudentSemesterFeeId.Value)
                    && a.PaymentTransaction.Status == "Completed")
                .GroupBy(a => a.StudentSemesterFeeId.Value)
                .Select(g => new { SemesterFeeId = g.Key, Total = g.Sum(a => a.Amount) })
                .ToDictionaryAsync(x => x.SemesterFeeId, x => x.Total);
        }

        private StudentSemesterFeeDTO MapToDTO(StudentSemesterFee obj, List<StudentSemesterFeeInstallment>? installments = null, decimal amountPaid = 0)
        {
            return new StudentSemesterFeeDTO
            {
                Id = obj.Id,
                StudentId = obj.StudentId,
                StudentName = obj.Student?.FormalName,
                StudentNumber = obj.Student?.StudentNumber,
                SemesterId = obj.SemesterId,
                SemesterName = obj.Semester?.Name,
                TuitionFee = obj.TuitionFee,
                MiscFee = obj.MiscFee,
                MedicalCheckupReimbursement = obj.MedicalCheckupReimbursement,
                PaymentStatus = obj.PaymentStatus,
                AmountPaid = amountPaid,
                Remarks = obj.Remarks,
                InvoiceNumber = obj.InvoiceNumber,
                PaymentTypeId = obj.PaymentTypeId,
                PaymentTypeName = obj.PaymentType?.Name,
                PaymentTypeCode = obj.PaymentType?.Code,
                InstallmentOption = obj.InstallmentOption,
                InvoiceAmount = obj.InvoiceAmount,
                OutstandingBalance = obj.OutstandingBalance,
                IsDueAlready = obj.IsDueAlready,
                SemesterEndDate = obj.SemesterEndDate,
                InstallmentMonths = obj.InstallmentMonths,
                Installments = (installments ?? new List<StudentSemesterFeeInstallment>())
                    .OrderBy(i => i.MonthNumber)
                    .Select(i => new StudentSemesterFeeInstallmentDTO
                    {
                        Id = i.Id,
                        StudentSemesterFeeId = i.StudentSemesterFeeId,
                        MonthNumber = i.MonthNumber,
                        InstallmentAmount = i.InstallmentAmount,
                        OutstandingBalance = i.OutstandingBalance,
                        DueDate = i.DueDate,
                        PaidDate = i.PaidDate,
                        PaymentStatus = i.PaymentStatus,
                        Remarks = i.Remarks,
                        CreatedDate = i.CreatedDate,
                        CreatedByUserId = i.CreatedByUserId,
                        UpdatedDate = i.UpdatedDate,
                        UpdatedByUserId = i.UpdatedByUserId
                    })
                    .ToList(),
                CreatedDate = obj.CreatedDate,
                CreatedByUserId = obj.CreatedByUserId,
                UpdatedDate = obj.UpdatedDate,
                UpdatedByUserId = obj.UpdatedByUserId
            };
        }
    }
}
