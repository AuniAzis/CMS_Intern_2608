using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ISchoolRepository
    {
        public Task<SchoolDTO> Create(SchoolDTO objDTO);
        public Task<SchoolDTO> Update(SchoolDTO objDTO);
        public Task<int> Delete(int id);
        public Task<SchoolDTO> Get(int id);
        public Task<IEnumerable<SchoolDTO>> GetAll();
        public Task<IEnumerable<SchoolLookup>> GetLookup();
        public Task<string?> GetSchoolNameById(int id);
    }
}
