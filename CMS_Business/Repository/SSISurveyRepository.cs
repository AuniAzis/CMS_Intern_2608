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
    public class SSISurveyRepository : ISSISurveyRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        public SSISurveyRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SSISurveyDTO> Create(SSISurveyDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = _mapper.Map<SSISurveyDTO, SSISurvey>(objDTO);
            _db.SSISurveys.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<SSISurvey, SSISurveyDTO>(entity);
        }

        public async Task<SSISurveyDTO> Update(SSISurveyDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = await _db.SSISurveys.FindAsync(objDTO.Id);
            if (entity == null) return null;
            entity.SemId = objDTO.SemId;
            entity.Title = objDTO.Title;
            entity.DateStart = objDTO.DateStart;
            entity.DateEnd = objDTO.DateEnd;
            entity.UpdatedDate = objDTO.UpdatedDate ?? System.DateTime.UtcNow.AddHours(8);
            entity.UpdatedByUserId = objDTO.UpdatedByUserId;
            await _db.SaveChangesAsync();
            return _mapper.Map<SSISurvey, SSISurveyDTO>(entity);
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = await _db.SSISurveys.FindAsync(id);
            if (entity == null) return 0;
            _db.SSISurveys.Remove(entity);
            return await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<SSISurveyDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var surveys = await _db.SSISurveys.ToListAsync();
            return _mapper.Map<IEnumerable<SSISurvey>, IEnumerable<SSISurveyDTO>>(surveys);
        }

        public async Task<SSISurveyDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = await _db.SSISurveys.FindAsync(id);
            return _mapper.Map<SSISurvey, SSISurveyDTO>(entity);
        }
    }
}
