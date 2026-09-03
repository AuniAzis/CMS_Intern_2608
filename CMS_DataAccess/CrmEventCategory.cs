using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    [Index(nameof(Id))]
    [Index(nameof(Name))]
    public class CrmEventCategory
    {
        [Key]
        public int Id { get; set; }

        //[StringLength(10)]
        //public string Code { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime? UpdatedDate { get; set; }

    }
}
