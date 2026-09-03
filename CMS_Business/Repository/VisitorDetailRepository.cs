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
    public class VisitorDetailRepository : IVisitorDetailRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _sql;

        public VisitorDetailRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, ISqlDataAccess sql)
        {
            _context = context;
            _mapper = mapper;
            _sql = sql;
        }

        public async Task<VisitorDetailDTO> Create(VisitorDetailDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<VisitorDetailDTO, VisitorDetail>(objDTO);
                var addedObj = _db.VisitorDetails.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<VisitorDetail, VisitorDetailDTO>(addedObj.Entity);
            }
        }

        public Task<int> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<VisitorDetailDTO> Get(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<VisitorDetailDTO>> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<VisitorDetailDTO>> GetAllByEventId(int evntId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.VisitorDetails.Where(p => p.VisitorEventId == evntId).ToListAsync();
                return _mapper.Map<IEnumerable<VisitorDetail>, IEnumerable<VisitorDetailDTO>>(data);
            }
        }

        public async Task<VisitorDetailDTO> Update(VisitorDetailDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.VisitorDetails.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Identity = objDTO.Identity;
                    objFromDb.Company = objDTO.Company;
                    objFromDb.Email = objDTO.Email;
                    objFromDb.CarPlate = objDTO.CarPlate;
                    objFromDb.Remark = objDTO.Remark;

                    _db.VisitorDetails.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<VisitorDetail, VisitorDetailDTO>(objFromDb);
                }
            }
            return objDTO;
        }
    }
}
