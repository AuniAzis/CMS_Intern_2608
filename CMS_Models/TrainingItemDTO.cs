using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CMS_Models
{
    public class TrainingApiResponse
    {
        [JsonPropertyName("status")]
        public int Status { get; set; }

        [JsonPropertyName("data")]
        public List<TrainingItemDTO> Data { get; set; }

        [JsonPropertyName("max")]
        public int Max { get; set; }
    }

    public class TrainingItemDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("start_date")]
        public DateTime? StartDate { get; set; }

        [JsonPropertyName("end_date")]
        public DateTime? EndDate { get; set; }

        [JsonPropertyName("duration")]
        public decimal Duration { get; set; }

        [JsonPropertyName("venue")]
        public string Venue { get; set; }

        [JsonPropertyName("location")]
        public string Location { get; set; }

        [JsonPropertyName("max_pax")]
        public int MaxPax { get; set; }

        [JsonPropertyName("student_max_pax")]
        public int StudentMaxPax { get; set; }

        [JsonPropertyName("reg_due")]
        public DateTime? RegDue { get; set; }

        [JsonPropertyName("nominate_due")]
        public DateTime? NominateDue { get; set; }

        [JsonPropertyName("cost")]
        public decimal Cost { get; set; }

        [JsonPropertyName("cost_type")]
        public string CostType { get; set; }

        [JsonPropertyName("featured")]
        public string Featured { get; set; }

        [JsonPropertyName("compulsory")]
        public string Compulsory { get; set; }

        [JsonPropertyName("program")]
        public TrainingProgramDTO Program { get; set; }

        [JsonPropertyName("training_type")]
        public TrainingTypeDTO TrainingType { get; set; }

        [JsonPropertyName("provider")]
        public TrainingProviderDTO Provider { get; set; }

        [JsonPropertyName("trainers")]
        public List<TrainingTrainerDTO> Trainers { get; set; }

        [JsonPropertyName("progress")]
        public TrainingProgressDTO Progress { get; set; }

        [JsonPropertyName("sessions")]
        public List<TrainingSessionDTO> Sessions { get; set; }
    }

    public class TrainingProgramDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("categories")]
        public TrainingCategoryDTO Categories { get; set; }

        [JsonPropertyName("tag")]
        public List<TrainingTagDTO> Tag { get; set; }
    }

    public class TrainingCategoryDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class TrainingTagDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class TrainingTypeDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("shortName")]
        public string ShortName { get; set; }
    }

    public class TrainingProviderDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class TrainingTrainerDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class TrainingProgressDTO
    {
        [JsonPropertyName("training_id")]
        public int TrainingId { get; set; }

        [JsonPropertyName("progress_code")]
        public int ProgressCode { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class TrainingSessionDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("training_id")]
        public int TrainingId { get; set; }

        [JsonPropertyName("start")]
        public DateTime? Start { get; set; }

        [JsonPropertyName("end")]
        public DateTime? End { get; set; }

        [JsonPropertyName("attendance_confirmed")]
        public string AttendanceConfirmed { get; set; }
    }
}
