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
    public class LibBorrowRepository : ILibBorrowRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public LibBorrowRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<LibBorrowDTO> Create(LibBorrowDTO objDTO)
        {
            var obj = _mapper.Map<LibBorrowDTO, LibBorrow>(objDTO);
            var addeddObj = _db.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<LibBorrow, LibBorrowDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.LibBorrows.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.LibBorrows.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<LibBorrowDTO> Get(int id)
        {
            var obj = await _db.LibBorrows.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<LibBorrow, LibBorrowDTO>(obj);
            }
            return new LibBorrowDTO();
        }

        public async Task<IEnumerable<LibBorrowDTO>> GetAll()
        {
            var data = await _db.LibBorrows.ToListAsync();
            return _mapper.Map<IEnumerable<LibBorrow>, IEnumerable<LibBorrowDTO>>(data);
        }

        public async Task<IEnumerable<LibBorrowDTO>> GetAllBorrow()
        {
            // Current Borrower List: show Borrowed first, then other statuses. Within each, sort by most recent relevant date.
            var data = await _db.LibBorrows
                .Where(o => o.DateOfBorrow != null || o.ApprovalDate != null)
                .OrderBy(b => b.Status == "Pending Collection" ? 0 : 1)
                .ThenByDescending(b => b.DateOfBorrow ?? b.ApprovalDate)
                .ToListAsync();
            return _mapper.Map<IEnumerable<LibBorrow>, IEnumerable<LibBorrowDTO>>(data);
        }

        public async Task<IEnumerable<LibBorrowDTO>> GetAllPreBook()
        {
            // Pre-book list: any requests not yet approved (still pending / declined etc.) and not collected.
            var data = await _db.LibBorrows
                .Where(o => o.Status != "Approved" && o.Status != "Borrowed" && o.Status != "Returned" && o.Status != "Pending Collection")
                .ToListAsync();
            return _mapper.Map<IEnumerable<LibBorrow>, IEnumerable<LibBorrowDTO>>(data);
        }

        public async Task<IEnumerable<LibBorrowDTO>> GetAllCreatedByUserId(Guid userId)
        {
            var data = await _db.LibBorrows
                .Where(i => i.CreatedByUserId == userId)
                .OrderByDescending(i => i.CreatedDate)
                .ToListAsync();
            return _mapper.Map<IEnumerable<LibBorrow>, IEnumerable<LibBorrowDTO>>(data);
        }

        public async Task<LibBorrowDTO> Update(LibBorrowDTO objDTO)
        {
            var objFromDb = await _db.LibBorrows.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.LibItemId = objDTO.LibItemId;
                objFromDb.DateOfBorrow = objDTO.DateOfBorrow;
                objFromDb.DateOfReturn = objDTO.DateOfReturn;
                objFromDb.DueDate = objDTO.DueDate;
                objFromDb.UserId = objDTO.UserId;
                objFromDb.Remarks = objDTO.Remarks;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.Status = objDTO.Status;
                objFromDb.ApprovalDate = objDTO.ApprovalDate;

                _db.LibBorrows.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<LibBorrow, LibBorrowDTO>(objFromDb);
            }
            return objDTO;
        }

        public async Task<IEnumerable<LibBorrowDTO>> GetCurrentBorrowersByLibItem(int libItemId)
        {
            var data = await _db.LibBorrows
                .Where(b => b.LibItemId == libItemId && b.Status == "Borrowed")
                .ToListAsync();
            return _mapper.Map<IEnumerable<LibBorrow>, IEnumerable<LibBorrowDTO>>(data);
        }
    }
}
