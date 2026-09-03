using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ILibBorrowRepository
    {
        public Task<LibBorrowDTO> Create(LibBorrowDTO objDTO);
        public Task<LibBorrowDTO> Update(LibBorrowDTO objDTO);
        public Task<int> Delete(int id);
        public Task<LibBorrowDTO> Get(int id);
        public Task<IEnumerable<LibBorrowDTO>> GetAll();
        public Task<IEnumerable<LibBorrowDTO>> GetAllBorrow();
        public Task<IEnumerable<LibBorrowDTO>> GetAllPreBook();
        public Task<IEnumerable<LibBorrowDTO>> GetAllCreatedByUserId(Guid userId);
        public Task<IEnumerable<LibBorrowDTO>> GetCurrentBorrowersByLibItem(int libItemId);
    }
}
