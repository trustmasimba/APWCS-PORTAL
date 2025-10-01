using Portal.EmployerInspection.Dtos;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.EmployerInspection.Services.Find
{
    public interface IGetInspectionSheetService
    {
        Task<StatusResponse> GenerateReport(string ssrNumber,
                                            InspectionRequest inspectionSheetRequestDto,
                                            string employerRepresentative);
    }
}
