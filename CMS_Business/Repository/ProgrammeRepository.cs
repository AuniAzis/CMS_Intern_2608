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
    public class ProgrammeRepository : IProgrammeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public ProgrammeRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ProgrammeDTO> Create(ProgrammeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<ProgrammeDTO, Programme>(objDTO);
                var addedObj =  _db.Programmes.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<Programme, ProgrammeDTO>(addedObj.Entity);
            }

        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Programmes.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                    _db.Programmes.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }

        }

        public async Task<ProgrammeDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Programmes.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                   return _mapper.Map<Programme, ProgrammeDTO>(obj);
                }
                return new ProgrammeDTO();
            }

        }

        public async Task<IEnumerable<ProgrammeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Programmes.ToListAsync();
                return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeDTO>>(data);

                //return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeDTO>>(_db.Programmes);
            }

        }
        
        public async Task<IEnumerable<ProgrammeDTO>> GetAllActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Programmes.Where(p=>p.IsActive == true).ToListAsync();
                return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeDTO>>(data);

                //return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeDTO>>(_db.Programmes);
            }

        }
        
        public async Task<IEnumerable<ProgrammeDTO>> GetAllDipActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Programmes.Where(p=>p.IsActive == true && p.Name.StartsWith("Diploma") ).ToListAsync();
                return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeDTO>>(data);

                //return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeDTO>>(_db.Programmes);
            }

        }
        
        public async Task<IEnumerable<ProgrammeDTO>> GetAllActiveHop(Guid? userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Programmes.Where(p => p.IsActive == true && p.HOPId == userId).ToListAsync();
                return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeDTO>>(data);

                //return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeDTO>>(_db.Programmes);
            }

        }

        public async Task<IEnumerable<ProgrammeLookup>> GetLookup_IsActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Programmes.Where(p => p.IsActive == true).OrderBy(o => o.Name).ToListAsync();
                return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeLookup>>(data);
            }
        }

        public async Task<IEnumerable<ProgrammeLookup>> GetLookupTVETActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Programmes.Where(p => p.IsActive == true && p.SchoolId == 2).OrderBy(o => o.Name).ToListAsync();
                return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeLookup>>(data);
            }
        }
        
        public async Task<IEnumerable<ProgrammeLookup>> GetLookup_All()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Programmes.OrderBy(o => o.Name).ToListAsync();
                return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeLookup>>(data);
            }
        }
        
        public async Task<IEnumerable<ProgrammeLookup>> GetLookupWithSchoolID(int? schoolId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Programmes.OrderBy(o => o.Name).Where(x => x.SchoolId == schoolId).ToListAsync();
                return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeLookup>>(data);
            }
        }
        
        public async Task<IEnumerable<ProgrammeLookup>> GetLookupCode()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Programmes.OrderBy(o => o.Name).Where(x => x.IsActive == true).ToListAsync();
                return _mapper.Map<IEnumerable<Programme>, IEnumerable<ProgrammeLookup>>(data);
            }
        }

        public async Task<ProgrammeDTO> Update(ProgrammeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.Programmes.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
                if (objFromDb!=null)
                {
                    objFromDb.Name=objDTO.Name;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.Code = objDTO.Code;
                    objFromDb.SchoolId = objDTO.SchoolId;
                    objFromDb.EducationLevelId = objDTO.EducationLevelId;
                    objFromDb.HOPId = objDTO.HOPId;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.GradeSchemeId = objDTO.GradeSchemeId;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.StudyDuration = objDTO.StudyDuration;
                    objFromDb.DocumentTemplateId = objDTO.DocumentTemplateId;
                    objFromDb.Remark = objDTO.Remark;

                    _db.Programmes.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<Programme, ProgrammeDTO>(objFromDb);
                }
                return objDTO;
            }


        }

        public async Task<ProgrammeDTO> GetIdByName(string name)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Programmes.FirstOrDefaultAsync(u => u.Name.ToLower() == name.ToLower());
                if (obj != null)
                {
                    return _mapper.Map<Programme, ProgrammeDTO>(obj);
                }
                return new ProgrammeDTO();
            }
        }
    }
}
