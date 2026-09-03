using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IAssessmentRepository
    {
        public Task<AssessmentDTO> Create(AssessmentDTO objDTO);
        public Task<AssessmentDTO> Update(AssessmentDTO objDTO);
        public Task<int> Delete(int id);
        public Task<AssessmentDTO> Get(int id);
        public Task<AssessmentDTO> GetByAssessmentTypeClass(int assessmentTypeId, int classId);
        public Task<IEnumerable<AssessmentDTO>> GetAll();
        public Task<IEnumerable<AssessmentDTO>> GetAllByClassId(int classid);
        public Task<IEnumerable<AssessmentDTO>> GetAllByCourseId(int courseid);
        public Task<IEnumerable<AssessmentDTO>> GetAllByCourseIdClassId(int courseid, int classid);

    }
}
