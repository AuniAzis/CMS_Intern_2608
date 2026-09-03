using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class Assessment
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }
        public int CourseId { get; set; }
        public string? Label { get; set; }
        public double? Score { get; set; }
        public double? ScoreOf100 { get; set; }
        public int AssessmentTypeId { get; set; }
        [ForeignKey("AssessmentTypeId")]
        public AssessmentType? AssessmentType { get; set; }
        public int? CloTypeId { get; set; }
        public int? PloTypeId { get; set; }
        public int ClassId { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
        public bool IsFinalExam { get; set; }
        public bool IsAllowResit { get; set; }

    }
}
