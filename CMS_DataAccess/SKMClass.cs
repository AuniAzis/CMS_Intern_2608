using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One SKM class. Since 2026-10-26 a class is one course (SKMDKMCourseId) taught to the students of one intake
    // (TVETCompanyId, a batch), the way a CMS class is a course taught in a semester, so a student is in one class per
    // course. Its students are in SKMClassStudents. Classes made before then have no intake or course.
    [Index(nameof(InstructorId))]
    [Index(nameof(TVETCompanyId))]
    [Index(nameof(SKMDKMCourseId))]
    [Index(nameof(ProgrammeId))]
    public class SKMClass
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int ProgrammeId { get; set; }                // Programmes.Id: the class's SKM programme (until 2026-11-12 the class stored the programme's name)
        public Guid InstructorId { get; set; }              // AspNetUsers.Id of an ADI_Instructor or TVETCoordinator (an SKMInstructor before 2026-10-28)
        public Guid? SecondInstructorId { get; set; }       // AspNetUsers.Id of another one, who also sees and marks the class
        public int? TVETCompanyId { get; set; }             // TVETCompanies.Id: the intake (batch) whose students take the class
        public int? SKMDKMCourseId { get; set; }            // SKMDKMCourses.Id: the course taught
        public bool IsActive { get; set; } = true;          // classes are retired, never deleted
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
