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
    public class TVETStudentRepository : ITVETStudentRepository
    {

        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public TVETStudentRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TVETStudentDTO> Create(TVETStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<TVETStudentDTO, TVETStudent>(objDTO);
                var addedObj = _db.TVETStudents.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<TVETStudent, TVETStudentDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETStudents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.TVETStudents.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<IEnumerable<TVETStudentDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TVETStudents.ToListAsync();
                return _mapper.Map<IEnumerable<TVETStudent>, IEnumerable<TVETStudentDTO>>(data);
            }
        }

        public async Task<TVETStudentDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETStudents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<TVETStudent, TVETStudentDTO>(obj);
                }
                return new TVETStudentDTO();
            }
        }

        public async Task<TVETStudentDTO> Update(TVETStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TVETStudents.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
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
                    
                    _db.TVETStudents.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<TVETStudent, TVETStudentDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<IEnumerable<TVETStudentDTO>> GetAllByCompanyId(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TVETStudents.Where(x => x.CompanyId == id && x.Status == "Active").ToListAsync();
                return _mapper.Map<IEnumerable<TVETStudent>, IEnumerable<TVETStudentDTO>>(data);
            }
        }

        public async Task<TVETStudentDTO> GetByStudentBadgeId(string id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETStudents
                    .FirstOrDefaultAsync(u => u.StudentBadge == id && u.Status == "Active");
                if (obj != null)
                {
                    return _mapper.Map<TVETStudent, TVETStudentDTO>(obj);
                }
                return new TVETStudentDTO();
            }
        }

        public async Task<TVETStudentDTO> GetByNRIC(string nric)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETStudents.FirstOrDefaultAsync(u => u.NRIC == nric);
                if (obj != null)
                {
                    return _mapper.Map<TVETStudent, TVETStudentDTO>(obj);
                }
                return new TVETStudentDTO();
            }
        }

        public async Task<TVETStudentDTO> GetByStudentId(string studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETStudents.FirstOrDefaultAsync(u => u.StudentId == studentId);
                if (obj != null)
                {
                    return _mapper.Map<TVETStudent, TVETStudentDTO>(obj);
                }
                return new TVETStudentDTO();
            }
        }
    }
}
