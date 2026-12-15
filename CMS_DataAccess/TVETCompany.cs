using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // A TVET cohort: what an enrollment's CompanyId and a TVET class's TVETCompanyId point at. Older rows are partner
    // companies (Sanmina, UWC...) and K-Youth cohorts. Since 2026-10 a batch (intake) made in the SKM / DKM Intake tab is a
    // row with a programme (ProgrammeId, a TVET programme in Programmes), named after it and its Year ("ADI SKM B6/26",
    // "ADI DKM B3/26", "K-Youth B8/26"), with its dates, head instructor and buddies (TVETCompanyBuddy).
    [Index(nameof(ProgrammeId))]
    public class TVETCompany
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Batch { get; set; }                     // the batch number, B(x)
        public string? Shift { get; set; }
        public int Year { get; set; }

        // ----- Batches (intakes) only -----
        public int? ProgrammeId { get; set; }               // Programmes.Id: the batch's programme (SKMDKMProgrammes.Id before 2026-11-11)
        public DateTime? OrientationDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid? HeadInstructorId { get; set; }         // AspNetUsers.Id
        public bool IsActive { get; set; } = true;          // batches are retired, never deleted (existing rows: true)

        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
