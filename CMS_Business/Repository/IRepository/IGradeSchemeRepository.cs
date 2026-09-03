using CMS_DataAccess;
using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IGradeSchemeRepository
    {
        public Task<GradeSchemeDTO> Create(GradeSchemeDTO objDTO);
        public Task<GradeSchemeDTO> Update(GradeSchemeDTO objDTO);
        public Task<int> Delete(int id);
        public Task<GradeSchemeDTO> Get(int id);
        public Task<IEnumerable<GradeSchemeDTO>> GetAll();
        public Task<IEnumerable<GradeSchemeLookup>> GetLookup();

        // Resolves the GradeScheme that applies to a programme at a given semester, walking any
        // SupersedesGradeSchemeId chain to find the newest version whose StartingSemester has
        // already been reached. Falls back to the programme's base GradeSchemeId when no
        // applicable version exists (e.g. for semesters before any version was introduced).
        public Task<int> ResolveGradeSchemeIdForProgrammeSemester(int programmeId, int semesterId);

    }
}
