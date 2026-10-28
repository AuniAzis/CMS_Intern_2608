using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISKMAttendanceSessionRepository
    {
        public Task<SKMAttendanceSessionDTO> Create(SKMAttendanceSessionDTO objDTO);
        public Task<SKMAttendanceSessionDTO> Update(SKMAttendanceSessionDTO objDTO);
        public Task<SKMAttendanceSessionDTO> Get(int id);
        public Task<IEnumerable<SKMAttendanceSessionDTO>> GetAllByClassId(int skmClassId);
        // A student's timetable between two dates, with their attendance, leave and whether they may apply now.
        public Task<IEnumerable<SKMStudentSessionDTO>> GetAllForStudent(int skmStudentId, DateTime fromDate, DateTime toDate, DateTime? today = null);
        public Task<int> Delete(int id);
        public Task<int> SyncStudents(int id, Guid userId);
        // The class's timetable template (SKMDKMTimetablePlanner): a blank one starting from its batch's dates, what a template
        // gives, and creating its new sessions.
        public Task<SKMDKMTimetableTemplateDTO> NewTimetableTemplate(int skmClassId, DateTime? today = null);
        public Task<SKMDKMTimetablePlanDTO> PlanTimetable(int skmClassId, SKMDKMTimetableTemplateDTO template);
        public Task<SKMDKMTimetablePlanDTO> CreateFromTimetable(int skmClassId, SKMDKMTimetableTemplateDTO template, Guid userId);
    }
}
