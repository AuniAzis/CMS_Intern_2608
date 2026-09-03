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
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public FavoriteRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<FavoriteDTO> Create(FavoriteDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<FavoriteDTO, Favorite>(objDTO);
                var addedObj = _db.Favorites.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<Favorite, FavoriteDTO>(addedObj.Entity);
            }

        }

        public async Task<FavoriteDTO> Create(Guid userId, string objectTableName, int objectId )
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                Favorite obj = new Favorite();
                obj.UserId = userId;
                obj.ObjectTableName = objectTableName;
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                obj.ObjectId = objectId;

                var addedObj = _db.Favorites.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<Favorite, FavoriteDTO>(addedObj.Entity);
            }

        }


        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Favorites.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.Favorites.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }

        }

        public async Task<FavoriteDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Favorites.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<Favorite, FavoriteDTO>(obj);
                }
                return new FavoriteDTO();
            }

        }

        public async Task<IEnumerable<FavoriteDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Favorites.ToListAsync();
                return _mapper.Map<IEnumerable<Favorite>, IEnumerable<FavoriteDTO>>(data);

                //return _mapper.Map<IEnumerable<Favorite>, IEnumerable<FavoriteDTO>>(_db.Favorites);
            }

        }

        public async Task<IEnumerable<FavoriteDTO>> GetUserFavorites(Guid userId, string objectTableName)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Favorites
                    .Where(o => o.UserId == userId && o.ObjectTableName == objectTableName)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<Favorite>, IEnumerable<FavoriteDTO>>(data);

            }
        }

        public async Task<FavoriteDTO> Update(FavoriteDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.Favorites.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
                if (objFromDb!=null)
                {
                    objFromDb.UserId = objDTO.UserId;
                    objFromDb.ObjectId = objDTO.ObjectId;
                    objFromDb.ObjectTableName = objDTO.ObjectTableName;

                    objFromDb.CreatedDate = objDTO.CreatedDate;

                    _db.Favorites.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<Favorite, FavoriteDTO>(objFromDb);
                }
                return objDTO;
            }


        }
    }
}
