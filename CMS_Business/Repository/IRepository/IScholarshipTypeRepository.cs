using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IScholarshipTypeRepository
    {
        Task<ScholarshipTypeDTO> Create(ScholarshipTypeDTO objDTO);
        Task<ScholarshipTypeDTO> Update(ScholarshipTypeDTO objDTO);
        Task<int> Delete(int id);
        Task<ScholarshipTypeDTO> Get(int id);
        Task<IEnumerable<ScholarshipTypeDTO>> GetAll();
        Task<IEnumerable<ScholarshipTypeDTO>> GetAllActive();
        Task<IEnumerable<ScholarshipTypeLookup>> GetLookup();
    }
}
