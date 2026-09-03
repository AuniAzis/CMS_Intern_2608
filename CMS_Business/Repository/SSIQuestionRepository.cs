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
    public class SSIQuestionRepository : ISSIQuestionRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        public SSIQuestionRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<SSIQuestionDTO> Create(SSIQuestionDTO objDTO)
        {
            var entity = _mapper.Map<SSIQuestionDTO, SSIQuestion>(objDTO);
            _db.SSIQuestions.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<SSIQuestion, SSIQuestionDTO>(entity);
        }

        public async Task<SSIQuestionDTO> Update(SSIQuestionDTO objDTO)
        {
            var entity = await _db.SSIQuestions.FindAsync(objDTO.Id);
            if (entity == null) return null;
            entity.SSICategoryId = objDTO.SSICategoryId;
            entity.Question = objDTO.Question;
            entity.IsActive = objDTO.IsActive;
            entity.UpdatedDate = objDTO.UpdatedDate ?? System.DateTime.UtcNow.AddHours(8);
            entity.UpdatedByUserId = objDTO.UpdatedByUserId;
            await _db.SaveChangesAsync();
            return _mapper.Map<SSIQuestion, SSIQuestionDTO>(entity);
        }

        public async Task<int> Delete(int id)
        {
            var entity = await _db.SSIQuestions.FindAsync(id);
            if (entity == null) return 0;
            _db.SSIQuestions.Remove(entity);
            return await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<SSIQuestionDTO>> GetAll()
        {
            var questions = await _db.SSIQuestions.ToListAsync();
            return _mapper.Map<IEnumerable<SSIQuestion>, IEnumerable<SSIQuestionDTO>>(questions);
        }

        public async Task<SSIQuestionDTO> Get(int id)
        {
            var entity = await _db.SSIQuestions.FindAsync(id);
            return _mapper.Map<SSIQuestion, SSIQuestionDTO>(entity);
        }
    }
}
