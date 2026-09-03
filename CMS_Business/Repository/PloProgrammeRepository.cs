using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Dapper.DataDataAccess;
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
    public class PloProgrammeRepository : IPloProgrammeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;

        public PloProgrammeRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }
        public async Task<PloProgrammeDTO> Create(PloProgrammeDTO objDTO)
        {
            var obj = _mapper.Map<PloProgrammeDTO, PloProgramme>(objDTO);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.PloProgrammes.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<PloProgramme, PloProgrammeDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.PloProgrammes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.PloProgrammes.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<PloProgrammeDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {

                var obj = await _db.PloProgrammes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<PloProgramme, PloProgrammeDTO>(obj);
                }
                return new PloProgrammeDTO();
            }
        }

        public async Task<IEnumerable<PloProgrammeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.PloProgrammes.ToListAsync();
                return _mapper.Map<IEnumerable<PloProgramme>, IEnumerable<PloProgrammeDTO>>(data);
            }
        }

        public async Task<IEnumerable<PloProgrammeDTO>> GetAllByProgrammeId(int programmeid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.PloProgrammes.Where(x => x.ProgrammeId == programmeid).ToListAsync();
                return _mapper.Map<IEnumerable<PloProgramme>, IEnumerable<PloProgrammeDTO>>(data);
            }
        }

        public Task<IEnumerable<PloProgrammeLookup>> GetLookupByProgId(int progid) =>
            _db.LoadDataSQL<PloProgrammeLookup>("select dbo.PloProgrammes.Id as PloProgrammeId, dbo.PloTypes.Code as PloCode from dbo.PloProgrammes join dbo.PloTypes on dbo.PloProgrammes.PLOTypeId = dbo.PloTypes.Id where ProgrammeId = " + progid);

        public async Task<PloProgrammeDTO> Update(PloProgrammeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.PloProgrammes.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.PLOTypeId = objDTO.PloTypeId;
                    objFromDb.ProgrammeId = objDTO.ProgrammeId;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.PloProgrammes.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<PloProgramme, PloProgrammeDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
