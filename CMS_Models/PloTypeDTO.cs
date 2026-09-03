using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class PloTypeDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter code.")]
        public string Code { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
