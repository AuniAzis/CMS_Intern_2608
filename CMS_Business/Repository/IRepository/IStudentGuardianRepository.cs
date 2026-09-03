using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentGuardianRepository
    {
        public Task<StudentGuardianDTO> Create(StudentGuardianDTO objDTO);
        public Task<StudentGuardianDTO> Update(StudentGuardianDTO objDTO);
        public Task<int> Delete(int id);
        public Task<StudentGuardianDTO> Get(int id);
        public Task<IEnumerable<StudentGuardianDTO>> GetAll();
        public Task<StudentGuardianDTO> GetByStudentId(int studentId);
        public Task<IEnumerable<StudentGuardianDTO>> GetAllByStudentId(int studentId);
    }
}
