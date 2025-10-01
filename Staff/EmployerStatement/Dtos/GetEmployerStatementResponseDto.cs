using Portal.Models;
using System.Collections.Generic;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployerStatement.Dtos
{
    public class GetEmployerStatementResponseDto : ResponseDto
    {
        public List<StatementDto> StatementDtos { get; set; }
    }
}
