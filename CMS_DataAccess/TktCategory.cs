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
    public class TktCategory
    {
        [Key]
        public int Id { get; set; }
        public Guid? AspNetUserId_PIC { get; set; } //email address of person in charge for email purpose

        public string Name { get; set; }
        public string? ShortName { get; set; }

        public DateTime CreatedDate { get; set; }
        public Guid? AspNetUserId_Manager { get; set; } //to get manager for email manager alert
        public Guid? AspNetRoleId { get; set; } //to get role 

    }
}
