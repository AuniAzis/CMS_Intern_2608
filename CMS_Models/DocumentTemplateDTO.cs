using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class DocumentTemplateDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Template key is required.")]
        public string TemplateKey { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Google Doc URL is required.")]
        public string GoogleDocUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public Guid? CreatedByUserId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
