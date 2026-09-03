namespace CMS_Models
{
    public class EnrollmentCustomFieldValueDTO
    {
        public int Id { get; set; }
        public int EnrollmentId { get; set; }
        public int ProgrammeCustomFieldId { get; set; }
        public string? Value { get; set; }

        // Denormalized for display/editing convenience - populated by a manual join in the repository, not AutoMapper
        public string? FieldName { get; set; }
        public string? FieldType { get; set; }
    }
}
