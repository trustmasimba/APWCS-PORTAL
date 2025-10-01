using System.Collections.Generic;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class RelationshipDocumentRequestDto
    {
        /// <summary>
        ///     Employee & dependant object
        /// </summary>
        public RelationshipDto RelationshipDto { get; set; }

        /// <summary>
        ///     List of dependant's documents
        /// </summary>
        public List<DependantDocumentDto> DependantDocumentDtos { get; set; }
    }
}