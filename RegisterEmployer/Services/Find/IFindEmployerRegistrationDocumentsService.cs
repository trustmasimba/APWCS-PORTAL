using Portal.RegisterEmployer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.RegisterEmployer.Services.Find
{
    public interface IFindEmployerRegistrationDocumentsService
    {
        Task<List<EmployerDocument>> GetEmployerDocumentNamesAsync();
    }
}
