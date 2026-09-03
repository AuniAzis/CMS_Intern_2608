using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentAccommodationRepository
    {
        public Task<StudentAccommodationDTO> Create(StudentAccommodationDTO objDTO);
        public Task<StudentAccommodationDTO> Update(StudentAccommodationDTO objDTO);
        public Task<int> Delete(int id);
        public Task<StudentAccommodationDTO> Get(int id);
        public Task<StudentAccommodationDTO> GetByStudentId(int studentid);
        public Task<IEnumerable<StudentAccommodationDTO>> GetAll();
    }
}
