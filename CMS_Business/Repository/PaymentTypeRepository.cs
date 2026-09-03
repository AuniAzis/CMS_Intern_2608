using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class PaymentTypeRepository : IPaymentTypeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public PaymentTypeRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PaymentTypeDTO> Create(PaymentTypeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<PaymentTypeDTO, PaymentType>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.PaymentTypes.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<PaymentType, PaymentTypeDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.PaymentTypes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.PaymentTypes.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<PaymentTypeDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.PaymentTypes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<PaymentType, PaymentTypeDTO>(obj);
                }
                return new PaymentTypeDTO();
            }
        }

        public async Task<IEnumerable<PaymentTypeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.PaymentTypes
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<PaymentType>, IEnumerable<PaymentTypeDTO>>(data);
            }
        }

        public async Task<IEnumerable<PaymentTypeDTO>> GetAllActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.PaymentTypes
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<PaymentType>, IEnumerable<PaymentTypeDTO>>(data);
            }
        }

        public async Task<IEnumerable<PaymentTypeLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.PaymentTypes
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<PaymentType>, IEnumerable<PaymentTypeLookup>>(data);
            }
        }

        public async Task<PaymentTypeDTO> Update(PaymentTypeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.PaymentTypes.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Code = objDTO.Code;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.DefaultAmount = objDTO.DefaultAmount;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                    _db.PaymentTypes.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<PaymentType, PaymentTypeDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}