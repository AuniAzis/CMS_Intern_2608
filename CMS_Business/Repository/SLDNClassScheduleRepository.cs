using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Dapper.DataDataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class SLDNClassScheduleRepository : ISLDNClassScheduleRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _sql;

        public SLDNClassScheduleRepository(ApplicationDbContext db, IMapper mapper, ISqlDataAccess sql)
        {
            _db = db;
            _mapper = mapper;
            _sql = sql;
        }

        public async Task<SLDNClassScheduleDTO> Create(SLDNClassScheduleDTO objDTO)
        {
            var obj = _mapper.Map<SLDNClassScheduleDTO, SLDNClassSchedule>(objDTO);
            var addeddObj = _db.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<SLDNClassSchedule, SLDNClassScheduleDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.SLDNClassSchedules.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.SLDNClassSchedules.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<SLDNClassScheduleDTO> Get(int id)
        {
            var obj = await _db.SLDNClassSchedules.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<SLDNClassSchedule, SLDNClassScheduleDTO>(obj);
            }
            return new SLDNClassScheduleDTO();
        }

        public async Task<IEnumerable<SLDNClassScheduleDTO>> GetAll()
        {
            var data = await _db.SLDNClassSchedules.ToListAsync();
            return _mapper.Map<IEnumerable<SLDNClassSchedule>, IEnumerable<SLDNClassScheduleDTO>>(data);
        }

        public async Task<IEnumerable<SLDNClassScheduleDTO>> GetAllByClassId(int id)
        {
            var data = await _db.SLDNClassSchedules.Where(x => x.ClassId == id).OrderByDescending(x => x.ClassDate).ThenByDescending(x => x.ClassStart).ToListAsync();
            return _mapper.Map<IEnumerable<SLDNClassSchedule>, IEnumerable<SLDNClassScheduleDTO>>(data);
        }

        public async Task<IEnumerable<SLDNClassScheduleDTO>> GetAllReport(int month, int year) => await _sql.LoadDataSQL<SLDNClassScheduleDTO>("SELECT c.SLDNCompanyId AS Class, c.Name AS ClassName, s.Id As ClassId, s.ClassDate, COUNT(a.Id) AS TotalRecords, SUM(CASE WHEN a.Status != 'Absent' THEN 1 ELSE 0 END) AS TotalPresent, SUM(CASE WHEN a.Status = 'Absent' OR a.Status IS NULL THEN 1 ELSE 0 END) AS TotalAbsent, CAST(100.0 * SUM(CASE WHEN a.Status != 'Absent' THEN 1 ELSE 0 END) / NULLIF(COUNT(a.Id), 0) AS decimal(5, 2)) AS PercentagePresent, CAST(100.0 * SUM(CASE WHEN a.Status = 'Absent' OR a.Status IS NULL THEN 1 ELSE 0 END) / NULLIF(COUNT(a.Id), 0) AS decimal(5, 2)) AS PercentageAbsent FROM SLDNClassSchedules s INNER JOIN SLDNClasses c ON s.ClassId = c.Id LEFT JOIN SLDNClassAttendances a ON a.SLDNScheduleId = s.Id LEFT JOIN SLDNStudents stu ON a.SLDNStudentId = stu.Id INNER JOIN SLDNCompanies com ON c.SLDNCompanyId = com.Id WHERE MONTH(s.ClassDate) = " + month + " AND YEAR(s.ClassDate) = " + year + " AND com.Name LIKE '%K-Youth%' AND stu.Status = 'Active' GROUP BY s.ClassDate, c.SLDNCompanyId, c.Name, s.Id ORDER BY s.ClassDate ASC, c.SLDNCompanyId, c.Name");

        //public async Task<IEnumerable<SLDNClassScheduleDTO>> GetAllReport(int month, int year) => await _sql.LoadDataSQL<SLDNClassScheduleDTO>("SELECT c.SLDNCompanyId AS Class, c.Name AS ClassName, s.ClassDate, COUNT(a.Id) AS TotalRecords, SUM(CASE WHEN a.Status != 'Absent' THEN 1 ELSE 0 END) AS TotalPresent, SUM(CASE WHEN a.Status = 'Absent' OR a.Status IS NULL THEN 1 ELSE 0 END) AS TotalAbsent, CAST(100.0 * SUM(CASE WHEN a.Status != 'Absent' THEN 1 ELSE 0 END) / NULLIF(COUNT(a.Id), 0) AS decimal(5, 2)) AS PercentagePresent, CAST(100.0 * SUM(CASE WHEN a.Status = 'Absent' OR a.Status IS NULL THEN 1 ELSE 0 END) / NULLIF(COUNT(a.Id), 0) AS decimal(5, 2)) AS PercentageAbsent FROM SLDNClassSchedules s INNER JOIN SLDNClasses c ON s.ClassId = c.Id LEFT JOIN SLDNClassAttendances a ON a.SLDNScheduleId = s.Id LEFT JOIN SLDNStudents stu ON a.SLDNStudentId = stu.Id INNER JOIN SLDNCompanies com ON c.SLDNCompanyId = com.Id WHERE MONTH(s.ClassDate) = "+month+" AND YEAR(s.ClassDate) = "+year+" AND com.Name LIKE '%vitrox%' AND stu.Status = 'Active' GROUP BY s.ClassDate, c.SLDNCompanyId,     c.Name ORDER BY s.ClassDate ASC, c.SLDNCompanyId, c.Name");

        public async Task<IEnumerable<SLDNClassScheduleDTO>> GetReportByStudent(int studentId) => await _sql.LoadDataSQL<SLDNClassScheduleDTO>("SELECT stu.Id AS StudentId, stu.Name AS StudentName, c.Name AS ClassName, s.ClassDate, s.ClassStart, s.ClassEnd, a.Status AS AttendanceStatus, a.Reasons, a.Remarks FROM SLDNClassSchedules s INNER JOIN SLDNClasses c ON s.ClassId = c.Id LEFT JOIN SLDNClassAttendances a ON a.SLDNScheduleId = s.Id LEFT JOIN SLDNStudents stu ON a.SLDNStudentId = stu.Id INNER JOIN SLDNCompanies com ON c.SLDNCompanyId = com.Id WHERE stu.Id = " + studentId + " ORDER BY s.ClassDate ASC;");

        public async Task<SLDNClassScheduleDTO> Update(SLDNClassScheduleDTO objDTO)
        {
            var objFromDb = await _db.SLDNClassSchedules.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.RoomId = objDTO.RoomId;
                objFromDb.ClassId = objDTO.ClassId;
                objFromDb.ClassDate = objDTO.ClassDate;
                objFromDb.ClassStart = objDTO.ClassStart;
                objFromDb.ClassEnd = objDTO.ClassEnd;
                objFromDb.IsFullDay = objDTO.IsFullDay;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;

                _db.SLDNClassSchedules.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<SLDNClassSchedule, SLDNClassScheduleDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
