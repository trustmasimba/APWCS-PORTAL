using Microsoft.AspNetCore.Http;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.RegisterEmployer.Services.Save
{
    public interface ISaveRegistrationDocumentsService
    {
        Task<StatusResponse> InsertDocument(IFormFile formFile,string documentTypeCode, string regionCode, string userName, string ssnNumber, string bpNumber);
    }
}
