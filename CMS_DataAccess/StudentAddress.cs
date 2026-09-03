using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class StudentAddress
    {
        [Key]
        public int Id { get; set; }
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        //public string Name { get; set; }
        [StringLength(10)]
        public string? PostCode { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }

        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student? Student { get; set; }


    }
}
