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
    public class InventoryRepository : IInventoryRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public InventoryRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<InventoryDTO> Create(InventoryDTO objDTO)
        {
            var obj = _mapper.Map<InventoryDTO, Inventory>(objDTO);
            var addeddObj = _db.Inventories.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<Inventory, InventoryDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.Inventories.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.Inventories.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<InventoryDTO> Get(int id)
        {
            var obj = await _db.Inventories.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<Inventory, InventoryDTO>(obj);
            }
            return new InventoryDTO();
        }

        public async Task<IEnumerable<InventoryDTO>> GetAll()
        {
            var data = await _db.Inventories.ToListAsync();
            return _mapper.Map<IEnumerable<Inventory>, IEnumerable<InventoryDTO>>(data);
        }

        public async Task<InventoryDTO> Update(InventoryDTO objDTO)
        {

            var objFromDb = await _db.Inventories.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.Quantity = objDTO.Quantity;
                objFromDb.Item = objDTO.Item;
                // objFromDb.Price = objDTO.Price;
                //objFromDb.Description = objDTO.Description;
                // objFromDb.Status = objDTO.Status;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.CurrentQuantity = objDTO.CurrentQuantity;

                _db.Inventories.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<Inventory, InventoryDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
