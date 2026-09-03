using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Dapper.DataDataAccess;
using CMS_DataAccess.Data;
using CMS_DataAccess;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Stripe;

namespace CMS_Business.Repository
{
    public class PloResultRepository : IPloResultRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;

        public PloResultRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }

        public async Task<PloResultDTO> Create(PloResultDTO objDTO)
        {
            var obj = _mapper.Map<PloResultDTO, PloResult>(objDTO);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.PloResults.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<PloResult, PloResultDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.PloResults.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.PloResults.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<PloResultDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {

                var obj = await _db.PloResults.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<PloResult, PloResultDTO>(obj);
                }
                return new PloResultDTO();
            }
        }

        public async Task<IEnumerable<PloResultDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.PloResults.ToListAsync();
                return _mapper.Map<IEnumerable<PloResult>, IEnumerable<PloResultDTO>>(data);
            }
        }

        public Task<IEnumerable<PloResultDTO>> GetAllByClassStudentId(int classid, int studentid) =>
            _db.LoadDataSQL<PloResultDTO>("SELECT dbo.PloResults.Id, dbo.PloResults.PloCourseId, dbo.PloTypes.Name as PloTypeName, dbo.PloTypes.Code as PloCode, dbo.PloCourses.Weightage as Percentage, dbo.PloResults.StudentId, dbo.PloResults.ClassId, dbo.PloResults.Score, dbo.PloResults.Result FROM dbo.PloResults join dbo.PloCourses on dbo.PloResults.PloCourseId = dbo.PloCourses.Id join dbo.PloTypes on dbo.PloCourses.PLOTypeId = dbo.PloTypes.Id where dbo.PloResults.ClassId = " + classid + " AND dbo.PloResults.StudentId = "+ studentid +" ORDER BY dbo.PloTypes.Id" );

        public Task<IEnumerable<PloResultDTO>> GetAllWithFullScoreWithClassId(int classid, int courseid, int gradeschemeid) =>
        _db.LoadDataSQL<PloResultDTO>("SELECT PRs.Id, PRs.StudentId, fullmarks.result as TotalScore , gred.result as GradeObtain, gred.gradepoint as GradePointObtain FROM PloResults PRs CROSS APPLY(SELECT 'TOT' as summary, iif(sum(pr.Result) is null, 0.00, sum(pr.Result)) as result FROM PloResults pr, PloCourses pc, PloTypes pt WHERE pc.CourseId = " + courseid+" and pc.PLOTypeId = pt.Id and pr.PloCourseId = pc.Id and pc.Id IN(SELECT Id FROM PloCourses WHERE CourseId = "+courseid+") and pr.ClassId = "+classid+" and pr.StudentId = PRs.StudentId)fullmarks CROSS APPLY(SELECT top 1 ge.Lettter as result, ge.GradePoint as gradepoint FROM dbo.GradeSchemes gs, dbo.GradeEntries ge, dbo.Courses sb, dbo.Classes cr, (SELECT iif(sum(ar.Result) is null, 0.00, sum(ar.Result)) as fullMarks FROM dbo.PloResults ar, dbo.PloCourses ac, dbo.PloTypes at WHERE ac.PloTypeId = at.id and ar.PloCourseId = ac.id and ac.Id IN(select Id from dbo.PloCourses where ClassId = "+classid+") and ar.ClassId = "+classid+" and ar.StudentId = PRs.StudentId) as res, (SELECT TOP 1 PERCENT LowerBoundry marks FROM dbo.GradeEntries ge WHERE GradeSchemeId = gradeschemeid ORDER BY LowerBoundry asc) pass WHERE gs.id=ge.GradeSchemeId and ge.GradeSchemeId="+gradeschemeid+" and ge.LowerBoundry<=(iif(gs.AutoPassBoundry IS NOT NULL AND (res.fullMarks>=gs.AutoPassBoundry AND res.fullMarks<pass.marks), pass.marks, res.fullMarks))  and cr.id = "+classid+" and cr.CourseId = sb.id ORDER BY ge.LowerBoundry desc) gred where PRs.ClassId = "+classid+" GROUP BY PRs.Id, PRs.StudentId, fullmarks.result, gred.result, gred.gradepoint");
        
        //public Task<IEnumerable<PloResultDTO>> GetAllWithFullScoreWithClassId(int classid, int courseid, int gradeschemeid) =>
        //_db.LoadDataSQL<PloResultDTO>("SELECT PRs.Id, PRs.StudentId, fullmarks.result as TotalScore FROM PloResults PRs CROSS APPLY(SELECT 'TOT' as summary, " +
        //        "iif(sum(pr.Result) is null, 0.00, sum(pr.Result)) as result FROM PloResults pr, PloCourses pc, PloTypes pt WHERE pc.CourseId =" + courseid +" " +
        //        "and pc.PLOTypeId = pt.Id and pr.PloCourseId = pc.Id and pc.Id IN (SELECT Id FROM PloCourses WHERE CourseId =" + courseid + ") and " +
        //        "pr.ClassId =" + classid +" and pr.StudentId = PRs.StudentId)fullmarks where PRs.ClassId =" + classid +" GROUP BY PRs.Id, PRs.StudentId, fullmarks.result");

        public async Task<PloResultDTO> Update(PloResultDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.PloResults.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.ClassId = objDTO.ClassId;
                    objFromDb.PloCourseId = objDTO.PloCourseId;
                    objFromDb.Score = objDTO.Score;
                    objFromDb.Result = objDTO.Result;
                    objFromDb.StudentId = objDTO.StudentId;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.PloResults.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<PloResult, PloResultDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
