using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IPloResultRepository
    {
        public Task<PloResultDTO> Create(PloResultDTO objDTO);
        public Task<PloResultDTO> Update(PloResultDTO objDTO);
        public Task<int> Delete(int id);
        public Task<PloResultDTO> Get(int id);
        public Task<IEnumerable<PloResultDTO>> GetAll();
        public Task<IEnumerable<PloResultDTO>> GetAllWithFullScoreWithClassId(int classid, int courseid, int gradeschemeid);
        public Task<IEnumerable<PloResultDTO>> GetAllByClassStudentId(int classid, int studentid);


    }
}
