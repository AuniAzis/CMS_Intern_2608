using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        //[StringLength(10)]
        //public string Code { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
