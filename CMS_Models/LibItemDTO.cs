using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_Models
{
    public class LibItemDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter title")]
        public string Title { get; set; }
        public string? Edition { get; set; }
        public string? Abstract { get; set; }

        public string? Authors { get; set; }
        public string? Author1LastName { get; set; }
        public string? Author1FirstName { get; set; }
        public string? Author2LastName { get; set; }
        public string? Author2FirstName { get; set; }
        public string? Author3LastName { get; set; }
        public string? Author3FirstName { get; set; }
        public string? Author4LastName { get; set; }
        public string? Author4FirstName { get; set; }
        public string? Author5LastName { get; set; }
        public string? Author5FirstName { get; set; }

        public int? Year { get; set; }
        public string? Series { get; set; }
        public string? SeriesNumber { get; set; }
        public int? Volume { get; set; }
        public int? NoOfVolumes { get; set; }
        public string? Place { get; set; }
        public string? Publisher { get; set; }
        public int? NoOfPages { get; set; }
        public string? Language { get; set; }
        public string? ISBN { get; set; }
        public string? ShortTitle { get; set; }
        public string? URL { get; set; }
        public DateTime? Assessed { get; set; }
        public string? CallNumber { get; set; }
        public string? Remarks { get; set; }
        public string? Status { get; set; } = "Active";
        public string? BookLocation { get; set; }
        public string? BookImage { get; set; }
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        
        [Required(ErrorMessage ="Please select item type")]
        public int? LibItemTypeId { get; set; }
        [ForeignKey("LibItemTypeId")]
        public ICollection<StudentAddressDTO>? Addresses { get; set; }
        public int? TotalQuantity { get; set; }
        public int? CurrentQuantity { get; set; }

    }
}
