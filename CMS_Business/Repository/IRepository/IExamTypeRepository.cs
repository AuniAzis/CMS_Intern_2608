using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IExamTypeRepository
    {
        public Task<ExamTypeDTO> Create(ExamTypeDTO objDTO);
        public Task<ExamTypeDTO> Update(ExamTypeDTO objDTO);
        public Task<int> Delete(int id);
        public Task<IEnumerable<ExamTypeDTO>> GetAll();

        Task<IEnumerable<ExamTypeLookup>> GetLookup();
    }
}
