using CMS_DataAccess.Data;
using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class SSISurveyStudentRepository : ISSISurveyStudentRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        public SSISurveyStudentRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<SSISurveyStudentDTO> Create(SSISurveyStudentDTO objDTO)
        {
            var entity = _mapper.Map<SSISurveyStudentDTO, SSISurveyStudent>(objDTO);
            _db.SSISurveyStudents.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<SSISurveyStudent, SSISurveyStudentDTO>(entity);
        }

        public async Task<IEnumerable<SSISurveyStudentDTO>> GetBySurvey(int surveyId)
        {
            var students = await _db.SSISurveyStudents.Where(x => x.SSISurveyId == surveyId).ToListAsync();
            return _mapper.Map<IEnumerable<SSISurveyStudent>, IEnumerable<SSISurveyStudentDTO>>(students);
        }

        public async Task<IEnumerable<SSISurveyStudentDTO>> GetByStudent(int studentId)
        {
            var students = await _db.SSISurveyStudents.Where(x => x.StudentId == studentId).ToListAsync();
            return _mapper.Map<IEnumerable<SSISurveyStudent>, IEnumerable<SSISurveyStudentDTO>>(students);
        }
    }
}
