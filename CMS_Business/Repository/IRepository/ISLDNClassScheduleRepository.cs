using CMS_Models;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISLDNClassScheduleRepository
    {

        public Task<SLDNClassScheduleDTO> Create(SLDNClassScheduleDTO objDTO);
        public Task<SLDNClassScheduleDTO> Update(SLDNClassScheduleDTO objDTO);
        public Task<int> Delete(int id);
        public Task<SLDNClassScheduleDTO> Get(int id);
        public Task<IEnumerable<SLDNClassScheduleDTO>> GetAll();
        public Task<IEnumerable<SLDNClassScheduleDTO>> GetAllByClassId(int id);
        public Task<IEnumerable<SLDNClassScheduleDTO>> GetAllReport(int month, int year);
        public Task<IEnumerable<SLDNClassScheduleDTO>> GetReportByStudent(int studentId);


    }

}
