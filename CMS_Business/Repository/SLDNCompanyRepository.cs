using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Data;
using CMS_DataAccess;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace CMS_Business.Repository
{
    public class SLDNCompanyRepository : ISLDNCompanyRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public SLDNCompanyRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SLDNCompanyDTO> Create(SLDNCompanyDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<SLDNCompanyDTO, SLDNCompany>(objDTO);
                var addedObj = _db.SLDNCompanies.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<SLDNCompany, SLDNCompanyDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNCompanies.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.SLDNCompanies.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<SLDNCompanyDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNCompanies.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<SLDNCompany, SLDNCompanyDTO>(obj);
                }
                return new SLDNCompanyDTO();
            }
        }

        public async Task<IEnumerable<SLDNCompanyDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SLDNCompanies.ToListAsync();
                return _mapper.Map<IEnumerable<SLDNCompany>, IEnumerable<SLDNCompanyDTO>>(data);
            }
        }

        public async Task<IEnumerable<SLDNCompanyLookup>> GetLookUpCompanySLDN()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SLDNCompanies.ToListAsync();
                var result = data.Select(d => new SLDNCompanyLookup
                {
                    SLDNCompanyId = d.Id,
                    Name = $"{d.Name} - {d.Shift} ({d.Batch})"
                });
                return result;
            }
        }

        public async Task<SLDNCompanyDTO> Update(SLDNCompanyDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.SLDNCompanies.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Batch = objDTO.Batch;
                    objFromDb.Year = objDTO.Year;
                    objFromDb.Shift = objDTO.Shift;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                    _db.SLDNCompanies.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<SLDNCompany, SLDNCompanyDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<SLDNCompanyDTO> GetIdByName(string name)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNCompanies.FirstOrDefaultAsync(u => u.Name.ToLower() == name.ToLower());
                if (obj != null)
                {
                    return _mapper.Map<SLDNCompany, SLDNCompanyDTO>(obj);
                }
                return new SLDNCompanyDTO();
            }
        }
    }
}
