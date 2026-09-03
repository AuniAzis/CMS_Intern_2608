using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class AssessmentRepository : IAssessmentRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public AssessmentRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<AssessmentDTO> Create(AssessmentDTO objDTO)
        {
            var obj = _mapper.Map<AssessmentDTO, Assessment>(objDTO);
           var addedObj =  _db.Assessments.Add(obj);
            await _db.SaveChangesAsync();

           return _mapper.Map<Assessment, AssessmentDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.Assessments.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
                _db.Assessments.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<AssessmentDTO> Get(int id)
        {
            var obj = await _db.Assessments.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
               return _mapper.Map<Assessment, AssessmentDTO>(obj);
            }
            return new AssessmentDTO();
        }
        
        public async Task<AssessmentDTO> GetByAssessmentTypeClass(int assessmentTypeId, int classId)
        {
            var obj = await _db.Assessments.FirstOrDefaultAsync(u => u.AssessmentTypeId==assessmentTypeId && u.ClassId == classId);
            if (obj!=null)
            {
               return _mapper.Map<Assessment, AssessmentDTO>(obj);
            }
            return new AssessmentDTO();
        }

        public async Task<IEnumerable<AssessmentDTO>> GetAll()
        {
            var data = await _db.Assessments.ToListAsync();
            return _mapper.Map<IEnumerable<Assessment>, IEnumerable<AssessmentDTO>>(data);
        }
        
        public async Task<IEnumerable<AssessmentDTO>> GetAllByClassId(int classid)
        {
            var data = await _db.Assessments.Where(x => x.ClassId == classid).ToListAsync();
            return _mapper.Map<IEnumerable<Assessment>, IEnumerable<AssessmentDTO>>(data);
        }

        public async Task<IEnumerable<AssessmentDTO>> GetAllByCourseId(int courseid)
        {
            var data = await _db.Assessments.Where(x => x.CourseId == courseid).ToListAsync();
            return _mapper.Map<IEnumerable<Assessment>, IEnumerable<AssessmentDTO>>(data);
        }
        
        public async Task<IEnumerable<AssessmentDTO>> GetAllByCourseIdClassId(int courseid, int classid)
        {
            var data = await _db.Assessments.Where(x => x.CourseId == courseid && x.ClassId == classid).ToListAsync();
            return _mapper.Map<IEnumerable<Assessment>, IEnumerable<AssessmentDTO>>(data);
        }

        public async Task<AssessmentDTO> Update(AssessmentDTO objDTO)
        {
            var objFromDb = await _db.Assessments.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
            if (objFromDb!=null)
            {
                objFromDb.Name=objDTO.Name;
                objFromDb.CourseId = objDTO.CourseId;
                objFromDb.Label = objDTO.Label;
                objFromDb.Score = objDTO.Score;
                objFromDb.ScoreOf100 = objDTO.ScoreOf100;
                objFromDb.AssessmentTypeId = objDTO.AssessmentTypeId;
                objFromDb.CloTypeId = objDTO.CloTypeId;
                objFromDb.PloTypeId = objDTO.PloTypeId;
                objFromDb.IsFinalExam = objDTO.IsFinalExam;
                objFromDb.IsAllowResit = objDTO.IsAllowResit;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                _db.Assessments.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<Assessment, AssessmentDTO>(objFromDb);
            }
            return objDTO;

        }
    }
}
