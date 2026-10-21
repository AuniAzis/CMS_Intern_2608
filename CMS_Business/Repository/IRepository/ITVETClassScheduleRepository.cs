using CMS_Models;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITVETClassScheduleRepository
    {

        public Task<TVETClassScheduleDTO> Create(TVETClassScheduleDTO objDTO);
        public Task<TVETClassScheduleDTO> Update(TVETClassScheduleDTO objDTO);
        public Task<int> Delete(int id);
        public Task<TVETClassScheduleDTO> Get(int id);
        public Task<IEnumerable<TVETClassScheduleDTO>> GetAll();
        public Task<IEnumerable<TVETClassScheduleDTO>> GetAllByClassId(int id);
        public Task<IEnumerable<TVETClassScheduleDTO>> GetAllReport(int month, int year);
        public Task<IEnumerable<TVETClassScheduleDTO>> GetReportByStudent(int studentId);


    }

}
