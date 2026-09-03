using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class IntakeRepository : IIntakeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public IntakeRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IntakeDTO> Create(IntakeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = _mapper.Map<IntakeDTO, Intake>(objDTO);
            var addeddObj = _db.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<Intake, IntakeDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.Intakes.FirstOrDefaultAsync(u => u.Id==id);
            if (obj != null)
            {
                _db.Intakes.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<IntakeDTO> GetById(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.Intakes.FirstOrDefaultAsync(u => u.Id == id);
            if(obj != null)
            {
                return _mapper.Map<Intake, IntakeDTO>(obj);
            }
            return new IntakeDTO();
        }

        public async Task<IEnumerable<IntakeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Intakes.ToListAsync();
            return _mapper.Map<IEnumerable<Intake>, IEnumerable<IntakeDTO>>(data);
        }

        public async Task<IEnumerable<IntakeLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Intakes.OrderBy(o => o.Code).ToListAsync();
            return _mapper.Map<IEnumerable<Intake>, IEnumerable<IntakeLookup>>(data);
        }

        //public async Task<IEnumerable<IntakeLookup>> GetLookupWithSemesterID(int? semesterId)
        //{

        //        var data = await _db.Intakes.OrderBy(o => o.Name).Where(x => x.semesterId == semesterId).ToListAsync();
        //        return _mapper.Map<IEnumerable<Intake>, IEnumerable<IntakeLookup>>(data);

        //}

        public async Task<IntakeDTO> Update(IntakeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var objFromDb = await _db.Intakes.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.Name = objDTO.Name;
                objFromDb.Code = objDTO.Code;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;

                _db.Intakes.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<Intake, IntakeDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
