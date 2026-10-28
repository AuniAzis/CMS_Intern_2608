using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IDKMAttendanceSessionRepository
    {
        public Task<DKMAttendanceSessionDTO> Create(DKMAttendanceSessionDTO objDTO);
        public Task<DKMAttendanceSessionDTO> Update(DKMAttendanceSessionDTO objDTO);
        public Task<DKMAttendanceSessionDTO> Get(int id);
        public Task<IEnumerable<DKMAttendanceSessionDTO>> GetAllByClassId(int dkmClassId);
        // A student's timetable between two dates, with their attendance, leave and whether they may apply now.
        public Task<IEnumerable<DKMStudentSessionDTO>> GetAllForStudent(int dkmStudentId, DateTime fromDate, DateTime toDate, DateTime? today = null);
        public Task<int> Delete(int id);
        public Task<int> SyncStudents(int id, Guid userId);
        // The class's timetable template (SKMDKMTimetablePlanner): a blank one starting from its batch's dates, what a template
        // gives, and creating its new sessions.
        public Task<SKMDKMTimetableTemplateDTO> NewTimetableTemplate(int dkmClassId, DateTime? today = null);
        public Task<SKMDKMTimetablePlanDTO> PlanTimetable(int dkmClassId, SKMDKMTimetableTemplateDTO template);
        public Task<SKMDKMTimetablePlanDTO> CreateFromTimetable(int dkmClassId, SKMDKMTimetableTemplateDTO template, Guid userId);
    }
}
