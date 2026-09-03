namespace CMS_Models
{
    public class ProgrammePlanSummary
    {
        public int ProgrammeId { get; set; }
        public string ProgrammeName { get; set; } = string.Empty;
        public string ProgrammeCode { get; set; } = string.Empty;
        public string? ProgrammeRemark { get; set; }
        public int IntakeId { get; set; }
        public string IntakeName { get; set; } = string.Empty;
        public int TotalCourses { get; set; }
        public int TotalCreditHours { get; set; }
        public int TotalSemesters { get; set; }
    }
}
