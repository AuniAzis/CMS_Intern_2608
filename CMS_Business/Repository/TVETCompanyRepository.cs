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
    public class TVETCompanyRepository : ITVETCompanyRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public TVETCompanyRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TVETCompanyDTO> Create(TVETCompanyDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<TVETCompanyDTO, TVETCompany>(objDTO);
                var addedObj = _db.TVETCompanies.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<TVETCompany, TVETCompanyDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETCompanies.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    EnsureNotABatch(obj);
                    _db.TVETCompanies.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<TVETCompanyDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETCompanies.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<TVETCompany, TVETCompanyDTO>(obj);
                }
                return new TVETCompanyDTO();
            }
        }

        public async Task<IEnumerable<TVETCompanyDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TVETCompanies.ToListAsync();
                return _mapper.Map<IEnumerable<TVETCompany>, IEnumerable<TVETCompanyDTO>>(data);
            }
        }

        public async Task<IEnumerable<TVETCompanyLookup>> GetLookUpCompanyTVET()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TVETCompanies.ToListAsync();
                var result = data.Select(d => new TVETCompanyLookup
                {
                    TVETCompanyId = d.Id,
                    Name = $"{d.Name} - {d.Shift} ({d.Batch})"
                });
                return result;
            }
        }

        public async Task<TVETCompanyDTO> Update(TVETCompanyDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TVETCompanies.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    EnsureNotABatch(objFromDb);
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Batch = objDTO.Batch;
                    objFromDb.Year = objDTO.Year;
                    objFromDb.Shift = objDTO.Shift;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                    _db.TVETCompanies.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<TVETCompany, TVETCompanyDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        // A batch of a TVET programme (ProgrammeId set: SKM, DKM or K-Youth) is changed only on SKM / DKM > Batch
        // (TVETBatchRepository), which keeps its generated name, its number per year and who may change it (since
        // 2026-12-15). This page (the TVET Company Partner List) keeps the older TVET cohorts, which have no programme.
        public const string BatchIsManagedElsewhere =
            "is a batch of a TVET programme. Change or retire it on SKM / DKM > Batch.";

        private static void EnsureNotABatch(TVETCompany company)
        {
            if (company.ProgrammeId != null)
            {
                throw new InvalidOperationException($"{company.Name} {BatchIsManagedElsewhere}");
            }
        }

        public async Task<TVETCompanyDTO> GetIdByName(string name)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETCompanies.FirstOrDefaultAsync(u => u.Name.ToLower() == name.ToLower());
                if (obj != null)
                {
                    return _mapper.Map<TVETCompany, TVETCompanyDTO>(obj);
                }
                return new TVETCompanyDTO();
            }
        }
    }
}
