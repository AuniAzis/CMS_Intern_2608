using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class SectionDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter code.")]
        public string Code { get; set; }
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public int? ClassId { get; set; }
        [ForeignKey("ClassId")]
        public ClassDTO Class { get; set; }




    }
}
