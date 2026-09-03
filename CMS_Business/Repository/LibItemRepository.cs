using AutoMapper;
using Microsoft.EntityFrameworkCore;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class LibItemRepository : ILibItemRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public LibItemRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public async Task<LibItemDTO> Create(LibItemDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<LibItemDTO, LibItem>(objDTO);
                var addedObj = _db.LibItems.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<LibItem, LibItemDTO>(addedObj.Entity);            
            }


        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.LibItems.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.LibItems.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }

        }

        public async Task<LibItemDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.LibItems.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<LibItem, LibItemDTO>(obj);
                }
                return new LibItemDTO();
            }
        }

        public async Task<int> GetCount()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                int count = await _db.LibItems.CountAsync(); //.Include(u => u.Addresses));
                return count;            
            }

        }

        public async Task<IEnumerable<LibItemDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.LibItems.ToListAsync();
                return _mapper.Map<IEnumerable<LibItem>, IEnumerable<LibItemDTO>>(data);
            }

        }

        public async Task<IEnumerable<LibItemDTO>> GetAllWithTypeId(int typeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.LibItems.Where(p => p.LibItemTypeId == typeId).ToListAsync();
                return _mapper.Map<IEnumerable<LibItem>, IEnumerable<LibItemDTO>>(data);
            }
        }

        public async Task<LibItemDTO> Update(LibItemDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.LibItems.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Title = objDTO.Title;
                    objFromDb.Edition = objDTO.Edition;

                    objFromDb.Abstract = objDTO.Abstract;

                    objFromDb.Authors = objDTO.Authors;
                    objFromDb.Author1LastName = objDTO.Author1LastName;
                    objFromDb.Author1FirstName = objDTO.Author1FirstName;
                    objFromDb.Author2LastName = objDTO.Author2LastName;
                    objFromDb.Author2FirstName = objDTO.Author2FirstName;
                    objFromDb.Author3LastName = objDTO.Author3LastName;
                    objFromDb.Author3FirstName = objDTO.Author3FirstName;
                    objFromDb.Author4LastName = objDTO.Author4LastName;
                    objFromDb.Author4FirstName = objDTO.Author4FirstName;
                    objFromDb.Author5LastName = objDTO.Author5LastName;
                    objFromDb.Author5FirstName = objDTO.Author5FirstName;
                    objFromDb.Year = objDTO.Year;


                    objFromDb.Series = objDTO.Series;
                    objFromDb.SeriesNumber = objDTO.SeriesNumber;
                    objFromDb.Volume = objDTO.Volume;
                    objFromDb.NoOfVolumes = objDTO.NoOfVolumes;
                    objFromDb.Place = objDTO.Place;
                    objFromDb.Publisher = objDTO.Publisher;
                    objFromDb.NoOfPages = objDTO.NoOfPages;
                    objFromDb.Language = objDTO.Language;
                    objFromDb.ISBN = objDTO.ISBN;
                    objFromDb.ShortTitle = objDTO.ShortTitle;
                    objFromDb.URL = objDTO.URL;
                    objFromDb.Assessed = objDTO.Assessed;
                    objFromDb.CallNumber = objDTO.CallNumber;
                    objFromDb.Remarks = objDTO.Remarks;
                    objFromDb.Status = objDTO.Status;
                    objFromDb.BookLocation = objDTO.BookLocation;
                    objFromDb.BookImage =  objDTO.BookImage;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.LibItemTypeId = objDTO.LibItemTypeId;
                    objFromDb.TotalQuantity = objDTO.TotalQuantity;
                    objFromDb.CurrentQuantity = objDTO.CurrentQuantity;
                    _db.LibItems.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<LibItem, LibItemDTO>(objFromDb);
                }
                return objDTO;            
            }
        }

        public async Task<IEnumerable<LibItemLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.LibItems.OrderBy(o => o.Title).ToListAsync();
                return _mapper.Map<IEnumerable<LibItem>, IEnumerable<LibItemLookup>>(data);
            }
        }

        public async Task<LibItemDTO> GetByISBN(string isbn)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.LibItems.FirstOrDefaultAsync(u => u.ISBN == isbn);
                if (obj != null)
                {
                    return _mapper.Map<LibItem, LibItemDTO>(obj);
                }
                return new LibItemDTO();
            }
        }
    }
}
