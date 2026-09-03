using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CMS_DataAccess
{
    [Index(nameof(AspNetUserId))]
    [Index(nameof(Email))]
    public class AppUser
    {
        [Key]
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? NickName { get; set; }
        public Guid? AspNetUserId { get; set; }
        public DateTime? LastLogin { get; set; }
    }
}
