using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class AssessmentDTO
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public int CourseId { get; set; }
        public ClassDTO? Class { get; set; }

        public string? Label { get; set; }

        public double? Score { get; set; }

        [Required(ErrorMessage = "Please enter weightage.")]
        [Range(0, 100, ErrorMessage = "Value must be between 0 and 100.")]
        public double? ScoreOf100 { get; set; }

        [Required(ErrorMessage = "Please select assessment type.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select assessment type")]
        public int AssessmentTypeId { get; set; }
        [ForeignKey("AssessmentTypeId")]
        public AssessmentTypeDTO? AssessmentType { get; set; }

        [Required(ErrorMessage = "Please select CLO type.")]
        public int? CloTypeId { get; set; }

        [Required(ErrorMessage = "Please select PLO/PO type.")]
        public int? PloTypeId { get; set; }
        public int? ClassId { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get;set; }
        public bool IsFinalExam { get; set; }
        public bool IsAllowResit { get; set; }



    }
}
