using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

   
namespace CMS_DataAccess
{
    public class FinDocsCategory
    {
        [Key]
        public int Id { get; set; } //Docs Id
        public string DocTypeName { get; set; } // Docs Type
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

    }
}
