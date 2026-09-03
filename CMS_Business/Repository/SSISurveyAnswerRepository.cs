using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_DataAccess.Data;
using Microsoft.Data.SqlClient;

namespace CMS_Business.Repository
{
    public class SSISurveyAnswerRepository : ISSISurveyAnswerRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        public SSISurveyAnswerRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SSISurveyAnswerDTO> Create(SSISurveyAnswerDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = _mapper.Map<SSISurveyAnswerDTO, SSISurveyAnswer>(objDTO);
            _db.SSISurveyAnswers.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<SSISurveyAnswer, SSISurveyAnswerDTO>(entity);
        }

        public async Task<IEnumerable<SSISurveyAnswerDTO>> GetBySurveyStudent(int surveyId, int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var answers = await _db.SSISurveyAnswers.Where(x => x.SSISurveyId == surveyId && x.StudentId == studentId).ToListAsync();
            return _mapper.Map<IEnumerable<SSISurveyAnswer>, IEnumerable<SSISurveyAnswerDTO>>(answers);
        }

        public async Task<IEnumerable<SSISurveyAnswerDTO>> GetBySurveyClassLecturer(int surveyId, int classId, string lecturerId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var answers = await _db.SSISurveyAnswers.Where(x => x.SSISurveyId == surveyId && x.ClassId == classId && x.LecturerId.ToString() == lecturerId).ToListAsync();
            return _mapper.Map<IEnumerable<SSISurveyAnswer>, IEnumerable<SSISurveyAnswerDTO>>(answers);
        }

        public async Task<bool> HasAnswersForQuestion(int questionId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            try
            {
                return await _db.SSISurveyAnswers.AnyAsync(a => a.SSIQuestionId == questionId);
            }
            catch (SqlException)
            {
                // Table may not exist yet; treat as no answers to avoid blocking delete
                return false;
            }
        }
    }
}
