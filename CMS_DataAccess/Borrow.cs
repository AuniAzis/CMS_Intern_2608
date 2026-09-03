using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class Borrow
    {
        [Key]
        public int Id { get; set; }
        public DateTime DateOfBorrow { get; set; }
        public DateTime DueDate { get; set; }

        public int LibItemId { get; set; }
        [ForeignKey("LibItemId")]
        public LibItem LibItem { get; set; }

        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public Course Course { get; set; }

    }
}
