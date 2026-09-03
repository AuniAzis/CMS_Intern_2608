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
    public class StudentFinanceRecordRepository : IStudentFinanceRecordRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;

        public StudentFinanceRecordRepository(IDbContextFactory<ApplicationDbContext> context)
        {
            _context = context;
        }

        public async Task<StudentFinanceRecordDTO> GetByStudentId(int studentId)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.StudentFinanceRecords
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);
            return obj != null ? MapToDTO(obj) : new StudentFinanceRecordDTO { StudentId = studentId };
        }

        public async Task<IEnumerable<StudentFinanceRecordDTO>> GetAllByStudentId(int studentId)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.StudentFinanceRecords
                .Include(s => s.Student)
                .Where(s => s.StudentId == studentId && !s.IsSystemGenerated)
                .OrderByDescending(s => s.CreatedDate)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        public async Task<decimal> RecalculateTotalPayable(int studentId)
        {
            using var _db = _context.CreateDbContext();
            var total = await _db.StudentSemesterFees
                .Where(f => f.StudentId == studentId)
                .SumAsync(f => (decimal?)f.InvoiceAmount) ?? 0m;

            var records = await _db.StudentFinanceRecords
                .Where(s => s.StudentId == studentId)
                .ToListAsync();

            if (records.Any())
            {
                foreach (var record in records)
                {
                    record.TotalPayableAmount = total;
                    record.UpdatedDate = DateTime.UtcNow.AddHours(8);
                }
            }
            else
            {
                _db.StudentFinanceRecords.Add(new StudentFinanceRecord
                {
                    StudentId = studentId,
                    TotalPayableAmount = total,
                    IsSystemGenerated = true,
                    CreatedDate = DateTime.UtcNow.AddHours(8)
                });
            }

            await _db.SaveChangesAsync();
            return total;
        }

        public async Task<StudentFinanceRecordDTO> Create(StudentFinanceRecordDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var currentTotal = await _db.StudentSemesterFees
                .Where(f => f.StudentId == objDTO.StudentId)
                .SumAsync(f => (decimal?)f.InvoiceAmount) ?? 0m;
            var obj = new StudentFinanceRecord
            {
                StudentId = objDTO.StudentId,
                TotalTuitionFeeInEpicor = objDTO.TotalTuitionFeeInEpicor,
                TotalPayableAmount = currentTotal,
                SaleOrderNo = objDTO.SaleOrderNo,
                Remarks = objDTO.Remarks,
                CreatedDate = DateTime.UtcNow.AddHours(8),
                CreatedByUserId = objDTO.CreatedByUserId
            };
            _db.StudentFinanceRecords.Add(obj);
            await _db.SaveChangesAsync();
            return MapToDTO(obj);
        }

        public async Task<StudentFinanceRecordDTO> Update(StudentFinanceRecordDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.StudentFinanceRecords.FirstOrDefaultAsync(s => s.Id == objDTO.Id);
            if (obj != null)
            {
                obj.TotalTuitionFeeInEpicor = objDTO.TotalTuitionFeeInEpicor;
                obj.SaleOrderNo = objDTO.SaleOrderNo;
                obj.Remarks = objDTO.Remarks;
                obj.UpdatedDate = DateTime.UtcNow.AddHours(8);
                obj.UpdatedByUserId = objDTO.UpdatedByUserId;
                _db.StudentFinanceRecords.Update(obj);
                await _db.SaveChangesAsync();
                return MapToDTO(obj);
            }
            return objDTO;
        }

        public async Task<int> Delete(int id)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.StudentFinanceRecords.FirstOrDefaultAsync(s => s.Id == id);
            if (obj != null)
            {
                _db.StudentFinanceRecords.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<StudentFinanceRecordDTO> CreateOrUpdate(StudentFinanceRecordDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.StudentFinanceRecords
                .FirstOrDefaultAsync(s => s.StudentId == objDTO.StudentId);

            if (obj != null)
            {
                obj.TotalTuitionFeeInEpicor = objDTO.TotalTuitionFeeInEpicor;
                obj.SaleOrderNo = objDTO.SaleOrderNo;
                obj.Remarks = objDTO.Remarks;
                obj.UpdatedDate = DateTime.UtcNow.AddHours(8);
                obj.UpdatedByUserId = objDTO.UpdatedByUserId;
                _db.StudentFinanceRecords.Update(obj);
            }
            else
            {
                obj = new StudentFinanceRecord
                {
                    StudentId = objDTO.StudentId,
                    TotalTuitionFeeInEpicor = objDTO.TotalTuitionFeeInEpicor,
                    SaleOrderNo = objDTO.SaleOrderNo,
                    Remarks = objDTO.Remarks,
                    CreatedDate = DateTime.UtcNow.AddHours(8),
                    CreatedByUserId = objDTO.CreatedByUserId
                };
                _db.StudentFinanceRecords.Add(obj);
            }

            await _db.SaveChangesAsync();
            return await GetByStudentId(objDTO.StudentId);
        }

        private StudentFinanceRecordDTO MapToDTO(StudentFinanceRecord obj)
        {
            return new StudentFinanceRecordDTO
            {
                Id = obj.Id,
                StudentId = obj.StudentId,
                StudentName = obj.Student?.FormalName,
                StudentNumber = obj.Student?.StudentNumber,
                TotalTuitionFeeInEpicor = obj.TotalTuitionFeeInEpicor,
                TotalPayableAmount = obj.TotalPayableAmount,
                IsSystemGenerated = obj.IsSystemGenerated,
                SaleOrderNo = obj.SaleOrderNo,
                Remarks = obj.Remarks,
                CreatedDate = obj.CreatedDate,
                CreatedByUserId = obj.CreatedByUserId,
                UpdatedDate = obj.UpdatedDate,
                UpdatedByUserId = obj.UpdatedByUserId
            };
        }
    }
}
