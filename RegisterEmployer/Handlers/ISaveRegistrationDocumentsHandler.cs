using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.RegisterEmployer.Handlers
{
    public interface ISaveRegistrationDocumentsHandler
    {
        Task<bool> InvokeSaveRegistrationDocumentsService(List<IFormFile> formFiles,string documentDetails, string regionCode, string userName, string ssnNumber, string bpNumber);
    }
}
