using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    [Index(nameof(StudentId))]
    public class FileStorage
    {
        [Key]
        public int Id { get; set; }
        public string FileName { get; set; }
        public int StudentId { get; set; }
        public bool EmailToStudent { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public Guid CreatedByUserId { get; set; }
        public DateTime? AcknowledgeDate { get; set; }

    }
}
