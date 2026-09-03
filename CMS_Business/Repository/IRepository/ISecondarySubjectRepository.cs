using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISecondarySubjectRepository
    {
        public Task<SecondarySubjectDTO> Create(SecondarySubjectDTO objDTO);
        public Task<SecondarySubjectDTO> Update(SecondarySubjectDTO objDTO);
        public Task<int> Delete(int id);
        public Task<IEnumerable<SecondarySubjectDTO>> GetAll();
        Task<IEnumerable<SecondarySubjectLookup>> GetLookup();
        Task<IEnumerable<SecondarySubjectLookup>> GetLookupExamId(int examId);
    }
}
