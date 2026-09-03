namespace CMS_Models
{
    public class ProgrammeCustomFieldLookup
    {
        public int ProgrammeCustomFieldId { get; set; } // mapped from ProgrammeCustomField.Id
        public string FieldName { get; set; }
        public string FieldType { get; set; }
        public int DisplayOrder { get; set; }
    }
}
