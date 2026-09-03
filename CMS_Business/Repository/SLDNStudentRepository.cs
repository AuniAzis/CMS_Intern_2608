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
    public class SLDNStudentRepository : ISLDNStudentRepository
    {

        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public SLDNStudentRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SLDNStudentDTO> Create(SLDNStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<SLDNStudentDTO, SLDNStudent>(objDTO);
                var addedObj = _db.SLDNStudents.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<SLDNStudent, SLDNStudentDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNStudents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.SLDNStudents.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<IEnumerable<SLDNStudentDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SLDNStudents.ToListAsync();
                return _mapper.Map<IEnumerable<SLDNStudent>, IEnumerable<SLDNStudentDTO>>(data);
            }
        }

        public async Task<SLDNStudentDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNStudents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<SLDNStudent, SLDNStudentDTO>(obj);
                }
                return new SLDNStudentDTO();
            }
        }

        public async Task<SLDNStudentDTO> Update(SLDNStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.SLDNStudents.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.StudentId = objDTO.StudentId;
                    objFromDb.Mobile = objDTO.Mobile;
                    objFromDb.PersonalEmail = objDTO.PersonalEmail;
                    objFromDb.Gender = objDTO.Gender;
                    objFromDb.Race = objDTO.Race;
                    objFromDb.Religion = objDTO.Religion;
                    objFromDb.Address = objDTO.Address;
                    objFromDb.ProgrammeId = objDTO.ProgrammeId;
                    objFromDb.CompanyId = objDTO.CompanyId;
                    objFromDb.StudentBadge = objDTO.StudentBadge;
                    objFromDb.Status = objDTO.Status;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.EmergencyMobile = objDTO.EmergencyMobile;
                    objFromDb.EmergencyName = objDTO.EmergencyName;
                    objFromDb.EmergencyEmail = objDTO.EmergencyEmail;
                    objFromDb.EmergencyRelationship = objDTO.EmergencyRelationship;
                    
                    _db.SLDNStudents.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<SLDNStudent, SLDNStudentDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<IEnumerable<SLDNStudentDTO>> GetAllByCompanyId(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SLDNStudents.Where(x => x.CompanyId == id && x.Status == "Active").ToListAsync();
                return _mapper.Map<IEnumerable<SLDNStudent>, IEnumerable<SLDNStudentDTO>>(data);
            }
        }

        public async Task<SLDNStudentDTO> GetByStudentBadgeId(string id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNStudents
                    .FirstOrDefaultAsync(u => u.StudentBadge == id && u.Status == "Active");
                if (obj != null)
                {
                    return _mapper.Map<SLDNStudent, SLDNStudentDTO>(obj);
                }
                return new SLDNStudentDTO();
            }
        }

        public async Task<SLDNStudentDTO> GetByNRIC(string nric)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNStudents.FirstOrDefaultAsync(u => u.NRIC == nric);
                if (obj != null)
                {
                    return _mapper.Map<SLDNStudent, SLDNStudentDTO>(obj);
                }
                return new SLDNStudentDTO();
            }
        }

        public async Task<SLDNStudentDTO> GetByStudentId(string studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNStudents.FirstOrDefaultAsync(u => u.StudentId == studentId);
                if (obj != null)
                {
                    return _mapper.Map<SLDNStudent, SLDNStudentDTO>(obj);
                }
                return new SLDNStudentDTO();
            }
        }
    }
}
