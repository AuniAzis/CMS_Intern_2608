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
    public class StudentAddressRepository : IStudentAddressRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public StudentAddressRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<StudentAddressDTO> Create(StudentAddressDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<StudentAddressDTO, StudentAddress>(objDTO);
                var addedObj =  _db.StudentAddresses.Add(obj);
                await _db.SaveChangesAsync();

               return _mapper.Map<StudentAddress, StudentAddressDTO>(addedObj.Entity);
            }

        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.StudentAddresses.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                    _db.StudentAddresses.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }

        }

        public async Task<StudentAddressDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                //var obj = await _db.Students.Include(u=>u.Category).Include(u=>u.ProductPrices).FirstOrDefaultAsync(u => u.Id==id);
                var obj = await _db.StudentAddresses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj!=null)
                {
                   return _mapper.Map<StudentAddress, StudentAddressDTO>(obj);
                }
                return new StudentAddressDTO();
            }

        }

        public async Task<IEnumerable<StudentAddressDTO>> GetAddressByStudentId(int studentid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.StudentAddresses.Where(u => u.StudentId == studentid).ToListAsync();
                return _mapper.Map<IEnumerable<StudentAddress>, IEnumerable<StudentAddressDTO>>(data);
            }
        }

        public async Task<IEnumerable<StudentAddressDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.StudentAddresses.ToListAsync();
                return _mapper.Map<IEnumerable<StudentAddress>, IEnumerable<StudentAddressDTO>>(data);
            }

        }

        public async Task<StudentAddressDTO> GetByStudentID(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.StudentAddresses.FirstOrDefaultAsync(u => u.StudentId == studentId);
                if (obj != null)
                {
                    return _mapper.Map<StudentAddress, StudentAddressDTO>(obj);
                }
                return new StudentAddressDTO();
            }
        }

        public async Task<StudentAddressDTO> Update(StudentAddressDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.StudentAddresses.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
                if (objFromDb!=null)
                {
                    objFromDb.Line1 = objDTO.Line1;
                    objFromDb.Line2 = objDTO.Line2;
                    objFromDb.PostCode = objDTO.PostCode;
                    objFromDb.City = objDTO.City;
                    objFromDb.State = objDTO.State;
                    objFromDb.Country = objDTO.Country;
                    //objFromDb.Description = objDTO.Description;
                    //objFromDb.ImageUrl = objDTO.ImageUrl;
                    //objFromDb.CategoryId = objDTO.CategoryId;
                    //objFromDb.Color= objDTO.Color;
                    //objFromDb.ShopFavorites = objDTO.ShopFavorites;
                    //objFromDb.CustomerFavorites = objDTO.CustomerFavorites;
                    _db.StudentAddresses.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<StudentAddress, StudentAddressDTO>(objFromDb);
                }
                return objDTO;

            }

        }
    }
}
