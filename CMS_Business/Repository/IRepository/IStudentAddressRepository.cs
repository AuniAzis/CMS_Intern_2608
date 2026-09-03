using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentAddressRepository
    {
        public Task<StudentAddressDTO> Create(StudentAddressDTO objDTO);
        public Task<StudentAddressDTO> Update(StudentAddressDTO objDTO);
        public Task<int> Delete(int id);
        public Task<StudentAddressDTO> Get(int id);
        public Task<IEnumerable<StudentAddressDTO>> GetAll();
        public Task<IEnumerable<StudentAddressDTO>> GetAddressByStudentId(int studentid);
        public Task<StudentAddressDTO> GetByStudentID(int studentId);



    }
}
