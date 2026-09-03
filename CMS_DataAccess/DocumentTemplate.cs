using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    public class DocumentTemplate
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Unique key identifying the template, e.g. "OfferLetter", "ConditionalOfferLetter".
        /// </summary>
        public string TemplateKey { get; set; }

        /// <summary>
        /// Display name for the template.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The Google Doc share URL for the template.
        /// </summary>
        public string GoogleDocUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public Guid? CreatedByUserId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
