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
    public class EnrollmentClassRepository : IEnrollmentClassRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _db;

        public EnrollmentClassRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper,ISqlDataAccess db)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }

        public async Task<EnrollmentClassDTO> Create(EnrollmentClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<EnrollmentClassDTO, EnrollmentClass>(objDTO);
                var addedObj = _db.EnrollmentClasses.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<EnrollmentClass, EnrollmentClassDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.EnrollmentClasses.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.EnrollmentClasses.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
            }

        }

        public async Task<EnrollmentClassDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.EnrollmentClasses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<EnrollmentClass, EnrollmentClassDTO>(obj);
                }
                return new EnrollmentClassDTO();
            }
        }

        public async Task<IEnumerable<EnrollmentClassDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.EnrollmentClasses.ToListAsync();
                return _mapper.Map<IEnumerable<EnrollmentClass>, IEnumerable<EnrollmentClassDTO>>(data);
            }
        }

        //public async Task<IEnumerable<EnrollmentClassDTO>> GetAllEnrollmentByClassId(int classId)
        //{
        //    using ApplicationDbContext _db = _context.CreateDbContext();
        //    {
        //        var data = await _db.EnrollmentClasses.Where(x => x.ClassId == classId).ToListAsync();
        //        return _mapper.Map<IEnumerable<EnrollmentClass>, IEnumerable<EnrollmentClassDTO>>(data);
        //    }
        //}

        //public Task<IEnumerable<EnrollmentClassDTO>> GetAllEnrollmentByClassId(int classId) =>
        //    _db.LoadDataSQL<EnrollmentClassDTO>("select * from EnrollmentClasses join Enrollments on Enrollments.Id = EnrollmentClasses.EnrollmentId where EnrollmentClasses.ClassId =  "+ classId + " And Enrollments.Status in ('Active', 'Pending')");
        
        public Task<IEnumerable<EnrollmentClassDTO>> GetAllEnrollmentByClassId(int classId) =>
            _db.LoadDataSQL<EnrollmentClassDTO>("select EnrollmentClasses.Id, Enrollments.IntakeId, Enrollments.Id as EnrollmentId, EnrollmentClasses.ClassId, EnrollmentClasses.StudentId, EnrollmentClasses.SubGroup from EnrollmentClasses join Enrollments on Enrollments.Id = EnrollmentClasses.EnrollmentId where EnrollmentClasses.ClassId =  " + classId + " And Enrollments.Status in ('Active', 'Pending')");

        //public async Task<IEnumerable<EnrollmentClassDTO>> GetAllEnrollmentByStudentId(int studentId) 
        //{
        //    using ApplicationDbContext _db = _context.CreateDbContext();
        //    {
        //        var data = await _db.EnrollmentClasses.Where(x => x.StudentId == studentId).ToListAsync();
        //        return _mapper.Map<IEnumerable<EnrollmentClass>, IEnumerable<EnrollmentClassDTO>>(data);
        //    }
        //}

        public Task<IEnumerable<EnrollmentClassDTO>> GetAllEnrollmentByStudentId(int studentId) => _db.LoadDataSQL<EnrollmentClassDTO>("SELECT DISTINCT EC.Id, Cls.CourseId, cr.Name as CourseName, cr.Code as CourseCode, cr.CreditHour, cls.Id as ClassId, Cls.Name as ClassName, Cls.SemesterId, EC.IsTransfered, EC.IsRetakeClass FROM dbo.EnrollmentClasses EC INNER JOIN dbo.Classes Cls ON EC.ClassId = Cls.Id join dbo.Courses cr on Cls.CourseId = cr.Id WHERE EC.StudentId = " + studentId + " order by Cls.SemesterId");

        // Same as GetAllEnrollmentByStudentId, but excludes classes left behind on enrollments the student is no longer on
        // (e.g. an old programme's registrations after a "Change Program" that never got withdrawn).
        public Task<IEnumerable<EnrollmentClassDTO>> GetActiveEnrollmentByStudentId(int studentId) => _db.LoadDataSQL<EnrollmentClassDTO>("SELECT DISTINCT EC.Id, EC.EnrollmentId, Cls.CourseId, cr.Name as CourseName, cr.Code as CourseCode, cr.CreditHour, cls.Id as ClassId, Cls.Name as ClassName, Cls.SemesterId, EC.IsTransfered, EC.IsRetakeClass FROM dbo.EnrollmentClasses EC INNER JOIN dbo.Enrollments E ON EC.EnrollmentId = E.Id INNER JOIN dbo.Classes Cls ON EC.ClassId = Cls.Id join dbo.Courses cr on Cls.CourseId = cr.Id WHERE EC.StudentId = " + studentId + " AND E.Status IN ('Active', 'Pending') order by Cls.SemesterId");

        
        public async Task<IEnumerable<EnrollmentClassDTO>> GetAllEnrollmentByEnrollmentId(int enrollmentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.EnrollmentClasses.Where(x => x.EnrollmentId == enrollmentId).ToListAsync();
                return _mapper.Map<IEnumerable<EnrollmentClass>, IEnumerable<EnrollmentClassDTO>>(data);
            }
        }

        public async Task<EnrollmentClassDTO> Update(EnrollmentClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.EnrollmentClasses.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (obj != null)
                {
                    obj.IsTransfered = objDTO.IsTransfered;
                    obj.OldClassId = objDTO.OldClassId;
                    obj.IsRetakeClass = objDTO.IsRetakeClass;
                    obj.SubGroup = objDTO.SubGroup;
                    _db.EnrollmentClasses.Update(obj);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<EnrollmentClass, EnrollmentClassDTO>(obj);
                }
                return objDTO;
            }
        }

        //get by sem (PLO)
        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySem(int studentId, int semesterId) =>
            _db.LoadDataSQL<EnrollmentClassDTO>("SELECT distinct PRs.StudentId, COUR.Name as CourseName, fullmarks.result as TotalScore , gred.result as GradeObtain, gred.gradepoint as GradePointObtain, COUR.CreditHour, gred.gradepoint * COUR.CreditHour as GPxCH FROM Enrollments Enrol join EnrollmentClasses EC on Enrol.Id = ec.EnrollmentId join PloResults PRs on EC.StudentId = PRs.StudentId join dbo.Classes CLS on PRs.ClassId = CLS.Id join dbo.Courses COUR on CLS.CourseId = COUR.Id CROSS APPLY(SELECT 'TOT' as summary, iif(sum(pr.Result) is null, 0.00, sum(pr.Result)) as result FROM PloResults pr, PloCourses pc, PloTypes pt WHERE pc.CourseId = COUR.Id and pc.PLOTypeId = pt.Id and pr.PloCourseId = pc.Id and pc.Id IN( SELECT Id FROM PloCourses WHERE CourseId = COUR.Id) and pr.ClassId = CLS.Id and pr.StudentId = " + studentId + ")fullmarks CROSS APPLY( SELECT top 1 ge.Lettter as result, ge.GradePoint as gradepoint FROM dbo.GradeSchemes gs, dbo.GradeEntries ge, dbo.Courses sb, dbo.Classes cr, (SELECT iif(sum(ar.Result) is null, 0.00, sum(ar.Result)) as fullMarks FROM dbo.PloResults ar, PloCourses ac, PloTypes at WHERE ac.PloTypeId = at.id and ar.PloCourseId = ac.id and ac.Id IN( select Id from dbo.PloCourses where ClassId = CLS.Id) and ar.ClassId = CLS.Id and ar.StudentId = " + studentId + ") as res, (SELECT TOP 1 PERCENT LowerBoundry marks FROM dbo.GradeEntries ge WHERE GradeSchemeId = gradeschemeid ORDER BY LowerBoundry asc) pass WHERE gs.id = ge.GradeSchemeId and ge.GradeSchemeId = 1 and ge.LowerBoundry <= (iif(gs.AutoPassBoundry IS NOT NULL AND(res.fullMarks >= gs.AutoPassBoundry AND res.fullMarks < pass.marks), pass.marks, res.fullMarks))  and cr.id = CLS.Id and cr.CourseId = sb.id     ORDER BY ge.LowerBoundry desc) gred where PRs.ClassId = CLS.Id and PRs.StudentId = " + studentId + " and Enrol.SemesterId = " + semesterId + " GROUP BY PRs.Id, PRs.StudentId, fullmarks.result, gred.result, gred.gradepoint, COUR.Name, COUR.CreditHour");


        //get by sem (Assessment)
        //public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySemA(int studentId, int semesterId) =>
        //    _db.LoadDataSQL<EnrollmentClassDTO>("SELECT distinct PRs.StudentId, COUR.Name as CourseName, fullmarks.result as TotalScore , gred.result as GradeObtain, gred.gradepoint as GradePointObtain, COUR.CreditHour, gred.gradepoint * COUR.CreditHour as GPxCH FROM Enrollments Enrol join EnrollmentClasses EC on Enrol.Id = ec.EnrollmentId join AssessmentResults PRs on EC.StudentId = PRs.StudentId join dbo.Classes CLS on PRs.ClassId = CLS.Id join dbo.Courses COUR on CLS.CourseId = COUR.Id CROSS APPLY(SELECT 'TOT' as summary, iif(sum(pr.Result1st) is null, 0.00, sum(pr.Result1st)) as result FROM AssessmentResults pr, Assessments pc, AssessmentTypes pt, Classes cr WHERE pc.ClassId = CLS.Id and cr.CourseId = COUR.Id and pc.AssessmentTypeId = pt.Id and pr.AssessementId = pc.Id and pc.Id IN(SELECT Id FROM Assessments WHERE ClassId = CLS.Id) and pr.ClassId = CLS.Id and pr.StudentId = " + studentId + ")fullmarks CROSS APPLY(SELECT top 1 ge.Lettter as result, ge.GradePoint as gradepoint FROM dbo.GradeSchemes gs, dbo.GradeEntries ge, dbo.Courses sb, dbo.Classes cr, (SELECT iif(sum(ar.Result1st) is null, 0.00, sum(ar.Result1st)) as fullMarks FROM dbo.AssessmentResults ar, Assessments ac, AssessmentTypes at WHERE ac.AssessmentTypeId = at.id and ar.AssessementId = ac.id and ar.ClassId = CLS.Id and ar.StudentId = " + studentId + ") as res, (SELECT TOP 1 PERCENT LowerBoundry marks FROM dbo.GradeEntries ge WHERE GradeSchemeId = gradeschemeid ORDER BY LowerBoundry asc) pass WHERE gs.id = ge.GradeSchemeId and ge.GradeSchemeId = 2 and ge.LowerBoundry <= (iif(gs.AutoPassBoundry IS NOT NULL AND(res.fullMarks >= gs.AutoPassBoundry AND res.fullMarks<pass.marks), pass.marks, res.fullMarks))  and cr.id = CLS.Id and cr.CourseId = sb.id ORDER BY ge.LowerBoundry desc) gred where PRs.ClassId = CLS.Id and PRs.StudentId = " + studentId + " and Enrol.SemesterId = " + semesterId +" GROUP BY PRs.Id, PRs.StudentId, fullmarks.result, gred.result, gred.gradepoint, COUR.Name, COUR.CreditHour");


        //comment on 11/3 add round off to new code
        //public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySemA(int studentId, int semesterId) => 
        //    _db.LoadDataSQL<EnrollmentClassDTO>("SELECT distinct PRs.StudentId, COUR.Name as CourseName, fullmarks.result/2 as TotalScore , gred.result as GradeObtain, gred.gradepoint as GradePointObtain, COUR.CreditHour, gred.gradepoint * COUR.CreditHour as GPxCH FROM Enrollments Enrol join EnrollmentClasses EC on Enrol.Id = ec.EnrollmentId join AssessmentResults PRs on EC.StudentId = PRs.StudentId join dbo.Classes CLS on PRs.ClassId = CLS.Id join dbo.Courses COUR on CLS.CourseId = COUR.Id CROSS APPLY(SELECT 'TOT' as summary, iif(sum(pr.Result1st) is null, 0.00, sum(pr.Result1st)) as result FROM AssessmentResults pr, Assessments pc, AssessmentTypes pt, Classes cr WHERE cr.CourseId = COUR.Id and pc.AssessmentTypeId = pt.Id and pr.AssessementId = pc.Id and pc.Id IN(SELECT Id FROM Assessments WHERE ClassId = CLS.Id) and pr.ClassId = CLS.Id and pr.StudentId = " + studentId + ")fullmarks CROSS APPLY(SELECT top 1 ge.Lettter as result, ge.GradePoint as gradepoint FROM dbo.GradeSchemes gs, dbo.GradeEntries ge, dbo.Courses sb, dbo.Classes cr, (SELECT iif(sum(ar.Result1st) is null, 0.00, sum(ar.Result1st)) as fullMarks FROM dbo.AssessmentResults ar, Assessments ac, AssessmentTypes at WHERE ac.AssessmentTypeId = at.id and ar.AssessementId = ac.id and ar.ClassId = CLS.Id and ar.StudentId = " + studentId + ") as res, (SELECT TOP 1 PERCENT LowerBoundry marks FROM dbo.GradeEntries ge WHERE GradeSchemeId = gradeschemeid ORDER BY LowerBoundry asc) pass WHERE gs.id = ge.GradeSchemeId and ge.GradeSchemeId = 1 and ge.LowerBoundry <= (iif(gs.AutoPassBoundry IS NOT NULL AND(res.fullMarks >= gs.AutoPassBoundry AND res.fullMarks<pass.marks), pass.marks, res.fullMarks))  and cr.id = CLS.Id and cr.CourseId = sb.id ORDER BY ge.LowerBoundry desc) gred where PRs.ClassId = CLS.Id and PRs.StudentId = " + studentId + " and Enrol.SemesterId = " + semesterId +" GROUP BY PRs.Id, PRs.StudentId, fullmarks.result, gred.result, gred.gradepoint, COUR.Name, COUR.CreditHour");

        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySemv2(int studentId, int semesterId) =>
            _db.LoadDataSQL<EnrollmentClassDTO>("SELECT Distinct PRs.StudentId, COUR.Name AS CourseName, COUR.Code, PRs.FinalMarks, PRs.Grade AS GradeObtain, PRs.GradePoint AS GradePointObtain, COUR.CreditHour, PRs.GradePoint * COUR.CreditHour AS GPxCH, PRs.IsResit, PRs.IsRetake, CASE WHEN PRs.IsRetake = 1 THEN 'Retake' WHEN PRs.IsResit = 1 AND PRs.Grade = 'C-' THEN 'Resit' ELSE '' END AS Remarks FROM Enrollments Enrol JOIN EnrollmentClasses EC ON Enrol.Id = EC.EnrollmentId JOIN FinalResults PRs ON EC.StudentId = PRs.StudentId AND EC.ClassId = PRs.ClassId JOIN dbo.Classes CLS ON PRs.ClassId = CLS.Id JOIN dbo.Courses COUR ON CLS.CourseId = COUR.Id WHERE PRs.ClassId = CLS.Id AND PRs.StudentId = " + studentId + " AND CLS.SemesterId = " + semesterId + " GROUP BY PRs.Id, PRs.StudentId, PRs.FinalMarks, PRs.Grade, PRs.GradePoint, PRs.IsResit, PRs.IsRetake, COUR.Name, COUR.CreditHour, COUR.Code ");


        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySemv2(int studentId, int semesterId, int enrollmentId) =>
            _db.LoadDataSQL<EnrollmentClassDTO>("SELECT Distinct PRs.StudentId, COUR.Name AS CourseName, COUR.Code, PRs.FinalMarks, PRs.Grade AS GradeObtain, PRs.GradePoint AS GradePointObtain, COUR.CreditHour, PRs.GradePoint * COUR.CreditHour AS GPxCH, PRs.IsResit, PRs.IsRetake, EC.IsTransfered, CASE WHEN PRs.IsRetake = 1 THEN 'Retake' WHEN PRs.IsResit = 1 AND PRs.Grade = 'C-' THEN 'Resit' ELSE '' END AS Remarks FROM Enrollments Enrol JOIN EnrollmentClasses EC ON Enrol.Id = EC.EnrollmentId JOIN FinalResults PRs ON EC.StudentId = PRs.StudentId AND EC.ClassId = PRs.ClassId JOIN dbo.Classes CLS ON PRs.ClassId = CLS.Id JOIN dbo.Courses COUR ON CLS.CourseId = COUR.Id WHERE PRs.ClassId = CLS.Id AND PRs.StudentId = " + studentId + " AND CLS.SemesterId = " + semesterId + " AND EC.EnrollmentId = " + enrollmentId + " GROUP BY PRs.Id, PRs.StudentId, PRs.FinalMarks, PRs.Grade, PRs.GradePoint, PRs.IsResit, PRs.IsRetake, EC.IsTransfered, COUR.Name, COUR.CreditHour, COUR.Code ");


        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySemA(int studentId, int semesterId) =>
            _db.LoadDataSQL<EnrollmentClassDTO>("SELECT distinct PRs.StudentId, COUR.Name as CourseName, COUR.Code, CAST(fullmarks.result/2 AS decimal(5, 0)) as TotalScore , gred.result as GradeObtain, gred.gradepoint as GradePointObtain, COUR.CreditHour, gred.gradepoint * COUR.CreditHour as GPxCH FROM Enrollments Enrol join EnrollmentClasses EC on Enrol.Id = ec.EnrollmentId join AssessmentResults PRs on EC.StudentId = PRs.StudentId join dbo.Classes CLS on PRs.ClassId = CLS.Id join dbo.Courses COUR on CLS.CourseId = COUR.Id CROSS APPLY(SELECT 'TOT' as summary, iif(sum(pr.Result1st) is null, 0.00, sum(pr.Result1st)) as result FROM AssessmentResults pr, Assessments pc, AssessmentTypes pt, Classes cr WHERE cr.CourseId = COUR.Id and pc.AssessmentTypeId = pt.Id and pr.AssessementId = pc.Id and pc.Id IN(SELECT Id FROM Assessments WHERE ClassId = CLS.Id) and pr.ClassId = CLS.Id and pr.StudentId = " + studentId + ")fullmarks CROSS APPLY(SELECT top 1 ge.Lettter as result, ge.GradePoint as gradepoint FROM dbo.GradeSchemes gs, dbo.GradeEntries ge, dbo.Courses sb, dbo.Classes cr, (SELECT iif(sum(ar.Result1st) is null, 0.00, sum(ar.Result1st)) as fullMarks FROM dbo.AssessmentResults ar, Assessments ac, AssessmentTypes at WHERE ac.AssessmentTypeId = at.id and ar.AssessementId = ac.id and ar.ClassId = CLS.Id and ar.StudentId = " + studentId + ") as res, (SELECT TOP 1 PERCENT LowerBoundry marks FROM dbo.GradeEntries ge WHERE GradeSchemeId = gradeschemeid ORDER BY LowerBoundry asc) pass WHERE gs.id = ge.GradeSchemeId and ge.GradeSchemeId = 1 and ge.LowerBoundry <= (iif(gs.AutoPassBoundry IS NOT NULL AND(res.fullMarks >= gs.AutoPassBoundry AND res.fullMarks<pass.marks), pass.marks, res.fullMarks))  and cr.id = CLS.Id and cr.CourseId = sb.id ORDER BY ge.LowerBoundry desc) gred where PRs.ClassId = CLS.Id and PRs.StudentId = " + studentId + " and Enrol.SemesterId = " + semesterId +" GROUP BY PRs.Id, PRs.StudentId, fullmarks.result, gred.result, gred.gradepoint, COUR.Name, COUR.CreditHour");

        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultByCumulativeSemester(int studentId, int semesterId) =>
            _db.LoadDataSQL<EnrollmentClassDTO>("SELECT distinct PRs.StudentId, COUR.Name as CourseName, CAST(fullmarks.result/2 AS decimal(5, 0)) as TotalScore , gred.result as GradeObtain, gred.gradepoint as GradePointObtain, COUR.CreditHour, gred.gradepoint * COUR.CreditHour as GPxCH FROM Enrollments Enrol join EnrollmentClasses EC on Enrol.Id = ec.EnrollmentId join AssessmentResults PRs on EC.StudentId = PRs.StudentId join dbo.Classes CLS on PRs.ClassId = CLS.Id join dbo.Courses COUR on CLS.CourseId = COUR.Id CROSS APPLY(SELECT 'TOT' as summary, CAST(ISNULL(sum(pr.Result1st), 0.00) AS decimal(5, 0)) AS result FROM AssessmentResults pr, Assessments pc, AssessmentTypes pt, Classes cr WHERE cr.CourseId = COUR.Id and pc.AssessmentTypeId = pt.Id and pr.AssessementId = pc.Id and pc.Id IN(SELECT Id FROM Assessments WHERE ClassId = CLS.Id) and pr.ClassId = CLS.Id and pr.StudentId = " + studentId + ")fullmarks CROSS APPLY(SELECT top 1 ge.Lettter as result, ge.GradePoint as gradepoint FROM dbo.GradeSchemes gs, dbo.GradeEntries ge, dbo.Courses sb, dbo.Classes cr, (SELECT ISNULL(CAST(sum(ar.Result1st) AS decimal(5, 0)), 0.00) AS fullMarks FROM dbo.AssessmentResults ar, Assessments ac, AssessmentTypes at WHERE ac.AssessmentTypeId = at.id and ar.AssessementId = ac.id and ar.ClassId = CLS.Id and ar.StudentId = " + studentId + ") as res, (SELECT TOP 1 PERCENT LowerBoundry marks FROM dbo.GradeEntries ge WHERE GradeSchemeId = gradeschemeid ORDER BY LowerBoundry asc) pass WHERE gs.id = ge.GradeSchemeId and ge.GradeSchemeId = 1 and ge.LowerBoundry <= (iif(gs.AutoPassBoundry IS NOT NULL AND(res.fullMarks >= gs.AutoPassBoundry AND res.fullMarks<pass.marks), pass.marks, res.fullMarks))  and cr.id = CLS.Id and cr.CourseId = sb.id ORDER BY ge.LowerBoundry desc) gred where PRs.ClassId = CLS.Id and PRs.StudentId = " + studentId + " and CLS.SemesterId <= " + semesterId +" GROUP BY PRs.Id, PRs.StudentId, fullmarks.result, gred.result, gred.gradepoint, COUR.Name, COUR.CreditHour");

        //public Task<IEnumerable<EnrollmentClassDTO>> GetUnenrollStudent(int classId) =>
        //    _db.LoadDataSQL<EnrollmentClassDTO>("SELECT ec.Id, ec.StudentId FROM EnrollmentClasses ec LEFT JOIN AssessmentResults ar ON ec.StudentId = ar.StudentId AND ec.CLassId = ar.CLassId WHERE ar.AssessementId IS NULL AND ec.ClassId = " + classId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetUnenrollStudent(int classId) =>
            _db.LoadDataSQL<EnrollmentClassDTO>("SELECT ec.Id, ec.StudentId FROM EnrollmentClasses ec join Enrollments e on e.StudentId = ec.StudentId LEFT JOIN AssessmentResults ar ON ec.StudentId = ar.StudentId AND ec.CLassId = ar.CLassId WHERE ar.AssessementId IS NULL AND ec.ClassId = " + classId + "and e.Status IN ('Active', 'Pending')");

        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentEnrolledSemester(int semesterId)=>
        _db.LoadDataSQL<EnrollmentClassDTO>("select DISTINCT EnrollmentClasses.StudentId, EnrollmentClasses.EnrollmentId from EnrollmentClasses join Classes as CL on CL.Id = EnrollmentClasses.ClassId where CL.SemesterId = "+ semesterId);
        
        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentEnrolledSemesterProgramme(int semesterId, int programmeId)=>
        _db.LoadDataSQL<EnrollmentClassDTO>("SELECT DISTINCT EnrollmentClasses.StudentId,     EnrollmentClasses.EnrollmentId,    Enrollments.ProgrammeId FROM    EnrollmentClasses JOIN Classes AS CL ON CL.Id = EnrollmentClasses.ClassId JOIN    Enrollments ON Enrollments.Id = EnrollmentClasses.EnrollmentId WHERE    CL.SemesterId = "+ semesterId + " and Enrollments.ProgrammeId = "+ programmeId);

        public async Task<EnrollmentClassDTO> GetStudentEnrolledClass(int classId, int enrollmentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.EnrollmentClasses.FirstOrDefaultAsync(u => u.ClassId == classId && u.EnrollmentId == enrollmentId);
                if (obj != null)
                {
                    return _mapper.Map<EnrollmentClass, EnrollmentClassDTO>(obj);
                }
                return new EnrollmentClassDTO();
            }
        }

        public async Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySemv3(int studentId, int semesterId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();

            var results = await (
                from prs in _db.FinalResults
                join cls in _db.Classes on prs.ClassId equals cls.Id
                join cour in _db.Courses on cls.CourseId equals cour.Id
                where prs.StudentId == studentId && cls.SemesterId == semesterId
                select new EnrollmentClassDTO
                {
                    StudentId = prs.StudentId,
                    CourseName = cour.Name,
                    Code = cour.Code,
                    FinalMarks = prs.FinalMarks,
                    GradeObtain = prs.Grade,
                    GradePointObtain = prs.GradePoint,
                    CreditHour = cour.CreditHour,
                    GPxCH = prs.GradePoint * cour.CreditHour,
                    IsResit = prs.IsResit,
                    IsRetake = prs.IsRetake,
                    Remarks = prs.IsResit && prs.Grade == "C-" ? "Resit"
                             : prs.IsRetake ? "Retake"
                             : ""
                })
                .Distinct()
                .ToListAsync();

            return results;
        }

    }
}
