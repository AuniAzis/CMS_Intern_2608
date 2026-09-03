using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class SchoolDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter code.")]
        public string Code { get; set; }
        
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }

        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? HOSId { get; set; }
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }


    }
}
