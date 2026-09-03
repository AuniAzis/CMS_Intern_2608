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
    public class TktCategoryRepository : ITktCategoryRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public TktCategoryRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TktCategoryDTO> Create(TktCategoryDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<TktCategoryDTO, TktCategory>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.TktCategories.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<TktCategory, TktCategoryDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TktCategories.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.TktCategories.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<TktCategoryDTO> GetById(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TktCategories.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<TktCategory, TktCategoryDTO>(obj);
                }
                return new TktCategoryDTO();
            }
        }

        public async Task<IEnumerable<TktCategoryDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TktCategories.ToListAsync();
                return _mapper.Map<IEnumerable<TktCategory>, IEnumerable<TktCategoryDTO>>(data);

                //return _mapper.Map<IEnumerable<LibItemType>, IEnumerable<LibItemTypeDTO>>(_db.LibItemTypes);
            }
        }

        //public async Task<TktCategoryDTO> GetByCategortId(int CategoryId)
        //{
        //    using ApplicationDbContext _db = _context.CreateDbContext();
        //    {
        //        var obj = await _db.TktCategories.FirstOrDefaultAsync(u => u.Id == CategoryId);
        //        if (obj != null)
        //        {
        //            return _mapper.Map<StudentAddress, StudentAddressDTO>(obj);
        //        }
        //        return new StudentAddressDTO();
        //    }
        //}



        public async Task<IEnumerable<TktCategoryLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TktCategories.OrderBy(o => o.Name).ToListAsync();
                var data2 = await _db.TktCategories.OrderBy(o => o.AspNetUserId_PIC).ToListAsync();
                return _mapper.Map<IEnumerable<TktCategory>, IEnumerable<TktCategoryLookup>>(data);
            }
            
        }


        public async Task<TktCategoryDTO> Update(TktCategoryDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TktCategories.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.AspNetUserId_PIC = objDTO.AspNetUserId_PIC;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.Name = objDTO.Name;
                    objFromDb.ShortName = objDTO.ShortName;
                    objFromDb.AspNetUserId_Manager = objDTO.AspNetUserId_Manager;
                    objFromDb.AspNetRoleId = objDTO.AspNetRoleId;

                    _db.TktCategories.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<TktCategory, TktCategoryDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
