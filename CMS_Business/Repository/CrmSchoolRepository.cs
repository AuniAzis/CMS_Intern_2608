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
    public class CrmSchoolRepository : ICrmSchoolRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CrmSchoolRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CrmSchoolDTO> Create(CrmSchoolDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<CrmSchoolDTO, CrmSchool>(objDTO);
                // set default values
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.CrmSchools.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<CrmSchool, CrmSchoolDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmSchools.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.CrmSchools.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<CrmSchoolDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmSchools.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<CrmSchool, CrmSchoolDTO>(obj);
                }
                return new CrmSchoolDTO();
            }
        }

        public async Task<IEnumerable<CrmSchoolDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CrmSchools.ToListAsync();
                return _mapper.Map<IEnumerable<CrmSchool>, IEnumerable<CrmSchoolDTO>>(data);
            }
        }

        public async Task<CrmSchoolDTO> GetIdByName(string name)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmSchools.FirstOrDefaultAsync(u => u.Name.ToLower() == name.ToLower());
                if (obj != null)
                {
                    return _mapper.Map<CrmSchool, CrmSchoolDTO>(obj);
                }
                return new CrmSchoolDTO();
            }
        }

        public async Task<IEnumerable<CrmSchoolDTO>> GetAll_IsPartnerSchool()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var partnerSchools = await _db.CrmSchools
                                       .Where(i => i.IsPartnerSchool == true)
                                       .ToListAsync();

                var partnerSchoolsDTOs = _mapper.Map<IEnumerable<CrmSchool>, IEnumerable<CrmSchoolDTO>>(partnerSchools);

                return partnerSchoolsDTOs;
            }
        }

        public async Task<IEnumerable<CrmSchoolLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return _mapper.Map<IEnumerable<CrmSchool>, IEnumerable<CrmSchoolLookup>>(
                    _db.CrmSchools.OrderBy(o => o.Name)
                    );
            }
        }

        public async Task<CrmSchoolDTO> Update(CrmSchoolDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.CrmSchools.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.State = objDTO.State;

                    objFromDb.District = objDTO.District;
                    objFromDb.Type = objDTO.Type;
                    objFromDb.NoOfStudents = objDTO.NoOfStudents;
                    objFromDb.NoOfTeachers = objDTO.NoOfTeachers;
                    objFromDb.UrbanOrRural = objDTO.UrbanOrRural; // urban or rurual, Bandar/Luar Bandar
                    objFromDb.City = objDTO.City;
                    objFromDb.AidedMode = objDTO.AidedMode; // SK or SBK
                    objFromDb.Telephone = objDTO.Telephone;
                    objFromDb.Email = objDTO.Email;
                    objFromDb.Fax = objDTO.Fax;
                    objFromDb.Postcode = objDTO.Postcode;
                    objFromDb.ContactPersonName = objDTO.ContactPersonName;
                    objFromDb.ContactPersonPhone = objDTO.ContactPersonPhone;
                    objFromDb.State = objDTO.State;
                    objFromDb.IsPartnerSchool = objDTO.IsPartnerSchool;

                    objFromDb.AssignedToUserId = objDTO.AssignedToUserId;
                    objFromDb.OwnedByUserId = objDTO.OwnedByUserId;

                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<CrmSchool, CrmSchoolDTO>(objFromDb);
                }
                return objDTO;
            }

        }
    }
}
