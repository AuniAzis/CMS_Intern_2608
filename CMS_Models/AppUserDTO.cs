using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class AppUserDTO
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? NickName { get; set; }
        public Guid? AspNetUserId { get; set; }
        public DateTime? LastLogin { get; set; }
    }

}
