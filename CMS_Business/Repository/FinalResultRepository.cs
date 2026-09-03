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
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class FinalResultRepository : IFinalResultRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _sql;

        public FinalResultRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, ISqlDataAccess sql)
        {
            _context = context;
            _mapper = mapper;
            _sql = sql;
        }

        public async Task<FinalResultDTO> Create(FinalResultDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<FinalResultDTO, FinalResult>(objDTO);
                var addedObj = _db.FinalResults.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<FinalResult, FinalResultDTO>(addedObj.Entity);
            }
        }

        public async Task<FinalResultDTO> Get(int studentId, int classId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.FinalResults.FirstOrDefaultAsync(u => u.StudentId == studentId && u.ClassId == classId);
                if (obj != null)
                {
                    return _mapper.Map<FinalResult, FinalResultDTO>(obj);
                }
                return new FinalResultDTO();
            }
        }

        // Pseudocode:
        // - Open DbContext using using-declaration
        // - Build LINQ query joining FinalResults -> EnrollmentClasses -> Enrollments
        // - Filter by provided classId
        // - Add ordering by e.StudentNumber ascending
        // - Project to FinalResultDTO including StudentNumber
        // - Execute ToListAsync and return

        public async Task<IEnumerable<FinalResultDTO>> GetAllByClassId(int classId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();

            var data = await (from fr in _db.FinalResults
                              join ec in _db.EnrollmentClasses
                                  on new { fr.StudentId, fr.ClassId } equals new { ec.StudentId, ec.ClassId }
                              join e in _db.Enrollments
                                  on ec.EnrollmentId equals e.Id
                              where fr.ClassId == classId
                              orderby e.StudentNumber
                              select new FinalResultDTO
                              {
                                  Id = fr.Id,
                                  StudentId = fr.StudentId,
                                  ClassId = fr.ClassId,
                                  FinalMarks = fr.FinalMarks,
                                  Grade = fr.Grade,
                                  GradePoint = fr.GradePoint,
                                  IsResit = fr.IsResit,
                                  IsRetake = fr.IsRetake,
                                  FinalCW = fr.FinalCW,
                                  FinalFE = fr.FinalFE,
                                  StudentNumber = e.StudentNumber
                              }).ToListAsync();

            return data;
        }

        public async Task<IEnumerable<FinalResultDTO>> GetAllResitByClassId(int classId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.FinalResults.Where(x => x.ClassId == classId && x.IsResit == true).ToListAsync();
                return _mapper.Map<IEnumerable<FinalResult>, IEnumerable<FinalResultDTO>>(data);
            }
        }

        //public async Task<IEnumerable<FinalResultDTO>> GetAllStudentList(int semesterId)
        //{
        //    using var db = await _context.CreateDbContextAsync();
        //
        //    var studentFinalResults = await db.FinalResults
        //        .Join(db.Classes,
        //              fr => fr.ClassId,
        //              c => c.Id,
        //              (fr, c) => new { FinalResult = fr, c.SemesterId })
        //        .Where(x => x.SemesterId == semesterId)
        //        .Select(x => new FinalResultDTO
        //        {
        //            Id = x.FinalResult.Id,
        //            StudentId = x.FinalResult.StudentId,
        //        })
        //        .ToListAsync();
        //
        //    return studentFinalResults;
        //}

        public async Task<IEnumerable<FinalResultDTO>> GetAllStudentList(int semesterId)
        {
            using var db = await _context.CreateDbContextAsync();

            var studentResults = await db.Enrollments
                //.Join(db.Classes,
                //      fr => fr.ClassId,
                //      cls => cls.Id,
                //      (fr, cls) => new { fr.StudentId, cls.SemesterId })
                .Where(x => x.Status == "Active")
                .Select(x => new FinalResultDTO
                {
                    StudentId = x.StudentId
                })
                .Distinct()
                .ToListAsync();

            return studentResults;
        }


        public async Task<IEnumerable<StudentDTO>> GetAllStudentListTESTdata()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Students.Where(x => x.Id == 120).ToListAsync();
                return _mapper.Map<IEnumerable<Student>, IEnumerable<StudentDTO>>(data);
            }
        }


        public Task<IEnumerable<FinalResultDTO>> GetStudentResultByCumulativeSemesterFinalResut(int studentId, int enrollmentId, int semesterId) =>
            _sql.LoadDataSQL<FinalResultDTO>("SELECT FR.ClassId, FR.FinalMarks,FR.Grade,FR.GradePoint, CR.CreditHour, FR.GradePoint * CR.CreditHour AS GPxCH, CR.Name as CourseName, CR.Code as CourseCode, FR.IsResit,FR.IsRetake,CR.Id as CourseId from FinalResults FR join Classes CL on CL.Id = FR.ClassId join Courses CR on CR.Id = CL.CourseId join EnrollmentClasses EC on EC.ClassId = FR.ClassId where FR.StudentId = " + studentId +" and EC.EnrollmentId = "+ enrollmentId + " and CL.SemesterId <= "+ semesterId );

        public async Task<IEnumerable<FinalResultDTO>> GetStudentResultByCumulativeSemesterFinalResultv2(int studentId, int enrollmentId, int semesterId)
        {
            using var _db = _context.CreateDbContext();

            var results = await (
                from fr in _db.FinalResults
                join cl in _db.Classes on fr.ClassId equals cl.Id
                join cr in _db.Courses on cl.CourseId equals cr.Id
                join ec in _db.EnrollmentClasses on fr.ClassId equals ec.ClassId
                where fr.StudentId == studentId
                      && ec.EnrollmentId == enrollmentId
                      && cl.SemesterId <= semesterId
                select new FinalResultDTO
                {
                    ClassId = fr.ClassId,
                    FinalMarks = fr.FinalMarks,
                    Grade = fr.Grade,
                    GradePoint = fr.GradePoint,
                    CreditHour = cr.CreditHour,
                    GPxCH = fr.GradePoint * cr.CreditHour,
                    CourseName = cr.Name,
                    CourseCode = cr.Code,
                    IsResit = fr.IsResit,
                    IsRetake = fr.IsRetake,
                    CourseId = cr.Id
                })
                .ToListAsync();

            return results;
        }


        public Task<IEnumerable<FinalResultDTO>> GetAllResultFinalBySemester(int semesterId) =>
            _sql.LoadDataSQL<FinalResultDTO>("SELECT Distinct PRs.StudentId, Enrol.ProgrammeId, Enrol.IntakeId, st.FormalName as StudentName, Enrol.StudentNumber as StudentNumber, COUR.Name AS CourseName, COUR.Code As CourseCode, PRs.FinalMarks, PRs.Grade AS Grade, PRs.GradePoint AS GradePoint, COUR.CreditHour, PRs.GradePoint * COUR.CreditHour AS GPxCH, RS.GPA, RS.CGPA, PRs.IsResit, PRs.IsRetake, CASE WHEN PRs.IsResit = 1 AND PRs.Grade = 'C-' THEN 'Resit' WHEN PRs.IsRetake = 1 THEN 'Retake' ELSE '' END AS Remark FROM Enrollments Enrol JOIN EnrollmentClasses EC ON Enrol.Id = EC.EnrollmentId JOIN FinalResults PRs ON EC.StudentId = PRs.StudentId JOIN dbo.Classes CLS ON PRs.ClassId = CLS.Id JOIN dbo.Courses COUR ON CLS.CourseId = COUR.Id JOIN dbo.Students st ON st.Id = PRs.StudentId INNER JOIN dbo.ResultSlipDatas AS RS ON PRs.StudentId = RS.StudentId AND CLS.SemesterId = RS.SemesterId WHERE PRs.ClassId = CLS.Id AND CLS.SemesterId = " + semesterId+ " and Enrol.Status IN ('Active', 'Graduated') order by Enrol.ProgrammeId, Enrol.StudentNumber");
        
        public Task<IEnumerable<FinalResultDTO>> GetAllResultFinalBySemesterProgramme(int semesterId, int programmeId) =>
            _sql.LoadDataSQL<FinalResultDTO>("SELECT Distinct PRs.StudentId, Enrol.ProgrammeId, Enrol.IntakeId, st.FormalName as StudentName, Enrol.StudentNumber as StudentNumber, COUR.Name AS CourseName, COUR.Code As CourseCode, PRs.FinalMarks, PRs.Grade AS Grade, PRs.GradePoint AS GradePoint, COUR.CreditHour, PRs.GradePoint * COUR.CreditHour AS GPxCH, RS.GPA, RS.CGPA, PRs.IsResit, PRs.IsRetake, CASE WHEN PRs.IsResit = 1 AND PRs.Grade = 'C-' THEN 'Resit' WHEN PRs.IsRetake = 1 THEN 'Retake' ELSE '' END AS Remark FROM Enrollments Enrol JOIN EnrollmentClasses EC ON Enrol.Id = EC.EnrollmentId JOIN FinalResults PRs ON EC.StudentId = PRs.StudentId JOIN dbo.Classes CLS ON PRs.ClassId = CLS.Id JOIN dbo.Courses COUR ON CLS.CourseId = COUR.Id JOIN dbo.Students st ON st.Id = PRs.StudentId INNER JOIN dbo.ResultSlipDatas AS RS ON PRs.StudentId = RS.StudentId AND CLS.SemesterId = RS.SemesterId WHERE PRs.ClassId = CLS.Id AND CLS.SemesterId = " + semesterId+ " and Enrol.ProgrammeId = " + programmeId+ " and Enrol.Status IN ('Active', 'Graduated') order by Enrol.ProgrammeId, Enrol.StudentNumber");



        public async Task<FinalResultDTO> Update(FinalResultDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.FinalResults.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.StudentId = objDTO.StudentId;
                    objFromDb.ClassId = objDTO.ClassId;
                    objFromDb.FinalMarks = objDTO.FinalMarks;
                    objFromDb.Grade = objDTO.Grade;
                    objFromDb.GradePoint = objDTO.GradePoint;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.IsResit = objDTO.IsResit;
                    objFromDb.IsRetake = objDTO.IsRetake;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.FinalFE = objDTO.FinalFE;
                    objFromDb.FinalCW = objDTO.FinalCW;

                    _db.FinalResults.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<FinalResult, FinalResultDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<IEnumerable<FinalResultDTO>> GetCurrentSemResult(int studentId, int currentSemId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();

            var data = await (from fr in _db.FinalResults
                              join c in _db.Classes on fr.ClassId equals c.Id
                              where fr.StudentId == studentId && c.SemesterId == currentSemId
                              select new FinalResultDTO
                              {
                                  StudentId = fr.StudentId,
                                  ClassId = fr.ClassId,
                                  FinalMarks = fr.FinalMarks,
                                  Grade = fr.Grade,
                                  GradePoint = fr.GradePoint,
                                  IsResit = fr.IsResit,
                                  IsRetake = fr.IsRetake,
                                  FinalCW = fr.FinalCW,
                                  FinalFE = fr.FinalFE
                              }).ToListAsync();

            return data;
        }

        public async Task<IEnumerable<FinalResultDTO>> GetResitAndRetakeResults()
        {
            using var db = _context.CreateDbContext();

            var results = await (
                from fr in db.FinalResults
                join st in db.Students on fr.StudentId equals st.Id
                join cl in db.Classes on fr.ClassId equals cl.Id
                join cr in db.Courses on cl.CourseId equals cr.Id
                join ec in db.EnrollmentClasses on new { fr.StudentId, fr.ClassId } equals new { ec.StudentId, ec.ClassId }
                join e in db.Enrollments on ec.EnrollmentId equals e.Id
                where fr.IsResit == true || fr.IsRetake == true
                select new FinalResultDTO
                {
                    Id = fr.Id,
                    StudentId = st.Id,
                    StudentName = st.FormalName,
                    StudentNumber = e.StudentNumber,
                    ClassId = fr.ClassId,
                    CourseId = cr.Id,
                    CourseName = cr.Name,
                    CourseCode = cr.Code,
                    GradePoint = fr.GradePoint,
                    IsResit = fr.IsResit,
                    IsRetake = fr.IsRetake,
                    Grade = fr.Grade
                })
                .ToListAsync();

            return results;
        }

        public async Task<IEnumerable<FinalResultDTO>> GetResitAndRetakeResultsBySemester(int semesterId)
        {
            using var db = _context.CreateDbContext();

            var results = await (
                from fr in db.FinalResults
                join st in db.Students on fr.StudentId equals st.Id
                join cl in db.Classes on fr.ClassId equals cl.Id
                join cr in db.Courses on cl.CourseId equals cr.Id
                join ec in db.EnrollmentClasses on new { fr.StudentId, fr.ClassId } equals new { ec.StudentId, ec.ClassId }
                join e in db.Enrollments on ec.EnrollmentId equals e.Id
                where (fr.IsResit == true || fr.IsRetake == true) && cl.SemesterId == semesterId
                select new FinalResultDTO
                {
                    Id = fr.Id,
                    StudentId = st.Id,
                    StudentName = st.FormalName,
                    StudentNumber = e.StudentNumber,
                    ClassId = fr.ClassId,
                    CourseId = cr.Id,
                    CourseName = cr.Name,
                    CourseCode = cr.Code,
                    GradePoint = fr.GradePoint,
                    IsResit = fr.IsResit,
                    IsRetake = fr.IsRetake,
                    Grade = fr.Grade
                })
                .ToListAsync();

            return results;
        }

        public async Task<IEnumerable<FinalResultDTO>> GetResitAndRetakeResultsByClass(int classId)
        {
            using var db = _context.CreateDbContext();

            var results = await (
                from fr in db.FinalResults
                join st in db.Students on fr.StudentId equals st.Id
                join cl in db.Classes on fr.ClassId equals cl.Id
                join cr in db.Courses on cl.CourseId equals cr.Id
                join ec in db.EnrollmentClasses on new { fr.StudentId, fr.ClassId } equals new { ec.StudentId, ec.ClassId }
                join e in db.Enrollments on ec.EnrollmentId equals e.Id
                where (fr.IsResit == true || fr.IsRetake == true) && fr.ClassId == classId
                select new FinalResultDTO
                {
                    Id = fr.Id,
                    StudentId = st.Id,
                    StudentName = st.FormalName,
                    StudentNumber = e.StudentNumber,
                    ClassId = fr.ClassId,
                    CourseId = cr.Id,
                    CourseName = cr.Name,
                    CourseCode = cr.Code,
                    GradePoint = fr.GradePoint,
                    IsResit = fr.IsResit,
                    IsRetake = fr.IsRetake,
                    Grade = fr.Grade
                })
                .ToListAsync();

            return results;
        }

        // Added: Filter by Programme
        public async Task<IEnumerable<FinalResultDTO>> GetResitAndRetakeResultsByProgramme(int programmeId)
        {
            using var db = _context.CreateDbContext();

            var results = await (
                from fr in db.FinalResults
                join st in db.Students on fr.StudentId equals st.Id
                join cl in db.Classes on fr.ClassId equals cl.Id
                join cr in db.Courses on cl.CourseId equals cr.Id
                join ec in db.EnrollmentClasses on new { fr.StudentId, fr.ClassId } equals new { ec.StudentId, ec.ClassId }
                join e in db.Enrollments on ec.EnrollmentId equals e.Id
                where (fr.IsResit == true || fr.IsRetake == true) && e.ProgrammeId == programmeId
                select new FinalResultDTO
                {
                    Id = fr.Id,
                    StudentId = st.Id,
                    StudentName = st.FormalName,
                    StudentNumber = e.StudentNumber,
                    ClassId = fr.ClassId,
                    CourseId = cr.Id,
                    CourseName = cr.Name,
                    CourseCode = cr.Code,
                    GradePoint = fr.GradePoint,
                    IsResit = fr.IsResit,
                    IsRetake = fr.IsRetake,
                    Grade = fr.Grade
                })
                .ToListAsync();

            return results;
        }

        // Combined Semester + Programme filter
        public async Task<IEnumerable<FinalResultDTO>> GetResitAndRetakeResultsBySemesterAndProgramme(int semesterId, int programmeId)
        {
            using var db = _context.CreateDbContext();

            var results = await (
                from fr in db.FinalResults
                join st in db.Students on fr.StudentId equals st.Id
                join cl in db.Classes on fr.ClassId equals cl.Id
                join cr in db.Courses on cl.CourseId equals cr.Id
                join ec in db.EnrollmentClasses on new { fr.StudentId, fr.ClassId } equals new { ec.StudentId, ec.ClassId }
                join e in db.Enrollments on ec.EnrollmentId equals e.Id
                where (fr.IsResit == true || fr.IsRetake == true)
                    && cl.SemesterId == semesterId
                    && e.ProgrammeId == programmeId
                select new FinalResultDTO
                {
                    Id = fr.Id,
                    StudentId = st.Id,
                    StudentName = st.FormalName,
                    StudentNumber = e.StudentNumber,
                    ClassId = fr.ClassId,
                    CourseId = cr.Id,
                    CourseName = cr.Name,
                    CourseCode = cr.Code,
                    GradePoint = fr.GradePoint,
                    IsResit = fr.IsResit,
                    IsRetake = fr.IsRetake,
                    Grade = fr.Grade
                })
                .ToListAsync();

            return results;
        }

        public async Task<Dictionary<int, int>> GetCourseAttemptCountsByClassId(int classId)
        {
            using var db = _context.CreateDbContext();

            // Get the courseId for this class
            var courseId = await db.Classes.Where(c => c.Id == classId).Select(c => c.CourseId).FirstOrDefaultAsync();

            // For each student in this class, count how many FinalResult records they have for the same courseId
            var counts = await (
                from fr in db.FinalResults
                join cl in db.Classes on fr.ClassId equals cl.Id
                where cl.CourseId == courseId
                      && db.FinalResults.Any(fr2 => fr2.ClassId == classId && fr2.StudentId == fr.StudentId)
                group fr by fr.StudentId into g
                select new { StudentId = g.Key, Count = g.Count() }
            ).ToDictionaryAsync(x => x.StudentId, x => x.Count);

            return counts;
        }
    }
}
