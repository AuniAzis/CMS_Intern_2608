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
    public class LibItemTypeRepository : ILibItemTypeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public LibItemTypeRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<LibItemTypeDTO> Create(LibItemTypeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<LibItemTypeDTO, LibItemType>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj =  _db.LibItemTypes.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<LibItemType, LibItemTypeDTO>(addedObj.Entity);
            }

        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.LibItemTypes.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                    _db.LibItemTypes.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<LibItemTypeDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.LibItemTypes.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                   return _mapper.Map<LibItemType, LibItemTypeDTO>(obj);
                }
                return new LibItemTypeDTO();
            }

        }

        public async Task<IEnumerable<LibItemTypeDTO>> GetAll()
        {

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.LibItemTypes.ToListAsync();
                return _mapper.Map<IEnumerable<LibItemType>, IEnumerable<LibItemTypeDTO>>(data);

                //return _mapper.Map<IEnumerable<LibItemType>, IEnumerable<LibItemTypeDTO>>(_db.LibItemTypes);
            }
        }

        public async Task<IEnumerable<LibItemTypeLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.LibItemTypes.OrderBy(o => o.Name).ToListAsync();
                return _mapper.Map<IEnumerable<LibItemType>, IEnumerable<LibItemTypeLookup>>(data);
            }

            //return _mapper.Map<IEnumerable<LibItemType>, IEnumerable<LibItemTypeLookup>>(
            //    _db.LibItemTypes.OrderBy(o => o.Name)
            //    );
        }

        public async Task<LibItemTypeDTO> Update(LibItemTypeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.LibItemTypes.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
                if (objFromDb!=null)
                {
                    objFromDb.Name=objDTO.Name;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.LibItemTypes.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<LibItemType, LibItemTypeDTO>(objFromDb);
                }
                return objDTO;
            }


        }
    }
}
