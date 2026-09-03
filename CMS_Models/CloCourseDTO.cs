using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class CloCourseDTO
    {
        [Key]
        public int Id { get; set; }
        public int CloTypeId { get; set; }
        public int PloProgrammeId { get; set; }
        public int PloTypeId{ get; set; }
        public int CourseId { get; set; }
        public double Weightage { get; set; } = 0;
        
        [Required(ErrorMessage = "Please enter description")]
        public string Description { get; set; } 
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
