using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployeeListing.Dtos
{
    public class GetActiveEmployeesResponseDto : ResponseDto
    {
        public List<EmployeeDto> EmployeeDtos { get; set; }
    }
}
