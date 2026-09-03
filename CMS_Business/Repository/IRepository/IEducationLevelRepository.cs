using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IEducationLevelRepository
    {
        public Task<EducationLevelDTO> Create(EducationLevelDTO objDTO);
        public Task<EducationLevelDTO> Update(EducationLevelDTO objDTO);
        public Task<int> Delete(int id);
        public Task<EducationLevelDTO> Get(int id);
        public Task<IEnumerable<EducationLevelDTO>> GetAll();
        public Task<IEnumerable<EducationLevelLookup>> GetLookup();
    }
}
