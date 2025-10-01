using System.Collections.Generic;

namespace Portal.Services.Documents.Dtos
{
    public class ViewDocumentsDto
    {
        public List<DocumentNameDto> TotalDocuments { get; set; }
        public List<DocumentNameDto> SingleDocuments { get; set; }
        public List<DocumentNameDto> OptionGroupDocuments { get; set; }

        public Dictionary<string, List<DocumentNameDto>> GroupedDocumentNamesDto { get; set; }
    }
}