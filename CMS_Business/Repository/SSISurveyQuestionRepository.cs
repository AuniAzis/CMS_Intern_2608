using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_DataAccess.Data;

namespace CMS_Business.Repository
{
    public class SSISurveyQuestionRepository : ISSISurveyQuestionRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        public SSISurveyQuestionRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SSISurveyQuestionDTO> Create(SSISurveyQuestionDTO dto)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = _mapper.Map<SSISurveyQuestionDTO, SSISurveyQuestion>(dto);
            _db.SSISurveyQuestions.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<SSISurveyQuestion, SSISurveyQuestionDTO>(entity);
        }

        public async Task<SSISurveyQuestionDTO> Update(SSISurveyQuestionDTO dto)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = await _db.SSISurveyQuestions.FindAsync(dto.Id);
            if (entity == null) return null;
            entity.Question = dto.Question;
            entity.SSISurveyId = dto.SSISurveyId;
            entity.SSICategoryId = dto.SSICategoryId;
            entity.UpdatedDate = dto.UpdatedDate ?? System.DateTime.UtcNow.AddHours(8);
            entity.UpdatedByUserId = dto.UpdatedByUserId;
            await _db.SaveChangesAsync();
            return _mapper.Map<SSISurveyQuestion, SSISurveyQuestionDTO>(entity);
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = await _db.SSISurveyQuestions.FindAsync(id);
            if (entity == null) return 0;
            _db.SSISurveyQuestions.Remove(entity);
            return await _db.SaveChangesAsync();
        }

        public async Task<SSISurveyQuestionDTO> AssignQuestionToSurvey(int questionId, int surveyId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            // Copy question text and category from SSIQuestions.
            var q = await _db.SSIQuestions.FirstOrDefaultAsync(x => x.Id == questionId);
            if (q == null) return null;
            var entity = new SSISurveyQuestion
            {
                SSISurveyId = surveyId,
                SSICategoryId = q.SSICategoryId,
                Question = q.Question
            };
            _db.SSISurveyQuestions.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<SSISurveyQuestion, SSISurveyQuestionDTO>(entity);
        }

        public async Task<SSISurveyQuestionDTO?> GetByQuestionId(int questionId)
        {
            // No longer applicable with removed foreign key.
            return null;
        }

        public async Task<IEnumerable<SSISurveyQuestionDTO>> GetBySurveyId(int surveyId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entities = await _db.SSISurveyQuestions.Where(x => x.SSISurveyId == surveyId).ToListAsync();
            return _mapper.Map<IEnumerable<SSISurveyQuestion>, IEnumerable<SSISurveyQuestionDTO>>(entities);
        }

        public async Task<bool> HasSurveyForCategory(int categoryId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            // Category tie is now stored on SSISurveyQuestions.
            return await _db.SSISurveyQuestions.AnyAsync(sq => sq.SSICategoryId == categoryId);
        }

        public async Task<IEnumerable<SSIQuestionDTO>> GetQuestionsForSurvey(int surveyId)
        {
            // Deprecated in decoupled model.
            return new List<SSIQuestionDTO>();
        }
    }
}
