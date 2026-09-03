using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class FinDocsListDTO
    {
        [Key] public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;  //name of the file
        public string? BillRefNo { get; set; } = string.Empty;   //Invoice, Receipt no.
        public string? PaymentStatus { get; set; } = "Pending";   //Pending,Partial,Paid,Refunded
        public bool? EmailReminderToStudent { get; set; } = false;   //Triggered Reminder?
        public bool? InstallmentMode { get; set; } = false; //Only Viewable by admin

        public DateTime? DocumentDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? DocumentDueDate { get; set; }
        public float? InvoiceAmount { get; set; } = 0;
        public float? AmountDue { get; set; } = 0;

        public DateTime DateCreated { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? DateUpdated { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }

        //FOREIGN DATA(s)
        public int? FinDocsCategoryId { get; set; }  // Foreign key property
        [ForeignKey("FinDocsCategoryId")]
        public FinDocsCategory FinDocsCategory { get; set; }  // Navigation property

        public int? SemesterId { get; set; }
        [ForeignKey("SemesterId")]
        public Semester Semester { get; set; }

        public int? StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        public int? EnrollmentId { get; set; }
        [ForeignKey("EnrollmentId")]
        public Enrollment Enrollment { get; set; }

        public int? ProgrammeId { get; set; }
        [ForeignKey("ProgrammeId")]
        public Programme Programme { get; set; }

        public int? IntakeId { get; set; }
        [ForeignKey("IntakeId")]
        public Intake Intake { get; set; }

        public int? StudentSemesterFeeId { get; set; }
        [ForeignKey("StudentSemesterFeeId")]
        public StudentSemesterFee? StudentSemesterFee { get; set; }

        public int? PaymentTransactionId { get; set; }
        [ForeignKey("PaymentTransactionId")]
        public PaymentTransaction? PaymentTransaction { get; set; }

    }
}
