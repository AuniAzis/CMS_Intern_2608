using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;

namespace CMS_Business.Repository
{
    public class ExamTypeRepository : IExamTypeRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public ExamTypeRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<ExamTypeDTO> Create(ExamTypeDTO objDTO)
        {
            var obj = _mapper.Map<ExamTypeDTO, ExamType>(objDTO);
            var addedObj = _db.ExamTypes.Add(obj);
            await _db.SaveChangesAsync();

            return _mapper.Map<ExamType, ExamTypeDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.ExamTypes.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.ExamTypes.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<IEnumerable<ExamTypeDTO>> GetAll()
        {
            var data = await _db.ExamTypes.ToListAsync();
            return _mapper.Map<IEnumerable<ExamType>, IEnumerable<ExamTypeDTO>>(data);
        }

        public async Task<IEnumerable<ExamTypeLookup>> GetLookup()
        {
            var data = await _db.ExamTypes.OrderBy(x => x.Name).ToListAsync();
            return _mapper.Map<IEnumerable<ExamType>, IEnumerable<ExamTypeLookup>>(data);
        }

        public async Task<ExamTypeDTO> Update(ExamTypeDTO objDTO)
        {
            var objFromDb = await _db.ExamTypes.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.Name = objDTO.Name;
                objFromDb.Code = objDTO.Code;
                _db.ExamTypes.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<ExamType, ExamTypeDTO>(objFromDb);
            }
            return objDTO;

        }
    }
}
