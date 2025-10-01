using Portal.Models;
using Portal.RegisterEmployer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.RegisterEmployer.Services.Save
{
    public interface ISaveContactPersonService
    {
        Task<StatusResponse> InsertContactPerson(ContactPersonOrDirector contactPerson,
                                            long employerBusinessPartnerNumber,
                                            string UserName);
    }
}
