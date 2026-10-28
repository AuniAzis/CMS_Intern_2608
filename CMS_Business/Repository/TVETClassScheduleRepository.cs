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
    public class TVETClassScheduleRepository : ITVETClassScheduleRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _sql;

        public TVETClassScheduleRepository(ApplicationDbContext db, IMapper mapper, ISqlDataAccess sql)
        {
            _db = db;
            _mapper = mapper;
            _sql = sql;
        }

        public async Task<TVETClassScheduleDTO> Create(TVETClassScheduleDTO objDTO)
        {
            var obj = _mapper.Map<TVETClassScheduleDTO, TVETClassSchedule>(objDTO);
            var addeddObj = _db.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<TVETClassSchedule, TVETClassScheduleDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.TVETClassSchedules.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.TVETClassSchedules.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<TVETClassScheduleDTO> Get(int id)
        {
            var obj = await _db.TVETClassSchedules.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<TVETClassSchedule, TVETClassScheduleDTO>(obj);
            }
            return new TVETClassScheduleDTO();
        }

        public async Task<IEnumerable<TVETClassScheduleDTO>> GetAll()
        {
            var data = await _db.TVETClassSchedules.ToListAsync();
            return _mapper.Map<IEnumerable<TVETClassSchedule>, IEnumerable<TVETClassScheduleDTO>>(data);
        }

        public async Task<IEnumerable<TVETClassScheduleDTO>> GetAllByClassId(int id)
        {
            var data = await _db.TVETClassSchedules.Where(x => x.ClassId == id).OrderByDescending(x => x.ClassDate).ThenByDescending(x => x.ClassStart).ToListAsync();
            return _mapper.Map<IEnumerable<TVETClassSchedule>, IEnumerable<TVETClassScheduleDTO>>(data);
        }

        // The K-Youth cohorts' attendance per class date. A row counts under the enrollment it was taken with while that
        // enrollment is Active or Graduated, so a K-Youth graduate's past classes still count after they start another
        // programme. Rows of withdrawn or terminated enrollments, and rows without an enrollment, don't count.
        public async Task<IEnumerable<TVETClassScheduleDTO>> GetAllReport(int month, int year) => await _sql.LoadDataSQLPara<TVETClassScheduleDTO, dynamic>(
            "SELECT c.TVETCompanyId AS Class, c.Name AS ClassName, s.Id As ClassId, s.ClassDate, COUNT(a.Id) AS TotalRecords, " +
            "SUM(CASE WHEN a.Status != 'Absent' THEN 1 ELSE 0 END) AS TotalPresent, " +
            "SUM(CASE WHEN a.Status = 'Absent' OR a.Status IS NULL THEN 1 ELSE 0 END) AS TotalAbsent, " +
            "CAST(100.0 * SUM(CASE WHEN a.Status != 'Absent' THEN 1 ELSE 0 END) / NULLIF(COUNT(a.Id), 0) AS decimal(5, 2)) AS PercentagePresent, " +
            "CAST(100.0 * SUM(CASE WHEN a.Status = 'Absent' OR a.Status IS NULL THEN 1 ELSE 0 END) / NULLIF(COUNT(a.Id), 0) AS decimal(5, 2)) AS PercentageAbsent " +
            "FROM TVETClassSchedules s " +
            "INNER JOIN TVETClasses c ON s.ClassId = c.Id " +
            "LEFT JOIN TVETClassAttendances a ON a.TVETScheduleId = s.Id " +
            "LEFT JOIN TVETEnrollments e ON a.TVETEnrollmentId = e.Id " +
            "INNER JOIN TVETCompanies com ON c.TVETCompanyId = com.Id " +
            "WHERE MONTH(s.ClassDate) = @Month AND YEAR(s.ClassDate) = @Year AND com.Name LIKE '%K-Youth%' AND e.Status IN @CountedStatuses " +
            "GROUP BY s.ClassDate, c.TVETCompanyId, c.Name, s.Id ORDER BY s.ClassDate ASC, c.TVETCompanyId, c.Name",
            new { Month = month, Year = year, CountedStatuses = new[] { TVETConstants.EnrollmentStatus_Active, TVETConstants.EnrollmentStatus_Graduated } });

        //public async Task<IEnumerable<TVETClassScheduleDTO>> GetAllReport(int month, int year) => await _sql.LoadDataSQL<TVETClassScheduleDTO>("SELECT c.TVETCompanyId AS Class, c.Name AS ClassName, s.ClassDate, COUNT(a.Id) AS TotalRecords, SUM(CASE WHEN a.Status != 'Absent' THEN 1 ELSE 0 END) AS TotalPresent, SUM(CASE WHEN a.Status = 'Absent' OR a.Status IS NULL THEN 1 ELSE 0 END) AS TotalAbsent, CAST(100.0 * SUM(CASE WHEN a.Status != 'Absent' THEN 1 ELSE 0 END) / NULLIF(COUNT(a.Id), 0) AS decimal(5, 2)) AS PercentagePresent, CAST(100.0 * SUM(CASE WHEN a.Status = 'Absent' OR a.Status IS NULL THEN 1 ELSE 0 END) / NULLIF(COUNT(a.Id), 0) AS decimal(5, 2)) AS PercentageAbsent FROM TVETClassSchedules s INNER JOIN TVETClasses c ON s.ClassId = c.Id LEFT JOIN TVETClassAttendances a ON a.TVETScheduleId = s.Id LEFT JOIN TVETStudents stu ON a.TVETStudentId = stu.Id INNER JOIN TVETCompanies com ON c.TVETCompanyId = com.Id WHERE MONTH(s.ClassDate) = "+month+" AND YEAR(s.ClassDate) = "+year+" AND com.Name LIKE '%vitrox%' AND stu.Status = 'Active' GROUP BY s.ClassDate, c.TVETCompanyId,     c.Name ORDER BY s.ClassDate ASC, c.TVETCompanyId, c.Name");

        public async Task<IEnumerable<TVETClassScheduleDTO>> GetReportByStudent(int studentId) => await _sql.LoadDataSQL<TVETClassScheduleDTO>("SELECT stu.Id AS StudentId, stu.Name AS StudentName, c.Name AS ClassName, s.ClassDate, s.ClassStart, s.ClassEnd, a.Status AS AttendanceStatus, a.Reasons, a.Remarks FROM TVETClassSchedules s INNER JOIN TVETClasses c ON s.ClassId = c.Id LEFT JOIN TVETClassAttendances a ON a.TVETScheduleId = s.Id LEFT JOIN TVETStudents stu ON a.TVETStudentId = stu.Id INNER JOIN TVETCompanies com ON c.TVETCompanyId = com.Id WHERE stu.Id = " + studentId + " ORDER BY s.ClassDate ASC;");

        public async Task<TVETClassScheduleDTO> Update(TVETClassScheduleDTO objDTO)
        {
            var objFromDb = await _db.TVETClassSchedules.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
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

                _db.TVETClassSchedules.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<TVETClassSchedule, TVETClassScheduleDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
