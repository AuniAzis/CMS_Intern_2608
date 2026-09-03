using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CMS_Models
{
    public class TktTicketDTO
    {
        [Key]
        public int Id { get; set; }
        public string? TktRefNum { get; set; }

        [Required(ErrorMessage = "Title cannot be empty!")]
        [MinLength(5, ErrorMessage = "Please enter at least 5 characters.")]
        [MaxLength(100, ErrorMessage = "Maximum 100 characters only")]
        public string Title { get; set; } 

        [Required(ErrorMessage = "Description cannot be empty!")]
        [MinLength(10, ErrorMessage = "Please enter at least 10 characters.")]
        [MaxLength(2000, ErrorMessage = "Maximum 2000 characters only")]
        public string? Description { get; set; }

        public Guid? RaisedByUserId { get; set; }
        public Guid? AssignedToUserId { get; set; }

        public int? Priority { get; set; } = 2;

        public DateTime? DateOfNextAction { get; set; } // for reminder/notification
        public string? Status { get; set; } = "Open"; // status text, eg., "Pending approval..."
        public bool IsClosed { set; get; } = false;
        public int? LatestReminderLevel { set; get; } // Track Level of Reminder sent


        [MinLength(10, ErrorMessage = "Please enter at least 10 characters.")]
        [MaxLength(200, ErrorMessage = "Maximum 200 characters only")]
        public string? Remarks { set; get; } = string.Empty; //used for stating reason on withdraw
                                                            // cannot set [Req] since only some tickets will be withdrawn

        [Required]
        public int TktCategoryId { get; set; }
        [ForeignKey("TktCategoryId")]
        public TktCategoryDTO TktCategory { get; set; }

        public ICollection<TktTicketUpdate>? TktTicketUpdate { get; set; }

        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? WIPDate { get; set; }
        public DateTime? CompletedDate { get; set; } // Closed or Withdrawn

    }
}



