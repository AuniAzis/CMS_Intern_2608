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
    public class AssessmentTypeRepository : IAssessmentTypeRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public AssessmentTypeRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<AssessmentTypeDTO> Create(AssessmentTypeDTO objDTO)
        {
            var obj = _mapper.Map<AssessmentTypeDTO, AssessmentType>(objDTO);
            var addedObj =  _db.AssessmentTypes.Add(obj);
            await _db.SaveChangesAsync();

           return _mapper.Map<AssessmentType, AssessmentTypeDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.AssessmentTypes.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
                _db.AssessmentTypes.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<AssessmentTypeDTO> Get(int id)
        {
            var obj = await _db.AssessmentTypes.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
               return _mapper.Map<AssessmentType, AssessmentTypeDTO>(obj);
            }
            return new AssessmentTypeDTO();
        }
        
        public async Task<AssessmentTypeDTO> GetByName(string assessmentId)
        {
            var obj = await _db.AssessmentTypes.FirstOrDefaultAsync(u => u.Name == assessmentId );
            if (obj!=null)
            {
               return _mapper.Map<AssessmentType, AssessmentTypeDTO>(obj);
            }
            return new AssessmentTypeDTO();
        }

        public async Task<IEnumerable<AssessmentTypeDTO>> GetAll()
        {
            var data = await _db.AssessmentTypes.ToListAsync();
            return _mapper.Map<IEnumerable<AssessmentType>, IEnumerable<AssessmentTypeDTO>>(data);
        }

        public async Task<IEnumerable<AssessmentTypeLookup>> GetLookup()
        {
            var data = await _db.AssessmentTypes.OrderBy(o => o.Name).ToListAsync();
            return _mapper.Map<IEnumerable<AssessmentType>, IEnumerable<AssessmentTypeLookup>>(data);
        }

        public async Task<AssessmentTypeDTO> Update(AssessmentTypeDTO objDTO)
        {
            var objFromDb = await _db.AssessmentTypes.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
            if (objFromDb!=null)
            {
                objFromDb.Name=objDTO.Name;
                
                _db.AssessmentTypes.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<AssessmentType, AssessmentTypeDTO>(objFromDb);
            }
            return objDTO;

        }
    }
}
