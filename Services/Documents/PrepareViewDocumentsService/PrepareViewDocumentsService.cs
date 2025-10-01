using System.Collections.Generic;
using System.Linq;
using Portal.Services.Documents.Dtos;

namespace Portal.Services.Documents.PrepareViewDocumentsService
{
    public class PrepareViewDocumentsService : IPrepareViewDocumentsService
    {
        public ViewDocumentsDto PrepareViewDocuments(IEnumerable<DocumentNameDto> documentNameDtos)
        {
            ViewDocumentsDto viewDocumentsDto = new()
            {
                TotalDocuments = new List<DocumentNameDto>(),
                SingleDocuments = new List<DocumentNameDto>(),
                OptionGroupDocuments = new List<DocumentNameDto>()
            };

            foreach (DocumentNameDto documentNameDto in documentNameDtos)
            {
                if (documentNameDto.TotalDocuments != 1) viewDocumentsDto.TotalDocuments.Add(documentNameDto);

                if (documentNameDto.OptionGroup != null) viewDocumentsDto.OptionGroupDocuments.Add(documentNameDto);

                if (documentNameDto.Condition.Equals("Single") && documentNameDto.TotalDocuments == 1)
                    viewDocumentsDto.SingleDocuments.Add(documentNameDto);
            }

            viewDocumentsDto.GroupedDocumentNamesDto = viewDocumentsDto.OptionGroupDocuments
                .GroupBy(documentNameDto => documentNameDto.GroupName)
                .ToDictionary(x => x.Key,
                    x => x.ToList());

            return viewDocumentsDto;
        }
    }
}