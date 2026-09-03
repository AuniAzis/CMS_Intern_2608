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
    public class CreditTransferRepository : ICreditTransferRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CreditTransferRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<CreditTranferDTO> Create(CreditTranferDTO objDTO)
        {
            var obj = _mapper.Map<CreditTranferDTO, CreditTransfer>(objDTO);
            var addedObj = _db.CreditTransfers.Add(obj);
            await _db.SaveChangesAsync();

            return _mapper.Map<CreditTransfer, CreditTranferDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.CreditTransfers.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.CreditTransfers.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<CreditTranferDTO> Get(int id)
        {
            var obj = await _db.CreditTransfers.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<CreditTransfer, CreditTranferDTO>(obj);
            }
            return new CreditTranferDTO();
        }

        public async Task<IEnumerable<CreditTranferDTO>> GetAll()
        {
            var data = await _db.CreditTransfers.ToListAsync();
            return _mapper.Map<IEnumerable<CreditTransfer>, IEnumerable<CreditTranferDTO>>(data);
        }

        public async Task<IEnumerable<CreditTranferDTO>> GetAllCreditTranferWithStudentId(int studentid)
        {
            var data = await _db.CreditTransfers.Include(c => c.Course).Where(u => u.StudentId == studentid).ToListAsync();
            var result = new List<CreditTranferDTO>();
            foreach (var item in data)
            {
                var dto = _mapper.Map<CreditTransfer, CreditTranferDTO>(item);
                dto.CreditHour = item.Course?.CreditHour;
                result.Add(dto);
            }
            return result;
        }

        public async Task<CreditTranferDTO> Update(CreditTranferDTO objDTO)
        {
            var objFromDb = await _db.CreditTransfers.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.StudentId = objDTO.StudentId;
                objFromDb.OldCourse = objDTO.OldCourse;
                objFromDb.OldCreditHour = objDTO.OldCreditHour;
                objFromDb.Result = objDTO.Result;
                objFromDb.CourseId = objDTO.CourseId;
                objFromDb.IsNotifyHOP = objDTO.IsNotifyHOP;
                objFromDb.IsVerifyHOP = objDTO.IsVerifyHOP;
                objFromDb.DateVerifyHOP = objDTO.DateVerifyHOP;
                objFromDb.SemOffered = objDTO.SemOffered;

                _db.CreditTransfers.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<CreditTransfer, CreditTranferDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
