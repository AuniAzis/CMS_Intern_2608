using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class ProgrammePlanDTO
    {
        public int Id { get; set; }
        public int IntakeId { get; set; }
        public string? IntakeName { get; set; }
        public int ProgrammeId { get; set; }
        public string? ProgrammeName { get; set; }
        public string? ProgrammeCode { get; set; }
        public int SemSeq { get; set; }
        public int CourseId { get; set; }
        public string? CourseCode { get; set; }
        public string? CourseName { get; set; }
        public int CreditHour { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
        public bool IsElective { get; set; }
        public string? ElectiveGroup { get; set; }
    }
}
