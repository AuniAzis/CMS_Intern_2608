using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class StudentSiblingRepository : IStudentSiblingRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public StudentSiblingRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<StudentSiblingDTO> Create(StudentSiblingDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<StudentSiblingDTO, StudentSibling>(objDTO);
                var addedObj = _db.StudentSiblings.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<StudentSibling, StudentSiblingDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.StudentSiblings.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.StudentSiblings.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<StudentSiblingDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.StudentSiblings.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<StudentSibling, StudentSiblingDTO>(obj);
                }
                return new StudentSiblingDTO();
            }
        }

        public async Task<IEnumerable<StudentSiblingDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.StudentSiblings.ToListAsync();
                return _mapper.Map<IEnumerable<StudentSibling>, IEnumerable<StudentSiblingDTO>>(data);
            }
        }

        public async Task<IEnumerable<StudentSiblingDTO>> GetAllByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.StudentSiblings.Where(u => u.StudentId == studentId).ToListAsync();
                return _mapper.Map<IEnumerable<StudentSibling>, IEnumerable<StudentSiblingDTO>>(data);
            }
        }

        public async Task<StudentSiblingDTO> Update(StudentSiblingDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.StudentSiblings.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Relationship = objDTO.Relationship;
                    objFromDb.Age = objDTO.Age;
                    objFromDb.SchoolOrCompanyName = objDTO.SchoolOrCompanyName;
                    objFromDb.LinkedStudentId = objDTO.LinkedStudentId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                    _db.StudentSiblings.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<StudentSibling, StudentSiblingDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
