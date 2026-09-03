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
    public class StudentGuardianRepository : IStudentGuardianRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public StudentGuardianRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<StudentGuardianDTO> Create(StudentGuardianDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<StudentGuardianDTO, StudentGuardian>(objDTO);
                var addedObj = _db.StudentGuardians.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<StudentGuardian, StudentGuardianDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.StudentGuardians.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.StudentGuardians.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<StudentGuardianDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.StudentGuardians.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<StudentGuardian, StudentGuardianDTO>(obj);
                }
                return new StudentGuardianDTO();
            }
        }

        public async Task<IEnumerable<StudentGuardianDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.StudentGuardians.ToListAsync();
                return _mapper.Map<IEnumerable<StudentGuardian>, IEnumerable<StudentGuardianDTO>>(data);
            }
        }

        public async Task<StudentGuardianDTO> GetByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.StudentGuardians.FirstOrDefaultAsync(u => u.StudentId == studentId);
                if (obj != null)
                {
                    return _mapper.Map<StudentGuardian, StudentGuardianDTO>(obj);
                }
                return new StudentGuardianDTO();
            }
        }

        public async Task<IEnumerable<StudentGuardianDTO>> GetAllByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.StudentGuardians.Where(u => u.StudentId == studentId).ToListAsync();
                return _mapper.Map<IEnumerable<StudentGuardian>, IEnumerable<StudentGuardianDTO>>(data);
            }
        }

        public async Task<StudentGuardianDTO> Update(StudentGuardianDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.StudentGuardians.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Title = objDTO.Title;
                    objFromDb.ICPassport = objDTO.ICPassport;
                    objFromDb.Occupation = objDTO.Occupation;
                    objFromDb.Relationship = objDTO.Relationship;
                    objFromDb.MobilePhone = objDTO.MobilePhone;
                    objFromDb.Email = objDTO.Email;
                    objFromDb.Address = objDTO.Address;
                    objFromDb.HouseholdIncome = objDTO.HouseholdIncome;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                    _db.StudentGuardians.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<StudentGuardian, StudentGuardianDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
