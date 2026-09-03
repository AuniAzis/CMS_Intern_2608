using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CMS_DataAccess
{
    [Index(nameof(TktUpdateId))]
    public class TktUpdateFileStorage
    {
        [Key]
        public int Id { get; set; }
        public string? TKtUpdateFileName { get; set; }
        public int? TktUpdateId { get; set; }
        public DateTime DateCreated { get; set; }
        public Guid CreatedByUserId { get; set; }

    }
}
