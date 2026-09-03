using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class EducationLevelDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter code.")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }

        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
