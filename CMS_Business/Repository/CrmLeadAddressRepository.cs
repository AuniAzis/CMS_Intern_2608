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
    public class CrmLeadAddressRepository : ICrmLeadAddressRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CrmLeadAddressRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<CrmLeadAddressDTO> Create(CrmLeadAddressDTO objDTO)
        {
            var obj = _mapper.Map<CrmLeadAddressDTO, CrmLeadAddress>(objDTO);
            
            // Default values here

            var addedObj =  _db.CrmLeadAddresses.Add(obj);
            await _db.SaveChangesAsync();

           return _mapper.Map<CrmLeadAddress, CrmLeadAddressDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.CrmLeadAddresses.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
                _db.CrmLeadAddresses.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<CrmLeadAddressDTO> Get(int id)
        {
            var obj = await _db.CrmLeadAddresses.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
               return _mapper.Map<CrmLeadAddress, CrmLeadAddressDTO>(obj);
            }
            return new CrmLeadAddressDTO();
        }

        public async Task<IEnumerable<CrmLeadAddressDTO>> GetAll()
        {
            var data = await _db.CrmLeadAddresses.ToListAsync();
            return _mapper.Map<IEnumerable<CrmLeadAddress>, IEnumerable<CrmLeadAddressDTO>>(data);
        }

        public async Task<CrmLeadAddressDTO> Update(CrmLeadAddressDTO objDTO)
        {
            var objFromDb = await _db.CrmLeadAddresses.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
            if (objFromDb!=null)
            {
                objFromDb.Line1 = objDTO.Line1;
                objFromDb.Line2 = objDTO.Line2;
                objFromDb.PostCode = objDTO.PostCode;
                objFromDb.City = objDTO.City;
                objFromDb.State = objDTO.State;
                objFromDb.Country = objDTO.Country;
                objFromDb.CrmLeadId = objDTO.CrmLeadId;

                _db.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<CrmLeadAddress, CrmLeadAddressDTO>(objFromDb);
            }
            return objDTO;

        }
    }
}
