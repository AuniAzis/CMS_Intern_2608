using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IClassTimetableRepository
    {
        public Task<ClassTimetableDTO> Create(ClassTimetableDTO objDTO);
        public Task<ClassTimetableDTO> Update(ClassTimetableDTO objDTO);
        public Task<int> Delete(int id);
        public Task<ClassTimetableDTO> Get(int id);
        public Task<IEnumerable<ClassTimetableDTO>> GetAll();
        public Task<IEnumerable<ClassTimetableDTO>> GetAllByClassId(int ClassId);
    }
}
