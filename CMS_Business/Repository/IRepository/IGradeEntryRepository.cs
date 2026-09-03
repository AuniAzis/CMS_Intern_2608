using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IGradeEntryRepository
    {
        public Task<GradeEntryDTO> Create(GradeEntryDTO objDTO);
        public Task<GradeEntryDTO> Update(GradeEntryDTO objDTO);
        public Task<int> Delete(int id);
        public Task<GradeEntryDTO> Get(int id);
        public Task<IEnumerable<GradeEntryDTO>> GetAll();
        public Task<IEnumerable<GradeEntryDTO>> GetAllByGradeSchemeId(int gradeSchemeId);
        public Task<IEnumerable<GradeEntryDTO>> DuplicateToGradeScheme(int sourceGradeSchemeId, int targetGradeSchemeId);
    }
}
