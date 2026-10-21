using CMS_Business.Repository;
using CMS_DataAccess;
using CMS_Models;

namespace CMSWeb_Server.Helper
{
    /// <summary>
    /// One box on a student form (New Student, Edit SKM / DKM Student) for a custom field of the student's programme
    /// (SKMDKMProgrammeCustomField). The box suits the field's type, as on the CMS enrollment page; ToValues turns the
    /// boxes into the stored text that the student repositories' SaveCustomFieldValues takes.
    /// </summary>
    public class SKMDKMCustomFieldInput
    {
        public int FieldId { get; set; }
        public string FieldName { get; set; } = "";
        public string FieldType { get; set; } = "";
        public string? TextValue { get; set; }
        public DateTime? DateValue { get; set; }
        public double? NumberValue { get; set; }

        // A box per field, filled with the student's stored value for it (field id -> value) when they have one.
        public static List<SKMDKMCustomFieldInput> For(IEnumerable<SKMDKMProgrammeCustomFieldDTO> fields, IReadOnlyDictionary<int, string?> storedValues)
        {
            return fields.Select(f =>
            {
                storedValues.TryGetValue(f.Id, out var stored);
                return new SKMDKMCustomFieldInput
                {
                    FieldId = f.Id,
                    FieldName = f.FieldName,
                    FieldType = f.FieldType,
                    TextValue = f.FieldType == SKMDKMConstants.CustomFieldType_Text ? stored : null,
                    DateValue = f.FieldType == SKMDKMConstants.CustomFieldType_Date ? SKMDKMProgrammeRepository.StoredDate(stored) : null,
                    NumberValue = f.FieldType == SKMDKMConstants.CustomFieldType_Number ? SKMDKMProgrammeRepository.StoredNumber(stored) : null
                };
            }).ToList();
        }

        // Field id -> stored value; a blank box gives null, which clears the student's value.
        public static Dictionary<int, string?> ToValues(IEnumerable<SKMDKMCustomFieldInput> inputs) =>
            inputs.ToDictionary(i => i.FieldId, i => SKMDKMProgrammeRepository.ToStoredValue(i.FieldType, i.TextValue, i.DateValue, i.NumberValue));
    }
}
