using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    /// <summary>
    ///     Defines the RelationshipType object
    /// </summary>
    public class RelationshipType
    {
        [Key]
        /// <summary>
        /// Code
        /// </summary>
        ///
        public string Code { get; set; }

        /// <summary>
        ///     Code description
        /// </summary>
        public string CodeDescription { get; set; }
    }
}