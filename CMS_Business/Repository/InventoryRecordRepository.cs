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
    public class InventoryRecordRepository : IInventoryRecordRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public InventoryRecordRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<InventoryRecordDTO> Create(InventoryRecordDTO objDTO)
        {
            var obj = _mapper.Map<InventoryRecordDTO, InventoryRecord>(objDTO);
            // set default values here.
            obj.DateCreated = DateTime.UtcNow.AddHours(8);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.InventoryRecords.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<InventoryRecord, InventoryRecordDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.InventoryRecords.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.InventoryRecords.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<InventoryRecordDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.InventoryRecords.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<InventoryRecord, InventoryRecordDTO>(obj);
                }
                return new InventoryRecordDTO();
            }
        }

        public async Task<IEnumerable<InventoryRecordDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.InventoryRecords.ToListAsync();
                return _mapper.Map<IEnumerable<InventoryRecord>, IEnumerable<InventoryRecordDTO>>(data);

            }
        }

        public async Task<IEnumerable<InventoryRecordDTO>> GetAllWithInventoryId(int inventoryId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.InventoryRecords.Where(p => p.InventoryListId == inventoryId).ToListAsync();

                return _mapper.Map<IEnumerable<InventoryRecord>, IEnumerable<InventoryRecordDTO>>(data);
            }
        }

        public async Task<InventoryRecordDTO> Update(InventoryRecordDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.InventoryRecords.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {

                    objFromDb.InventoryListId = objDTO.InventoryListId;
                    objFromDb.QuantityUsed = objDTO.QuantityUsed;
                    objFromDb.QuantityAdded = objDTO.QuantityAdded;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.DateCreated = objDTO.DateCreated;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    //objFromDb.TypeOfRecord = objDTO.TypeOfRecord;
                    objFromDb.isUsedItem = objDTO.isUsedItem;
                    objFromDb.isAddItem = objDTO.isAddItem;
                    _db.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<InventoryRecord, InventoryRecordDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
