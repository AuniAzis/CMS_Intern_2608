using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IAssessmentTypeRepository
    {
        public Task<AssessmentTypeDTO> Create(AssessmentTypeDTO objDTO);
        public Task<AssessmentTypeDTO> Update(AssessmentTypeDTO objDTO);
        public Task<int> Delete(int id);
        public Task<AssessmentTypeDTO> Get(int id);
        public Task<AssessmentTypeDTO> GetByName(string assessmentId);
        public Task<IEnumerable<AssessmentTypeDTO>> GetAll();
        public Task<IEnumerable<AssessmentTypeLookup>> GetLookup();
    }
}
